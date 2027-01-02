# Standalone Windows engine check. Never connect to an installed MySQL service.
param([string]$Bin = "$env:ProgramFiles\MySQL\MySQL Server 8.0\bin", [switch]$Accounts)

$ErrorActionPreference = 'Stop'
$server = Join-Path $Bin 'mysqld.exe'
$client = Join-Path $Bin 'mysql.exe'
$admin = Join-Path $Bin 'mysqladmin.exe'
foreach ($exe in $server, $client, $admin) {
    if (!(Test-Path -LiteralPath $exe)) { throw "Missing executable $exe" }
}
$name = "dwcheck_$([guid]::NewGuid().ToString('N'))"
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../.local'))
$work = Join-Path $root $name
$null = New-Item -ItemType Directory -Path $work
$instance = $null
$localArgs = @('--no-defaults', '--protocol=MEMORY', "--shared-memory-base-name=$name",
    '--user=root', '--skip-password', '--connect-timeout=2')
try {
    & $server --no-defaults "--datadir=$work" --initialize-insecure --console
    if ($LASTEXITCODE) { throw 'Could not initialize the disposable MySQL instance.' }

    $options = @('--no-defaults', "--datadir=`"$work`"", '--skip-networking', '--mysqlx=OFF',
        '--shared-memory', "--shared-memory-base-name=$name", '--console')
    $instance = Start-Process -FilePath $server -ArgumentList $options -WindowStyle Hidden -PassThru
    $ready = $false
    for ($attempt = 0; $attempt -lt 30; $attempt++) {
        if ($instance.HasExited) { throw 'Disposable MySQL stopped during startup.' }
        Start-Sleep -Seconds 1
        & $admin @localArgs ping 2>$null | Out-Null
        if ($LASTEXITCODE -eq 0) { $ready = $true; break }
    }
    if (!$ready) { throw 'Disposable MySQL startup timed out.' }
    $actual = & $client @localArgs --raw -N -B -e 'SELECT @@datadir'
    if ($LASTEXITCODE -or $actual.TrimEnd('\','/') -ne $work) {
        throw 'Unexpected MySQL data directory. No DDL executed.'
    }

    if ($Accounts) {
        $password = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
        $setup = @"
CREATE DATABASE $name CHARACTER SET utf8mb4;
CREATE USER 'dw_migration_test'@'localhost' IDENTIFIED BY '$password';
GRANT ALL ON $name.* TO 'dw_migration_test'@'localhost';
"@
        $setup | & $client @localArgs -N -B 2>$null
        if ($LASTEXITCODE) { throw 'Disposable account provisioning failed.' }
        try {
            $env:DEALWISE_TEST_INSTANCE = $name
            $env:DEALWISE_TEST_PASSWORD = $password
            $tests = Join-Path $PSScriptRoot '../backend/tests/DealWise.IntegrationTests'
            dotnet test $tests --no-restore --filter 'FullyQualifiedName~AccountMigrationTests'
            if ($LASTEXITCODE) { throw 'Account migration verification failed.' }
        }
        finally {
            Remove-Item Env:DEALWISE_TEST_INSTANCE, Env:DEALWISE_TEST_PASSWORD -ErrorAction SilentlyContinue
        }
        return
    }

    $sql = @'
CREATE DATABASE fixture CHARACTER SET utf8mb4;
USE fixture;
CREATE TEMPORARY TABLE probe (id BIGINT PRIMARY KEY, amount DECIMAL(18,2)) ENGINE=InnoDB;
ALTER TABLE probe ADD COLUMN recorded_at DATETIME(6);
START TRANSACTION;
INSERT INTO probe VALUES (1, 12.34, UTC_TIMESTAMP(6));
SELECT amount FROM probe WHERE id = 1;
ROLLBACK;
SELECT COUNT(*) FROM probe;
DROP TEMPORARY TABLE probe;
'@
    $result = $sql | & $client @localArgs -N -B
    if ($LASTEXITCODE -or ($result -join ',') -ne '12.34,0') { throw 'Engine check failed.' }
    Write-Output 'Disposable MySQL DDL, decimal and transaction checks passed.'
}
finally {
    if ($instance -and !$instance.HasExited) {
        & $admin @localArgs shutdown | Out-Null
        if (!$instance.WaitForExit(15000)) { throw "Check disposable process $($instance.Id)" }
    }
    $resolved = (Resolve-Path -LiteralPath $work).Path
    if ($resolved -eq (Join-Path $root $name) -and $name -match '^dwcheck_[a-f0-9]{32}$') {
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}

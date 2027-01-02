# Back up dealwise_dev, restore the copy into a scratch database and compare every table.
# Stop the API first. The file holds personal data, so keep it outside the repository.
param([Parameter(Mandatory)][string]$Folder)
$ErrorActionPreference = 'Stop'
$bin = Join-Path $env:ProgramFiles 'MySQL/MySQL Server 8.0/bin'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..')).TrimEnd('\', '/')
$target = (Resolve-Path $Folder).Path
if ("$target/".Replace('\', '/').StartsWith("$root/".Replace('\', '/'), [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Choose a folder outside the repository.'
}
$scratch = 'dealwise_restore_check'
$file = (Join-Path $target "dealwise-$(Get-Date -Format yyyyMMdd-HHmmss).sql").Replace('\', '/')
$login = '--no-defaults', '--protocol=TCP', '--host=127.0.0.1', '--port=3306', '--user=root', '--default-character-set=utf8mb4'

function Invoke-Sql([string]$Sql, [string]$Database) {
    $rows = & "$bin/mysql.exe" @login --batch --skip-column-names --execute=$Sql $Database
    if ($LASTEXITCODE) { throw 'MySQL command failed. Check the first reported error.' }
    $rows
}
function Get-Checksums([string]$Database) {
    $names = Invoke-Sql "SELECT table_name FROM information_schema.tables WHERE table_schema = '$Database' ORDER BY table_name" ''
    if (!$names) { throw "$Database has no tables." }
    $list = ($names | ForEach-Object { "``$_``" }) -join ', '
    (Invoke-Sql "CHECKSUM TABLE $list EXTENDED" $Database) -replace "^$Database\.", ''
}

$secret = Read-Host 'Local MySQL root password' -AsSecureString
$created = $false
try {
    # The client reads this variable, so the password never becomes a visible argument.
    $env:MYSQL_PWD = [Net.NetworkCredential]::new('', $secret).Password
    if (Invoke-Sql "SELECT 1 FROM information_schema.schemata WHERE schema_name = '$scratch'" '') {
        throw "$scratch already exists. Look inside it before removing it yourself."
    }
    & "$bin/mysqldump.exe" @login --single-transaction --hex-blob --no-tablespaces --set-gtid-purged=OFF "--result-file=$file" dealwise_dev
    if ($LASTEXITCODE) { throw 'Backup failed. Do not rely on the partial file.' }

    $null = Invoke-Sql "CREATE DATABASE $scratch CHARACTER SET utf8mb4" ''
    $created = $true
    $null = Invoke-Sql "source $file" $scratch
    $before = Get-Checksums 'dealwise_dev'
    $after = Get-Checksums $scratch
    if (Compare-Object @($before) @($after)) { throw 'The restored copy differs. Stop the API and try again.' }
    Write-Output "Backup verified. $(@($after).Count) tables match after a test restore: $file"
}
finally {
    if ($created) { $null = Invoke-Sql "DROP DATABASE $scratch" '' }
    $env:MYSQL_PWD = $null
    $secret.Dispose()
}

# Run locally in a private PowerShell terminal after the AddMyCards migration.
$ErrorActionPreference = 'Stop'
$client = Join-Path $env:ProgramFiles 'MySQL/MySQL Server 8.0/bin/mysql.exe'
$sql = Get-Content -Raw (Join-Path $PSScriptRoot '../database/reference/initial-cards.sql')
Write-Host 'Import ten reviewed card products into dealwise_dev. Enter the local MySQL root password.'
& $client --no-defaults --protocol=TCP --host=127.0.0.1 --port=3306 --user=root --password --database=dealwise_dev --batch --execute=$sql
if ($LASTEXITCODE) { throw 'Card import failed. Check the first reported database error.' }
Write-Host 'Catalog import complete.'

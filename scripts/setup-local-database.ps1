# Run once from a private terminal. MySQL prompts for the administrator password.
$ErrorActionPreference = 'Stop'
$mysql = Join-Path $env:ProgramFiles 'MySQL/MySQL Server 8.0/bin/mysql.exe'
$api = Join-Path $PSScriptRoot '../backend/src/DealWise.Api/DealWise.Api.csproj'
if (!(Test-Path $mysql)) { throw 'MySQL 8.0 client required.' }
$null = Get-Command dotnet
$id = ([xml](Get-Content -Raw $api)).Project.PropertyGroup.UserSecretsId
$store = Join-Path $env:APPDATA "Microsoft/UserSecrets/$id/secrets.json"
if (Test-Path $store) {
    $existing = Get-Content -Raw $store | ConvertFrom-Json
    if ($existing.'Database:Password' -or $existing.Database.Password) {
        throw 'Database:Password already exists. No changes made.'
    }
}

# Batch execution stops if the account exists. Never reset another account.
$account = "'dealwise_app'@'localhost'"
$sql = "CREATE USER $account IDENTIFIED BY RANDOM PASSWORD;"
$sql += "GRANT SELECT ON dealwise_dev.__EFMigrationsHistory TO $account;"
foreach ($table in 'banks','card_networks','card_products','card_product_networks','merchants','membership_plans','reward_programs','card_benefits','merchant_domains','offers','offer_products','offer_stacking_rules','voucher_offers') {
    $sql += "GRANT SELECT ON dealwise_dev.$table TO $account;"
}
foreach ($table in 'users','user_addresses','refresh_tokens','authentication_events','postal_offices','user_cards','user_memberships','products','product_variants','merchant_listings','listing_price_observations','shopping_lists','shopping_list_items','wishlist_items','search_history','listing_ratings') {
    $sql += "GRANT SELECT, INSERT, UPDATE, DELETE ON dealwise_dev.$table TO $account;"
}
try {
    $row = & $mysql --no-defaults --protocol=TCP --host=127.0.0.1 --port=3306 --user=root --password --database=dealwise_dev --batch --raw --skip-column-names --execute=$sql
    $status = $LASTEXITCODE
    if (!$row -or $row -isnot [string]) { throw 'No account created. Check the MySQL error.' }
    $fields = $row.Split([char]9)
    if ($fields[0] -ne 'dealwise_app' -or $fields[1] -ne 'localhost' -or !$fields[2]) {
        throw 'Unexpected MySQL response.'
    }
    @{ 'Database:Password' = $fields[2] } | ConvertTo-Json -Compress |
        dotnet user-secrets set --project $api | Out-Null
    if ($LASTEXITCODE) { throw 'Could not save the application password.' }
    if ($status) { throw 'Account created but grants incomplete. Check the MySQL error.' }
    Write-Output 'Saved the application password in DealWise.Api User Secrets.'
}
finally {
    $row = $fields = $existing = $null
}

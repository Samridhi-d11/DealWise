# Save a search provider key in DealWise.Api User Secrets and turn that provider on.
# The key travels over standard input, never through command arguments. No request is made.
param([Parameter(Mandatory)][ValidateSet('SerpApi', 'Tavily', 'Gemini')][string]$Provider)
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '../backend/src/DealWise.Api'
$secret = Read-Host "Paste your $Provider key, then press Enter" -AsSecureString
try {
    $key = [Net.NetworkCredential]::new('', $secret).Password.Trim()
    if ([string]::IsNullOrWhiteSpace($key) -or $key -match '\s') { throw 'Expected a nonempty key without spaces.' }
    @{ "Providers:${Provider}:ApiKey" = $key; "Providers:${Provider}:Enabled" = 'true' } | ConvertTo-Json -Compress |
        dotnet user-secrets set --project $project | Out-Null
    if ($LASTEXITCODE) { throw 'Could not save the key.' }
    Write-Output "$Provider is on. Restart the API to use it."
}
finally {
    $key = $null
    $secret.Dispose()
}

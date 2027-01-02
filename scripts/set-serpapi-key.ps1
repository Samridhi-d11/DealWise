# The JSON travels over standard input, never through external command arguments.
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '../tools/DealWise.ProviderProbe'
$secret = Read-Host 'Paste your SerpApi private key, then press Enter' -AsSecureString
try {
    $key = [Net.NetworkCredential]::new('', $secret).Password.Trim()
    if ([string]::IsNullOrWhiteSpace($key) -or $key -match '\s') {
        throw 'Expected a nonempty key without spaces.'
    }
    @{ 'Providers:SerpApi:ApiKey' = $key } | ConvertTo-Json -Compress |
        dotnet user-secrets set --project $project | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Could not save the probe secret.' }
    Write-Output 'SerpApi key saved for the DealWise probe only. No search was made.'
}
finally {
    $key = $null
    $secret.Dispose()
}

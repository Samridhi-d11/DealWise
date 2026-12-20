param([switch]$CleanInstall, [switch]$CheckMySql, [switch]$CheckLive)

$ErrorActionPreference = 'Stop'
function Invoke-FoundationCheck {
    param([string]$Tool, [string[]]$Arguments)
    & $Tool @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Tool $Arguments failed ($LASTEXITCODE)" }
}

Push-Location (Join-Path $PSScriptRoot '..')
try {
    $solution = 'backend/DealWise.slnx'
    Invoke-FoundationCheck dotnet @('restore', $solution, '--locked-mode')
    Invoke-FoundationCheck dotnet @('build', $solution, '--no-restore', '--no-incremental', '-m:1')
    Invoke-FoundationCheck dotnet @('test', $solution, '--no-build', '-m:1')

    Push-Location frontend
    try {
        if ($CleanInstall) { Invoke-FoundationCheck npm.cmd @('ci', '--no-audit', '--no-fund') }
        Invoke-FoundationCheck npm.cmd @('run', 'check')
        Invoke-FoundationCheck npm.cmd @('run', 'build')
    }
    finally { Pop-Location }

    if ($CheckMySql) { & "$PSScriptRoot/test-mysql.ps1" }
    if ($CheckLive) {
        foreach ($origin in @('http://localhost:5091', 'http://localhost:5173')) {
            $response = Invoke-WebRequest "$origin/api/v1/health" -UseBasicParsing -TimeoutSec 10
            if ($response.StatusCode -ne 200 -or ($response.Content | ConvertFrom-Json).status -ne 'ok' -or
                !$response.Headers['X-Correlation-ID']) { throw "Health response failed for $origin" }
        }
        $doc = Invoke-RestMethod 'http://localhost:5173/swagger/v1/swagger.json' -TimeoutSec 10
        if (!$doc.paths.'/api/v1/health'.get) { throw 'Swagger is missing the health endpoint.' }
    }
    Invoke-FoundationCheck git @('diff', '--check')
    Invoke-FoundationCheck git @('diff', '--cached', '--check')
    Write-Output 'Selected foundation checks passed.'
}
finally { Pop-Location }

# DW-039. Search ten real products through the local API and record what each store returned.
# Start the API with live providers first. It spends provider credits, so it asks before starting.
param(
    [Parameter(Mandatory)][string]$Report,
    [pscredential]$Account = (Get-Credential -Message 'Your local DealWise login'),
    [string]$Api = 'http://localhost:5091',
    [string[]]$Products = @(
        'Samsung Galaxy S25 Mint 12GB 256GB', 'Apple iPhone 16 Black 128GB', 'OnePlus 13R Black 12GB 256GB',
        'Sony WH-1000XM5 Black', 'JBL Flip 6 Blue', 'Philips HL7756 Mixer Grinder',
        'Puma Smash v2 White UK 9', 'Levis 511 Blue Jeans Size 32',
        'Minimalist Niacinamide 10% Serum 30ml', 'Cetaphil Gentle Skin Cleanser 250ml'),
    [switch]$Yes
)
$ErrorActionPreference = 'Stop'
if (([uri]$Api).Host -notin 'localhost', '127.0.0.1') { throw 'Use a local API.' }
if (!$Yes) {
    Write-Output "This runs $($Products.Count) searches. Each new one uses up to 2 SerpApi credits and 1 Tavily request."
    if ((Read-Host 'Type yes to spend them') -ne 'yes') { Write-Output 'Nothing was searched.'; return }
}

$login = @{ email = $Account.UserName; password = $Account.GetNetworkCredential().Password } | ConvertTo-Json
# The API expects this header from its own clients, so other websites cannot sign a browser in.
$session = Invoke-RestMethod "$Api/api/v1/auth/login" -Method Post -ContentType 'application/json' -Body $login -Headers @{ 'X-DealWise' = '1' }
$headers = @{ Authorization = "Bearer $($session.accessToken)" }

function Read-Product([string]$Name) {
    $row = [ordered]@{ Product = $Name; Result = ''; Exact = 0; Priced = 0; Ranked = 0; Rated = 0; Lowest = ''; Seconds = 0 }
    $watch = [Diagnostics.Stopwatch]::StartNew()
    try {
        $found = Invoke-RestMethod "$Api/api/v1/search?q=$([uri]::EscapeDataString($Name))" -Headers $headers -TimeoutSec 40
        $exact = @($found.offers | Where-Object exactVariant)
        $row.Exact = $exact.Count
        $row.Priced = @($exact | Where-Object { $null -ne $_.price }).Count
        $row.Ranked = @($exact | Where-Object { $null -ne $_.rank }).Count
        $row.Rated = @($exact | Where-Object { $null -ne $_.rating }).Count
        $best = $exact | Where-Object rank -EQ 1
        if ($best) { $row.Lowest = "$($best.merchant) $($best.total)" }
        $row.Result = if ($found.isSample) { 'Sample data' } elseif ($found.hasWinner) { 'Compared' }
            elseif (@($found.choices).Count) { 'Needs a variant choice' }
            elseif ($row.Priced) { 'Priced, no winner' } elseif ($row.Exact) { 'Found, no price' } else { 'Not found' }
        $script:offers += @($found.offers | Select-Object @{ n = 'product'; e = { $Name } }, merchant, title, url, price,
            deliveryCharge, total, availability, exactVariant, rank, rating, ratingCount)
    }
    catch { $row.Result = "Failed: $($_.Exception.Message)" }
    $row.Seconds = [math]::Round($watch.Elapsed.TotalSeconds, 1)
    [pscustomobject]$row
}

$offers = @()
$rows = foreach ($product in $Products) { Read-Product $product }
$null = New-Item -ItemType Directory -Force $Report
$rows | Export-Csv (Join-Path $Report 'trial-summary.csv') -NoTypeInformation -Encoding utf8
$offers | Export-Csv (Join-Path $Report 'trial-offers.csv') -NoTypeInformation -Encoding utf8
$rows | Format-Table -AutoSize
$compared = @($rows | Where-Object Result -EQ 'Compared').Count
Write-Output "$compared of $($rows.Count) products had a confirmed winner. Open each link in trial-offers.csv and check the price by hand."

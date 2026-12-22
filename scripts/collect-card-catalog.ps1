# PowerShell 7. Only public issuer pages. No database or credentials.
[CmdletBinding()]
param([switch]$Refresh)
$ErrorActionPreference = 'Stop'
$targets = @'
Issuer,Code,Name,Type,Url
ICICI,AMAZON_PAY,Amazon Pay,Credit,https://www.icici.bank.in/personal-banking/cards/credit-card/amazon-pay-credit-card
AXIS,FLIPKART_CREDIT,Flipkart,Credit,https://www.axis.bank.in/cards/credit-card/flipkart-axisbank-credit-card
SBI_CARD,CASHBACK,Cashback,Credit,https://www.sbicard.com/en/faq/cashback-sbi-card-faq.page
HDFC,MILLENNIA_CREDIT,Millennia,Credit,https://www.hdfc.bank.in/credit-cards/millennia-credit-card
AXIS,ACE,ACE,Credit,https://www.axis.bank.in/cards/credit-card/axis-bank-ace-credit-card
HDFC,MILLENNIA_DEBIT,Millennia,Debit,https://www.hdfc.bank.in/debit-cards/millennia-debit-card
SBI,GLOBAL_INTERNATIONAL,Global International,Debit,https://sbi.bank.in/en/web/personal-banking/cards/debit-card/sbi-global-international-debit-car/
AXIS,FLIPKART_DEBIT,Flipkart,Debit,https://www.axis.bank.in/cards/debit-card/flipkart-debit-card
HDFC,EASYSHOP_PLATINUM,Easyshop Platinum,Debit,https://www.hdfc.bank.in/debit-cards/easyshop-platinum-debit-card
ICICI,PLATINUM_CHIP,Platinum,Debit,https://www.icici.bank.in/personal-banking/cards/debit-card/platinum-chip-card
'@ | ConvertFrom-Csv

$cards = foreach ($target in $targets) {
    $page = Invoke-WebRequest $target.Url -TimeoutSec 20 -MaximumRedirection 0
    $html = $page.Content
    $title = [Net.WebUtility]::HtmlDecode([regex]::Match(
        $html, '(?is)<title[^>]*>(.*?)</title>').Groups[1].Value.Trim())
    $name = [regex]::Escape($target.Name)
    $pattern = if ($target.Code -eq 'CASHBACK') {
        'Cashback SBI Card'
    } else {
        "\b$name\b.*?$($target.Type) Card\b"
    }
    $identity = [regex]::Match($title, $pattern, 'IgnoreCase')
    if ($page.StatusCode -ne 200 -or !$identity.Success -or $title.Length -gt 180) {
        throw "Review product identity at $($target.Url). Snapshot unchanged."
    }

    $clean = $html -replace '(?is)<(script|style|nav)\b.*?</\1>', ' '
    $body = [Net.WebUtility]::HtmlDecode(($clean -replace '<[^>]+>', ' ')) -replace '\s+', ' '
    $networks = @()
    if ($target.Code -eq 'GLOBAL_INTERNATIONAL' -and
        $body -match 'SBI Global International Debit Card \(Available on RuPay / MasterCard / VISA\)') {
        $networks = @('RUPAY', 'MASTERCARD', 'VISA')
    }
    if ($target.Code -eq 'FLIPKART_DEBIT' -and
        $body -match 'Card Platform Visa/ Mastercard Issuance Fees') {
        $networks = @('VISA', 'MASTERCARD')
    }

    [pscustomobject]@{
        issuerCode = $target.Issuer
        productCode = $target.Code
        name = $target.Name
        type = $target.Type
        networks = $networks
        source = $target.Url
        observedUtc = [DateTime]::UtcNow.ToString('o')
        matchedText = $identity.Value
    }
}

if ($Refresh) {
    $path = Join-Path $PSScriptRoot '../backend/tests/DealWise.UnitTests/Cards/catalog.json'
    ConvertTo-Json -InputObject $cards -Depth 4 | Set-Content $path -Encoding utf8
}
$cards

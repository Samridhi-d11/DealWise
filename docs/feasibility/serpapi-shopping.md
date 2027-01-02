# Phase 1.1 · Google Shopping India

DW-013 · Compare Samsung Galaxy S25 Mint 12 GB / 256 GB using the [standalone probe](../../tools/DealWise.ProviderProbe/). This read-only test uses no application database, browser login, React UI or generative AI.

## Seven-store comparison

Install Chrome and Node 24. Set both keys in the ignored probe .env as described below. Check remaining free credits before a live run. From the repository root run

```powershell
npm ci --prefix tools/DealWise.ProviderProbe/browser --ignore-scripts
dotnet run --project tools/DealWise.ProviderProbe -- --compare
```

The command sends seven site-restricted SerpApi queries and at most one Basic Tavily batch. Unresolved URLs open in isolated Playwright Chrome sessions. Croma, Reliance Digital and Samsung can reuse reviewed product links if discovery misses them. Their prices must come from this run. Missing links skip both detail providers. Access denials remain unresolved.

The trace records each provider and the time of the last observation in UTC. Search prices can be stale. Conflicting quotes trigger a check of the first matching priced listing. Samsung requires the selected model code and storage before stock assessment. Estimates use at least two distinct quoted stores, never enter rankings and never replace unavailable items. The top three are observed listings only. No PIN, shipping, coupon or checkout verification is included.

## Local setup

1. [Register](https://serpapi.com/users/sign_up) and confirm the [free plan](https://serpapi.com/pricing) has a remaining search. Avoid paid usage.
2. Sign in and copy the key from [Manage API Key](https://serpapi.com/manage-api-key).
3. In `tools/DealWise.ProviderProbe/`, copy [.env.example](../../tools/DealWise.ProviderProbe/.env.example) to `.env` if missing. Open only the local `.env`, paste the key after `SERPAPI_API_KEY=` and save. Keep the example blank.
4. Run this from the repository root to check presence without sending a request.

```powershell
dotnet run --project tools/DealWise.ProviderProbe -- --check
```

The probe reads its own Git-ignored .env on each run without exporting values to the process. An absent or blank key falls back to this tool's .NET User Secrets. To configure that fallback, run [the masked helper](../../scripts/set-serpapi-key.ps1). Both stores are local and unencrypted. Keep them out of logs, screenshots, shell history, chat and frontend files. To remove both credentials, clear the local .env entry and run `dotnet user-secrets remove Providers:SerpApi:ApiKey --project tools/DealWise.ProviderProbe` if configured.

## Verification

Run the [offline suite](../../tools/DealWise.ProviderProbe.Tests/ShoppingSearchTests.cs) without credentials. All provider responses in these tests are synthetic.

```powershell
dotnet test tools/DealWise.ProviderProbe.Tests
```

For one authorized site-restricted Google Search run the following once. Use `--shopping` instead to test Google Shopping with the same scope. Each invocation can consume quota. No automatic retries, pagination or unrestricted fallback.

The Samsung probe targets Amazon India, Flipkart, Croma, Reliance Digital, Vijay Sales, Tata CLiQ and Samsung India. Organic results require a matching HTTPS host and the Indian path for Samsung. Numeric snippet prices without explicit INR currency remain unknown. Shopping results require an approved source label. Label-only candidates remain unverified.

```powershell
dotnet run --project tools/DealWise.ProviderProbe -- --live
```

The [Google Shopping request](https://serpapi.com/google-shopping-api) uses English, India and Bengaluru. Check the [Samsung India reference](https://www.samsung.com/in/smartphones/galaxy-s/galaxy-s25-mint-256gb-sm-s931blgcins/) for the base Galaxy S25, Mint, 12 GB RAM and 256 GB storage. Reject accessories, refurbished, Plus, Ultra, wrong colour and wrong storage. Mark missing attributes uncertain.

## Read the report

Record receipt time, provider processing time if present, latency, dashboard quota delta, source count, exact matches, unknown prices and usable retailer links. Review similar names carefully. A source label may cover multiple sellers. The console keeps query-free HTTPS paths for the seven selected retailers. A path may lose variant information. Recheck the selected option on the merchant page. Google links and opaque detail tokens do not count as direct purchase URLs.

Prices require a positive numeric extracted_price and an INR display marker. Review displayed price, rating and delivery text separately. Never infer PIN serviceability or free shipping from a city search. Two distinct confirmed offers with known delivered totals are required before declaring a winner. This probe does not rank stores.

Exit 0 indicates a completed check or a parsed list, including an empty list. Exit 2 means usage or key setup needs attention. Exit 1 means the search, connection or response failed. Check the dashboard before retrying. Do not publish raw responses or full request URLs.

### Tavily merchant detail check

Set TAVILY_API_KEY in the same ignored probe .env file. Run `dotnet run --project tools/DealWise.ProviderProbe -- --extract` for one live Basic Extract batch covering Croma, Reliance Digital and Samsung India. Use free credits only. Review excerpts for S25 Mint 12 GB / 256 GB manually. Exclude MRP, EMI, exchange and conditional offers from the base price. Missing evidence leaves the merchant price unknown.

# DW-032 · Phase 9 · Price history

Status: Awaiting User Review. No schema change. It reads `listing_price_observations` from DW-027.

- A point is the lowest listed price DealWise saw on one day in India, across all stores, before delivery and
  offers. Sold-out prices are left out.
- The window is the last 12 months. Prices exist only for days when somebody searched, so the page states how
  many days were seen and since when. The line stops after 14 days without a price.
- "Now" uses each store's latest price from the last 24 hours. Percent above lowest compares it with the
  12-month low.

| Suggestion | Rule |
| --- | --- |
| Not enough history | Fewer than 20 days with a price, or less than 90 days between the first and last |
| No current price | Nothing seen in the last 24 hours |
| Close to the lowest | Up to 3% above the lowest |
| Above the lowest | More than 3% and less than 15% |
| Well above the lowest | 15% or more |

The thresholds are proposed defaults in `PriceHistory.cs`. They describe the past. There is no forecast or alert.
No outside history is imported, so real products start with one point and fill in over time.

## Local review

1. With the sample source on, search `aster n5 mint 12gb ram 256gb`. Expect "Not enough history".
2. Run `./scripts/import-cards.ps1 -Catalog sample-price-history`. It adds 69 invented past prices, which a live
   source ignores. Run it again and expect no new rows.
3. Refresh. Expect 70 days, a lowest price of ₹41,884, now ₹41,999, 0.3% above, and a gap in the line.
4. Move over the chart to read a day, then open the table.

API: `GET /api/v1/products/{variantId}/history`.

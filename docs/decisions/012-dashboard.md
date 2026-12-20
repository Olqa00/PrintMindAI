# 012 Dashboard

Accepted for PM-010. Combine live inventory, printers, unarchived projects and printing jobs with historical activity. Count UTC calendar days including today (7, 30 default, 90, current month or all). Use historical print time or finalization time. Success is completed divided by completed plus failed. Display cancellations separately and no rate for an empty denominator.

Include actual grams and time even for failures, cancellations and historical runs without deductions. Stock shows current balances independently. For each terminal job select the newest complete actual snapshot in the selected currency, breaking ties by ID. Ignore manual and planned quotes. Show unpriced counts and keep missing totals distinct from zero. Chart only days with activity. No AI operations exist yet.

Use an owner-scoped no-tracking read model without changes to the database. Recharts 3.11.3 (MIT) with react-is 19.3.1 matches React 19.3.1.

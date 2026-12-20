# 011 Pricing

Accepted for PM-009. Support manual estimates and planned or actual job calculations. Use one of PLN, EUR and USD per calculation without conversion. Global energy and labor defaults are currency-specific. Use printer power and printer-specific wear. Save immutable snapshots explicitly, including inputs and outputs. Missing costs allow partial totals only.

Implementation conventions: decimal arithmetic, midpoint away from zero at two currency digits per displayed component, total of rounded components. Round unit prices independently. Inputs cover a whole run. Optional charges default to zero. A missing power, tariff, wear or material price is unknown unless the corresponding quantity is zero. Labor rate is required for positive labor time.

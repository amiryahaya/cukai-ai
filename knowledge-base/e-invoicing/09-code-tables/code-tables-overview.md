# Code Tables Overview

> Source: https://sdk.myinvois.hasil.gov.my/codes/
> Last fetched: 2026-03-02

## Available Code Tables

| # | Code Table | Description | Detailed File |
|---|-----------|-------------|---------------|
| 1 | Classification Codes | Category of products/services being billed | [classification-codes.md](classification-codes.md) |
| 2 | Country Codes | Country codes for address information and Country of Origin | See SDK `/codes/countries/` |
| 3 | Currency Codes | Permitted currency codes for document submission | See SDK `/codes/currencies/` |
| 4 | e-Invoice Types | Document type identification codes | [e-invoice-types.md](e-invoice-types.md) |
| 5 | MSIC Codes | Malaysia Standard Industrial Classification codes | See SDK `/codes/msic-codes/` |
| 6 | Payment Modes | Payment mechanism codes | [payment-mode-codes.md](payment-mode-codes.md) |
| 7 | State Codes | Malaysian states and federal territories | [state-codes.md](state-codes.md) |
| 8 | Tax Types | Tax classification codes | [tax-type-codes.md](tax-type-codes.md) |
| 9 | Unit of Measurement | UN/ECE measurement unit codes | [unit-of-measurement.md](unit-of-measurement.md) |

## Usage Notes

- Always use **numeric code values**, not descriptions, when submitting documents
- Each code table has a downloadable JSON file from the SDK for integration
- Country codes also apply to "Country of Origin" data fields
- MSIC codes are a large reference table — download the JSON for integration
- Currency codes follow ISO 4217 standard

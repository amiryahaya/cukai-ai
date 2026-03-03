# e-Invoice Document Types

> Source: https://sdk.myinvois.hasil.gov.my/types/
> Last fetched: 2026-03-02

## Overview

The MyInvois System supports UBL 2.1 standards in both JSON and XML formats, following:
- [UBL-2.1](http://docs.oasis-open.org/ubl/UBL-2.1.html)
- [UBL-2.1-JSON-v2.0](https://docs.oasis-open.org/ubl/UBL-2.1-JSON/v2.0/cnd01/UBL-2.1-JSON-v2.0-cnd01.html)

## Document Types

| Code | Type | Description |
|------|------|-------------|
| 01 | Invoice | Commercial documents issued by suppliers to record transactions with buyers |
| 02 | Credit Note | Correct errors, apply discounts, or record returns — reduces original invoice value without refunding money |
| 03 | Debit Note | Indicate additional charges on a previously issued invoice |
| 04 | Refund Note | Confirm payment refunds to buyers |
| 11 | Self-Billed Invoice | Invoices issued by parties other than the supplier (typically buyers) under specific circumstances per e-Invoice guidelines |
| 12 | Self-Billed Credit Note | Buyer-issued corrections on self-billed invoices |
| 13 | Self-Billed Debit Note | Buyer-issued additional charges on self-billed invoices |
| 14 | Self-Billed Refund Note | Buyer-issued payment refund confirmations |

## Document Versions

Each document type supports two versions:

| Version | Signature Validation | Status |
|---------|---------------------|--------|
| v1.0 | Disabled | **Deprecated** — will be replaced by v1.1 |
| v1.1 | Enabled | **Recommended** — use for digital signature testing and production |

### Key Differences

- Digital signature can **only be validated in version 1.1**
- Version 1.0 submission is allowed until LHDNM issues an official notice requiring v1.1
- Version 1.1 strongly recommended for all new integrations

## UBL JSON Value Mappings

Every attribute value should be paired with key `"_"`. Example:

```json
{
  "InvoiceTypeCode": {
    "_": "02"
  }
}
```

This represents a Credit Note (code `02`).

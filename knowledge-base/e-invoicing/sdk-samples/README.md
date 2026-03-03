# SDK Sample Files

> Source: https://sdk.myinvois.hasil.gov.my/sample/
> Downloaded: 2026-03-02
> Total files: 49

## Directory Structure

```
sdk-samples/
├── signed/          # 2 files — Signed document examples (with digital signature)
├── postman/         # 3 files — Postman collection + environment configs
└── payloads/        # 44 files — Sample e-invoice payloads (v1.0 + v1.1, XML + JSON)
```

## Signed Document Samples

| File | Description |
|------|-------------|
| `one-doc-signed.xml` | UBL 2.1 Invoice XML with XAdES digital signature |
| `sample-ul-invoice-2.1-signed.min.json` | UBL 2.1 Invoice JSON with digital signature |

## Postman Collection

| File | Description |
|------|-------------|
| `EInvoicing-SDK.postman_collection.json` | Full API collection for e-Invoice testing |
| `PROD-Env.postman_environment.json` | Production environment variables |
| `SANDBOX-Env.postman_environment.json` | Sandbox environment variables |

## Sample Payloads (44 files)

All document types available in both XML and JSON, for versions 1.0 and 1.1.

### Document Types Covered

| Document Type | v1.0 Variants | v1.1 Variants |
|---------------|---------------|---------------|
| Invoice | Standard, Foreign Currency, Multi-Line Item, Consolidated | Standard, Foreign Currency, Multi-Line Item, Consolidated |
| Credit Note | Standard | Standard |
| Debit Note | Standard | Standard |
| Refund Note | Standard | Standard |
| Self-Billed Invoice | Standard | Standard |
| Self-Billed Credit Note | Standard | Standard |
| Self-Billed Debit Note | Standard | Standard |
| Self-Billed Refund Note | Standard | Standard |

### File Naming Convention

```
{version}-{DocumentType}-{Variant}-Sample.{format}
```

- **Version**: `1.0` or `1.1`
- **DocumentType**: `Invoice`, `Credit-Note`, `Debit-Note`, `Refund-Note`, `Self-Billed-Invoice`, `Self-Billed-Credit`, `Self-Billed-Debit`, `Self-Billed-Refund`
- **Variant** (Invoice only): `ForeignCurrency`, `MultiLineItem`, `Consolidated`
- **Format**: `.xml` or `.json`

### Complete File List

#### Invoices (16 files)
- `1.0-Invoice-Sample.xml` / `.json`
- `1.0-Invoice-ForeignCurrency-Sample.xml` / `.json`
- `1.0-Invoice-MultiLineItem-Sample.xml` / `.json`
- `1.0-Invoice-Consolidated-Sample.xml` / `.json`
- `1.1-Invoice-Sample.xml` / `.json`
- `1.1-Invoice-ForeignCurrency-Sample.xml` / `.json`
- `1.1-Invoice-MultiLineItem-Sample.xml` / `.json`
- `1.1-Invoice-Consolidated-Sample.xml` / `.json`

#### Credit Notes (4 files)
- `1.0-Credit-Note-Sample.xml` / `.json`
- `1.1-Credit-Note-Sample.xml` / `.json`

#### Debit Notes (4 files)
- `1.0-Debit-Note-Sample.xml` / `.json`
- `1.1-Debit-Note-Sample.xml` / `.json`

#### Refund Notes (4 files)
- `1.0-Refund-Note-Sample.xml` / `.json`
- `1.1-Refund-Note-Sample.xml` / `.json`

#### Self-Billed Invoices (4 files)
- `1.0-Self-Billed-Invoice-Sample.xml` / `.json`
- `1.1-Self-Billed-Invoice-Sample.xml` / `.json`

#### Self-Billed Credit Notes (4 files)
- `1.0-Self-Billed-Credit-Sample.xml` / `.json`
- `1.1-Self-Billed-Credit-Sample.xml` / `.json`

#### Self-Billed Debit Notes (4 files)
- `1.0-Self-Billed-Debit-Sample.xml` / `.json`
- `1.1-Self-Billed-Debit-Sample.xml` / `.json`

#### Self-Billed Refund Notes (4 files)
- `1.0-Self-Billed-Refund-Sample.xml` / `.json`
- `1.1-Self-Billed-Refund-Sample.xml` / `.json`

## Notes

- v1.0 samples use the original field set; v1.1 adds additional fields introduced in SDK updates
- Invoice samples include variants (foreign currency, multi-line, consolidated); other document types have standard samples only
- Self-billed samples use `Self-Billed-Credit` (not `Self-Billed-Credit-Note`) in filenames
- Signed samples include XAdES digital signature structure required for submission
- Postman collection covers all API endpoints and can be used with sandbox environment for testing

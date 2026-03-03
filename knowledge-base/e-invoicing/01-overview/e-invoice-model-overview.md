# Overview of the e-Invoice Model

> Source: https://www.hasil.gov.my/en/e-invoice/implementation-of-e-invoicing-in-malaysia/overview-of-the-e-invoice-model/
> Last fetched: 2026-03-02

## Two Transmission Mechanisms

Taxpayers can select the most suitable mechanism based on their business requirements:

### 1. MyInvois Portal

- Hosted directly by IRBM — no cost to access or use
- Suitable for taxpayers without API connectivity
- User-friendly alternative for smaller transaction volumes
- Available on web (computers, laptops, tablets) and mobile apps (iOS, Android, Huawei AppGallery)
- Users must activate profile via web portal before accessing mobile app

### 2. Application Programming Interface (API)

- Direct system-to-system data transmission between taxpayer ERP systems and MyInvois
- Requires initial technology investment and system modifications
- Best suited for large enterprises with high transaction volumes
- Supports JSON and XML formats (UBL 2.1)

## e-Invoice Workflow

1. **Transaction Occurs** — Sale or business transaction takes place
2. **e-Invoice Issuance** — Supplier issues e-Invoice via MyInvois Portal or API
3. **Data Transmission** — Document sent to IRBM's system
4. **Validation** — e-Invoices validated in near real-time within IRBM database
5. **Storage & Access** — Validated documents stored for taxpayer historical review

## Environment URLs

| Environment | Portal | API |
|------------|--------|-----|
| Production | myinvois.hasil.gov.my | api.myinvois.hasil.gov.my |
| Sandbox | preprod.myinvois.hasil.gov.my | preprod-api.myinvois.hasil.gov.my |

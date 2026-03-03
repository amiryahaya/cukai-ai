# ClearTax Malaysia e-Invoicing Overview

> Source: https://www.cleartax.com/my/en/e-invoicing-malaysia
> Authority: Third-party (MDEC-accredited provider)
> Last fetched: 2026-03-02
> Use: Reference material — cross-check against official LHDN sources

## What is e-Invoicing?

An electronic invoice represents a structured electronic document of a commercial transaction between a seller and purchaser, in a predefined format (such as XML or JSON), that goes through the IRBM portal in real time for validation and recordkeeping.

## Key Requirements

- **Format**: UBL 2.1 format (XML or JSON)
- **Data Fields**: Must include 55 specific data points covering seller/buyer details, transaction items, quantities, prices, taxes, totals, and payment information
- **Digital Signature**: Required using Digital Certificates issued by IRBM
- **Scope**: Applies to B2B, B2C, and B2G transactions (including cross-border trade where Malaysian buyers self-bill for imports)
- **Real-time Validation**: All invoices must be validated through the MyInvois system in real-time

## Implementation Timeline (4-Phase Rollout)

| Phase | Start Date | Turnover Threshold | Relaxation End |
|-------|------------|-------------------|-----------------|
| 1 | Aug 1, 2024 | >RM100 million | Jan 31, 2025 |
| 2 | Jan 1, 2025 | RM25–100 million | Jun 30, 2025 |
| 3 | Jul 1, 2025 | RM5–25 million | Dec 31, 2025 |
| 4 | Jan 1, 2026 | RM1–5 million | Dec 31, 2026 (Extended) |

**Important Update (January 2026)**: Transactions exceeding RM10,000 now require individual e-invoices; consolidated invoicing prohibited for these amounts.

## Exemptions

Businesses are exempt from e-invoicing if:

- Annual revenue is below **RM1,000,000** (threshold increased from RM500,000)
- Foreign diplomatic offices
- Individuals not conducting business
- Statutory bodies/local authorities (with specific conditions)
- International organizations (for transactions before July 1, 2025)

**Critical**: Once required to implement e-invoicing, businesses must continue even if revenue later falls below exemption thresholds.

## Determining Your Phase

Reference your audited financial statement or tax return for the relevant Year of Assessment (typically YA2022). Your phase is determined by the highest annual revenue reported in that year. If revenue exceeds RM1,000,000 in a later year, compliance begins the second year after crossing the threshold.

## Types of E-Documents

Four document types must be issued electronically:

1. **Invoices** — Records transactions between supplier and buyer; includes self-billed invoices
2. **Credit Notes** — Correct errors or account for returned items by reducing invoice value
3. **Debit Notes** — Record additional costs related to previously issued invoices
4. **Refund Notes** — Official documents recording refunds issued to buyers

## B2B E-Invoicing Process

1. **Issuance**: Supplier creates and submits e-invoice via MyInvois Portal or integrated business system (API)
2. **Real-time Validation**: IRBM validates and issues Unique Identifier Number
3. **Notification**: Both parties receive validated invoice notification
4. **Sharing**: Supplier shares validated invoice with buyer (includes QR code)
5. **Modification Window**: Buyer may request rejection within 72 hours; supplier can cancel with justification
6. **Format Options**: Supplier can share human-readable versions (PDF, JPG) after validation

## B2C E-Invoicing Process

- **When buyer requests e-invoice**: Generate real-time individual e-invoices (similar to B2B)
- **When buyer doesn't require e-invoice**: Consolidate monthly transactions into a single consolidated e-invoice

## Submission Methods

### MyInvois Portal
- Manual generation (single invoices or bulk upload via spreadsheet)
- Suitable for MSMEs and lower transaction volumes
- Access: preprod-mytax.hasil.gov.my or mytax.hasil.gov.my

### API Integration
- Automatic generation, sending, receiving, and correction of e-invoices
- Direct integration with ERP, billing, or accounting systems
- Handles high-volume, real-time transactions
- IRBM provides Software Development Kit (SDK) for implementation support

## Penalties for Non-Compliance

Failure to issue e-invoices violates Section 120(1)(d) of the Income Tax Act 1967:

- **Fine**: RM200 to RM20,000
- **Imprisonment**: Up to 6 months or both
- **Application**: Per instance of non-compliance

## Digital Certificate Requirement

Every e-invoice must include:
- Digital signature from IRBM-issued Digital Certificate
- Timestamp ensuring integrity
- Unique Identification Number and QR code (assigned by IRBM upon submission)
- Certificate validity: 3 years

## Tax Incentives

Businesses implementing e-invoicing can access:

- **Tax Deduction**: Up to RM50,000 annually (2024–2027) for implementation costs
- **Accelerated Capital Allowance**: 2-year claim period for ICT equipment and software (if obligations met during relaxation periods)

## Industry-Specific Guidance

IRBM publishes FAQs addressing complex billing practices in: Healthcare, Construction, Telecommunications, E-commerce, Petroleum Operations, Insurance and Takaful, Aviation, Tourism, Donations, and Financial Services.

## Business Implementation Challenges

Common obstacles:
- Compliance complexity through technological integration
- Transition from manual to automated systems requiring staff training
- Employee resistance to process changes
- IT infrastructure limitations (particularly for smaller businesses)
- Data accuracy and system integration difficulties

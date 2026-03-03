# Document Validation Rules

> Source: https://sdk.myinvois.hasil.gov.my/document-validation-rules/
> Last fetched: 2026-03-02

## Overview

The MyInvois system applies multiple validation layers to submitted documents. Eight distinct validators are executed during document submission.

## Validation Types

### 1. Structure Validator

Validates the submitted document type version to check its structure matches what is required by the document type version. Supports both XML and JSON formats compliant with UBL 2.1 standards.

### 2. Core Fields Validator

Confirms documents contain essential fields necessary for system processing.

### 3. Signature Validator

Verifies document signatures meet validation requirements. Only applies to document version 1.1.

### 4. Taxpayer Validator

Checks taxpayer validity as of document issuance date. Performs issuer verification (requires asynchronous processing).

### 5. Referenced Documents Validator

Validates that credit notes, debit notes, and refund notes reference legitimate invoices at time of issuance.

### 6. Code Validator

Validates various codes used in submitted documents against valid reference codes (e.g., currency codes, tax types, state codes, MSIC codes).

### 7. Duplicate Document Validator

Identifies recently submitted documents that are identical or similar, detecting accidental resubmissions. Compares using AND logic:
- e-Invoice type/version
- Issuance date/time
- Internal ID/invoice number
- Supplier TIN (normal invoice) or Buyer TIN (self-billed)

Documents flagged as duplicate within a **2-hour period**.

### 8. Currency Validator

Ensures proper application of currency codes and exchange rates within documents.

## Field Validation Rules (from FAQ)

### Supplier/Buyer Information Fields

| Field | Rule |
|-------|------|
| Name | Max 300 characters |
| Email | RFC 5321/5322 format, max 320 characters, no spaces |
| Phone | 8-20 characters, optional leading `+`, no spaces |
| Address lines | Max 150 characters each |
| City | Max 50 characters |
| Postal Code (Malaysia) | 5 digits only |
| Postal Code (Other countries) | Max 50 alphanumeric characters |
| SST Number | Max 35 characters, dash/semicolon only, up to 2 numbers |
| TTX Number | Max 17 characters, dash only, allows 'NA' |

## Common Validation Errors

| Error | Cause | Fix |
|-------|-------|-----|
| "Issuance date time value too old" | Date more than 72 hours before submission | Adjust date to within 72 hours |
| "Document issuance date and time is in the future" | Date/time format non-compliant with UTC | Format dates correctly to UTC |
| "Authenticated TIN and documents TIN not matching" | TIN mismatch between login and document | Verify TIN matches Client ID/Secret |
| "Invalid Structure" | Incorrect element sequence | Ensure correct format per UBL 2.1 |
| "ItemCode 00 was not active when document issued" | Invalid state code '00' | Use correct state codes (01-17) |

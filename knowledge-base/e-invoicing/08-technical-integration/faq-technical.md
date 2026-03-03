# Technical FAQ

> Source: https://sdk.myinvois.hasil.gov.my/faq/
> Last fetched: 2026-03-02

## TIN (Tax Identification Number)

**Q: How to retrieve and validate the accuracy of my TIN?**

Multiple channels: MyTax Portal (e-Daftar or Profile), Validate Taxpayer's TIN API, or HASiL Contact Centre (03-8911 1000).

- **Individual TIN (prefix IG):** New prefix is 'IG' (replacing 'OG'/'SG'). Max 14 characters including prefix.
- **Non-Individual TIN (prefixes C, CS, D, F, FA, PT, TA, TC, TN, TR, TP, J, LE):** Remove leading zeros after prefix. Always ends with zero.

**Q: What to do if Error 400 appears when validating TIN?**

Error indicates TIN or input parameters don't match argument structure. Verify TIN format is correct.

---

## Authentication

**Q: Which login API should I use?**

- Taxpayers submitting own documents → Login as Taxpayer
- Service providers submitting on behalf → Login as Intermediary

**Q: Should I use different credentials for Production and Sandbox?**

Yes, different Client ID and Client Secret required for each environment.

**Q: How to obtain Client ID and Client Secret?**

Self-provision via MyInvois Portal → "View and Register ERP" section.

**Q: Why two Client Secrets?**

Redundancy — simultaneous expiration. If one is compromised, the other remains valid.

**Q: What if API displays "Unauthorized" or "401 Unauthorized"?**

Access token expired (1 hour lifetime). Generate new token using Login API.

**Q: What to do with Error 429 "Too many requests"?**

Too many requests received. Retry after brief period.

**Q: Why "403 - Forbidden" error in Sandbox?**

Wrong credentials. Production credentials don't work in Sandbox. Register in pre-production portal and register ERP for correct credentials.

---

## Document Submission

**Q: How to hash documentHash and encode document values?**

- **documentHash:** SHA-256 hash of the XML/JSON document
- **document:** Same document encoded as Base64

**Q: How to reduce XML document size exceeding 300KB?**

Use minification — remove unnecessary whitespace, comments, and formatting.

**Q: Can an e-Invoice code include special characters?**

Yes, the system does not restrict special characters.

**Q: Can an e-Invoice be issued with negative value?**

Yes, negative values are allowed for fields within Document Submission.

**Q: How to submit Credit/Debit/Refund Note with multiple Original e-Invoice References?**

- **XML:** Add new line at Billing Reference (not under same InvoiceDocumentReference)
- **JSON:** Add new line at InvoiceDocumentReference

**Q: How to submit e-Invoice with multiple tax types?**

Repeat `TaxSubtotal` element within the line item section.

**Q: How does the system detect duplicates?**

Compares using AND operator: e-Invoice type/version, issuance date/time, internal ID/invoice number, Supplier TIN (normal) or Buyer TIN (self-billed). Flagged within 2-hour period.

**Q: What is the printing difference between API and Portal submissions?**

e-Invoices submitted via API cannot be printed from MyInvois Portal. Printing only available for Portal-submitted e-Invoices.

---

## Validation Errors

**Q: "Issuance date time value too old"**

Adjust date to within 72 hours before submission.

**Q: "Document issuance date and time is in the future"**

Date/time format doesn't comply with UTC standard. Format dates correctly.

**Q: "Authenticated TIN and documents TIN not matching"**

Verify:
1. Login as Taxpayer — issuer TIN matches Client ID/Secret TIN
2. Login as Intermediary — issuer TIN matches represented taxpayer TIN
3. Sole proprietors with "IG" prefix and BRN require "Business Owner" role

**Q: "Invalid Structure" error**

Incorrect element sequence. Ensure format matches UBL 2.1 spec.

**Q: "ItemCode 00 was not active when document issued"**

State code '00' is invalid. Use correct state codes (01-17).

---

## Digital Signature

**Q: How to acquire Digital Signature?**

Use valid digital certificate from Malaysian CA. Reference: MCMC List of Licensees.

**Q: Which document version for testing?**

Version 1.1 recommended for digital signature testing and validation.

**Q: Is v1.0 submission still allowed?**

Yes, until LHDNM issues official notice. v1.1 strongly recommended.

**Q: What type of certificate needed?**

Both Soft (local machine) and Roaming (server) certificates acceptable. **Organisation** certificate required for API submission.

**Q: Does each subsidiary need separate certificate?**

No — subsidiaries can procure independently or designate headquarters as intermediary.

**Q: Do service providers need different certificate per customer?**

No — use own certificate for all customers.

---

## Integration

**Q: What are UBL JSON Value Mappings?**

Every attribute value paired with key `"_"`. Example: `"InvoiceTypeCode": { "_": "02" }`

**Q: How to handle special characters?**

- **XML:** `<` → `&lt;`, `>` → `&gt;`, `&` → `&amp;`, `"` → `&quot;`, `'` → `&apos;`
- **JSON:** `"` → `\"`, `\\` → `\\\\`, `/` → `\/`, newline → `\n`, tab → `\t`

**Q: How to get validation link and generate QR code?**

Format: `{envbaseurl}/uuid-of-document/share/longid`. UUID and long ID from Get Submission, Get Document, or Get Document Detail API.

**Q: Can intermediaries view e-Invoices received by taxpayers?**

No. Intermediaries can only view e-Invoices they submitted on behalf of taxpayers. They cannot access e-Invoices submitted independently by taxpayers or received by taxpayers.

**Q: What code for tax exemption?**

Tax Exemption code `E` added for Tax Type code. Reference: `/codes/tax-types/`

**Q: Is there a limit to buyer email addresses?**

No limit on count, but field size limited to 320 characters for single email.

---

## Document Statuses

| Status | Code | Description |
|--------|------|-------------|
| Submitted | 1 | Pending validations |
| Valid | 2 | Successful validation |
| Invalid | 3 | Validation issues |
| Cancelled | 4 | Issuer-cancelled |

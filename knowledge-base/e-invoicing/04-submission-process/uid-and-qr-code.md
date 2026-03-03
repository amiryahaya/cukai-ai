# Sharing, Visual Representation, Unique Identifier Number and QR Code

> **Source:** IRBM e-Invoice Guideline Version 4.6, published 7 December 2025
> **Sections:** 2.3.4, 2.3.5, 2.4.3, 2.4.4 (Pages 22-24, 31-32)
> **PDF File:** irbm-e-invoice-guideline-v4.6.pdf

---

## IRBM Unique Identifier Number (UID)

### What It Is

Upon successful validation of an e-Invoice (whether via MyInvois Portal or API), IRBM assigns a Unique Identifier Number to the validated e-Invoice. This number is a critical component of the e-Invoice ecosystem.

### Information Assigned Upon Validation

When an e-Invoice is validated, the following are assigned/returned:

1. **IRBM Unique Identifier Number** -- a unique tracking identifier assigned by IRBM
2. **Date and time of validation** -- the exact timestamp when validation occurred
3. **Validation link** -- information to form a link that can be used to verify the e-Invoice (for API, refer to Get Recent Documents / Get Document / Get Documents Details in the SDK for guidance)

### Purpose of the UID

- The IRBM Unique Identifier Number will allow **traceability by IRBM**.
- It will **reduce instances of tampering** with the e-Invoice.
- It serves as the **Original e-Invoice Reference Number** (Field No. 21) when a debit note, credit note, or refund note e-Invoice is issued against the original document.

---

## QR Code

### Purpose

The QR code embedded in the visual representation of the e-Invoice can be used to **validate the existence and status** of the e-Invoice via the MyInvois Portal.

### MyInvois Portal (Section 2.3.5)

The visual representation of the e-Invoice generated from the MyInvois Portal will include a QR code, which can be used to validate the existence and status of the e-Invoice via the MyInvois Portal.

### API (Section 2.4.4)

When using the API model, if the Supplier shares the visual representation of the e-Invoice to the Buyer, the Supplier is required to ensure that the QR code is embedded accordingly. The QR code can be used to validate the existence and status of the e-Invoice via MyInvois Portal.

### QR Code Contains

The QR code contains a **validation link** to the validated e-Invoice. Scanning the QR code directs to the MyInvois Portal where the existence and current status of the e-Invoice can be verified.

---

## Sharing of e-Invoice / Visual Representation

### Obligation to Share

Upon validation of the e-Invoice, the Supplier is **obliged to share** the validated e-Invoice with the Buyer.

### Concession on Sharing Format

The IRBM acknowledges that there may be practical challenges in sharing the validated e-Invoice with the Buyer. Therefore, **until further notice**, the IRBM provides a concession allowing the Supplier to share **either**:

1. The validated e-Invoice (in XML/JSON format); **OR**
2. A visual representation of the validated e-Invoice (e.g., PDF with embedded QR code)

with the Buyer.

### MyInvois Portal Sharing (Section 2.3.5)

- The Supplier shares the validated e-Invoice or its visual representation with the Buyer.
- The visual representation generated from MyInvois Portal automatically includes the QR code.

### API Sharing (Section 2.4.4)

- The Supplier shares the validated e-Invoice (XML/JSON) or visual representation with the Buyer.
- If sharing visual representation, the Supplier must ensure the QR code is embedded accordingly.
- The Supplier is responsible for generating and embedding the QR code when using the API model.

---

## Visual Representation Format

### Flexibility on Format (Section 2.6.3)

For clarity, taxpayers are allowed to adopt any visual representation format for e-Invoice as per current practice. In this regard, taxpayers are advised to include any other particulars as may be required under the applicable laws, rules and regulations such as Sales Tax Act 2018 and Service Tax Act 2018.

### Service Tax Example (Section 2.6.4)

For example, if the taxpayer is registered for service tax and the visual representation of the e-Invoice contains the necessary particulars required under Service Tax Regulations 2018, the taxpayer can use the same visual representation for service tax purposes.

---

## Notification of Validated e-Invoice

### MyInvois Portal (Section 2.3.4)

Once the e-Invoice has been validated, IRBM will notify both the Supplier and Buyer via the MyInvois Portal. An e-mail will be sent for this notification. Notifications include:

- Invoice clearance
- Buyer rejection requests

### API (Section 2.4.3)

Once the e-Invoice is successfully validated, notification will be sent to the Supplier and Buyer. If errors are detected during validation, an API error response will be shown.

---

## Example: API QR Code Workflow (Example 4)

Fresh Food Hub (Supplier) uses its own ERP system to generate and issue e-Invoices via API in XML / JSON format. Fresh Food Hub is required to attach its digital signature on the e-Invoice to validate that the invoice originated from Fresh Food Hub. Upon validation of the e-Invoice by IRBM, Fresh Food Hub embeds a QR code which contains a validation link to the visual representation of the validated e-Invoice and shares it with Hebat Group (Buyer).

---

## Validation Workflow Summary

### Via MyInvois Portal

| Step | Action | Result |
|------|--------|--------|
| Step 1 | Supplier creates and submits e-Invoice via MyInvois Portal | e-Invoice sent to IRBM Cloud |
| Step 2 | IRBM validates in near real-time | Supplier receives validated e-Invoice + visual representation (PDF) with UID, date/time, validation link. Or error message if invalid. |
| Step 3 | IRBM notifies both parties | E-mail notification sent via MyInvois Portal |
| Step 4 | Supplier shares with Buyer | Validated e-Invoice or visual representation (with QR code) shared |

### Via API

| Step | Action | Result |
|------|--------|--------|
| Step 1 | Supplier/technology provider submits e-Invoice via API in XML/JSON | e-Invoice sent to IRBM Cloud |
| Step 2 | IRBM validates in near real-time | API response returned with: (a) IRBM UID, (b) date/time of validation, (c) information to form validation link. Or API error response if invalid. |
| Step 3 | Supplier shares with Buyer | Validated e-Invoice (XML/JSON) or visual representation with embedded QR code shared with Buyer |

---

## Reporting Formats Available

### MyInvois Portal (Section 2.3.8)

Taxpayers can request and retrieve e-Invoice information in the following formats:

1. XML / JSON, either one-by-one or in package
2. Metadata
3. Grid
4. PDF file

### API (Section 2.4.7)

Taxpayers can request and retrieve e-Invoice information in the following formats:

1. XML / JSON, either one-by-one or in package
2. Metadata

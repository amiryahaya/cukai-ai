# e-Invoice Model via API

> **Source:** IRBM e-Invoice Guideline Version 4.6, published 7 December 2025
> **Section:** 2.4 e-Invoice model via API (Pages 28-36)
> **PDF File:** irbm-e-invoice-guideline-v4.6.pdf

---

## Overview

API allows taxpayers to submit e-Invoices directly to IRBM. Methods to transmit e-Invoice via API include:

1. Direct integration of taxpayers' ERP system with MyInvois System.
2. Through Peppol service providers.
3. Through non-Peppol technology providers.

The API integration and configuration guide along with the API endpoints are included in the SDK.

The e-Invoice structure has been specifically designed to cater to B2B, B2G and B2C transactions to ease e-Invoice procedures for businesses and individuals. The following formats will be supported for e-Invoice submission, while adhering to the data structure of Universal Business Language Version 2.1 (UBL2.1):

1. **Extensible Markup Language (XML):** XML is defined as a simple text-based format for representing structured information. It is one of the most widely used formats for sharing field structured information today. The syntax rules for XML are strict. It will not process files that contain errors and error messages will be sent to inform that rectification is required. Almost all XML documents can be processed reliably by computer software.

2. **JavaScript Object Notation (JSON):** JSON is a lightweight text-based data interchange format that is simpler to read and write as compared to XML. Though it is derived from a subset of JavaScript, it is language independent. Therefore, the code for generating and parsing JSON data can be written in any other programming language.

---

## Data Fields (55 Fields in 8 Categories)

There are 55 data fields that are required to issue an e-Invoice. These fields are grouped into eight (8) categories:

1. Address
2. Business Details
3. Contact Number
4. Invoice Details
5. Parties
6. Party Details
7. Payment Info
8. Products / Services

In addition, for specific circumstances, an annex will be required to be submitted as part of the e-Invoice to IRBM. For the list of data fields, refer to Appendix 1.

---

## API Key Features and Considerations (Table 2.1)

| Aspect | Detail |
|---|---|
| **Mechanism** | API |
| **Key Features** | Enables businesses to conveniently transmit high-volume of transactions |
| **Methods** | (i) Direct integration of taxpayers' Enterprise Resource Planning (ERP) system with MyInvois System; (ii) Through Peppol technology providers; (iii) Through non-Peppol technology providers |
| **Considerations** | Requires upfront investment in technology and adjustments to existing systems. API connection may be made directly to IRBM or through intermediary technology providers. |
| **Ideal for** | Large taxpayers or businesses with substantial transaction volume |

---

## 2.4.1 Pre-Submission -- e-Invoice Submission Requirements

### 2.4.1.1 Digital Certificate

A digital certificate is a document (i.e., .cer or .pfx) that helps to verify the identity of the issuer issuing the e-Invoice. The digital signature will verify that the submitted e-Invoice originates from a specific taxpayer. The hashed value of the digital signature will be part of the e-Invoice API submission request body.

### 2.4.1.2 e-Invoice Preparation

Taxpayers need to configure their systems or engage a technology provider to assist them in generating e-Invoices in the required XML or JSON format with mandatory and optional fields in accordance with the defined structure.

---

## 2.4.2 Step 1 -- Submission

When a sale or transaction is concluded (including e-Invoice adjustments), the Supplier or technology provider creates an e-Invoice in accordance with the defined UBL2.1 structure in XML / JSON format, and submits it to IRBM via API for validation. Supplier is to ensure the accuracy of the information included in the e-Invoice that is submitted to IRBM for validation, to the extent possible.

**Workflow (Figure 2.12):** Supplier submits Issuance (Invoice/Debit/Credit/Refund) / Cancellation via API (Direct/Technology Provider) to IRBM Cloud.

---

## 2.4.3 Step 2 -- e-Invoice Validation

Once validated by the MyInvois System (which is done in near real-time), the Supplier or technology provider (if Supplier utilises a technology provider) will receive an API response which contains the following:

(a) the IRBM Unique Identifier Number from IRBM;

(b) date and time of validation; and

(c) information to form validation link (please refer to Get Recent Documents / Get Document / Get Documents Details in the SDK for guidance),

via API.

The IRBM Unique Identifier Number will allow traceability by IRBM and will reduce instances of tampering with the e-Invoice.

If errors are detected during validation, an API error response will be shown. Accordingly, API response will be provided upon successful validation. Once the e-Invoice is successfully validated, notification will be sent to the Supplier and Buyer.

**Workflow (Figure 2.13):** IRBM Cloud returns API response (success) or API error response (failure) to Supplier.

---

## 2.4.4 Step 3 -- Sharing of e-Invoice / Visual Representation

Upon validation of the e-Invoice, the Supplier is obliged to share the validated e-Invoice with the Buyer. In the event the Supplier shares the visual representation of the e-Invoice to the Buyer, the Supplier is required to ensure that the QR code is embedded accordingly, which the QR code can be used to validate the existence and status of the e-Invoice via MyInvois Portal.

However, the IRBM acknowledges that there may be practical challenges in sharing the validated e-Invoice with the Buyer. Therefore, until further notice, the IRBM provides a concession allowing the Supplier to share either the validated e-Invoice or a visual representation of the validated e-Invoice with the Buyer.

**Workflow (Figure 2.14):** Supplier shares e-Invoice or visual representation (XML/JSON or visual representation document) to Buyer.

---

## 2.4.5 Step 4, 5 and 6 -- Rejection and Cancellation

Once the e-Invoice has been validated by IRBM, Supplier and Buyer are allowed to cancel or reject the said e-Invoice, within a stipulated time.

### 1. Buyer to request rejection of the e-Invoice via API

a. If the e-Invoice contains errors, the Buyer is able to request a rejection of the e-Invoice within 72 hours from the time of validation via API.

b. The rejection request in the request body of the API should specify the unique identifier of the e-Invoice and the reason for rejection, which can include erroneous information (e.g., SST number, business registration number, any business-related information, etc.).

c. Upon the Buyer initiating the rejection request, a notification will be sent to the Supplier.

d. If the Supplier is satisfied / agreeable to the reason provided, the Supplier may proceed to cancel the said e-Invoice within 72 hours from the time of validation.

e. If the Supplier did not accept the request for rejection initiated by the Buyer (or did not proceed to cancel the said e-Invoice), no cancellation would be allowed after the 72 hours have elapsed. Any amendment thereon would require a new e-Invoice (e.g., credit note, debit note or refund note e-Invoice) to be issued.

### 2. Supplier to perform cancellation of e-Invoice via API

a. If the e-Invoice contains errors or was erroneously issued, the Supplier can cancel the e-Invoice within 72 hours from the time of the validation via API where the request body of the API must contain the unique identifier of the e-Invoice.

b. Upon cancellation, a notification will be sent to the Buyer. The Supplier would need to issue a new e-Invoice in accordance with Step 1 above, if applicable.

### After 72 Hours

If the e-Invoice is not rejected or cancelled within 72 hours, no cancellation would be allowed. Any subsequent adjustments would have to be made by issuing a new e-Invoice (e.g., credit note, debit note or refund note e-Invoice).

Kindly note that the 72-hour timeframe for Buyers to raise rejection request and/or Supplier to cancel the e-Invoice is provided for the convenience of Supplier and Buyer. In the event the Supplier does not want to utilise the cancellation / rejection function, any adjustment can still be done via issuance of credit note / debit note / refund note e-Invoice.

---

## 2.4.6 Step 7 -- Storing e-Invoices

All validated e-Invoices will be stored in IRBM's database. Notwithstanding the storage of e-Invoice by IRBM, taxpayers are reminded to retain sufficient records and documentation in relation to the transaction.

---

## 2.4.7 Step 8 -- Reporting and Dashboards Services for Taxpayer

Through API integration, both Supplier and Buyer will have the option to request and retrieve e-Invoice, which can be seamlessly displayed on their respective systems. The API integration enables access to essential e-Invoice details such as the invoice date, amount, invoice status, and other relevant information submitted to IRBM, in the format of:

1. XML / JSON, either one-by-one or in package
2. Metadata

Figure 2.17 depicts the integration to enable Suppliers and Buyers to efficiently retrieve and utilise e-Invoice within their own systems, thus streamlining processes and enhancing transparency in e-Invoice management.

---

## Example 4 (Using API, Step 1 to Step 6)

Hebat Group (Buyer) obtains supplies of various fresh produce for all its hypermarket outlets directly from Fresh Food Hub (Supplier), once a week. For each sale made, Fresh Food Hub uses its own ERP system to generate and issue e-Invoices via API in XML / JSON format. Fresh Food Hub will be required to attach its digital signature on the e-Invoice to validate that the invoice originated from Fresh Food Hub. Upon validation of the e-Invoice by IRBM, Fresh Food Hub embeds a QR code which contains a validation link to the visual representation of the validated e-Invoice and shares it with Hebat Group.

Upon receiving the e-Invoice, Hebat Group's Finance Manager detected errors on the quantity and pricing for certain products. Within 72 hours, Hebat Group requested for a rejection of the said e-Invoice from Fresh Food Hub via MyInvois Portal or API (depending on the e-Invoice model adopted by Hebat Group) and included an explanation on the errors detected. Upon requesting for a rejection of the e-Invoice, a notification was sent by IRBM to both Fresh Food Hub and Hebat Group. Fresh Food Hub contacted Hebat Group's Finance Manager immediately to discuss on the errors and once the errors have been verified, Fresh Food Hub reissues a revised e-Invoice (and the process of issuing e-Invoice is repeated).

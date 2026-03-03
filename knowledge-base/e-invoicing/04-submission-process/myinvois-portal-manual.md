# e-Invoice Model via MyInvois Portal

> **Source:** IRBM e-Invoice Guideline Version 4.6, published 7 December 2025
> **Section:** 2.3 e-Invoice model via MyInvois Portal (Pages 19-27)
> **PDF File:** irbm-e-invoice-guideline-v4.6.pdf

---

## Overview

MyInvois Portal contains all the functionalities required for taxpayers (Supplier) to perform e-Invoice actions (i.e., generate, submit, view, cancel or reject invoice, etc.) and is specifically designed for the following purposes:

- Allows all taxpayers to view and search for their respective e-Invoices; and
- Provides a platform to taxpayers who are not able to issue an e-Invoice on their own system.

Taxpayers are required to login to MyTax Portal to utilise MyInvois Portal to perform their e-Invoice obligations in accordance with the rules and requirements outlined by IRBM.

---

## MyInvois Portal Key Features and Considerations (Table 2.1)

| Aspect | Detail |
|---|---|
| **Mechanism** | MyInvois Portal |
| **Key Features** | Enables individual generation through a comprehensive form OR the option for batch generation through spreadsheet upload for processing multiple transactions |
| **Considerations** | Accessible to all taxpayers. Businesses that need to issue e-Invoice but API connection is unavailable. |

---

## 2.3.1 Pre-Submission -- e-Invoice Submission Requirements

### How to Retrieve and Verify TIN

To facilitate the retrieval and verification of TIN for taxpayers, there are two (2) primary avenues available:

1. Utilise the MyTax Portal which allows businesses to conveniently check their TIN;

2. In the event that a TIN cannot be retrieved through this channel, taxpayers can use the e-Daftar platform to initiate registration and obtain their respective TIN via the steps below:
   - a. Log in to MyTax Portal (https://mytax.hasil.gov.my)
   - b. Choose the e-Daftar option
   - c. Fill in the required fields (e.g., type of taxpayer, e-mail and phone number / mobile number)
   - d. Click "Search" to register taxpayer's TIN

---

## 2.3.2 Step 1 -- Creation and Submission

When a sale or transaction is concluded (including e-Invoice adjustments such as debit note, credit note and refund note), the Supplier creates an e-Invoice and submits it to IRBM via the MyInvois Portal for validation immediately. Supplier is to ensure the accuracy of the information included in the e-Invoice that is submitted to IRBM for validation, to the extent possible.

The MyInvois Portal will specify the mandatory and optional fields to facilitate taxpayers in filling out the data required for the issuance of e-Invoice. For the list of data fields, refer to Appendix 1.

Two (2) options are available:

1. **Individual Creation:** Taxpayers can create e-Invoices individually by completing a form with all the required fields; or

2. **Batch Upload:** Taxpayers can upload a certain number of e-Invoices in batches by uploading pre-defined Microsoft Excel spreadsheet to the portal, containing the necessary invoice information.

**Workflow (Figure 2.4):** Supplier submits Issuance (Invoice/Debit/Credit/Refund) / Cancellation via IRBM MyInvois Portal to IRBM Cloud.

---

## 2.3.3 Step 2 -- e-Invoice Validation

Once validated (which is done in near real-time), the Supplier will receive a validated e-Invoice as well as a visual representation of the validated e-Invoice in PDF from IRBM via the MyInvois Portal. The IRBM Unique Identifier Number, date and time of validation, and validation link will be assigned to the validated e-Invoice. The IRBM Unique Identifier Number will allow traceability by IRBM and will reduce instances of tampering with the e-Invoice.

If the e-Invoice is returned unvalidated, an error message will be displayed. The Supplier is required to correct the error and submit it for validation again once the errors have been corrected.

**Workflow (Figure 2.5):** IRBM Cloud returns validated e-Invoice (success) or error message displayed (failure) to Supplier.

---

## 2.3.4 Step 3 -- Notification

Once the e-Invoice has been validated, IRBM will notify both the Supplier and Buyer via the MyInvois Portal. An e-mail will be sent for this notification. Notifications include invoice clearance and Buyer rejection requests.

**Workflow (Figure 2.6):** IRBM Cloud sends Validation Notification to both Supplier and Buyer.

---

## 2.3.5 Step 4 -- Sharing of e-Invoice / Visual Representation

Upon validation of the e-Invoice, the Supplier is obliged to share the validated e-Invoice with the Buyer. The visual representation of the e-Invoice generated from the MyInvois Portal will include a QR code, which can be used to validate the existence and status of the e-Invoice via the MyInvois Portal.

However, the IRBM acknowledges that there may be practical challenges in sharing the validated e-Invoice with the Buyer. Therefore, until further notice, the IRBM provides a concession allowing the Supplier to share either the validated e-Invoice or a visual representation of the validated e-Invoice with the Buyer.

**Workflow (Figure 2.7):** Supplier shares e-Invoice or visual representation to Buyer.

---

## 2.3.6 Step 5, 6 and 7 -- Rejection or Cancellation

Once the e-Invoice has been validated by IRBM, Supplier and Buyer are allowed to cancel or reject the said e-Invoice, within a stipulated time.

### 1. Buyer to request rejection of the e-Invoice

a. If the e-Invoice contains errors, the Buyer is able to request rejection of the e-Invoice within 72 hours from the time of validation via the MyInvois Portal.

b. The rejection request should specify the reason, which can include erroneous information (e.g., SST number, business registration number, any business-related information, etc.).

c. Upon the Buyer initiating the rejection request, a notification will be sent to the Supplier.

d. If the Supplier is satisfied / agreeable to the reason provided, the Supplier may proceed to cancel the said e-Invoice within 72 hours from the time of validation.

e. If the Supplier did not accept the request for rejection initiated by the Buyer (or did not proceed to cancel the said e-Invoice), no cancellation would be allowed after the 72 hours have elapsed. Any amendment thereon would require a new e-Invoice (e.g., credit note, debit note or refund note e-Invoice) to be issued.

### 2. Supplier to perform cancellation of e-Invoice

a. If the e-Invoice contains errors or was erroneously issued, the Supplier can cancel the e-Invoice within 72 hours from the time of the validation via MyInvois Portal.

b. Cancellation requests must also be accompanied by justifications.

c. Upon cancellation, a notification will be sent to the Buyer.

### After 72 Hours

If the e-Invoice is not rejected or cancelled within 72 hours, no cancellation would be allowed. Any subsequent adjustments would have to be made by issuing a new e-Invoice (e.g., credit note, debit note or refund note e-Invoice).

Kindly note that the 72-hour timeframe for Buyers to raise rejection request and/or Supplier to cancel the e-Invoice is provided for the convenience of Supplier and Buyer. In the event the Supplier does not want to utilise the cancellation / rejection function, any adjustment can still be done via issuance of credit note / debit note / refund note e-Invoice.

**Workflow (Figure 2.8):** Buyer sends Request for Rejection to IRBM Cloud. IRBM Cloud sends Request for Rejection Notification and Cancellation Notification to both Supplier and Buyer.

---

## Example 3 (Using MyInvois Portal, Step 1 to Step 7)

Stationery Hub Sdn. Bhd. (Supplier) is an MSME that supplies stationeries. Stationery Hub Sdn. Bhd. generates an e-Invoice for the sale of 50 stationery items, purchased by Mrs. Kim (Buyer), on the MyInvois Portal and submits the e-Invoice for validation. Upon validation by IRBM, both Stationery Hub Sdn. Bhd. and Mrs. Kim are notified. Mrs. Kim receives the validated e-Invoice from Stationery Hub Sdn. Bhd. Mrs. Kim is responsible to check the e-Invoice for accuracy and completeness (e.g., TIN, price, product quantity, etc). In the event the e-Invoice contains errors, Mrs. Kim is able to request a rejection of the e-Invoice via the MyInvois Portal within 72 hours from the time of validation.

---

## 2.3.7 Step 8 -- Storing e-Invoices

All validated e-Invoices will be stored in IRBM's database. Notwithstanding the storage of e-Invoice by IRBM, taxpayers are reminded to retain sufficient records and documentation in relation to the transaction.

For e-Invoices generated through MyInvois Portal, taxpayers would be able to request and retrieve the said e-Invoices via MyInvois Portal.

---

## 2.3.8 Step 9 -- Reporting and Dashboard Services for Taxpayers

Through the MyInvois Portal, both Supplier and Buyer will have the option to request and retrieve e-Invoice. MyInvois Portal provides essential invoice details such as the invoice date, amount, invoice status, and other relevant information submitted to IRBM, in the format of:

1. XML / JSON, either one-by-one or in package
2. Metadata
3. Grid
4. PDF file

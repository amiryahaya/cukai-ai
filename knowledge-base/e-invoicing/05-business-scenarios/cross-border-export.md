# Cross Border Transactions -- Malaysian Seller to Foreign Purchaser (Export)

> **Source:** IRBM e-Invoice Specific Guideline v4.6, published 5 January 2026
> **Section Reference:** Section 10.5 (pages 90-94)

## 10.5 Goods Sold or Services Rendered by Malaysian Seller to Foreign Purchaser

### 10.5.1 Current Practice

Currently, Malaysian Seller would issue an invoice / bill / receipt to the Foreign Purchaser to record the transaction e.g., sale of goods or provision of services.

### 10.5.2 e-Invoice Requirement

Upon the implementation of e-Invoice, Malaysian Seller is required to issue an e-Invoice to the Foreign Purchaser to record the said income.

### 10.5.3 Steps for e-Invoice Issuance

The steps involved for issuance of e-Invoice by the Malaysian Seller are as follows:

**Step 1:** Upon a sale or transaction being concluded, the Malaysian Seller will issue an e-Invoice to Foreign Purchaser to record the transaction e.g., sale of goods or provision of services.

For the purpose of e-Invoice issuance, the roles of both parties would be as follows:

- i. **Supplier:** Malaysian Seller
- ii. **Buyer:** Foreign Purchaser

**Step 2:** The Malaysian Seller will be required to complete the required fields as outlined in Appendices 1 and 2 of the e-Invoice Guideline.

Where certain required details are not available due to:

- i. The details are not applicable to the Foreign Purchaser; or
- ii. The details are not provided by Foreign Purchaser

the Malaysian Seller to input "NA" in the e-Invoice.

**Step 3:** The process of issuing the e-Invoice by Malaysian Seller shall follow the detailed e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) of the e-Invoice Guideline, with the following exceptions:

- i. Once the e-Invoice has been validated, IRBM will send notification to the Malaysian Seller only (i.e., no notification to be sent to Foreign Purchaser as they are not using MyInvois System).
- ii. The validated e-Invoice will serve as proof of income for Malaysian Seller. The Malaysian Seller may share a copy of the visual representation of the validated e-Invoice to the Foreign Purchaser as a business-as-usual practice for record purposes.
- iii. As Foreign Purchaser is not part of MyInvois System, there would not be any request for rejection from Foreign Purchaser. Should there be any error on the validated e-Invoice, any adjustment should be made by issuance of credit note / debit note / refund note e-Invoice by the Malaysian Seller.

### 10.5.4 Required Data Fields

The information required to be included in the e-Invoice are as per the required data fields outlined in Appendices 1 and 2 of the e-Invoice Guideline. The following details would assist the Malaysian Seller in issuing the e-Invoice:

### Table 10.2 -- Details to be input by Malaysian Seller (Supplier) for issuance of e-Invoice to Foreign Purchaser (Buyer)

| No | Data Field | Details to be input by Malaysian Seller in an e-Invoice | Additional Remarks |
|----|-----------|-------------------------------------------------------|-------------------|
| 1 | Buyer's Name | Name of Foreign Purchaser | For business: Name of business. For non-Malaysian individual: Full name as per passport / MyPR / MyKAS |
| 2 | Buyer's TIN | TIN of Foreign Purchaser | Malaysian Seller to input the Foreign Purchaser's TIN, where available. Where TIN is not available or not provided, Malaysian Seller to input "EI00000000020" for Foreign Purchaser |
| 3 | Buyer's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | Where available, Malaysian Seller to input the business registration / passport number / MyPR / MyKAS identification number of Foreign Purchaser. Malaysian Seller to input "NA" if business registration number is not available or not provided |
| 4 | Buyer's Address | Address of Foreign Purchaser | Malaysian Seller to input the business address (for business) / residential address (for individual) of Foreign Purchaser |
| 5 | Buyer's Contact Number | Telephone number of Foreign Purchaser | Malaysian Seller to input the contact number of Foreign Purchaser |
| 6 | Buyer's SST Registration Number | SST registration number of the Foreign Purchaser | Where applicable, Malaysian Seller to input Foreign Purchaser's SST registration number. Malaysian Seller to input "NA" if such information is not applicable, not available or not provided |

## Key Differences: Import vs Export e-Invoice

| Aspect | Import (Section 10.4) | Export (Section 10.5) |
|--------|----------------------|----------------------|
| e-Invoice type | Self-billed e-Invoice | Standard e-Invoice |
| Issued by | Malaysian Purchaser (as Buyer assuming Supplier role) | Malaysian Seller (as Supplier) |
| Foreign party TIN | "EI00000000030" (Foreign Supplier) | "EI00000000020" (Foreign Buyer / Shipping Recipient) |
| Notification | Malaysian Purchaser only | Malaysian Seller only |
| Sharing obligation | Not obliged to share with Foreign Seller | May share visual representation as business practice |
| Rejection by foreign party | N/A | N/A (use credit/debit/refund note for corrections) |
| SST consideration | Must include service tax on imported taxable services | N/A |
| Timing (goods) | By end of 2nd month after customs clearance | Upon transaction |
| Timing (services) | By end of month after payment or invoice receipt (whichever earlier) | Upon transaction |

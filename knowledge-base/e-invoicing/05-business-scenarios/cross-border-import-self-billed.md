# Cross Border Transactions -- Foreign Seller to Malaysian Purchaser (Import / Self-Billed)

> **Source:** IRBM e-Invoice Specific Guideline v4.6, published 5 January 2026
> **Section Reference:** Section 10.1-10.4 (pages 83-90)

## 10.1 Definition

Cross-border transaction involves a transaction between a Malaysian buyer and a foreign supplier and vice versa.

## 10.2 Definitions of Foreign Parties

- **Foreign supplier** refers to any supplier operating outside of Malaysia / not established in Malaysia, including non-Malaysian individual.
- **Foreign buyer** refers to any foreign person whom acquires goods and/or services from Malaysia.

## 10.3 Types of Cross-Border Transactions

Cross-border transactions consists of the following:

- (a) Goods sold or services rendered by Foreign Seller (Supplier) to Malaysian Purchaser (Buyer); and
- (b) Goods sold or services rendered by Malaysian Seller (Supplier) to Foreign Purchaser (Buyer).

---

## 10.4 Goods Sold or Services Rendered by Foreign Seller to Malaysian Purchaser

### 10.4.1 Current Practice

Currently, Foreign Seller would issue an invoice / bill / receipt to the Malaysian Purchaser to record the transaction e.g., sale of goods or provision of services.

### 10.4.2

The invoice / bill / receipt would be issued in accordance with the Foreign Seller local invoicing requirements as part of their business practices.

### 10.4.3 Self-Billed e-Invoice Requirement

Given that the Foreign Seller is not mandated to implement Malaysia's e-Invoice, the Malaysian Purchaser is required to issue a self-billed e-Invoice to document the said expense. A self-billed e-Invoice is required to support the said transaction for tax purposes.

### 10.4.4 Roles of Parties

For the purpose of self-billed e-Invoice issuance, the roles of both parties would be as follows:

- **(a) Supplier:** Foreign Seller
- **(b) Buyer:** Malaysian Purchaser (assumed the role of Supplier to issue a self-billed e-Invoice for proof of expense)

### 10.4.5 Steps for Self-Billed e-Invoice Issuance

The steps involved for issuance of self-billed e-Invoice by the Malaysian Purchaser are as follows:

**Step 1:** When a sale or transaction is concluded, Foreign Seller will issue an invoice / receipt / bill to the Malaysian Purchaser to record its income generated from sale of goods or services rendered.

**Step 2:** The Malaysian Purchaser is required to assume the role of Supplier and issue a self-billed e-Invoice to document the expense for tax purposes, in accordance with the timing of issuance as mentioned in Section 10.4.8 and 10.4.9 respectively. In issuing the self-billed e-Invoice, the Malaysian Purchaser will complete the required fields as outlined in Appendices 1 and 2 of e-Invoice Guideline. The Malaysian Purchaser may extract the details of the Foreign Seller from the invoice / receipt / bill issued by the Foreign Seller or request the relevant details from the Foreign Seller. Where certain required details are not available due to: (i) The details are not applicable to the Foreign Seller; or (ii) The details are not provided by Foreign Seller; the Malaysian Purchaser to input "NA" in the self-billed e-Invoice.

**Step 3:** The process of issuing a self-billed e-Invoice by the Malaysian Purchaser shall follow the detailed e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) of the e-Invoice Guideline. Once the self-billed e-Invoice has been validated, IRBM will send notification to the Malaysian Purchaser only (i.e., no notification to be sent to Foreign Seller).

### 10.4.6 No Obligation to Share with Foreign Seller

The validated self-billed e-Invoice will serve as proof of expense for Malaysian Purchaser. The Malaysian Purchaser is not obliged to share the self-billed e-Invoice with the Foreign Seller.

### 10.4.7 Service Tax on Imported Taxable Services

Kindly note that for the purposes of self-billed e-Invoice, where service tax on imported taxable service is applicable in accordance with the relevant SST legislation, taxpayer is required to include the service tax amount in the said self-billed e-Invoice.

### 10.4.8 Timing -- Importation of Goods

In relation to importation of goods, the Malaysian Purchaser should issue a self-billed e-Invoice latest by the end of the second month following the month of customs clearance is obtained.

### 10.4.9 Timing -- Importation of Services

Meanwhile, in relation to importation of services, self-billed e-Invoice should be issued latest by the end of the month following the month upon (1) payment made by the Malaysian Purchaser; or (2) receipt of invoice from foreign supplier, whichever earlier. The determination of the aforementioned (1) and (2) is in accordance with the prevailing rules applicable for imported taxable service.

### 10.4.10 Required Data Fields

The information required to be included in the self-billed e-Invoice are as per the required data fields outlined in Appendices 1 and 2 of the e-Invoice Guideline. The following details would assist Malaysian Purchaser in issuing the self-billed e-Invoice:

### Table 10.1 -- Details to be input by Malaysian Purchaser (Buyer) for issuance of self-billed e-Invoice to Foreign Seller (Supplier)

| No | Data Field | Details to be included by Malaysian Purchaser in a self-billed e-Invoice | Additional Remarks |
|----|-----------|-------------------------------------------------------------------------|-------------------|
| 1 | Supplier's Name | Name of Foreign Seller | For Business: Name of business. For non-Malaysian individual: Full name as per passport / MyPR / MyKAS |
| 2 | Supplier's TIN | TIN of Foreign Seller | Malaysian Purchaser to input the Foreign Seller's TIN, where available. Where TIN is not available or not provided, Malaysian Purchaser to input "EI00000000030" for Foreign Seller |
| 3 | Supplier's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | Malaysian Purchaser to input business registration / passport number / MyPR / MyKAS identification number of Foreign Seller. Malaysian Purchaser to input "NA" if business registration number is not available or not provided |
| 4 | Supplier's Address | Address of Foreign Seller | Malaysian Purchaser to input business address (for business) / residential address (for individual) of the Foreign Seller |
| 5 | Supplier's Contact Number | Telephone number of Foreign Seller | Malaysian Purchaser to input the contact number of Foreign Seller |
| 6 | Supplier's SST Registration Number | SST registration number of the Foreign Seller | Where applicable, Malaysian Purchaser to input Foreign Seller's SST registration number. Malaysian Purchaser to input "NA" if such information is not applicable, not available or not provided |
| 7 | Supplier's Malaysia Standard Industrial Classification (MSIC code) | MSIC code of Foreign Seller | Where applicable, Malaysian Purchaser to input Foreign Seller's MSIC code. Malaysian Purchaser to input "00000" if such information is not applicable, not available or not provided |
| 8 | Supplier's Business Activity Description | Description of the Foreign Seller's business activity | Where applicable, Malaysian Purchaser to input Foreign Seller's Business Activity Description. Malaysian Purchaser to input "NA" if such information is not applicable, not available or not provided |
| 9 | Classification | Classification of products or services | Malaysian Purchaser to input a 3-digit integer (e.g., "000" to "999"), in accordance with the catalogue set by IRBM |

---

## Example 22

Food Eatery Sdn Bhd (Buyer) has entered into an agreement with ABC Advisory Ltd (Supplier), a legal advisory service provider based in the United Kingdom. ABC Advisory Ltd has issued an invoice amounting to RM200,000 for providing professional legal advice to Food Eatery Sdn Bhd. The legal advice relates to matters in Malaysia and thus, imported taxable service would be applicable on the provision of the services. Food Eatery Sdn Bhd has paid for the services on 31 July 2025.

In order to substantiate the expense for tax purposes, Food Eatery Sdn Bhd is required to issue a self-billed e-Invoice. In completing the self-billed e-Invoice, Food Eatery Sdn Bhd is required to input all the required fields as outlined in Appendices 1 and 2 of the e-Invoice Guideline, including supplier's details as per the invoice, with the exception for supplier's TIN (i.e., buyer to input general supplier TIN as mentioned in Table 10.1).

**Visual representation of self-billed e-Invoice issued by Food Eatery Sdn Bhd:**

| Field | Value |
|-------|-------|
| Supplier TIN | EI00000000030 |
| Supplier Name | ABC Advisory Ltd |
| Supplier Registration Number | NA |
| Supplier SST ID | NA |
| Supplier Business Address | 1, Street Avenue, NOP 123, England |
| Supplier Contact Number (Office) | 441234567890 |
| Supplier e-mail | ABC.advisory@gmail.com |
| Supplier MSIC code | 00000 |
| Supplier business activity description | NA |
| Buyer TIN | C967654321120 |
| Buyer Business Registration Number | 298021010​0023 |
| Buyer SST ID | LT0-5821-78000000 |
| e-Invoice Type | 11 -- Self-billed Invoice |
| Classification | 035 |
| Description | Provision of legal advisory services |
| Quantity | 1 |
| Unit Price | RM200,000.00 |
| Amount | RM200,000.00 |
| Tax code | 02 |
| Tax type | Service Tax |
| Tax Rate | 8.00% |
| Tax Amount | RM16,000 |
| Total excluding tax | RM200,000.00 |
| Tax amount (SST) | RM16,000.00 |
| Total including tax | RM216,000.00 |
| Total payable amount | RM216,000.00 |

Note: The above example is for illustration purposes only and are subject to changes.

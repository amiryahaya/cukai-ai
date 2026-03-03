# Statements or Bills on a Periodic Basis

> **Source:** IRBM e-Invoice Specific Guideline v4.6, published 5 January 2026
> **Section Reference:** Section 4 (pages 42-52)

## 4.1 Overview

Currently, certain businesses / industries / sectors practice the issuance of statements or bills to record multiple transactions between Supplier and Buyer (e.g., businesses, customers, etc.) over a set period of time (e.g., monthly, bi-monthly, quarterly, bi-annually, annually), instead of issuance of individual invoices for each transaction. These industries / sectors include but not limited to:

- (a) Digital / Electronic payment
- (b) Financial services, including banking and financial institutions
- (c) Healthcare
- (d) Insurance
- (e) Stockbroking
- (f) Telecommunications

---

## 4.2 Issuance of e-Invoice to Buyer

### 4.2.1 Current Practice

Currently, businesses (Supplier) who issue statements / bills to customers (Buyer) would have included the amount owed by Buyers to the Supplier (e.g., transaction charges). The statements / bills may also include adjustments to prior period's statements / bills and payments / credit to Buyers (e.g., rebate).

### 4.2.2 e-Invoice Requirement

Upon the implementation of e-Invoice, Suppliers are required to issue e-Invoice as proof of income and/or proof of expense for items that are shown in the statement / bill. In other words, Suppliers are allowed to include the amount owing by Buyers to the Supplier as well as payment / credit to Buyers in the same e-Invoice.

### 4.2.3 Minimising Business Disruption

To minimise business disruption, IRBM allows Suppliers that issue statement / bill on a periodic basis to issue e-Invoice in the format of XML or JSON for IRBM's validation and convert the validated e-Invoice into visual presentation in the form of statements / bills, to be sent to Buyers.

### 4.2.4 XML/JSON Scope Limitation

For the purpose of transmitting e-Invoice in XML / JSON file to IRBM, the e-Invoice would only be limited to the income and expense of the Supplier.

### 4.2.5 Issuance Frequency

Supplier is allowed to create and submit e-Invoice for IRBM's validation in accordance with their respective issuance frequency (e.g., monthly, bi-monthly, quarterly, bi-annually, annually).

### 4.2.6 Steps for e-Invoice Issuance to Buyer

The steps involved for issuance of an e-Invoice to Buyer are as follows:

**Step 1:** Supplier seek confirmation from Buyer if an e-Invoice is required.

**Step 2:** If the Buyer confirmed that an e-Invoice is required, the Buyer is then required to furnish the Supplier with the required information to facilitate the issuance of e-Invoice (refer Table 3.1 of this e-Invoice Specific Guideline for further details).

**Step 3:** The Supplier is required to complete the remaining required fields as outlined in Appendices 1 and 2 of e-Invoice Guideline. The process of issuing an e-Invoice is similar to the e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) of the e-Invoice Guideline.

**Step 4:** The validated e-Invoice can be used as the Supplier's proof of income and/or expense while the validated e-Invoice that is being visually presented in the form of statements / bills to Buyer can be used as Buyer's proof of expense and/or income, to substantiate a particular transaction for tax purposes.

### 4.2.7 Concession for Individuals

In facilitating a more efficient e-Invoice issuance process as well as to ease the burden of individuals in providing TIN and identification number details, IRBM provides a concession to individuals. Please refer to Section 3.5.4 to Section 3.5.7 of this e-Invoice Specific Guideline for further details.

### 4.2.8 Required Data Fields

The information required to be included in the e-Invoice are as per the required data fields outlined in Appendices 1 and 2 of e-Invoice Guideline. The following details would assist the Supplier in issuing the e-Invoice:

### Table 4.1 -- Details to be input by Supplier for issuance of e-Invoice to Buyer (translate into statement / bill format for visual presentation)

| No | Data Field | Details to be included by Supplier in e-Invoice | Additional Remarks |
|----|-----------|------------------------------------------------|-------------------|
| 1 | Buyer's Name | Name of Buyer | For business: Name of business. For Malaysian individual: Full name as per MyKad / MyTentera. For non-Malaysian individual: Full name as per passport / MyPR / MyKAS |
| 2 | Buyer's TIN | TIN of Buyer | **For Malaysian Businesses:** Supplier to input Buyer's TIN and business registration number. **For Foreign Businesses:** Where available, Supplier to input Buyer's TIN and business registration number. Where TIN is not available or not provided, Supplier to input "EI00000000020" for Buyer. Where business registration number is not available or not provided, Supplier to input "NA" |
| 3 | Buyer's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | **For Malaysian individuals:** i. Option 1: TIN only; ii. Option 2: MyKad / MyTentera identification number only; iii. Option 3: Both TIN and MyKad / MyTentera identification number. **For non-Malaysian individuals:** i. Option 1: TIN only; ii. Option 2: Both TIN and passport number / MyPR / MyKAS identification number. For clarity, (i) refers to the TIN assigned by IRBM. In the event that the non-Malaysian individual does not have a TIN, Supplier may use the general TIN (as listed in Appendix 1 of this e-Invoice Specific Guideline), along with the passport number / MyPR / MyKAS identification number of the said individual |
| 4 | Buyer's Address | Address of Buyer | Supplier to input business address (for business) / residential address (for individual) of Buyer |
| 5 | Buyer's Contact Number | Telephone number of Buyer | Supplier to input contact number of Buyer |
| 6 | Buyer's SST Registration Number | SST registration number of Buyer | Where applicable, Supplier to input Buyer's SST registration number. Supplier to input "NA" if such information is not applicable, not available or not provided |
| 7 | e-Invoice Code / Number | Reference number of the statement issued by Supplier to Buyer (e.g., business / individual) | Supplier to input the reference number of the statement / bill issued to Buyer (e.g., business / individual) |

---

## Worked Examples

### Example 6

Jenny has been a loyal subscriber of Delca Telco Sdn Bhd's postpaid plan for years. In appreciation of the Jenny's loyalty, Delca Telco Sdn Bhd has decided to provide a RM10 monthly rebate for a period of 24 months.

Delca Telco Sdn Bhd is required to include the RM10 monthly rebate in the e-Invoice, where it will be visually represented in the format of statement / bill, issued to Jenny, along with the monthly plan commitment fee payable by Jenny.

### Example 7

Envisage Telco Sdn Bhd (ETSB) issues a monthly statement to their customers to bill them for telecommunication charges incurred for the previous month. Rajesh, one of ETSB's customers has requested for an e-Invoice as a proof of expense for tax purposes. ETSB has created and submitted e-Invoice to IRBM for validation. Once validated, ETSB has converted the e-Invoice into visual presentation form of statement before sharing the e-Invoice with Rajesh.

**Visual representation of validated e-Invoice in statement form (Figure 4.1):**

| Field | Value |
|-------|-------|
| Supplier TIN | C135456789120 |
| Supplier Registration Number | 674590111122 |
| Supplier SST ID | E10-1234-56789012 |
| Supplier MSIC code | 61902 |
| Supplier business activity description | Provision of telecommunications services over existing telecom connection |
| Buyer TIN | IG678654321120 |
| Buyer Name | Rajesh A/L Kumar |
| Buyer Identification Number | 000000000000 |
| Buyer Address | 23, Tingkat 6, Jln Jaya, 40150 Selangor, Malaysia |
| Buyer Contact Number (Mobile) | 601234567890 |
| Payment mode | Credit Card |
| Frequency of billing | Monthly |
| Billing period | 1 Aug 2024 -- 31 Aug 2024 |

| Classification | Description | Quantity | Unit Price | Amount | Disc | Tax Rate | Tax Amount | Total Product / Service Price (incl. tax) |
|---------------|-------------|----------|-----------|--------|------|----------|-----------|----------------------------------------|
| 022 | Monthly charges -- G60 | 1 | RM60.00 | RM60.00 | - | 6% | RM3.60 | RM63.60 |
| 022 | Other charges | 1 | RM15.00 | RM15.00 | - | 6% | RM0.90 | RM15.90 |
| | Subtotal | | | RM75.00 | - | | RM4.50 | RM79.50 |
| | Total excluding tax | | | | | | | RM75.00 |
| | Tax amount | | | | | | | RM 4.50 |
| | Total including tax | | | | | | | RM79.50 |
| | Total payable amount | | | | | | | RM79.50 |

| Total Product / Service Price | Tax type | Tax Rate | Tax amount |
|------------------------------|----------|----------|-----------|
| RM75.00 | Service Tax | 6.00% | RM4.50 |

Note: The above examples are for illustration purposes only and are subject to changes.

---

## 4.3 Issuance of Consolidated e-Invoice for Buyers Who Do Not Require e-Invoice

### 4.3.1

In the case where a Buyer does not require an e-Invoice, Supplier will issue a normal statement / bill to Buyer (same as current business practice, in which such information included in statement / bill will not be required to submit for IRBM's validation).

### 4.3.2

Supplier is allowed to aggregate statements / bills in accordance with the current issuance period for statements / bills for the respective businesses.

### 4.3.3

Upon aggregation of statements / bills, Supplier is required to create and submit a consolidated e-Invoice to IRBM for validation, within seven (7) calendar days after the end of the billing month.

### 4.3.4 Steps for Consolidated e-Invoice

In summary, where a Buyer does not require for an e-Invoice to be issued, the steps involved for issuance of a consolidated e-Invoice are as follows:

**Step 1:** Supplier seek confirmation from Buyer if an e-Invoice is required.

**Step 2:** If the Buyer confirmed that no e-Invoice is required, Supplier would continue to issue statement / bill to the Buyer (same as current business practice).

**Step 3:** Within seven (7) calendar days after end of the billing month, Supplier will retrieve all the statements / bills that were issued for the previous billing month and issue a consolidated e-Invoice as proof of Supplier's income and expense.

**Step 4:** The Supplier will issue the consolidated e-Invoice as per the required fields as outlined in Appendices 1 and 2 of e-Invoice Guideline. The process of issuing a consolidated e-Invoice is similar to the e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) with the following exception:
- Once the consolidated e-Invoice has been validated, IRBM will send notification to the Supplier only (i.e., no notification will be sent to Buyer as this is an e-Invoice issued to general public). Consequently, there would not be any request for rejection from Buyer.

### 4.3.5

The validated e-Invoice will serve as the Supplier's proof of income and expense. Hence, the validated e-Invoice is not required to be shared with Buyer.

### 4.3.6 Required Data Fields for Consolidated e-Invoice

The information required to be included in the consolidated e-Invoice are as per the required data fields outlined in Appendices 1 and 2 of the e-Invoice Guideline. The following details would assist the Supplier in issuing the consolidated e-Invoice:

### Table 4.2 -- Details to be input by Supplier for issuance of consolidated e-Invoice (aggregation of statements / bills)

| No | Data Field | Details to be included by Supplier in consolidated e-Invoice | Additional Remarks |
|----|-----------|-------------------------------------------------------------|-------------------|
| 1 | Buyer's Name | Name of Buyer | Supplier to input "General Public" in the consolidated e-Invoice |
| 2 | Buyer's TIN | TIN of Buyer | Supplier to input "EI00000000010" in the consolidated e-Invoice |
| 3 | Buyer's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | Supplier to input "NA" |
| 4 | Buyer's Address | Address of Buyer | Supplier to input "NA" |
| 5 | Buyer's Contact Number | Telephone number of Buyer | Supplier to input "NA" |
| 6 | Buyer's SST Registration Number | SST registration number of Buyer | Supplier to input "NA" |
| 7 | Description of Product / Services | Details of products or services being billed for as a result of commercial transaction with Buyers | IRBM allows the Suppliers to adopt one (or a combination) of the following methods: **(a)** Summary of each statement / bill is presented as separate line items. **(b)** List of statements / bills (in a continuous statements / bills reference number) is presented as line items (i.e., where there is a break of statements / billed reference number chain, the next chain shall be included as a new line item). **(c)** Branch(es) or location(s) will submit consolidated e-Invoice, adopting either (a) or (b) above for the statements / bills issued by the said branch(es) or location(s). Note that for any method adopted by businesses, the statement / bill reference number for each transaction are required to be included under this field in the consolidated e-Invoice |

### 4.3.7 Regulated Industries Exemption

Note that regulated industries e.g., financial institutions, payment systems and other relevant entities are not required to disclose the statement / bill reference number in the consolidated e-Invoice.

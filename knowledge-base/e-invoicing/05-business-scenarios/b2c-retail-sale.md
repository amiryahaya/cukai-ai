# B2C Transactions -- Retail Sales to Individual Buyers

> **Source:** IRBM e-Invoice Specific Guideline v4.6, published 5 January 2026
> **Section Reference:** Section 3 (pages 9-41), focusing on individual Buyer scenarios, consolidated e-Invoice, and supplier issuance options

## 3.1 Current Practice

Currently, businesses (Suppliers) will issue a receipt / bill / invoice in hardcopy and/or softcopy (e.g., via e-mail) to customers (Buyers) to record a transaction (e.g., sale of products or provision of services to Buyers for personal consumption).

## 3.2 e-Invoice Requirement

Upon implementation of e-Invoice, Suppliers are required to issue e-Invoice for all of its transactions. However, certain Buyers, particularly customers and certain businesses, may not require an e-Invoice as proof of expense.

## 3.3 Consolidation Allowed

To assist the Suppliers in complying with e-Invoice requirements and to reduce the burden to both Suppliers and Buyers, the IRBM allows the Suppliers to consolidate the transactions with Buyers (who do not require an e-Invoice) into a consolidated e-Invoice on a monthly basis.

## 3.4 Overview of Invoicing Process (Figure 3.1)

The invoicing process has two main scenarios:

**Scenario 1 -- Buyer requires e-Invoice:**
1. Supplier obtains Buyer's details
2. Supplier issues and validates e-Invoice with IRBM
3. Supplier shares validated e-Invoice or visual representation to Buyer
4. Buyer may scan QR code on visual representation to view e-Invoice validity
5. Buyer will be able to substantiate the transaction for tax purposes

**Scenario 2 -- Buyer does NOT require e-Invoice:**
1. Supplier issues normal receipts to Buyer (same as current business practice)
2. Supplier consolidates all receipts on a monthly basis
3. Supplier issues and validates consolidated e-Invoice with IRBM

---

## 3.5 Scenario 1: Where the Buyer Requires an e-Invoice

### 3.5.1

In relation to a particular transaction, Buyer that requires an e-Invoice would need to make a request by informing the Supplier accordingly.

### 3.5.2

Upon receiving the request from the Buyer for an e-Invoice, Supplier obtains the Buyer's details (refer to Table 3.1 of this e-Invoice Specific Guideline for further details) required for the issuance of e-Invoice.

### 3.5.3 Steps for e-Invoice Issuance to Buyer

**Step 1:** Supplier seek confirmation from Buyer if an e-Invoice is required.

**Step 2:** If the Buyer confirmed that he / she requires an e-Invoice, the Buyer is required to furnish the Supplier with the required information to facilitate the issuance of e-Invoice (refer Table 3.1 of this e-Invoice Specific Guideline for further details).

**Step 3:** The Supplier is required to complete the remaining required fields as outlined in Appendices 1 and 2 of e-Invoice Guideline and proceed to issue an e-Invoice. The process of issuing an e-Invoice is similar to the e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) of the e-Invoice Guideline.

**Step 4:** The validated e-Invoice can be used as the Buyer's proof of expense, to substantiate a particular transaction for tax purposes.

### 3.5.4 Concession for Individuals

In facilitating a more efficient e-Invoice issuance process as well as to ease the burden of individuals in providing their Tax Identification Number (TIN) and identification number details, IRBM provides the following concession to individuals:

**(a) For Malaysian individuals to provide either:**

- i. TIN;
- ii. MyKad / MyTentera identification number; or
- iii. Both TIN and MyKad / MyTentera identification number.

**(b) For non-Malaysian individuals to provide either:**

- i. TIN; or
- ii. Both TIN and passport number / MyPR / MyKAS identification number.

For clarity, (b)(i) refers to the TIN assigned by IRBM. In the event that the non-Malaysian individual does not have a TIN, Supplier may use the general TIN (as listed in Appendix 1 of this e-Invoice Specific Guideline), along with the passport number / MyPR / MyKAS identification number of the said individual.

### 3.5.5 Individual Buyer Details (Table 3.1)

### Table 3.1 -- Individual Buyer's details to be provided to Supplier

| No | Data Field | Details to be included by Supplier in e-Invoice | Additional Remarks |
|----|-----------|------------------------------------------------|-------------------|
| 1 | Buyer's Name | Name of individual Buyer | For Malaysian individuals: Full name as per MyKad / MyTentera. For non-Malaysian individuals: Full name as per passport / MyPR / MyKAS |
| 2 | Buyer's TIN | TIN of individual Buyer | **For Malaysian individuals:** i. Option 1: TIN only; ii. Option 2: MyKad / MyTentera identification number only; iii. Option 3: Both TIN and MyKad / MyTentera identification number. **For non-Malaysian individuals:** i. Option 1: TIN only; ii. Option 2: Both TIN and passport number / MyPR / MyKAS identification number. For clarity, (i) refers to the TIN assigned by IRBM. In the event that the non-Malaysian individual does not have a TIN, Supplier may use the general TIN (as listed in Appendix 1 of this e-Invoice Specific Guideline), along with the passport / MyPR / MyKAS identification number of the said individual |
| 3 | Buyer's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | (See Buyer's TIN above for combined options) |
| 4 | Buyer's Address | Address of individual Buyer | Individual Buyer is required to provide residential address |
| 5 | Buyer's Contact Number | Telephone number of individual Buyer | Individual Buyer is required to provide a contact number |
| 6 | Buyer's SST Registration Number | SST registration number of individual Buyer | Where applicable, individual Buyer to provide SST registration number. If individual Buyer is not registered for SST, Supplier to input "NA" |

### 3.5.6 Shipping Recipient Annexure (Table 3.2)

The details to be provided by the individual Shipping Recipient for the issuance of Annexure to the e-Invoice are as follows:

### Table 3.2 -- Individual Shipping Recipient's details to be provided to Supplier

| No | Data Field | Details to be included by Supplier in Annexure to the e-Invoice | Additional Remarks |
|----|-----------|--------------------------------------------------------------|-------------------|
| 1 | Shipping Recipient's Name | Name of individual Shipping Recipient | For Malaysian individuals: Full name as per MyKad / MyTentera. For non-Malaysian individuals: Full name as per passport / MyPR / MyKAS |
| 2 | Shipping Recipient's Address | Address of individual Shipping Recipient | Individual Shipping Recipient is required to provide residential address |
| 3 | Shipping Recipient's TIN | TIN of individual Shipping Recipient | **For Malaysian individuals:** Option 1: TIN only; Option 2: MyKad / MyTentera identification number only; Option 3: Both TIN and MyKad / MyTentera identification number. **For non-Malaysian individuals:** Option 1: TIN only; Option 2: Both TIN and passport number / MyPR / MyKAS identification number. For clarity, (i) refers to the TIN assigned by IRBM. In the event that the non-Malaysian individual does not have a TIN, Supplier may use the general TIN (as listed in Appendix 1 of this e-Invoice Specific Guideline), along with the passport / MyPR / MyKAS identification number of the said individual |
| 4 | Shipping Recipient's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | (See Shipping Recipient's TIN above for combined options) |

### 3.5.7 TIN / Identification Number Options When Only One Provided (Table 3.3)

In the event the individual Buyer and/or individual Shipping Recipient (where applicable) provides either TIN or MyKad / MyTentera identification number (instead of both), the Supplier should input the following details for e-Invoice purposes:

### Table 3.3 -- Details of TIN and identification number / passport number to be included by Supplier for issuance of e-Invoice to individual Buyer / individual Shipping Recipient

| No | Option | Data Field | Details to be included by Supplier in e-Invoice |
|----|--------|-----------|------------------------------------------------|
| 1 | Option 1 (for Malaysian and non-Malaysian individuals), where the individual Buyer / individual Shipping Recipient only provides TIN | Buyer's / Shipping Recipient's Registration / Identification Number / Passport Number | Supplier to input "000000000000" in the e-Invoice |
| 2 | Option 2 (for Malaysian individuals), where the individual Buyer / individual Shipping Recipient only provides MyKad / MyTentera identification number | Buyer's / Shipping Recipient's TIN | Supplier to input "EI00000000010" in the e-Invoice |
| | | Buyer's / Shipping Recipient's Registration / Identification Number / Passport Number | Supplier to input MyKad / MyTentera identification number provided by the individual Buyer / individual Shipping Recipient |

---

## 3.6 Scenario 2: Where the Buyer Does Not Require an e-Invoice (Consolidated e-Invoice)

### 3.6.1

Where the Buyer does not require an e-Invoice, the Supplier will issue a normal receipt to the Buyer (same as current business practice). However, such receipt would not be required to be submitted for IRBM's validation as this document is not e-Invoice.

### 3.6.2 Monthly Consolidation

Supplier will be allowed to aggregate transactions with Buyers who do not require an e-Invoice on a monthly basis and submit a consolidated e-Invoice to IRBM, within seven (7) calendar days after the month end.

### 3.6.3 Consolidation Methods

For consolidated e-Invoices, the IRBM allows the Suppliers to adopt one (or a combination) of the following methods:

**(a)** The summary of each receipt is presented as separate line items in the consolidated e-Invoice (refer Figure 3.7 of Example 4).

**(b)** The list of receipts (in a continuous receipt number) is presented as line items (i.e., where there is a break of the receipt number chain, the next chain shall be included as a new line item) (refer to Figure 3.3 of Example 2).

**(c)** Branch(es) or location(s) to submit consolidated e-Invoice, adopting either (a) or (b) above for the receipts issued by the branch(es) or location(s).

### 3.6.4 MyInvois System Limitations

In order to improve the performance of the MyInvois System, the following limitations have been put in place:

- (a) maximum size of 5MB per submission;
- (b) maximum of 100 e-Invoices per submission; and
- (c) maximum size of 300KB per e-Invoice.

As such, Suppliers are allowed to split the receipts into several consolidated e-Invoices to meet the above requirements.

### 3.6.5 Self-Billed Consolidation Exception

Kindly note that consolidation does not apply to self-billed e-Invoice, except for the following self-billed circumstances:

- (a) transactions with individuals (who are not conducting a business)
- (b) interest payment to public at large (regardless businesses or individuals)
- (c) claim, compensation or benefit payments from the insurance business of an insurer to individuals (who are not conducting a business), government, government authority, state government or state authority
- (d) self-billed circumstances involving taxpayers' overseas branches or offices.

### 3.6.6 Timing of Consolidated Self-Billed e-Invoice

The timing of issuance of consolidated self-billed e-Invoice is similar to the timing of issuance of consolidated e-Invoice as mentioned under Section 3.6.2 of this e-Invoice Specific Guideline (i.e., submit consolidated self-billed e-Invoice to IRBM on a monthly basis, within seven (7) calendar days after the month end).

### 3.6.7 Consolidated Self-Billed e-Invoice Fields (Table 3.4)

In relation to the consolidated self-billed e-Invoice, Buyer (assuming the role of the Supplier) will be required to complete the Supplier's details and certain transaction details using the following information:

### Table 3.4 -- Details required to be input by Buyer for issuance of consolidated self-billed e-Invoice

| No | Data Field | Details to be included by Buyer in consolidated self-billed e-Invoice | Additional Remarks |
|----|-----------|---------------------------------------------------------------------|-------------------|
| 1 | Supplier's Name | Name of Supplier | Buyer to input "General Public" in the consolidated self-billed e-Invoice |
| 2 | Supplier's TIN | TIN of Supplier | Buyer to input "EI00000000010" in the consolidated self-billed e-Invoice |
| 3 | Supplier's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | Buyer to input "NA" |
| 4 | Supplier's Address | Address of Supplier | Buyer to input "NA" |
| 5 | Supplier's Contact Number | Telephone number of Supplier | Buyer to input "NA" |
| 6 | Supplier's SST Registration Number | SST registration number of Supplier | Buyer to input "NA" |
| 7 | Supplier's Malaysia Standard Industrial Classification (MSIC code) | MSIC code of Supplier (where applicable) | Buyer to input "00000" |
| 8 | Supplier's Business Activity Description | Description of the Supplier's business activity | Buyer to input "NA" |
| 9 | Classification | Classification of product or services | Buyer to input a 3-digit integer (e.g., "004"), in accordance with the catalogue set by IRBM |
| 10 | Description of Product / Services | Details of products or services being billed for a transaction with Supplier | IRBM allows the Buyers to adopt one (or a combination) of the following methods for the consolidated self-billed e-Invoice: **(a)** Summary of each receipt is presented as separate line items. **(b)** List of receipts (in a continuous receipt number) is presented as line items (i.e., where there is a break of the receipt number chain, the next chain shall be included as a new line item). **(c)** Branch(es) or location(s) will submit consolidated self-billed e-Invoice, adopting either (a) or (b) above for the receipts issued by the said branch(es) or location(s). Note that for any method adopted by businesses, the receipt reference number for each transaction are required to be included under this field in the consolidated self-billed e-Invoice |

### 3.6.8 Buyer Request After Receiving Receipt

In any event, if Buyers require an e-Invoice after receiving a receipt from the Supplier, the Buyer can request for an e-Invoice from the Supplier within the month of the transaction. The aforementioned timeframe allows the Supplier to have a cut-off for the receipt to be aggregated for into the consolidated e-Invoice.

### 3.6.9 Timely Request Guidance

Buyers are encouraged to request for an e-Invoice as soon as possible after receiving the receipt to ensure that the request will be processed by Supplier in a timely manner. Conversely, Suppliers are advised to ensure that they will be able to create and submit e-Invoice to IRBM for validation as soon as possible to ensure that the Buyers' request for e-Invoice can be fulfilled promptly.

### 3.6.10 Steps for Consolidated e-Invoice

In summary, where a Buyer does not require for an e-Invoice to be issued, the steps involved for issuance of consolidated e-Invoice are as follows:

**Step 1:** Supplier to seek confirmation from Buyers if e-Invoice is required.

**Step 2:** If Buyers confirmed that no e-Invoice is required, Supplier would continue to issue receipt to the Buyers (same as current business practice).

**Step 3:** Within seven (7) calendar days after end of the month, Supplier will retrieve the details of all the receipts that were issued for the previous month and issue a consolidated e-Invoice as proof of Supplier's income.

**Step 4:** The Supplier will issue the consolidated e-Invoice as per the required fields as outlined in Appendices 1 and 2 of e-Invoice Guideline. The process of issuing a consolidated e-Invoice is similar to the e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API), with the following exceptions:

- Once the consolidated e-Invoice has been validated, IRBM will send notification to the Supplier only (i.e., no notification will be sent to Buyer as this is an e-Invoice issued to general public). Consequently, there would not be any request for rejection from Buyer.
- The validated e-Invoice will serve as the Supplier's proof of income. Hence, the validated e-Invoice is not required to be shared with Buyer.

### 3.6.11 Consolidated e-Invoice Required Fields (Table 3.5)

In relation to the consolidated e-Invoice, Supplier will be required to complete the required fields as outlined in Appendices 1 and 2 of the e-Invoice Guideline and complete the Buyer's details and certain transaction details using the following information:

### Table 3.5 -- Details to be included by Supplier for issuance of consolidated e-Invoice

| No | Data Field | Details to be included by Supplier in consolidated e-Invoice | Additional Remarks |
|----|-----------|-------------------------------------------------------------|-------------------|
| 1 | Buyer's Name | Name of Buyer | Supplier to input "General Public" in the consolidated e-Invoice |
| 2 | Buyer's TIN | TIN of Buyer | Supplier to input "EI00000000010" in the consolidated e-Invoice |
| 3 | Buyer's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | Supplier to input "NA" |
| 4 | Buyer's Address | Address of Buyer | Supplier to input "NA" |
| 5 | Buyer's Contact Number | Telephone number of Buyer | Supplier to input "NA" |
| 6 | Buyer's SST Registration Number | SST registration number of Buyer | Supplier to input "NA" |
| 7 | Description of Product / Services | Details of products or services being billed for a transaction with Buyer | IRBM allows the Suppliers to adopt one (or a combination) of the following methods: **(a)** Summary of each receipt is presented as separate line items. **(b)** List of receipts (in a continuous receipt number) is presented as line items (i.e., where there is a break of the receipt number chain, the next chain shall be included as a new line item). **(c)** Branch(es) or location(s) will submit consolidated e-Invoice, adopting either (a) or (b) above for the receipts issued by the said branch(es) or location(s). Note that for any method adopted by businesses, the receipt reference number for each transaction are required to be included under this field in the consolidated e-Invoice |

---

## 3.8 Illustration of Suppliers' Options for e-Invoice Issuance to Buyers

### 3.8.1

In facilitating the issuance of e-Invoice, there are various options for Suppliers to allow Buyers to request for e-Invoice at Buyer's convenience. The examples provided below allow Suppliers to accommodate Buyers' request for an e-Invoice immediately after the transaction or at a later date, subject to Buyers' preferences.

### 3.8.2

Note that the examples described below are suggestions provided for Suppliers' consideration. Suppliers are allowed to adopt and implement any method that are not mentioned in this section to comply with e-Invoice requirements and improve their customers' experience.

### 3.8.3 Overview of Methods (Figure 3.8)

There are four (4) key scenarios to demonstrate the application of e-Invoice:

**Request on the spot** (Buyer makes a purchase and requests for e-Invoice):
1. Online Platform (Retailer Web Portal / Mobile App)
2. Point-of-Sale (POS) System (Retailer)
3. MyInvois Mobile App

**Post-transaction request** (Buyer makes a purchase and did not request for e-Invoice):
4. Online Platform (Retailer Web Portal / Mobile App)

### 3.8.4 Detailed Method Descriptions

**1. Online platform (Retailer Web Portal / Mobile App):**
The Retailer Web Portal / Mobile App can be integrated with the IRBM MyInvois System to generate and validate the e-Invoice upon request.

**2. Retailers' Point-of-sale (POS) system:**
The Retailer's POS system can be integrated with the IRBM MyInvois System to generate e-Invoice in real-time. Buyers are required to provide their details (refer to Table 3.1 of this e-Invoice Specific Guideline) to the Retailer (Supplier) at the point of purchase to generate the e-Invoice upon request.

**3. MyInvois Mobile App:**
Retailers without a Retailer App or POS system can utilise the MyInvois Mobile App to issue the e-Invoice to Buyers upon request. Retailers (Suppliers) will have to input the details required to issue an e-Invoice.

**4. Post-Transaction Request via Online Platform (Retailer Web Portal / Mobile App):**
Buyers who did not request for an e-Invoice at the point of purchase can still request for one through the Web Portal or Mobile App developed by the Retailers (Suppliers).

### 3.8.5 Buyer's Journey Details

**1. Online Platform (Retailer Web Portal / Mobile App) -- Figure 3.9**

Example Scenario: The Buyer drives to a nearby petrol station to refuel their vehicle. At the station, the Buyer uses the Retailer Mobile App to conveniently pay for the desired amount of petrol and request for e-Invoice. The Retailer Mobile App allows Buyer to choose either Personal or Corporate profile, which contains the required Buyer's details for e-Invoice purposes (refer to Table 3.1 of this e-Invoice Specific Guideline). Upon confirmation of the details, the Retailer Mobile App sends a request to the MyInvois System to generate e-Invoice. In less than two (2) seconds, the API validates the e-Invoice and promptly responds to the Retailer Mobile App with a validated e-Invoice.

Once the validated e-Invoice is received from IRBM, the Retailer Mobile App sends a push notification to alert the app user to view the e-Invoice within the app. Simultaneously, IRBM notifies the Buyer as soon as the e-Invoice is validated.

**2. Retailers' Point-of-Sale (POS) System -- Figure 3.10**

Example Scenario: The Buyer purchases groceries at a store and requests for an e-Invoice. The cashier scans the purchases using the POS System, as a business-as-usual-practice, and requests for the Buyer's details (refer to Table 3.1 of this e-Invoice Specific Guideline). The interaction duration of this process may take up to sixty (60) seconds. The POS system will then send a request to the MyInvois System with the Buyer's details to generate an e-Invoice. Once the e-Invoice is validated, the API responds to the POS with a validated e-Invoice in less than two (2) seconds. Simultaneously, IRBM notifies the Buyer as soon as the e-Invoice is validated.

The POS system displays the validated e-Invoice to the cashier to prove successful validation. Finally, the cashier shares the printed validated e-Invoice with the Buyer, completing the transaction process.

**3. MyInvois Mobile App -- Figure 3.11**

Example Scenario: The Buyer purchases food from a stall and requests for an e-Invoice from the stall owner. The stall owner inputs the purchase details into the MyInvois Mobile App to draft the e-Invoice. Thereafter, stall owner requests the Buyer to insert their details via the MyInvois Mobile App whilst the stall owner packs the food requested by Buyer. Once the Buyer has completed their details, the stall owner submits the e-Invoice to IRBM for validation. Once the e-Invoice is validated, the MyInvois System responds to the MyInvois Mobile App with a validated e-Invoice, taking less than two (2) seconds.

Simultaneously, IRBM notifies the Buyer as soon as the e-Invoice is validated. The MyInvois mobile app then displays the validated e-Invoice to the cashier as a proof of a successful validation. Finally, stall owner shares the validated e-Invoice to the Buyer via e-mail or mobile app, in which the Buyer may use the validated e-Invoice as proof of expense for tax purposes.

**4. Retailers' Self-serve Web Portal / Mobile App (for e-Invoice that is not generated at the point of purchase / point of sale) -- Figure 3.12**

Example Scenario: The Buyer purchased sports equipment from a shop for personal consumption and a normal receipt has been issued by the shop, given that the Buyer has not requested for an e-Invoice during check-out. The Buyer later visits the Web Portal or Mobile App created by the retailer. The Buyer inputs the receipt number as well as Buyer's details (refer to Table 3.1 of this e-Invoice Specific Guideline) into the Retailer's Web Portal or Mobile App. Upon input, the Retailer's Web Portal or Mobile App sends a request to the MyInvois System with the Buyer's details to generate the e-Invoice for validation. The MyInvois System responds to the Retailer's Web Portal or Mobile App with the validated e-Invoice in less than two (2) seconds.

Simultaneously, IRBM notifies the Buyer as soon as the e-Invoice is validated. The Retailer's Web Portal or Mobile App allows the Buyer to download or e-mail the e-Invoice to their own inbox, which allows the Buyer to use the validated e-Invoice as proof of expense for tax purposes.

---

## Worked Examples

### Example 1

Mr. Soo (Buyer) spent RM2,500 to buy a smartphone from Global Telco Sdn Bhd (Supplier) and has requested for an e-Invoice to be issued.

Global Telco Sdn Bhd has requested for Mr. Soo's personal details to proceed with the issuance of e-Invoice. Mr. Soo has provided all the details required (including his MyKad identification number), except his TIN. Global Telco Sdn Bhd is still able to issue an e-Invoice to Mr. Soo despite Mr. Soo's TIN has not been provided.

Upon receiving the validated e-Invoice, Mr. Soo will be able to use the validated e-Invoice as a proof of expense to substantiate for tax purposes.

**Visual representation of validated e-Invoice (Figure 3.2):**

| Field | Value |
|-------|-------|
| Supplier TIN | C123456789120 |
| Supplier Registration Number | 200901111122 |
| Supplier SST ID | W10-0543-456789123 |
| Supplier MSIC code | 47413 |
| Supplier business activity description | Retail sale of telecommunication equipment |
| Buyer TIN | EI00000000010 |
| Buyer Name | Soo Ah Chong |
| Buyer Identification Number | 790801100000 |
| Buyer Address | 1, Tingkat 2, Jln Jaya, 40150 Selangor, Malaysia |
| Buyer Contact Number (Mobile) | 6012334567890 |
| Buyer Email | sooahchong@gmail.com |
| e-Invoice Type | 01 -- Invoice |
| e-Invoice code | INV00002 |

| Classification | Description | Quantity | Unit Price | Amount | Disc | Tax Rate | Tax Amount | Total Product / Service Price (incl. tax) |
|---------------|-------------|----------|-----------|--------|------|----------|-----------|----------------------------------------|
| 003 | Smartphone | 1 | RM2,500.00 | RM2,500.00 | - | - | - | RM2,500.00 |
| | Subtotal | | | | | | | RM2,500.00 |
| | Total excluding tax | | | | | | | RM2,500.00 |
| | Tax amount | | | | | | | RM0.00 |
| | Total including tax | | | | | | | RM2,500.00 |
| | Total payable amount | | | | | | | RM2,500.00 |

Note: The above example is for illustration purposes only and are subject to changes.

### Example 2

Hibiscus Mart Sdn Bhd (Hibiscus Mart) is a small retail business that offers a wide range of food products and beverages via its two (2) branches located in Penang and Kuala Lumpur. The following represents the number of transactions with normal receipts issued alongside with the total sales made by each branch (with no e-Invoice issued) in October:

- (a) Penang branch: 500 transactions amounting to RM25,000
- (b) Kuala Lumpur branch: 2,000 transactions amounting to RM65,000

Within seven calendar (7) days after the end of October (i.e., by 7 November), Hibiscus Mart issues two (2) separate consolidated e-Invoice after aggregating the total sales from each branch i.e., one e-Invoice for Penang branch and another e-Invoice for Kuala Lumpur branch and its corresponding sales for each branch. Hibiscus Mart consolidated the sales by presenting each receipt number chain as separate line item. Note that Hibiscus Mart is required to include all the receipt reference numbers that made up to the total sales in "Description" field for the relevant branch.

**Visual representation of validated consolidated e-Invoice (Figure 3.3 -- Kuala Lumpur branch):**

| Field | Value |
|-------|-------|
| Supplier TIN | C321456789120 |
| Supplier Registration Number | 680901111122 |
| Supplier SST ID | M10-123-45678901 |
| Supplier MSIC code | 47112 |
| Supplier business activity description | Supermarket |
| Buyer TIN | EI00000000010 |
| Buyer Name | General Public |
| Buyer Registration Number | NA |
| Buyer Address | NA |
| Buyer Contact Number | NA |
| Buyer SST Registration ID | NA |

| Classification | Description | Quantity | Unit Price | Amount | Disc | Tax Rate | Tax Amount | Total Product / Service Price (incl. tax) |
|---------------|-------------|----------|-----------|--------|------|----------|-----------|----------------------------------------|
| 004 | 1110 - 1112 | 1 | RM 3,000.00 | RM 3,000.00 | - | - | - | RM 3,000.00 |
| 004 | 1114 | 1 | RM 100.00 | RM 100.00 | - | - | - | RM 100.00 |
| 004 | 1116 - 2450 | 1 | RM 34,900.00 | RM 34,900.00 | - | - | - | RM 34,900.00 |
| 004 | 2452 - 2459 | 1 | RM 4,500.00 | RM 4,500.00 | - | - | - | RM 4,500.00 |
| 004 | 2461 - 3107 | 1 | RM 22,250.00 | RM 22,250.00 | - | - | - | RM 22,250.00 |
| 004 | 3109 - 3114 | 1 | RM 250.00 | RM 250.00 | - | - | - | RM 250.00 |
| | Subtotal | | | | | | | RM 65,000.00 |
| | Total excluding tax | | | | | | | RM 65,000.00 |
| | Tax amount | | | | | | | - |
| | Total including tax | | | | | | | RM 65,000.00 |
| | Total payable amount | | | | | | | RM 65,000.00 |

Meanwhile, Cer-Mart Sdn Bhd, a competitor of Hibiscus Mart, who has four (4) branches located in the same area as Hibiscus Mart as well as in Malacca and Ipoh, has issued a consolidated e-Invoice to record its sales for the month of October. Sales made by each branch of Cer-Mart in October (with no e-Invoices issued) are outlined as follows:

- (a) Penang branch: 2,500 transactions amounting to RM75,000
- (b) Kuala Lumpur branch: 5,800 transactions amounting to RM125,000
- (c) Malacca branch: 1,300 transactions amounting to RM22,000
- (d) Ipoh branch: 1,850 transactions amounting to RM25,300

Unlike Hibiscus Mart, Cer-Mart Sdn Bhd decides to consolidate its sales revenue of each branch in separate consolidated e-Invoices by presenting each receipt as a single line item. Note that Cer-Mart is required to include all the receipt reference numbers that made up to the total sales in "Description" field.

### Example 3

Wani, Lilian and Muthu (Buyers) dined at Restaurant XYZ (Supplier) on 8 July, 17 July and 21 July respectively. They did not request for an e-Invoice. As such, Restoran XYZ issued receipts to them.

**Receipts issued (Figure 3.4):**

- Receipt 12345 (08/07/2025): 3 x Chicken pie at RM25.00 = RM75.00, Service Tax (6%) RM4.50, Total RM79.50 (Cash RM80.00, Change RM0.50)
- Receipt 12390 (17/07/2025): 2 x Pie RM30.00, 3 x Cordial RM9.00, 4 x Spaghetti RM76.00, 1 x Tea RM10.00 = RM125.00, Service Tax (6%) RM7.50, Total RM132.50 (Credit Card RM132.50)
- Receipt 12442 (21/07/2025): 10 x Coffee RM125.00, 2 x Tea RM20.00 = RM145.00, Service Tax (6%) RM8.70, Total RM153.70 (e-Wallet RM153.70)

On 1 August 2025 (i.e., within seven (7) calendar days after the month end), Restoran XYZ aggregates all receipts for the month of July and issues a consolidated e-Invoice and transmits it to IRBM for validation.

Restoran XYZ is not required to share the validated consolidated e-Invoice with its Buyers as the consolidated e-Invoice is issued to General Public instead of specific Buyer. This is a proof of income for Restoran XYZ and its Buyers have not requested for any e-Invoice to be issued.

**Visual representation of validated consolidated e-Invoice (Figure 3.7):**

| Field | Value |
|-------|-------|
| Supplier TIN | C123456789120 |
| Supplier Registration Number | 200901111122 |
| Supplier SST ID | W10-5876-45678901 |
| Supplier MSIC code | 56101 |
| Supplier business activity description | Restaurants and restaurants cum night clubs |
| Buyer TIN | EI00000000010 |
| Buyer Name | General Public |
| Buyer Registration Number | NA |
| Buyer Address | NA |
| Buyer Contact Number | NA |
| Buyer SST Registration ID | NA |

| Classification | Description | Quantity | Unit Price | Amount | Disc | Tax Amount | Total Product / Service Price (incl. tax) |
|---------------|-------------|----------|-----------|--------|------|-----------|----------------------------------------|
| 004 | 12345 | 1 | RM 75.00 | RM 75.00 | - | RM 4.50 | RM 79.50 |
| 004 | 12390 | 1 | RM125.00 | RM125.00 | - | RM 7.50 | RM132.50 |
| 004 | 12442 | 1 | RM145.00 | RM145.00 | - | RM 8.70 | RM153.70 |
| | Subtotal | | | RM345.00 | - | RM20.70 | RM365.70 |
| | Total excluding tax | | | | | | RM345.00 |
| | Tax amount | | | | | | RM 20.70 |
| | Total including tax | | | | | | RM365.70 |
| | Total payable amount | | | | | | RM365.70 |

| Total Product / Service Price | Tax type | Tax Rate | Tax amount |
|------------------------------|----------|----------|-----------|
| RM345.00 | Service tax | 6.00% | RM20.70 |

Note: The above example is for illustration purposes only and are subject to changes.

### Example 4

Same facts as in Example 3. On 28 July 2025, Muthu (Buyer) decided to request for an e-Invoice for his meal (receipt number: 12442) on 21 July 2025.

Muthu contacted Restoran XYZ (Supplier) to enquire on how to convert his receipt to an e-Invoice. As Restoran XYZ has provided a web portal / mobile application for this purpose, Muthu visited the web portal / mobile application (refer Section 3.8 of this e-Invoice Specific Guideline for more details) and provided his personal details (refer Table 3.1 of this e-Invoice Specific Guideline) to obtain the e-Invoice.

The request on the issuance of e-Invoice should be made by Muthu latest by 31 July 2025 (i.e., within the month of the transaction).

### Example 5

Wendy (Buyer) purchased badminton rackets and shuttlecocks from Hari-Hari Sukan Sdn Bhd (Supplier) on 30 September 2025. She has not requested for an e-Invoice upon check-out as she was running late for her class.

As Wendy was swarmed with errands and coursework, Wendy forgot to request for an e-Invoice from Hari-Hari Sukan Sdn Bhd's web portal on the same day of her purchase. She only requested for an e-Invoice on 1 October 2025.

In view that Wendy has not requested for an e-Invoice within the month of the transaction (i.e., latest by end of 30 September 2025), Hari-Hari Sukan Sdn Bhd may deny Wendy's request for issuance of e-Invoice for her purchase, based on the abovementioned guidance.

Since Hari-Hari Sukan Sdn Bhd has issued the consolidated e-Invoice for receipts issued in the month of September 2025, Hari-Hari Sukan Sdn Bhd rejected Wendy's request accordingly.

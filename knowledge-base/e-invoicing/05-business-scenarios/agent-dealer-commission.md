# Transactions Which Involve Payments (Whether in Monetary Form or Otherwise) to Agents, Dealers or Distributors

> **Source:** IRBM e-Invoice Specific Guideline v4.6, published 5 January 2026
> **Section Reference:** Section 9 (pages 76-82)

## 9.1 Overview

The use of an agent, dealer or distributor are commonly seen in a business supply chain. An agent, dealer or distributor (i.e., a third party / intermediary) will earn commission on the sale of products or provision of services to customers.

## 9.2 General Flow

Figure 9.1 provides a general overview of payment to agent, dealer or distributor:

1. Agent / Dealer / Distributor performs sale of goods or services rendered to Purchaser
2. Commission paid to agents, dealers or distributors (from Seller to Agent / Dealer / Distributor)

---

## 9.3 Issuance of e-Invoice from Seller to Purchaser

### 9.3.1

When a Purchaser acquires goods or services from the Seller through an Agent / Dealer / Distributor, Seller is required to issue an e-Invoice to the Purchaser to record the transaction.

### 9.3.2 Roles of Parties

For the purposes of e-Invoice issuance, the roles of both parties would be as follows:

- **(a) Supplier:** Seller
- **(b) Buyer:** Purchaser

### 9.3.3 Consolidated e-Invoice Option

Where the Purchaser does not request for an e-Invoice to be issued, Seller will issue a normal receipt to the Purchaser. Subsequently, Seller is required to issue a consolidated e-Invoice, aggregating all receipts issued for the prior month, for proof of income within seven (7) calendar days after the month-end.

### 9.3.4 Issuance Process

The process of issuing an e-Invoice to Purchaser is similar to the issuance of e-Invoice under Section 3.5 of this e-Invoice Specific Guideline (for Purchaser who requires an e-Invoice) and Section 3.6 of this e-Invoice Specific Guideline (for Purchaser who does not require an e-Invoice) above.

---

## 9.4 Issuance of Self-Billed e-Invoice from Seller to Agent / Dealer / Distributor

### 9.4.1

Upon concluding a sale or transaction, the Agent / Dealer / Distributor is eligible to receive a payment or any other incentive (whether in monetary form or otherwise) from the Seller (e.g., commission). The Seller is required to issue self-billed e-Invoice for the payment or any other incentive (whether in monetary form or otherwise), pursuant to Section 83A of the Income Tax Act 1967, made to Agent / Dealer / Distributor.

### 9.4.2 Roles of Parties

For the purpose of self-billed e-Invoice issuance, the roles of both parties would be as follows:

- **(a) Supplier:** Agent / Dealer / Distributor
- **(b) Buyer:** Seller (assumes the role of Supplier to issue a self-billed e-Invoice for proof of expense)

### 9.4.3 Issuance Process

The process of issuing a self-billed e-Invoice is similar to the detailed e-Invoice workflow as provided under Section 2.3 and Section 2.4 of the e-Invoice Guideline.

### 9.4.4 Concession for Individual Suppliers

In facilitating a more efficient e-Invoice issuance process as well as to ease the burden of individual Suppliers in providing TIN and identification number details, IRBM provides a concession to individual Suppliers. Please refer to Section 3.5.4 and Section 8.8 of this e-Invoice Specific Guideline for further details.

### 9.4.5 Required Data Fields

The information required to be included in the self-billed e-Invoice are as per the required data fields outlined in Appendices 1 and 2 of the e-Invoice Guideline. The following details would assist the Seller in issuing the self-billed e-Invoice:

### Table 9.1 -- Details to be input by Seller (i.e., Buyer) for issuance of self-billed e-Invoice to agent / dealer / distributor

| No | Data Field | Details to be included by Seller in a self-billed e-Invoice | Additional Remarks |
|----|-----------|-----------------------------------------------------------|-------------------|
| 1 | Supplier's Name | Name of Agent / Dealer / Distributor | For Business: Name of business. For Malaysian individual: Full name as per MyKad / MyTentera. For non-Malaysian individual: Full name as per passport / MyPR / MyKAS |
| 2 | Supplier's TIN | TIN of Agent / Dealer / Distributor | **For Malaysian Businesses:** Seller to input Agent / Dealer / Distributor's TIN and business registration number. Note that it is mandatory for Malaysian Agent / Dealer / Distributor to provide TIN and business registration number |
| 3 | Supplier's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | TIN and business registration number. **For Foreign Businesses:** Where available, Seller to input Agent / Dealer / Distributor's TIN and business registration number. Where TIN is not available or not provided, Seller to input "EI00000000030" for Foreign Agent / Dealer / Distributor. Where business registration number is not available or not provided, Seller to input "NA". **For Malaysian Individuals:** i. Option 1: TIN only; ii. Option 2: MyKad / MyTentera identification number only; iii. Option 3: Both TIN and MyKad / MyTentera identification number. **For non-Malaysian individuals:** i. Option 1: TIN only; ii. Option 2: Both TIN and passport number / MyPR / MyKAS identification number. For clarity, (i) refers to the TIN assigned by IRBM. In the event that the non-Malaysian individual does not have a TIN, Supplier may use the general TIN (as listed in Appendix 1 of this e-Invoice Specific Guideline), along with the passport number / MyPR / MyKAS identification number of the said individual |
| 4 | Supplier's Address | Address of Agent / Dealer / Distributor | Seller to input the business address (for business) / residential address (for individual) of Agent / Dealer / Distributor |
| 5 | Supplier's Contact Number | Telephone number of the Agent / Dealer / Distributor | Seller to input the contact number of Agent / Dealer / Distributor |
| 6 | Supplier's SST Registration Number | SST registration number of the Agent / Dealer / Distributor | Where applicable, Seller to input Agent / Dealer / Distributor's SST registration number. Seller to input "NA" if such information is not applicable, not available or not provided |
| 7 | Supplier's Malaysia Standard Industrial Classification (MSIC code) | MSIC code of the Agent / Dealer / Distributor | Where applicable, Seller to input Agent / Dealer / Distributor's MSIC code. Seller to input "00000" if such information is not available or not provided |
| 8 | Supplier's Business Activity Description | Description of the Agent / Dealer / Distributor's business activity | Where applicable, Seller to input Agent / Dealer / Distributor's Business Activity Description. Seller to input "NA" if such information is not available or not provided |
| 9 | Classification | Classification of products or services | Seller to input a 3-digit integer (e.g., "000" to "999"), in accordance with the catalogue set by IRBM |
| 10 | e-Invoice Code / Number | Document reference number used by Seller for internal tracking purposes | Reference number of the receipt issued by the Seller |

---

## Example 21

Ali works as a sales agent of Chere Automotive Sdn Bhd (CASB). On 22 June 2025, Ali sold a car (Schnell model) at a price of RM600,000 and earns a 20% commission on the sales he made.

CASB issues a self-billed e-Invoice to Ali, recording the 20% commission earned by Ali as proof of income and proof of expense for CASB.

**Visual representation of self-billed e-Invoice issued by CASB to Ali:**

| Field | Value |
|-------|-------|
| Supplier TIN | IG531456789120 |
| Supplier Name | Ali bin Ahmad |
| Supplier Identification Number | 800804020000 |
| Supplier SST ID | NA |
| Supplier Business Address | Lot 9, Jalan 8, Taman Ria, 50480, Kuala Lumpur |
| Supplier Contact Number (Office) | 60129753864​2 |
| Supplier e-mail | ali.ahmad@gmail.com |
| Supplier MSIC code | 00000 |
| Supplier business activity description | NA |
| Buyer TIN | C918273645120 |
| Buyer Business Registration Number | 984220101523 |
| Buyer SST ID | C10-5643-8700200 |
| e-Invoice Type | 11 -- Self-billed Invoice |
| Classification | 037 |
| Description | Agent commission on Schnell Car -- 20% of RM600,000 |
| Quantity | 1 |
| Unit Price | RM120,000.00 |
| Amount | RM120,000.00 |
| Total payable amount | RM120,000.00 |

Note: The above example is for illustration purposes only and are subject to changes.

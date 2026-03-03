# Self-Billed e-Invoice

> **Source:** IRBM e-Invoice Specific Guideline v4.6, published 5 January 2026
> **Section Reference:** Section 8 (pages 63-75)

## 8.1 Overview

When a sale or transaction is concluded, an e-Invoice is issued by Supplier to recognise income of the Supplier (proof of income) and as a record for purchases made / spending by Buyer (proof of expense).

## 8.2 Self-Billing Circumstances

However, there are certain circumstances where another party (other than the Supplier) will be required to issue a self-billed e-Invoice.

## 8.3 Self-Billed Transaction Types

For e-Invoice purposes, Buyer shall issue self-billed e-Invoices for the following transactions:

### (a) Payment to agents, dealers, distributors, etc.

Refer to Section 9 of this e-Invoice Specific Guideline for further details.

### (b) Goods sold or services rendered by foreign suppliers

Refer to Section 10.4 of this e-Invoice Specific Guideline for further details.

### (c) Profit distribution (e.g., dividend distribution)

Refer to Section 11 of this e-Invoice Specific Guideline for further details.

### (d) Electronic commerce ("e-commerce") transactions

Refer to Section 14 of this e-Invoice Specific Guideline for further details.

### (e) Pay-out to all betting and gaming winners

Pay-outs to winners in relation to betting and gaming (i) in casino and (ii) from gaming machines (refer to Table 3.6 of this e-Invoice Specific Guideline) are exempted from self-billed e-Invoice until further notice.

### (f) Transactions with individuals (who are not conducting a business)

Applicable only if the other self-billed circumstances are not applicable.

### (g) Interest payment, except:

- i. Businesses (e.g., financial institutions, etc.) that charge interest to public at large (regardless of whether they are businesses or individuals);
- ii. Interest payment made by employee to employer;
- iii. Interest payment made by foreign payor to Malaysian taxpayers;
- iv. Interest payment to a related company (as defined in the Income Tax Act 1967) incorporated in Malaysia who provides centralised treasury services to its related companies (taxpayers are allowed to implement this requirement latest by 1 July 2025); and
- v. Late payment interest or charges imposed by Malaysian taxpayers.

**Note:** The Supplier is required to issue e-Invoice for exceptions mentioned above (i.e., these are NOT self-billed; the Supplier issues a regular e-Invoice).

### (h) Claim, compensation or benefit payments from the insurance business of an insurer

### (i) Payment in relation to capital reduction, share / capital / unit redemption, share buyback, return of capital or liquidation proceeds

Note that the Buyer is required to issue self-billed e-Invoice in accordance with the following timing of issuance:

| Condition | Timing of Issuance |
|-----------|-------------------|
| If there is a written agreement | If no approval is required from the government or state government, the date of issuance will be the date of the agreement. If approval is required from the government or state government, the date of issuance will be the date of such approval, or if the approval is conditional, the date of issuance will be the date in which the last condition is satisfied |
| If there is no written agreement | Date of completion |

---

## 8.4 Buyer Assumes Supplier Role

Where a Buyer is required to issue a self-billed e-Invoice, the Buyer will assume the role of the Supplier to be the issuer of e-Invoice and submits it to IRBM for validation. Upon validation, Buyer would be able to use the validated e-Invoice as a proof of expense for tax purposes. As such, the other party is no longer required to issue an e-Invoice where a self-billed e-Invoice has been issued for the particular transaction.

## 8.5 Sharing Obligation

As the Buyer is required to assume the role of Supplier and issue self-billed e-Invoice, the Buyer is obliged to share validated self-billed e-Invoice with the Supplier upon validation.

**Via MyInvois Portal:** The visual representation of the self-billed e-Invoice generated from the MyInvois Portal will include a QR code, which can be used to validate the existence and status of the e-Invoice via the MyInvois Portal.

**Via API:** In the event the Buyer shares the visual representation of the self-billed e-Invoice to the Supplier, the Buyer is required to ensure that the QR code is embedded accordingly prior to sharing it with the Supplier.

**Concession:** The IRBM acknowledges that there may be practical challenges in sharing the validated self-billed e-Invoice with the Supplier. Therefore, until further notice, the IRBM provides a concession allowing the Buyer to share either the validated self-billed e-Invoice or a visual representation of the validated self-billed e-Invoice with the Supplier.

## 8.6 Parties Involved (Table 8.1)

For the purposes of self-billed e-Invoice, the parties of the e-Invoice are as follows:

### Table 8.1 -- Parties involved in self-billed e-Invoice

| No | Transaction | Supplier | Buyer (assumes the role of Supplier to issue self-billed e-Invoice) |
|----|-----------|----------|------------------------------------------------------------------|
| 1 | Payment to agents, dealers, distributors, etc | Agents, dealers, distributors, etc. | Taxpayer that makes the payment |
| 2 | Goods sold or services rendered by foreign suppliers | Foreign Seller | Malaysian Purchaser |
| 3 | Profit distribution (e.g., dividend distribution) | Recipient of the distribution | Taxpayer that makes the distribution |
| 4 | e-Commerce | Merchant, service providers (e.g., driver, rider) | e-Commerce / Intermediary platform |
| 5 | Pay-out to all betting and gaming winners | Recipient of the pay-out | Licensed betting and gaming provider |
| 6 | Transactions with individuals who are not conducting a business | Individual not conducting a business | Person transacting with the individual not conducting a business |
| 7 | Interest payment | Recipient of interest payment | Taxpayer that makes the interest payment |
| 8 | Claim, compensation or benefit payments from the insurance business of an insurer | Policyholder / Beneficiary | Insurer |
| 9 | Payment in relation to capital reduction, share / capital / unit redemption, share buyback, return of capital or liquidation proceeds | Investor | Investee |

## 8.7 Concession for Individual Suppliers

In facilitating a more efficient e-Invoice issuance process as well as to ease the burden of individual Suppliers in providing TIN and identification number details, IRBM provides a concession to individual Suppliers. Please refer to Section 3.5.4 of this e-Invoice Specific Guideline for further details.

## 8.8 Individual Supplier TIN/ID Options (Table 8.2)

In the event the individual Supplier provides either TIN or MyKad / MyTentera identification number (instead of both), the Buyer should input the following details for self-billed e-Invoice purposes:

### Table 8.2 -- Details of TIN and identification number / passport number to be included by Buyer for issuance of self-billed e-Invoice to individual Supplier

| No | Option | Details field | Details to be included by Buyer in self-billed e-Invoice |
|----|--------|-------------|--------------------------------------------------------|
| 1 | Option 1 (for Malaysian and non-Malaysian individuals), where the individual Supplier only provides TIN | Supplier's TIN | Buyer to input the TIN as provided by individual Supplier |
| | | Supplier's Registration / Identification Number / Passport Number | Buyer to input "000000000000" in the e-Invoice |
| 2 | Option 2 (for Malaysian individuals), where the individual Supplier only provides MyKad / MyTentera identification number | Supplier's TIN | Buyer to input "EI00000000010" in the e-Invoice |
| | | Supplier's Registration / Identification Number / Passport Number | Buyer to input MyKad / MyTentera identification number provided by the individual Supplier |

## 8.9 Required Data Fields (Table 8.3)

The information required to be included in the self-billed e-Invoice are as per the required data fields outlined in Appendices 1 and 2 of the e-Invoice Guideline. The following details would assist the Buyer in issuing the self-billed e-Invoice:

### Table 8.3 -- Details required to be input by Buyer for issuance of self-billed e-Invoice

| No | Data Field | Details to be included by Buyer in a self-billed e-Invoice | Additional Remarks |
|----|-----------|----------------------------------------------------------|-------------------|
| 1 | Supplier's Name | Name of Supplier | For Business: Name of business. For Malaysian individuals: Full name as per MyKad / MyTentera. For non-Malaysian individuals: Full name as per passport / MyPR / MyKAS |
| 2 | Supplier's TIN | TIN of Supplier | **For Malaysian Businesses:** Buyer to input the Supplier's TIN and business registration number. **For Foreign Businesses:** Where available, Buyer to input foreign Supplier's business registration number and TIN. Where TIN is not available or not provided, Buyer to input "EI00000000030" for foreign supplier. Where business registration number is not available or not provided, Buyer to input "NA" |
| 3 | Supplier's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | **For Malaysian Individuals:** i. Option 1: TIN only; ii. Option 2: MyKad / MyTentera identification number only; iii. Option 3: Both TIN and MyKad / MyTentera identification number. **For non-Malaysian Individuals:** i. Option 1: TIN only; ii. Option 2: Both TIN and passport number / MyPR / MyKAS identification number. For clarity, (i) refers to the TIN assigned by IRBM. In the event that the non-Malaysian individual does not have a TIN, Buyer may use the general TIN (as listed in Appendix 1 of this e-Invoice Specific Guideline), along with the passport number / MyPR / MyKAS identification number of the said individual |
| 4 | Supplier's Address | Address of Supplier | Buyer to input the business address (for business) / residential address (for individual) of Supplier |
| 5 | Supplier's Contact Number | Telephone number of Supplier | Buyer to input the contact number of Supplier |
| 6 | Supplier's SST Registration Number | SST registration number of Supplier | Where applicable, Buyer to input Supplier's SST registration number. Where Supplier is not registered for SST, Buyer to input "NA" |
| 7 | Supplier's Malaysia Standard Industrial Classification (MSIC code) | MSIC code of Supplier (where applicable) | Where applicable, Buyer to input Supplier's MSIC code. Buyer to input "00000" if such information is not available or not provided |
| 8 | Supplier's Business Activity Description | Description of the Supplier's business activity | Where applicable, Buyer to input Supplier's Business Activity Description. Buyer to input "NA" if such information is not available or not provided |
| 9 | Classification | Classification of products or services | Buyer to input a 3-digit integer (e.g., "000" to "999"), in accordance with the catalogue set by IRBM |
| 10 | e-Invoice Code / Number | Document reference number used by Supplier for internal tracking purposes | Reference number of the invoice / bill / receipt issued by the Supplier (if applicable) |

---

## Worked Examples

### Example 11

Ahmad is a full-time employee of Syarikat ABC. On 1 November 2024, he decided to sell his gaming console to IT Computer Sdn Bhd.

As Ahmad is an individual who is not conducting a business, IT Computer Sdn Bhd is required to assume the role of Supplier and issue self-billed e-Invoice for the purchase of gaming console from Ahmad.

### Example 12

Saloma, a primary school teacher, has inherited a vacant land from her grandparents. Since then, she receives income from renting the vacant land to XYZ Enterprise. Note that Saloma does not provide maintenance or support services for the land rented to XYZ Enterprise.

As Saloma is an individual who is not conducting a business, XYZ Enterprise is required to assume the role of Supplier and issue a self-billed e-Invoice to Saloma.

### Example 13

Farhan is an employee of Perniagaan Nusa Kasih where he is generally responsible to arrange for client meetings.

On 29 May 2025, Farhan has purchased cupcakes from Mak Cik Rosa, who runs a small roadside stall nearby Perniagaan Nusa Kasih, as tea-time refreshment for a client meeting. Mak Cik Rosa has provided Farhan a handwritten receipt as she has yet to be mandated to issue e-Invoice.

Perniagaan Nusa Kasih is not required and not allowed to issue self-billed e-Invoice for the said expense and may continue to use the handwritten receipt provided by Mak Cik Rosa to substantiate for tax purposes.

Upon full implementation of e-Invoice, Mak Cik Rosa is required to issue e-Invoice for all of her sales (either individual or consolidated e-Invoice) and submit for IRBM's validation.

### Example 14

Best Mesra Sdn Bhd has rented a new office space which is owned by three (3) individuals, namely Kamal, Cheng and Sunita.

From Best Mesra Sdn Bhd's discussions with the landlords, Best Mesra Sdn Bhd understands that the landlords are individuals who do not conduct business.

As such, Best Mesra Sdn Bhd is required to assume the role of Supplier and issue separate self-billed e-Invoices to each individual property owners based on their agreed proportion.

### Example 15 (Interest Payment -- Financial Institution)

Adi has secured a mortgage loan from Bank Primaras, where he is subjected to a fixed annual interest rate of 3.75%. Adi will make an instalment payment to Bank Primaras on a monthly basis. This instalment is made up of two components: interest and principal.

In view that Adi is an individual making interest payment on loan to bank, Bank Primaras is required to issue e-Invoice to Adi for the instalment in relation to mortgage loan, in accordance with the exception provided under Section 8.3(g)(i) of this e-Invoice Specific Guideline.

Bank Primaras is required to issue the e-Invoice in XML / JSON format for the purposes of IRBM validation. Thereafter, Bank Primaras may generate a visual representation of the validated e-Invoice (in the form of statements / bills) for the purpose of sharing the e-Invoice with Adi.

### Example 16 (Interest Payment -- Non-Treasury Company)

Cee Sdn Bhd has obtained RM10 million loan for business purpose from its holding company, Beeny Sdn Bhd. Beeny Sdn Bhd charges an arm's length interest to Cee Sdn Bhd. Beeny Sdn Bhd is not an entity providing centralised treasury services to its group of companies.

In line with Section 8.3(g) of this e-Invoice Specific Guideline, as Beeny Sdn Bhd is not an entity providing centralised treasury services to its group, Cee Sdn Bhd is required to assume the role of Supplier and issue self-billed e-Invoice for the interest paid to Beeny Sdn Bhd.

### Example 17 (Interest Payment -- Treasury Company)

Same facts as in Example 16, except that now Cee Sdn Bhd has now obtained the loan from Yee Sdn Bhd, a related company that offers centralised treasury services to Beeny group of companies.

As Yee Sdn Bhd is a Malaysian company providing centralised treasury services to its group, Yee Sdn Bhd is required to issue an e-Invoice to Cee Sdn Bhd for the interest charged on the loan, in line with the exception provided under Section 8.3(g)(iv) of this e-Invoice Specific Guideline.

### Example 18 (Late Payment Charges)

Kayan Jaya Sdn Bhd, a timber manufacturing company, provides a 30-day credit term to its customers. In the event where the customer fails to make payment within this credit period, a late payment charge of three percent (3%) will be imposed on the outstanding amount.

In view that Kayan Jaya Sdn Bhd imposes late payment charges to its customers for payment received after the 30-day credit term period, Kayan Jaya Sdn Bhd is required to issue an e-Invoice to the buyer for the late interest payment charged, in accordance with the exception provided under Section 8.3(g)(v) of this e-Invoice Specific Guideline.

### Example 19 (Employee Interest Payment)

Kelip Karat Berhad, a department store, provides a low interest-bearing loan to its employees, as part of the company's employee benefits. An annual interest rate of three percent (3%) is charged on the outstanding loan balance.

Since this transaction involves interest payment from employees on staff loan provided by Kelip Karat Berhad, Kelip Karat Berhad is required to issue an e-Invoice for the interest received, in line with the exception provided under Section 8.3(g)(ii) of this e-Invoice Specific Guideline.

### Example 20 (Estate Administrator)

Mark serves as the estate administrator for John, who was a money lender. After John's death, Mark has been administering the estate of John as well as John's money lending business. Syarikat Deepak, one of John's customers, will make monthly instalment payment to Mark, which consists of interest and principal.

As Mark is only an estate administrator, Syarikat Deepak is required to issue self-billed e-Invoice on the interest paid to Mark, in accordance with Section 8.3(g) of this e-Invoice Specific Guideline.

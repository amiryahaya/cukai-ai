# Profit Distribution (e.g., Dividend Distribution)

> **Source:** IRBM e-Invoice Specific Guideline v4.6, published 5 January 2026
> **Section Reference:** Section 11 (pages 95-101)

## 11.1 Domestic Distribution

### 11.1.1 Current Practice

Currently, companies distributing profits to its shareholders issues dividend vouchers or dividend warrants to its shareholders. Taxpayers in other forms of legal entity (e.g., trusts, unit trusts, etc.) adopt similar practice.

### 11.1.2 Exemption for Section 108 ITA 1967 and Bursa-Listed Taxpayers

Upon implementation of e-Invoice in Malaysia, taxpayers that are not entitled to deduct tax under Section 108 of the Income Tax Act 1967 as well as taxpayers who are listed on Bursa Malaysia will be exempted from issuing self-billed e-Invoice on dividend distribution. Correspondingly, their shareholders are not required to issue an e-Invoice for proof of income. This exemption will be reviewed and updated from time to time.

### 11.1.3 Continuation of Existing Processes

In other words, taxpayers enjoying the exemption under Section 11.1.2 above can continue with their existing processes in relation to profit distributions (e.g., issuance of dividend vouchers or warrants).

### 11.1.4 Self-Billed e-Invoice Requirement for Others

However, taxpayers other than those mentioned in Section 11.1.2 are required to issue self-billed e-Invoice to document the expense. Similarly, the self-billed e-Invoice will serve as a proof of income for the Supplier (i.e., recipients of the profit distribution).

### 11.1.5 Roles of Parties

For the purpose of self-billed e-Invoice issuance, the roles of both parties would be as follows:

- **(a) Supplier:** Recipient of the distribution
- **(b) Buyer:** Taxpayer that makes the distribution

### 11.1.6 Steps for Issuance

Where a self-billed e-Invoice is required to be issued, the steps involved for issuance are as follows:

**Step 1:** When profit (e.g., dividend) is being paid or credited, the taxpayer that makes the distribution will issue a dividend voucher to the recipient.

**Step 2:** The taxpayer that makes the distribution is required to assume the role of Supplier and issue a self-billed e-Invoice to the recipient of the distribution.

**Step 3:** In issuing the self-billed e-Invoice, the taxpayer that makes the distribution will complete the required fields as outlined in Appendices 1 and 2 of the e-Invoice Guideline. The process of issuing a self-billed e-Invoice by the taxpayer that makes the distribution shall follow the detailed e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) of the e-Invoice Guideline.

### 11.1.7 Required Data Fields

The information required to be included in the self-billed e-Invoice are as per the required data fields outlined in Appendices 1 and 2 of the e-Invoice Guideline. The following details would assist the taxpayer that makes the distribution in issuing the self-billed e-Invoice:

### Table 11.1 -- Details required to be input by the taxpayer that makes the distribution (Buyer) for issuance of self-billed e-Invoice to recipient (Supplier)

| No | Data Field | Details to be included by taxpayer that makes the distribution in self-billed e-Invoice | Additional Remarks |
|----|-----------|----------------------------------------------------------------------------------------|-------------------|
| 1 | Supplier's Name | Name of Recipient | For business: Name of business. For Malaysian individuals: Full name as per MyKad / MyTentera. For non-Malaysian individuals: Full name as per passport / MyPR / MyKAS |
| 2 | Supplier's TIN | TIN of Recipient | **For Malaysian Businesses:** Taxpayer that makes the distribution to input Recipient's TIN and business registration number. Note that it is mandatory for Malaysian Businesses to provide TIN and business registration number. **For Foreign Businesses:** Taxpayer that makes the distribution to input Recipient's TIN and business registration number, where available |
| 3 | Supplier's Registration / Identification Number / Passport Number | Details of registration / identification number / passport number | Where TIN is not available or not provided, taxpayer that makes the distribution to input "EI00000000030" for Foreign Recipient. Where business registration number is not available or not provided, taxpayer that makes the distribution to input "NA" for Foreign Recipient. **For Malaysian individuals:** i. Option 1: TIN only; ii. Option 2: MyKad / MyTentera identification number only; iii. Option 3: Both TIN and MyKad / MyTentera identification number. **For non-Malaysian individuals:** i. Option 1: TIN only; ii. Option 2: Both TIN and passport number / MyPR / MyKAS identification number. For clarity, (i) refers to the TIN assigned by IRBM. In the event that the non-Malaysian individual does not have a TIN, Supplier may use the general TIN (as listed in Appendix 1 of this e-Invoice Specific Guideline), along with the passport number / MyPR / MyKAS identification number of the said individual |
| 4 | Supplier's Address | Address of Recipient | Taxpayer that makes the distribution to input business address (for business) / residential address (for individual) of the Recipient |
| 5 | Supplier's Contact Number | Telephone number of Recipient | Taxpayer that makes the distribution to input the contact number of Recipient |
| 6 | Supplier's SST Registration Number | SST registration number of Recipient | Where applicable, taxpayer that makes the distribution to input Recipient's SST registration number. Taxpayer that makes the distribution to input "NA" if such information is not applicable, not available or not provided |
| 7 | Classification | Classification of products or services | Taxpayer that makes the distribution to input a 3-digit integer (e.g., "000" to "999"), in accordance with the catalogue set by IRBM |
| 8 | e-Invoice Code / Number | Document reference number used by the taxpayer that makes the distribution for internal tracking purposes | Reference number of the dividend voucher issued by the taxpayer that makes the distribution |

## 11.2 Foreign Profits / Dividend

### 11.2.1 Requirement

For any foreign profits / dividend received in Malaysia, the recipient is required to issue an e-Invoice to document as a proof of income for tax purposes.

### 11.2.2 Roles of Parties

For the purposes of e-Invoice issuance, the roles of both parties would be as follows:

- **(a) Supplier:** Profit / Dividend Recipient
- **(b) Buyer:** Foreign Distributor

### 11.2.3 Issuance Process

The process of issuing an e-Invoice by the Profit / Dividend Recipient shall follow the detailed e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) of the e-Invoice Guideline.

### 11.2.4 Cross-Reference

Please refer to Section 12 of this e-Invoice Specific Guideline for more details on foreign income.

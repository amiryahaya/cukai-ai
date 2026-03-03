# Disbursement or Reimbursement

> **Source:** IRBM e-Invoice Specific Guideline v4.6, published 5 January 2026
> **Section Reference:** Section 5 (pages 53-58)

## 5.1 Reimbursements

Reimbursements refers to out-of-pocket expenses incurred by the payee in the course of rendering services or sale of goods to the payer (i.e., Buyer), which are subsequently reimbursed by the payer. Such expenses include the cost of airfare, travelling, accommodation, telephone and photocopying charges.

## 5.2 Disbursements

Disbursements are out-of-pocket expenses incurred by the payer (i.e., buyer) and paid to a third party (on behalf of the payer) by the payee in connection with services rendered or sale of goods by the payee to the payer.

## 5.3 Current Practice

Currently, Suppliers would include the reimbursement and disbursement in their invoices to the buyers.

## 5.4 Terminologies

The following terminologies have been adopted to ease the understanding of the scenario discussion in Section 5.5 and 5.6:

- **(a) 'Supplier 1'** represents the first supplier; and
- **(b) 'Supplier 2'** represents the third party / intermediary.

---

## 5.5 Scenario 1: Supplier 1 Issues e-Invoice to Buyer

### Flow

1. Supplier 1 issues an e-Invoice to Buyer for the goods sold or services rendered
2. Payment made on behalf of Buyer (from Supplier 2 to Supplier 1)

### 5.5.1

Supplier 1 issues an e-Invoice directly to Buyer for the goods sold or services rendered to Buyer. Subsequently, Supplier 2 made payment to Supplier 1 to settle the said e-Invoice issued to Buyer, in accordance with the arrangement agreed between Supplier 2 and Buyer.

### 5.5.2

Accordingly, Supplier 2 will issue an e-Invoice to Buyer for the goods sold or service rendered by Supplier 2.

### 5.5.3

As Supplier 1 has issued an e-Invoice to Buyer, the same should not be included in the e-Invoice issued by Supplier 2 to Buyer.

### 5.5.4 Steps for e-Invoice Issuance

The steps involved for the issuance of e-Invoice for the scenario above are as follows:

**Step 1:** Supplier 2 entered into an agreement with Buyer for supply of goods or provision of services. As part of the arrangement, Supplier 2 will make payment on behalf of Buyer to settle any expenses incurred during the contract period.

**Step 2:** Upon concluding a sale or transaction, Supplier 1 will issue an e-Invoice directly to the Buyer as per the required fields as outlined in Appendices 1 and 2 of e-Invoice Guideline and submit it to IRBM for validation. The process of issuing an e-Invoice is similar to the e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) of e-Invoice Guideline.

**Step 3:** Supplier 2 will make payment on behalf of Buyer to Supplier 1 to settle the outstanding amount. Supplier 1 will issue payment proof to Supplier 2 for the settlement.

**Step 4:** Supplier 2 will issue an e-Invoice to the Buyer for the goods supplied or services rendered by Supplier 2 to Buyer (the process of issuing e-Invoice is similar to Step 2 above). Supplier 2 should neither include the payment made on behalf of Buyer in Supplier 2's e-Invoice nor issue an additional e-Invoice for it. Supplier 2 provides payment proof to the Buyer to recover the payment made to Supplier 1 on behalf of the Buyer.

### Example 8

Perniagaan Adibah appointed an event planner to launch their latest product on 9 October 2024. On 1 October 2024, the event planner sourced for flowers from a florist for decoration. The florist has issued an e-Invoice directly to Perniagaan Adibah for the flowers supplied on 7 October 2024.

As agreed in the service contract, event planner will make payment on behalf of Perniagaan Adibah to settle any outstanding amount incurred and recover the same from Perniagaan Adibah at a later date. On 8 October 2024, the event planner paid RM4,000 to the florist on behalf of Perniagaan Adibah for the flowers purchased.

On 12 October 2024, the event planner issues an e-Invoice to Perniagaan Adibah for services rendered. The event planner should only include the service fee in the e-Invoice to Perniagaan Adibah, along with the other charges. However, the RM4,000 paid on behalf should not be included in the event planner's e-Invoice.

For the purposes of recovering the RM4,000 paid on behalf of Perniagaan Adibah to the florist, the event planner provides a copy of the payment proof to Perniagaan Adibah.

---

## 5.6 Scenario 2: Supplier 1 Issues e-Invoice to Supplier 2

### Flow

1. Supplier 1 issues an e-Invoice to Supplier 2 for the goods sold or services rendered
2. Payment for goods or services (from Supplier 2 to Supplier 1)

### 5.6.1

Supplier 1 issues an e-Invoice to Supplier 2 for the goods sold or services rendered intended for Buyer. Supplier 2 makes payment to Supplier 1, according to the arrangement agreed between Supplier 2 and Buyer.

### 5.6.2

Accordingly, Supplier 2 will issue a separate e-Invoice to Buyer to record the amount incurred on behalf of Buyer alongside with the goods sold or service rendered by Supplier 2, in which these will be presented as separate line items in the e-Invoice (i.e., one line for service fee charges and another line for disbursement / reimbursement).

### 5.6.3 Steps for e-Invoice Issuance

The steps involved for issuance of e-Invoice for the scenario above are as follows:

**Step 1:** Supplier 2 entered into an agreement with Buyer for supply of goods or provision of services. As part of the arrangement, Supplier 2 will make payment on behalf of Buyer to settle any expenses incurred during the contract period.

**Step 2:** Upon concluding a sale or transaction, Supplier 1 will issue an e-Invoice to Supplier 2 as per the required fields as outlined in Appendices 1 and 2 of e-Invoice Guideline and submit it to IRBM for validation. The process of issuing an e-Invoice is similar to the e-Invoice workflow as discussed in Section 2.3 (e-Invoice model via MyInvois Portal) and Section 2.4 (e-Invoice model via API) of e-Invoice Guideline.

**Step 3:** Supplier 2 will make payment to Supplier 1. Supplier 1 will issue payment proof to Supplier 2 for the settlement.

**Step 4:** Supplier 2 will issue an e-Invoice to the Buyer (similar as per Step 2 above) to record the amount incurred on behalf of Buyer (e.g., disbursement / reimbursement) alongside with the goods sold or service rendered by Supplier 2, which will be presented as separate line items in the e-Invoice.

### Example 9

DEF Company Sdn Bhd (DEF) is a subsidiary of ABC Company Sdn Bhd (ABC). On 1 September 2024, HR Hiring Sdn Bhd has provided recruitment services to DEF amounting to RM10,000 and an e-Invoice has been issued by HR Hiring Sdn Bhd to DEF.

As DEF is tied on cashflow, ABC has paid, on behalf of DEF, RM10,000 to HR Hiring Sdn Bhd and records an amount owing from DEF in its accounting books. Subsequently, DEF has repaid the amount owing to ABC (i.e., RM10,000) on 31 December 2024.

There is no requirement for an e-Invoice to be issued by:
- (a) HR Hiring Sdn Bhd to ABC; and
- (b) ABC to DEF,

as there is no sale or transaction being concluded between the said parties.

In any event if ABC charges certain intercompany fee to DEF for payment made on behalf arrangement, an e-Invoice is required to be issued by ABC to DEF for proof of income (for ABC) and proof of expense (for DEF).

### Example 10

Same facts as in Example 8, except that now the event planner has incurred RM30,000 to rent a hotel banquet hall for the product launch event. An e-Invoice has been issued by the hotel to the event planner.

The event planner will issue an e-Invoice to charge Perniagaan Adibah for the service provided as well as to recover the rental of hotel banquet hall. Separate line items will be presented in the e-Invoice issued by the event planner for the service fee and hotel banquet hall rental.

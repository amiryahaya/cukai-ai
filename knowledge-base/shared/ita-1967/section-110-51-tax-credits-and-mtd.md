# Sections 110, 51, 107A, 109, 132-133 -- Tax Credits, Withholding Tax, and MTD

> Authority: Synthesized (cross-referenced against primary LHDN sources)
> Sources: personal-tax/public-rulings/pr-03-2023-income-tax-computation.md, personal-tax/filing/nota-penerangan-be2024-part1-income.md, business-tax/filing/explanatory-notes-b2024-part3-computation.md, personal-tax/filing/faq-individual.md, personal-tax/rates-schedules/rebates.md
> Date synthesized: 2026-03-02

---

## Overview

This file covers the ITA 1967 provisions that deal with tax credits, withholding tax, and the Monthly Tax Deduction (MTD/PCB) mechanism. These provisions operate at the final stage of the tax computation chain -- after chargeable income has been determined, tax rates applied, and rebates deducted. Tax credits and MTD are set off against the remaining tax to determine the final balance payable or refundable.

**Final computation chain:**
```
Chargeable Income (from Sections 45-49)
  Apply progressive tax rates (Schedule 1) = TAX CHARGED
  Less: Tax rebates (Section 6A -- self/spouse RM400 each if <=RM35,000) = TAX AFTER REBATES
  Less: Zakat / fitrah rebate (Section 6A(3)) = TAX AFTER ZAKAT
  Less: Tax credits (Section 110) = NET TAX
  Less: MTD / PCB already deducted (Section 51) = TAX PAYABLE or REFUND
```

---

## Section 51 -- Monthly Tax Deduction (MTD / PCB)

### How MTD Works

The Monthly Tax Deduction (known as PCB -- Potongan Cukai Bulanan -- in Bahasa Malaysia) is the system by which employers deduct estimated income tax from employees' monthly salary and remit it to LHDN.

**Key mechanism:**
- Employers calculate the monthly deduction amount based on the employee's salary, reliefs claimed, and the LHDN-published MTD computation tables
- The deducted amount is remitted to LHDN by the employer each month
- At year-end, the total MTD deducted during the year is credited against the employee's final tax liability
- **If total MTD exceeds final tax:** the employee receives a refund from LHDN
- **If total MTD is less than final tax:** the employee must pay the balance to LHDN by the filing deadline

### MTD as Final Tax (From YA 2014)

Beginning YA 2014, if the MTD amount accurately reflects the individual's actual final tax liability, the employee is **not required to file an income tax return form** (ITRF). This is known as "MTD as Final Tax."

**Qualifying conditions** (all must be met):
1. The employee has only **one source of employment income** (including BIK and VOLA)
2. MTD has been correctly deducted according to the prescribed rules, or is zero if below the deductible threshold
3. The employee has served the **same employer for the full 12 months** of the calendar year
4. The employer has **not borne the employee's tax**
5. The employee has **not elected joint or combined assessment** with their spouse

**Important caveat:** Even when MTD is treated as final tax, it is still recommended for the employee to file a return. Filing allows the employee to claim additional reliefs not reflected in the MTD calculation, potentially resulting in a refund.

### MTD in the e-BE Computation

In Form e-BE, MTD appears at field B22 (Payments Already Made). The total MTD deducted by all employers during the year is entered here and set off against the tax payable amount at B20. The result at B23 is the balance payable (if positive) or overpaid (if negative, meaning a refund is due).

---

## Section 107A -- Advance Tax Payment (Instalment Payments)

Section 107A governs instalment tax payments for individuals and companies with business income. This is primarily relevant to Form B (e-B) filers and companies.

### For Individuals with Business Income (Form B)

- LHDN issues a **CP500 notice** requiring the taxpayer to make bimonthly instalment payments of estimated tax
- The instalment amount is based on the previous year's tax liability or LHDN's estimate
- Instalments are typically payable in 6 bimonthly payments starting in March each year
- The total instalments paid during the year are credited against the final tax liability at Form B field B33

### Amending CP500

- A taxpayer may apply to revise the instalment amount by submitting **Form CP502** by 30 June of the relevant year
- The application must be supported by revised income estimates and submitted to the LHDN office handling the tax file

---

## Section 109 -- Withholding Tax on Payments to Non-Residents

Section 109 imposes a withholding tax obligation on Malaysian payers who make certain payments to non-residents.

### Key Withholding Tax Rates

| Payment Type | Rate | ITA Section |
|-------------|------|-------------|
| Interest paid to non-resident | 15% | 109 |
| Royalty paid to non-resident | 10% | 109 |
| Technical or management service fees | 10% | 109B |
| Contract payments for services | 10% + 3% | 107A |
| Rental of movable property | 10% | 109 |
| Public entertainer fees | 15% | 109A |

**Mechanism:** The Malaysian payer must deduct the withholding tax from the gross payment and remit it to LHDN within one month after the payment is made. The non-resident recipient receives the net amount.

**Relevance to individual taxpayers:** Most individual Form BE filers will not encounter withholding tax obligations. However, individuals with rental income from non-resident tenants, or those paying royalties to non-residents, may have Section 109 obligations. Form B filers with business dealings involving non-resident service providers are more commonly affected.

---

## Section 110 -- Tax Credits Set-Off Against Tax Charged

Section 110 provides the mechanism for crediting various tax amounts that have already been deducted or paid against the taxpayer's final tax liability.

### Section 110(1) -- Tax Deducted at Source

When withholding tax has been deducted from income payments received by a resident individual (such as interest or royalties), the amount deducted can be credited against the individual's final tax liability.

**In Form e-BE:** This appears at field B18 (Section 110 Tax Deduction -- Others). The taxpayer uses Working Sheet HK-6 to compute the Section 110 credit. This covers withholding tax on interest, royalties, Section 4A income, and trust income.

**Important:** Section 110(1) credits do NOT include MTD/PCB (which is dealt with separately under Section 51) or instalment payments under Section 107A (which appear as "payments already made").

### Section 110(2) -- Foreign Tax Credit

Where a resident individual has been taxed on the same income in both Malaysia and a foreign country under a **Double Taxation Agreement (DTA)**, the foreign tax paid may be credited against Malaysian tax. This prevents the same income from being taxed twice.

**Computation:** The credit is the lower of:
- The actual foreign tax paid on the income, or
- The Malaysian tax attributable to that foreign income

**In Form e-BE:** This appears at field B19 (Double Tax Relief). Working Sheets HK-8 (for DTA countries under Section 132) and HK-9 (for non-DTA countries under Section 133) are used to compute the relief.

### Section 108 -- Dividend Tax Credits (Historical)

Section 108 relates to dividend tax credits under the imputation system. This system applied to dividends paid **before 1 January 2014**. Under the imputation system, companies that paid corporate tax could pass on tax credits to shareholders via franked dividends. The shareholder would then credit the imputed tax against their personal tax liability.

**Current relevance:** Since Malaysia transitioned to the single-tier dividend system from 1 January 2014, most dividends received by individual taxpayers are now tax-exempt and do not carry imputation credits. Section 108 credits are only relevant for legacy dividends paid under the old system.

---

## Sections 132-133 -- Double Taxation Agreements

### Section 132 -- Relief Under Bilateral DTAs

Malaysia has Double Taxation Agreements with numerous countries. When a resident individual earns income that has been taxed in both Malaysia and a DTA partner country, Section 132 provides relief by allowing the individual to credit the foreign tax paid against their Malaysian tax liability.

**How to claim:** Use Working Sheet HK-8 in the Form BE/B guidebook. The credit amount is entered at field B19 of the return form.

**Cap:** The total double tax relief (Section 132 + Section 133 combined) cannot exceed the tax charged after rebates (field B17).

### Section 133 -- Unilateral Relief for Non-DTA Countries

Even when there is no DTA between Malaysia and the country where income was taxed, Section 133 provides unilateral relief. The Malaysian resident can still claim a credit for the foreign tax paid, subject to the same computation principles as Section 132.

**How to claim:** Use Working Sheet HK-9 in the Form BE/B guidebook.

---

## Complete Computation Chain: Tax Charged to Tax Payable

This chain shows where each section operates in the final stages of the tax computation:

```
CHARGEABLE INCOME
    |
    v
Apply Schedule 1 progressive rates (0%-30%)
    = TAX CHARGED (B14/B15 in Form BE; B25/B26 in Form B)
    |
    v
Less: Tax rebates -- Section 6A
    - Self rebate: RM400 (if chargeable income <= RM35,000)
    - Spouse rebate: RM400 (if applicable)
    - Departure levy rebate (max 2 Umrah trips)
    = TAX AFTER INDIVIDUAL REBATES
    |
    v
Less: Zakat/fitrah rebate -- Section 6A(3)
    - Actual zakat paid (capped at remaining tax charged)
    - Zakat is a REBATE (reduces tax ringgit-for-ringgit), not a deduction
    = TAX AFTER ALL REBATES (B17 in Form BE; B28 in Form B)
    |
    v
Less: Section 110 tax credits (B18 in Form BE; B29 in Form B)
    - Tax deducted at source on interest/royalties
    |
    v
Less: DTA relief -- Sections 132/133 (B19 in Form BE; B30 in Form B)
    - Foreign tax credit
    = TAX PAYABLE (B20 in Form BE; B31 in Form B)
    |
    v
Less: Payments already made (B22 in Form BE; B33 in Form B)
    - MTD/PCB (Section 51)
    - CP500 instalments (Section 107A) -- Form B only
    - Section 107D deductions (2% on agent/dealer payments)
    = BALANCE PAYABLE or REFUND (B23 in Form BE; B34 in Form B)
```

---

## Worked Example: Final Computation for e-BE Filer

```
Chargeable income:                              RM 85,000

Tax computation (Schedule 1):
  First RM5,000              @ 0%    =   RM     0
  Next  RM15,000             @ 1%    =   RM   150
  Next  RM15,000             @ 3%    =   RM   450
  Next  RM15,000             @ 6%    =   RM   900
  Next  RM20,000             @ 11%   =   RM 2,200
  Next  RM15,000             @ 19%   =   RM 2,850
                                         ---------
Tax charged:                              RM 6,550

Less: Self rebate (chargeable income > RM35,000):    RM     0
Less: Zakat paid during the year:                    (RM 1,200)
                                                     ---------
Tax after rebates:                                    RM 5,350

Less: Section 110 (withholding on interest):         (RM   150)
Less: Section 132 DTA relief:                        (RM     0)
                                                     ---------
Tax payable:                                          RM 5,200

Less: MTD deducted by employer:                      (RM 5,000)
                                                     ---------
Balance payable to LHDN:                              RM   200
```

---

## RAG-Critical Points

1. **Zakat is a rebate, not a deduction:** This is the most commonly confused concept. Zakat reduces tax payable ringgit-for-ringgit (like a direct credit), but cannot create a negative tax amount. It does NOT reduce chargeable income. Donations to approved charities are deductions (under Section 44), which reduce aggregate income.
2. **MTD may satisfy filing obligation:** From YA 2014, employees whose MTD accurately reflects their final tax need not file a return. However, filing is strongly recommended to claim additional reliefs and potentially obtain a refund.
3. **Section 110 is NOT MTD:** Section 110 covers withholding tax on investment income (interest, royalties, trust distributions). MTD/PCB is governed by Section 51 and appears separately in the computation.
4. **DTA relief is capped:** The combined Section 132 + Section 133 relief cannot exceed the tax charged after all rebates. Excess foreign tax credits are generally not refundable.
5. **CP500 instalments are for business income earners:** Form BE filers with only employment income will not have CP500 instalments. They rely solely on MTD for prepayment of tax.
6. **Refund timeline:** If the return is filed by the deadline, refunds are processed within 30 working days (e-Filing) or 90 working days (manual filing).

**Cross-references:**
- `personal-tax/public-rulings/pr-03-2023-income-tax-computation.md` -- complete worked examples of the tax computation chain from chargeable income to tax payable
- `personal-tax/filing/nota-penerangan-be2024-part1-income.md` -- fields B14-B23 mapping tax computation to Form BE fields
- `business-tax/filing/explanatory-notes-b2024-part3-computation.md` -- fields B25-B34 mapping for Form B, including CP500 and business-specific credits
- `personal-tax/rates-schedules/rebates.md` -- details on RM400 self/spouse rebate, zakat rebate, and departure levy rebate
- `personal-tax/filing/faq-individual.md` -- Q27-Q31 on zakat, MTD as final tax, and Section 132/133 relief

# Explanatory Notes B 2024 — Part 3: Tax Computation & Working Sheets

> Source: https://www.hasil.gov.my/media/eaglbe10/explanatory_notes_b2024_2.pdf
> Authority: Primary (LHDN official explanatory notes for Form B YA 2024)
> Last fetched: 2026-03-02
> Pages: Appendices and computation sections

## Business Income Computation Flow

The computation of statutory business income for Form B follows this chain:

```
Gross Business Income (sales, services, professional fees)
  MINUS
Allowable Deductions (Section 33 — wholly and exclusively incurred)
  EQUALS
Adjusted Income
  MINUS
Capital Allowances (Schedule 3 — IA + AA for business assets)
  EQUALS
Statutory Business Income (enters B1 of Form B)
```

### Working Sheet HK-1: Business Income Computation

| Step | Item | Description |
|------|------|-------------|
| J1 | Gross business income | Sales, services rendered, professional fees |
| J2 | Less: Allowable expenses | Section 33 deductions wholly/exclusively for business |
| J3 | Adjusted income | J1 minus J2 |
| J4 | Less: Capital allowances | From HK-1.2 (IA + AA, limited to adjusted income) |
| J5 | **Statutory business income** | J3 minus J4 → enters B1 |

### Working Sheet HK-1B: Partnership Income

| Step | Item | Description |
|------|------|-------------|
| E | Share of partnership profit | Individual's share of statutory partnership income |
| G | Share of partnership loss | Individual's share of partnership loss |

### Working Sheet HK-1.2 / HK-1.2A: Capital Allowance Computation

| Step | Item |
|------|------|
| Cost of asset | Original qualifying plant expenditure |
| Less: Initial Allowance (IA) | 20% of cost (year of purchase) |
| Residual expenditure | Cost minus cumulative IA and AA |
| Annual Allowance (AA) | Prescribed rate on cost (see Schedule 3 rates) |
| Balancing allowance | On disposal: if proceeds < residual expenditure |
| Balancing charge | On disposal: if proceeds > residual expenditure (limited to total allowances given) |

## Aggregate Income to Chargeable Income

```
B1   Statutory income from businesses            ___________
B2   Statutory income from partnerships           ___________
B3   Business/partnership income from abroad      ___________
B4   = Total business/partnership income          ___________
B5   Less: Business losses brought forward        (__________)
B6   = Net business income                        ___________
B7   Employment income                            ___________
B8   Rental income                                ___________
B9   Interest, discounts, royalties               ___________
     Other income (pensions, annuities, etc.)     ___________
B10  Foreign source income received in Malaysia   ___________
B11  = AGGREGATE INCOME                           ___________
B12  Less: Approved investment incentive          (__________)
B13  = Balance after investment                   ___________
B14  Less: Current year business losses           (__________)
B15  = Balance after current losses               ___________
B16  Less: Other deductions (prospecting)         (__________)
B17  Less: Approved donations/gifts               (__________)
B18  Less: Insurance/takaful deduction            (__________)
B19  Less: Taxable pioneer income (exempt)        (__________)
B20  = TOTAL INCOME                               ___________
B23  Less: Total relief (Part H)                  (__________)
B24  = CHARGEABLE INCOME                          ___________
```

## Tax Computation

```
B25a  Tax on first [bracket]           ___________
B25b  Tax on balance at [rate]%        ___________
B26   = TOTAL INCOME TAX               ___________
B27   Less: Total rebate               (__________)
B28   = TAX CHARGED                    ___________
B29   Less: Section 110 tax deduction  (__________)
B30   Less: Section 132/133 relief     (__________)
B31   = TAX PAYABLE                    ___________
B33   Less: Payments made (MTD+CP500)  (__________)
B34   = BALANCE OF TAX PAYABLE/(REPAYABLE) _______
```

## Tax Schedule — Year of Assessment 2024

| Chargeable Income (RM) | Tax on Column 1 (RM) | Rate on Excess (%) |
|------------------------|---------------------|-------------------|
| 0 – 5,000 | 0 | 0 |
| 5,001 – 20,000 | 0 | 1 |
| 20,001 – 35,000 | 150 | 3 |
| 35,001 – 50,000 | 600 | 6 |
| 50,001 – 70,000 | 1,500 | 11 |
| 70,001 – 100,000 | 3,700 | 19 |
| 100,001 – 400,000 | 9,400 | 25 |
| 400,001 – 600,000 | 84,400 | 26 |
| 600,001 – 2,000,000 | 136,400 | 28 |
| Exceeding 2,000,000 | 528,400 | 30 |

> **Note:** This is the same tax schedule for Form BE filers. Sole proprietors and partnerships are taxed at individual rates, NOT corporate rates.

## Key Working Sheets Summary

| Working Sheet | Purpose | Relevant Form B Item |
|---------------|---------|---------------------|
| HK-1 | Business income computation | B1 |
| HK-1B | Partnership income | B2 |
| HK-1.2 / HK-1.2A | Capital allowance computation | B1 (deducted from adjusted income) |
| HK-1.3 | Business losses brought forward | B5 |
| HK-1E | Pioneer income | B19 |
| HK-2 | Employment income | B7 |
| HK-2.2–2.7 | Employment sub-items (BIK, VOLA, etc.) | B7 sub-items |
| HK-5 | Royalty income | B9 |
| HK-6 | Section 110 tax deduction | B29 |
| HK-8 / HK-9 | Foreign tax credit (S.132/133) | B30 |
| HK-10 | Self-instalment / CP500 | B33 |

## Worked Example: Sole Proprietor with Employment Income

Mr. Ahmad (YA 2024):
- Business income (adjusted): RM80,000
- Capital allowance claimed: RM12,000
- Employment income: RM48,000
- EPF contributions: RM5,760
- No losses carried forward

**Computation:**
```
B1  Statutory business income: 80,000 - 12,000 = 68,000
B7  Employment income:                            48,000
B11 Aggregate income:                            116,000
B20 Total income (no deductions):                116,000
B23 Less: Reliefs (H1 individual RM9,000 +
    H14 EPF RM5,760 = RM14,760):                (14,760)
B24 Chargeable income:                           101,240

Tax computation:
  Tax on first RM100,000:                          9,400
  Tax on balance RM1,240 @ 25%:                      310
  Total income tax:                                9,710
  Less: Rebate (chargeable income >RM35,000):          0
  Tax charged:                                     9,710
```

## RAG Notes

- The computation flow is the **key differentiator** between Form B and Form BE
- Form B adds: B1 (business income), B2 (partnership income), B3 (foreign business income), B5 (losses brought forward), B14 (current year losses), B19 (pioneer income)
- Capital allowances are deducted at the **business income level** (within HK-1), not from aggregate income
- Business losses can offset ALL other income in the current year (B14), but carry-forward losses (B5) can only offset business income
- Tax rates for sole proprietors are **individual progressive rates** (0%–30%), not corporate rates

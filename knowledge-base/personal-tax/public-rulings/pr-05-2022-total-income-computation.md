# Public Ruling No. 5/2022 — Taxation of a Resident Individual Part II: Computation of Total Income and Chargeable Income

> Source: https://www.hasil.gov.my/media/qwfbqhog/pr-5_2022.pdf
> Authority: Primary (LHDN Public Ruling)
> Last fetched: 2026-03-02
> Date issued: 9 December 2022
> Replaces: PR No. 5/2018 (issued 13 September 2018)
> Pages: 45 (includes 15 worked examples)

---

## Scope

This Public Ruling explains the **step-by-step computation chain** from gross income to chargeable income for a resident individual who derives income from employment, business, and other sources. It is the foundational ruling for understanding how income is computed for e-BE filing purposes.

---

## Key Legal Provisions

- **Section 5** — Scope of charge (chargeable income definition)
- **Section 7** — Residence status of individuals
- **Section 21-21B** — Basis period
- **Section 22-24** — Gross income from various sources
- **Section 33** — Adjusted income (allowable expenses)
- **Section 42** — Statutory income
- **Section 43** — Aggregate income
- **Section 44** — Total income (after deductions for gifts/contributions)
- **Section 45-49** — Personal reliefs (deducted to arrive at chargeable income)

---

## The Computation Chain

This is the core income computation chain that the RAG system must understand:

```
Step 1: Determine GROSS INCOME (per source)
         |
Step 2: Deduct allowable expenses → ADJUSTED INCOME (or adjusted loss)
         |
Step 3: Add back capital allowances absorbed → STATUTORY INCOME (per source)
         |
Step 4: Sum all statutory income sources → AGGREGATE INCOME
         |
Step 5: Deduct gifts/contributions (Section 44) → TOTAL INCOME
         |
Step 6: Deduct personal reliefs (Sections 45-49) → CHARGEABLE INCOME
```

---

## Step-by-Step Explanation

### Step 1: Gross Income (Section 22-24)

Income is classified by source under Section 4:
- **Section 4(a)** — Business income
- **Section 4(b)** — Employment income (most common for e-BE filers)
- **Section 4(c)** — Dividends, interest, discounts
- **Section 4(d)** — Rents, royalties, premiums
- **Section 4(e)** — Pensions, annuities
- **Section 4(f)** — Other income (gains or profits not falling under above)

For employment income (Section 4(b)), gross income includes:
- Salary, wages, leave pay, fees, commissions, bonuses
- Gratuities (unless exempt)
- Perquisites (see PR 5/2019)
- Benefits-in-kind (see PR 11/2019)
- Value of living accommodation (VOLA)
- Tax borne by employer
- Compensation for loss of employment

### Step 2: Adjusted Income / Adjusted Loss (Section 33)

- Adjusted income = Gross income minus allowable expenses
- For employment income: limited deductions (e.g., subscriptions to professional bodies)
- For business income: all revenue expenses wholly and exclusively incurred in production of income
- **Adjusted loss** arises when allowable expenses exceed gross income for a business source

### Step 3: Statutory Income (Section 42)

- Statutory income = Adjusted income (for non-business sources, this is the same as adjusted income)
- For business sources: adjusted income minus capital allowances absorbed
- Statutory income cannot be less than zero (capital allowances can only reduce business income to nil)

### Step 4: Aggregate Income (Section 43)

```
Aggregate Income = Sum of all statutory income from all sources
                   MINUS current year business adjusted losses
                   MINUS brought forward business losses (subject to 10-year limit)
```

**Key rule on business losses (effective YA 2019):**
- Unabsorbed business losses can only be carried forward for **10 consecutive years of assessment**
- After 10 years, any remaining unabsorbed loss expires
- This replaced the previous unlimited carry-forward rule

**For e-BE filers (non-business individuals):** Aggregate income is typically just the total of all statutory income from employment and other sources, since there are no business losses to offset.

### Step 5: Total Income (Section 44)

```
Total Income = Aggregate Income
               MINUS deductions for gifts/contributions (see PR 7/2025)
```

### Step 6: Chargeable Income (Sections 45-49)

```
Chargeable Income = Total Income
                    MINUS personal reliefs (self, spouse, children, medical, education, lifestyle, etc.)
```

Chargeable income cannot be less than zero.

---

## Basis Period (Sections 21-21B)

- For individuals, the basis period for a year of assessment is the **calendar year** (1 January to 31 December)
- YA 2024 = basis period 1 January 2024 to 31 December 2024
- Employment income is assessed based on when it is **received** or **receivable**

---

## Taxation of Husband and Wife

- From YA 2001: separate assessment is the default
- Each spouse files their own return and is assessed independently
- Joint assessment can be elected: wife's income is aggregated with husband's (or vice versa), and the combined income is assessed under one spouse
- Election must be made annually

**Options:**
1. **Separate assessment** — Each files own return with own reliefs
2. **Joint assessment under husband** — Wife's income added to husband's; combined reliefs claimed
3. **Joint assessment under wife** — Husband's income added to wife's; combined reliefs claimed

---

## Worked Example: Employment Income Individual (e-BE Filer)

```
Employment income (gross salary, bonus, perquisites)    RM 150,000
Less: Allowable deductions (professional subscriptions)  RM   (500)
                                                        ----------
Adjusted income / Statutory income                      RM 149,500

Rental income (statutory income)                        RM  12,000
Interest income (exempt under specific orders)          RM       0
                                                        ----------
Aggregate income                                        RM 161,500

Less: Gift to approved charity (max 10% of RM161,500)   RM (10,000)
Less: Gift to Government                                RM  (5,000)
                                                        ----------
Total income                                            RM 146,500

Less: Personal reliefs
  - Self                                                RM  (9,000)
  - Spouse                                              RM  (4,000)
  - Medical (parents)                                   RM  (3,000)
  - Lifestyle relief                                    RM  (2,500)
  - EPF/SOCSO                                           RM  (4,000)
  - Life insurance                                      RM  (3,000)
  - Education (self)                                    RM  (2,000)
                                                        ----------
Chargeable income                                       RM 121,000
```

---

## RAG-Critical Points for e-BE Filing

1. **e-BE is for non-business individuals** — Form e-BE is for resident individuals who do NOT carry on business. Their primary income source is Section 4(b) employment income.
2. **Computation chain is sequential** — Each step feeds into the next. The system must follow: gross income -> adjusted income -> statutory income -> aggregate income -> total income -> chargeable income.
3. **Employment deductions are limited** — Unlike business income, employment income has very few allowable deductions (mainly professional body subscriptions).
4. **10-year loss carry-forward** — Only relevant for individuals who also have business income (Form e-B, not e-BE).
5. **Personal reliefs are the final step** — Reliefs are deducted from total income (not aggregate income) to arrive at chargeable income.
6. **Separate vs. joint assessment** — The system should ask users about their assessment preference as it affects relief claims.

---

## Related Rulings

- PR No. 7/2025 — Gifts/Contributions and Allowable Deductions (Step 5 detail)
- PR No. 3/2023 — Computation of Income Tax and Tax Payable (what happens after chargeable income is determined)
- PR No. 11/2017 — Residence Status of Individuals (gates whether this computation applies)
- PR No. 5/2019 — Perquisites from Employment (affects Step 1 gross income)

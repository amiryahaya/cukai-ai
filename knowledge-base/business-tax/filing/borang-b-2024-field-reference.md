# Borang B 2024 — Form B Field Reference

> Source: Explanatory Notes B 2024 (https://www.hasil.gov.my/media/eaglbe10/explanatory_notes_b2024_2.pdf)
> Authority: Primary (LHDN official — Form B CP4A Pin. 2024)
> Last fetched: 2026-03-02

## Form Structure

Form B (e-B) has **7 parts** compared to Form BE's 5 parts:

| Part | Title | Business-Specific? |
|------|-------|-------------------|
| **Basic** | Basic Particulars (1–5) | No |
| **A** | Particulars of Individual (A1–A7) | No |
| **B** | Computation of Income Tax (B1–B34) | **B1–B5, B19 are business-specific** |
| **C** | Particulars of Husband/Wife (C1–C4) | No |
| **D** | Other Particulars (D1–D12b) | **D6a–D6b (e-Commerce) is business-specific** |
| **E** | Statutory Income for Business/Partnership Outside Malaysia | **Yes — entirely business-specific** |
| **F** | Other Statutory Income Outside Malaysia | No |
| **G** | Donations/Gifts/Contributions (G1–G8) | No |
| **H** | Relief (H1–H22) | No |

## Complete Field Reference

### Basic Particulars
| Field | Description |
|-------|-------------|
| 1–4 | Name, TIN, IC/Passport |
| 5 | Last passport no. registered with LHDNM |

### Part A: Individual Particulars
| Field | Description | Values |
|-------|-------------|--------|
| A1 | Citizen | 'MYS' or country code |
| A2 | Gender | 1=Male, 2=Female |
| A3 | Date of birth | dd/mm/yyyy |
| A4 | Status | 1=Single, 2=Married, 3=Widow/er/Divorcee, 4=Deceased |
| A5 | Date of marriage/divorce/demise | dd/mm/yyyy |
| A6 | Record-keeping compliance | 1=Compliant, 2=Non-compliant |
| A7 | Type of assessment | 1–5 (see Part 1 for details) |

### Part B: Income Tax Computation

#### Business Income Section (B1–B6) — FORM B SPECIFIC

| Field | Description | Source |
|-------|-------------|--------|
| **B1** | **Statutory income from businesses in Malaysia** | WS HK-1 (J5) |
| **B1a** | **Number of businesses** | Count |
| **B2** | **Statutory income from partnerships in Malaysia** | WS HK-1B (E/G) |
| **B2a** | **Number of partnerships** | Count |
| **B3** | **Aggregate statutory income from business/partnership outside Malaysia received in Malaysia** | Part E |
| B4 | Total (B1 + B2 + B3) | Sum |
| **B5** | **Business losses brought forward** | WS HK-1.3 (max = B4) |
| B6 | B4 minus B5 | Net business income |

#### Other Income Section (B7–B11) — Shared with Form BE

| Field | Description | Source |
|-------|-------------|--------|
| B7 | Employment income | WS HK-2 |
| B7a | Number of employments | Count |
| B8 | Rental income | — |
| B9 | Interest, discounts, royalties | WS HK-5 |
| B10 | Other statutory income from outside Malaysia received in Malaysia | Part F |
| B11 | Aggregate income (B6 + B7 + B8 + B9 + B10) | Sum |

#### Deductions Section (B12–B20)

| Field | Description | Notes |
|-------|-------------|-------|
| B12 | Angel investor tax incentive | Max 50% of investment, RM50,000, 10% of B11 |
| B13 | B11 minus B12 | — |
| **B14** | **Current year business losses** | Deductible from aggregate income |
| B15 | B13 minus B14 | — |
| B16 | Other deductions (prospecting expenditure) | Schedule 4 |
| B17 | Approved donations/gifts/contributions | From G8 |
| B18 | Life insurance deduction (business source) | — |
| **B19** | **Taxable pioneer income (exempt)** | WS HK-1E |
| B20 | Total income | — |

#### Joint Assessment (B21–B22)

| Field | Description |
|-------|-------------|
| B21 | Total income transferred from spouse | Only for joint assessment |
| B22 | B20 + B21 | — |

#### Tax Computation (B23–B34)

| Field | Description |
|-------|-------------|
| B23 | Total relief (from H22) |
| B24 | Chargeable income (B20–B23 or B22–B23) |
| B25a | Tax on first [bracket] |
| B25b | Tax on balance at marginal rate |
| B26 | Total income tax (B25a + B25b) |
| B27 | Total rebate (self RM400 + spouse RM400 + zakat + departure levy) |
| B28 | Tax charged (B26 – B27) |
| B29 | Section 110 tax deduction (others) |
| B30 | Section 132/133 tax relief |
| B31 | Tax payable (B28 – B29 – B30) |
| B32 | Tax repayable |
| B33 | Payments (MTD + S.107D + CP500) |
| B34 | Balance of tax payable / (tax paid in excess) |

### Part D: Other Particulars (D1–D12b)
| Field | Description |
|-------|-------------|
| D1 | Telephone no. |
| D2 | E-mail (mandatory for e-Filing) |
| D3 | Employer's TIN |
| D4 | Tax borne by employer (1=Yes, 2=No) |
| D5 | Financial accounts outside Malaysia (1=Yes, 2=No) |
| **D6a** | **Carries on e-Commerce (1=Yes, 2=No)** |
| **D6b** | **e-Commerce business model (1–7)** |
| D7 | Business premises address |
| D8 | Correspondence address |
| D9 | Tax refund method (1=Bank, 2=DuitNow) |
| D10 | Bank details (if D9=1) |
| D11 | DuitNow info (if D9=2) |
| D12a | Disposal under RPGT (1=Yes, 2=No) |
| D12b | Disposal declared to LHDNM (1=Yes, 2=No) |

## Form B vs Form BE — Field Differences

| Section | Form B | Form BE |
|---------|--------|---------|
| B1–B6 | Business/partnership income + losses | **Not present** |
| B7 onwards | Same fields but numbered differently | Starts at B1 |
| B14 | Current year business losses | Not present |
| B19 | Pioneer income | Not present |
| D6a–D6b | e-Commerce declaration | Not present |
| Part E | Foreign business income | Not present |

## RAG Notes

- Form B has **34 items in Part B** vs Form BE's fewer items
- Business-specific items: B1, B1a, B2, B2a, B3, B5, B14, B19, D6a, D6b, Part E
- All reliefs (Part H) and donations (Part G) are identical between Form B and Form BE
- The tax schedule (rates) is identical — sole proprietors use individual progressive rates

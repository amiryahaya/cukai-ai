# LHDN e-Invoicing Knowledge Base — Research Plan

**Date:** March 2026
**Objective:** Map, collect, and structure all authoritative LHDN e-invoicing documentation for a vertical RAG knowledge base powering a B2B compliance AI assistant.

---

## 1. Source Inventory

### 1.1 OFFICIAL LHDN SOURCES (Primary — Highest Authority)

These are the canonical sources. Everything in your RAG should trace back to these.

| # | Document | URL / Location | Format | Status |
|---|----------|---------------|--------|--------|
| 1 | **e-Invoice Guideline v4.6** | https://www.hasil.gov.my/media/fzagbaj2/irbm-e-invoice-guideline.pdf | PDF | Published 7 Dec 2025 |
| 2 | **e-Invoice Specific Guideline v4.6** | https://www.hasil.gov.my/media/uwwehxwq/irbm-e-invoice-specific-guideline.pdf | PDF | Published 5 Jan 2026 |
| 3 | **General FAQs (PDF)** | https://www.hasil.gov.my/media/0xqitc2t/lhdnm-e-invoice-general-faqs.pdf | PDF | Updated periodically |
| 4 | **LHDN e-Invoice main page** | https://www.hasil.gov.my/en/e-invoice/ | HTML | Live |
| 5 | **Implementation timeline page** | https://www.hasil.gov.my/en/e-invoice/implementation-of-e-invoicing-in-malaysia/ | HTML | Live |
| 6 | **Communication & Publicity** | https://www.hasil.gov.my/en/e-invoice/communication-and-publicity/ | HTML | May contain announcements, press releases |
| 7 | **e-Invoice Events** | https://www.hasil.gov.my/en/e-invoice/e-invoice-events/ | HTML | Webinars, workshops |
| 8 | **e-Invoice FAQ page** | https://www.hasil.gov.my/en/e-invoice/reference-for-the-implementation-of-e-invoice/frequently-asked-questions/ | HTML | Live |

### 1.2 MyInvois SDK (Technical Documentation)

The official SDK site is a goldmine — it's the technical spec for API integration.

| # | Document | URL | Format | Notes |
|---|----------|-----|--------|-------|
| 9 | **SDK Landing / Release Notes** | https://sdk.myinvois.hasil.gov.my/sdk-1-0-release/ | HTML | Version history, changelog |
| 10 | **e-Invoice API Overview** | https://sdk.myinvois.hasil.gov.my/einvoicingapi/ | HTML | All API endpoints listed |
| 11 | **Submit Documents API** | https://sdk.myinvois.hasil.gov.my/einvoicingapi/02-submit-documents/ | HTML | Core submission spec |
| 12 | **Get Document API** | https://sdk.myinvois.hasil.gov.my/einvoicingapi/07-get-document/ | HTML | Document retrieval |
| 13 | **Document Type Versions** | https://sdk.myinvois.hasil.gov.my/einvoicingapi/document-type-versions/ | HTML | v1.0, v1.1 schemas |
| 14 | **Digital Signature** | https://sdk.myinvois.hasil.gov.my/einvoicingapi/signature/ | HTML | Certificate signing process |
| 15 | **Validation Rules** | https://sdk.myinvois.hasil.gov.my/einvoicingapi/validation-rules/ | HTML | Field validation |
| 16 | **Code Tables** | https://sdk.myinvois.hasil.gov.my/codes/ | HTML | MSIC codes, unit codes, tax types, state codes, currency codes |
| 17 | **Sample XML/JSON files** | Linked from SDK pages | XML/JSON | Invoice samples for v1.0, v1.1 |
| 18 | **Integration Practices** | https://sdk.myinvois.hasil.gov.my/integration-practices/ | HTML | Best practices, rate limits |
| 19 | **FAQ (SDK)** | https://sdk.myinvois.hasil.gov.my/faq/ | HTML | Technical FAQs |

### 1.3 SECONDARY AUTHORITATIVE SOURCES

| # | Document | URL | Format | Notes |
|---|----------|-----|--------|-------|
| 20 | **Income Tax Act 1967** (relevant sections) | Available via AGC (attorney general) or Malaysian legislation databases | PDF/HTML | Sections related to e-invoice obligations |
| 21 | **Finance Act 2024/2025** | Government gazette | PDF | Amendments enabling e-invoice mandate |
| 22 | **LHDN Public Rulings** (e-invoice related) | https://www.hasil.gov.my/en/legislation/public-rulings/ | PDF | Check for any e-invoice specific rulings |
| 23 | **MDEC accredited solution providers list** | MDEC website | HTML | Useful reference for users |

### 1.4 HIGH-QUALITY THIRD-PARTY EXPLAINERS

These help you create "worked examples" and plain-language explanations for the knowledge base. Don't use as primary authority — use to identify common questions and scenarios, then ground answers in official sources.

| # | Source | URL | Quality | Notes |
|---|--------|-----|---------|-------|
| 24 | ClearTax MY | https://www.cleartax.com/my/en/e-invoicing-malaysia | High | Comprehensive overview, good structure |
| 25 | YYC Advisors | https://www.yycadvisors.com/guide-to-understanding-e-invoice-syetem-in-malaysia.html | High | Big 4 level, trusted |
| 26 | JomeInvoice FAQs | https://jomeinvoice.my/latest-malaysia-e-invoicing-faqs/ | Good | 59 FAQs, good for common questions |
| 27 | Flick Network (B2B guide) | https://www.flick.network/en-my/b2b-b2g-e-invoicing-malaysia-guide | Good | B2B/B2G specific |
| 28 | Axxis Consulting (Phase 4) | https://axxis-consulting.com/lhdn-e-invoicing-2026-update/ | Good | SME-specific Phase 4 guidance |
| 29 | VATUpdate briefing | https://www.vatupdate.com/2025/12/07/briefing-document-comprehensive-overview-of-e-invoicing-compliance-in-malaysia/ | Good | International perspective, good summary |
| 30 | BDO Malaysia | Search for their e-invoice guide | High | Big 4 firm, authoritative |
| 31 | PwC / EY / Deloitte MY | Search for their e-invoice publications | High | Big 4, but may be paywalled |

### 1.5 COMMUNITY / OPEN SOURCE RESOURCES

| # | Source | URL | Notes |
|---|--------|-----|-------|
| 32 | Node.js SDK (community) | https://github.com/syukranDev/e-invoice-sdk-nodejs | Reference implementation |
| 33 | Other GitHub repos | Search: "malaysia e-invoice LHDN" on GitHub | Community tools, sample code |

---

## 2. Scraping Strategy

### What I CAN Do Right Now (in this conversation)

| Method | What | Limitations |
|--------|------|------------|
| **web_fetch** | Scrape HTML pages (SDK docs, FAQ pages, guidelines pages) | Text only, no JavaScript rendering |
| **web_search** | Find additional sources, announcements, updates | Search results are summaries |
| **PDF fetch** | Fetch PDFs via URL if publicly accessible | Large PDFs may be truncated |

### What You'll Need To Do Manually

| Task | Why |
|------|-----|
| **Download the 2 main LHDN PDFs** (Guideline v4.6 + Specific Guideline v4.6) | These are the foundational documents. Download and store locally. |
| **Download the General FAQs PDF** | Large PDF, best handled locally |
| **Capture SDK sample XML/JSON files** | These are downloadable files linked from SDK pages |
| **Screenshot any diagrams/flowcharts** | Visual content from LHDN that explains workflows |
| **Monitor for updates** | LHDN updates guidelines periodically — set up alerts |

### Recommended Scraping Approach

**Phase 1: Automated collection (I can help with now)**
- Fetch all SDK HTML documentation pages → save as structured text
- Fetch all publicly accessible FAQ pages → save as structured text
- Fetch third-party explainer pages → save as reference material

**Phase 2: Manual download**
- Download the 3 core LHDN PDFs
- Download SDK sample files (XML/JSON templates)
- Download any linked annexures or appendices

**Phase 3: Processing pipeline (for your RAG system)**
- Extract text from PDFs (use PyMuPDF or similar)
- Structure into sections by topic
- Tag each chunk with metadata: source, version, date, section number, topic
- Generate embeddings and store in Qdrant

---

## 3. Knowledge Base Structure

### 3.1 Proposed Topic Taxonomy

```
e-invoicing-kb/
├── 01-overview/
│   ├── what-is-e-invoice.md
│   ├── who-must-comply.md
│   ├── implementation-timeline.md
│   ├── penalties-and-enforcement.md
│   └── exemptions.md
│
├── 02-document-types/
│   ├── invoice.md
│   ├── credit-note.md
│   ├── debit-note.md
│   ├── refund-note.md
│   ├── self-billed-invoice.md
│   ├── self-billed-credit-note.md
│   ├── self-billed-debit-note.md
│   └── consolidated-invoice.md
│
├── 03-data-requirements/
│   ├── 55-mandatory-fields.md
│   ├── seller-buyer-details.md
│   ├── item-line-details.md
│   ├── tax-calculations.md
│   ├── currency-and-exchange-rates.md
│   ├── digital-signature-requirements.md
│   └── ubl-21-format-spec.md
│
├── 04-submission-process/
│   ├── myinvois-portal-manual.md
│   ├── api-integration-overview.md
│   ├── submit-documents-api.md
│   ├── validation-rules.md
│   ├── uid-and-qr-code.md
│   ├── rejection-process-72hr.md
│   ├── cancellation-process.md
│   └── batch-submission.md
│
├── 05-business-scenarios/
│   ├── b2b-standard-sale.md
│   ├── b2c-retail-sale.md
│   ├── b2g-government-supply.md
│   ├── cross-border-export.md
│   ├── cross-border-import-self-billed.md
│   ├── agent-dealer-commission.md
│   ├── foreign-vendor-payment.md
│   ├── employee-reimbursement.md
│   ├── rental-income.md
│   ├── ecommerce-marketplace.md
│   ├── construction-materials.md
│   └── rm10k-rule-transactions.md
│
├── 06-industry-specific/
│   ├── electricity-providers.md
│   ├── telco-postpaid.md
│   ├── aviation.md
│   ├── petroleum.md
│   ├── gaming.md
│   ├── insurance.md
│   ├── banking-financial.md
│   └── wholesale-retail.md
│
├── 07-msme-specific/
│   ├── rm1m-exemption-threshold.md
│   ├── turnover-calculation-rules.md
│   ├── subsidiary-related-company-rules.md
│   ├── new-business-from-2026.md
│   ├── grace-period-2026.md
│   └── when-exemption-lost.md
│
├── 08-technical-integration/
│   ├── api-authentication.md
│   ├── api-endpoints-reference.md
│   ├── rate-limits-throttling.md
│   ├── error-codes.md
│   ├── digital-certificate-setup.md
│   ├── xml-sample-templates.md
│   ├── json-sample-templates.md
│   ├── erp-integration-patterns.md
│   └── sandbox-testing.md
│
├── 09-code-tables/
│   ├── msic-codes.md
│   ├── state-codes.md
│   ├── country-codes.md
│   ├── currency-codes.md
│   ├── tax-type-codes.md
│   ├── unit-of-measurement.md
│   ├── payment-mode-codes.md
│   └── classification-codes.md
│
├── 10-compliance-operations/
│   ├── record-retention-7years.md
│   ├── audit-readiness.md
│   ├── common-validation-errors.md
│   ├── correction-workflow.md
│   └── reporting-obligations.md
│
└── metadata/
    ├── sources.json          # Source document registry with versions
    ├── last-updated.json     # When each section was last verified
    └── changelog.md          # Track LHDN guideline version changes
```

### 3.2 Chunk Metadata Schema

Each chunk in your vector database should have:

```json
{
  "chunk_id": "03-data-requirements/55-mandatory-fields/chunk-003",
  "text": "The supplier's TIN (Tax Identification Number) is a mandatory field...",
  "source": "IRBM e-Invoice Specific Guideline v4.6",
  "source_url": "https://www.hasil.gov.my/media/uwwehxwq/irbm-e-invoice-specific-guideline.pdf",
  "source_section": "Section 4.2 - Supplier Information",
  "source_page": 23,
  "guideline_version": "4.6",
  "published_date": "2026-01-05",
  "language": "en",
  "topics": ["mandatory-fields", "supplier-details", "TIN"],
  "applies_to": ["all-phases"],
  "document_type": ["invoice", "credit-note", "debit-note"],
  "last_verified": "2026-03-02"
}
```

---

## 4. Collection Action Plan

### Week 1: Core Document Collection

| Day | Task | Method | Output |
|-----|------|--------|--------|
| 1 | Download 3 LHDN PDFs (guideline, specific guideline, FAQs) | Manual download | 3 PDF files |
| 1 | Fetch all SDK documentation pages (9-19 in source list) | Script / web_fetch | ~15 HTML files → markdown |
| 2 | Fetch SDK code tables (MSIC, state codes, etc.) | Script / web_fetch | Structured data files |
| 2 | Download SDK sample XML/JSON templates | Manual from SDK site | Template files |
| 3 | Extract text from PDFs, split by section | PyMuPDF + manual review | Structured markdown files |
| 3 | Cross-reference: map FAQ questions to guideline sections | Manual | Mapping document |

### Week 2: Secondary Sources & Gap Analysis

| Day | Task | Method | Output |
|-----|------|--------|--------|
| 4 | Fetch high-quality third-party explainers (24-29) | web_fetch | Reference material |
| 4 | Identify gaps: common SME questions NOT covered by official docs | Analyze third-party FAQs | Gap list |
| 5 | Search for LHDN press releases, announcements about e-invoice | web_search | News/updates list |
| 5 | Check for any Public Rulings related to e-invoicing | LHDN legislation page | PDF downloads |
| 6 | Search GitHub for community e-invoice tools/SDKs | GitHub search | Reference repos |

### Week 3: Structuring & Embedding

| Day | Task | Method | Output |
|-----|------|--------|--------|
| 7-8 | Structure all content into taxonomy (section 3.1 above) | Manual + LLM-assisted | Knowledge base files |
| 9 | Write worked examples for business scenarios (section 05) | Manual authoring, grounded in official sources | Scenario documents |
| 10 | Chunk documents, add metadata, generate embeddings | Pipeline script | Qdrant-ready vectors |
| 10 | Test retrieval: run 50 common e-invoicing questions | RAG pipeline test | Quality assessment |

### Week 4: Validation & Bilingual

| Day | Task | Method | Output |
|-----|------|--------|--------|
| 11 | Validate answers against official sources | Manual spot-check | Accuracy report |
| 12 | Add Bahasa Malaysia content for key sections | Translation + BM source docs | Bilingual KB |
| 13 | Build update monitoring process (RSS/alerts for LHDN changes) | Script + alerts | Monitoring system |
| 14 | Document the knowledge base maintenance SOP | Write SOP | Process document |

---

## 5. Key URLs to Fetch (Ready to Scrape)

Here are all the URLs ready for automated fetching. These are all public HTML pages:

**SDK Documentation (highest priority):**
```
https://sdk.myinvois.hasil.gov.my/einvoicingapi/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/02-submit-documents/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/07-get-document/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/03-get-submission/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/04-get-document-details/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/05-search-documents/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/06-cancel-document/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/08-reject-document/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/01-validate-tin/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/signature/
https://sdk.myinvois.hasil.gov.my/einvoicingapi/validation-rules/
https://sdk.myinvois.hasil.gov.my/codes/
https://sdk.myinvois.hasil.gov.my/integration-practices/
https://sdk.myinvois.hasil.gov.my/faq/
https://sdk.myinvois.hasil.gov.my/sdk-1-0-release/
```

**LHDN Official Pages:**
```
https://www.hasil.gov.my/en/e-invoice/
https://www.hasil.gov.my/en/e-invoice/implementation-of-e-invoicing-in-malaysia/
https://www.hasil.gov.my/en/e-invoice/reference-for-the-implementation-of-e-invoice/frequently-asked-questions/
https://www.hasil.gov.my/en/e-invoice/communication-and-publicity/
https://www.hasil.gov.my/en/e-invoice/myinvois-portal/
```

**PDFs to Download Manually:**
```
https://www.hasil.gov.my/media/fzagbaj2/irbm-e-invoice-guideline.pdf
https://www.hasil.gov.my/media/uwwehxwq/irbm-e-invoice-specific-guideline.pdf
https://www.hasil.gov.my/media/0xqitc2t/lhdnm-e-invoice-general-faqs.pdf
```

---

## 6. Can Claude Scrape This?

**Yes, partially.** Here's what I can do right now in this conversation:

| Can Do | How |
|--------|-----|
| Fetch HTML pages from SDK and LHDN | `web_fetch` tool — returns page text |
| Search for additional sources | `web_search` tool |
| Fetch and read publicly accessible PDFs | `web_fetch` with PDF URLs |
| Structure and organize fetched content | Process in conversation |
| Generate the markdown files for your KB | Create files on Claude's computer |

| Cannot Do | Why | Workaround |
|-----------|-----|------------|
| JavaScript-rendered content | web_fetch gets raw HTML only | Use browser extension or Puppeteer |
| Login-required content | No authentication | Manual download |
| Bulk automated scraping with retries | Rate limits, session limits | Write a Python script for your machine |
| Monitor for future updates | Session-based, not persistent | Set up a cron job or RSS monitor |

**My recommendation:** Let me start by fetching the SDK documentation pages right now — those are the most structured and scrape-friendly. The LHDN PDFs you should download manually (they're only 3 files). Then I can help you process and structure everything into the knowledge base taxonomy.

---

## 7. Next Steps

1. **Shall I start scraping the SDK pages now?** I can fetch all ~15 pages and save them as structured markdown files.

2. **You download the 3 LHDN PDFs** and upload them to me — I'll extract and structure the content.

3. **Together we build the knowledge base** following the taxonomy in Section 3.1.

This knowledge base will serve BOTH the tax assistant (CukaiAI) and the e-invoicing assistant — the LHDN sources overlap significantly.

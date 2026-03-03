# CukaiAI — Malaysian Personal Tax Assistant
## Product & Business Planning Document

**Date:** March 2026
**Author:** Planning Document for Amir
**Status:** Pre-development / Research Phase

---

## 1. Product Overview

**CukaiAI** is a vertical RAG-powered tax assistant for Malaysian individual taxpayers. Subscribers upload their tax documents (EA forms, receipts, investment statements), and the system helps them fill out their LHDN e-Filing forms accurately — citing specific tax rulings, relief categories, and applicable limits.

**Core Value Proposition:** "Your personal tax accountant that knows Malaysian tax law inside out — at 1/10th the cost of hiring one."

**Target Users:**
- Malaysian salaried employees (Form e-BE filers)
- Freelancers and gig workers (Form e-B filers)
- Small business owners filing personal tax
- Tax agents looking for a productivity tool

---

## 2. System Architecture

### 2.1 High-Level Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    CLIENT LAYER                          │
│  WhatsApp Bot  │  Web App (Next.js)  │  Mobile (future) │
└────────────────┬────────────────────────────────────────┘
                 │ HTTPS / WebSocket
┌────────────────▼────────────────────────────────────────┐
│                   API GATEWAY                            │
│  .NET 10 (or Node.js) — Auth, Rate Limiting, Routing    │
└────────────────┬────────────────────────────────────────┘
                 │
┌────────────────▼────────────────────────────────────────┐
│              ORCHESTRATION LAYER                         │
│                                                          │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────┐  │
│  │  Document     │  │  RAG Engine  │  │  Form Filler  │  │
│  │  Processor    │  │              │  │  Engine        │  │
│  └──────┬───────┘  └──────┬───────┘  └───────┬───────┘  │
│         │                 │                   │          │
└─────────┼─────────────────┼───────────────────┼──────────┘
          │                 │                   │
┌─────────▼──┐  ┌──────────▼────┐  ┌───────────▼──────────┐
│ OCR /      │  │ Vector DB     │  │  LLM API             │
│ Extraction │  │ (Qdrant)      │  │  (Claude Sonnet 4.5)  │
│ Service    │  │               │  │                       │
└────────────┘  └──────┬────────┘  └───────────────────────┘
                       │
               ┌───────▼────────┐
               │ Knowledge Base │
               │ (Tax Rules DB) │
               └────────────────┘

┌─────────────────────────────────────────────────────────┐
│                   DATA LAYER                             │
│  PostgreSQL (users, subscriptions, audit logs)           │
│  S3-compatible (encrypted document storage)              │
│  Redis (session cache, rate limiting)                    │
└─────────────────────────────────────────────────────────┘
```

### 2.2 Component Breakdown

#### A. Document Processing Pipeline

**Purpose:** Extract structured data from uploaded tax documents.

**How it works:**
1. User uploads document (photo/scan of EA form, receipts, bank statements)
2. OCR extracts text — use Claude's vision capability directly (send image as base64 to API) or a dedicated OCR service like Google Document AI
3. Structured extraction — LLM parses OCR output into structured fields:
   - EA Form → employer name, gross salary, EPF, SOCSO, EIS, PCB, benefits-in-kind
   - Receipts → category, amount, date, vendor
   - Investment statements → dividends, unit trust distributions
4. Validation — cross-check extracted amounts (e.g., EPF should be ~11% of gross)
5. Store structured data in PostgreSQL, encrypted at rest

**Why Claude Vision works well here:** EA forms follow a standard LHDN format. Claude can reliably extract fields from these semi-structured documents without needing a custom ML model. For receipts (more varied), you may need a fallback to Google Document AI or AWS Textract for reliability.

**No custom model needed.** The extraction is a prompting task, not a training task.

#### B. RAG Engine (The Vertical Knowledge Base)

**Purpose:** Ground all tax advice in verified Malaysian tax law.

**Knowledge Base Contents:**

| Source | Type | Update Frequency |
|--------|------|-----------------|
| Income Tax Act 1967 (as amended) | Legislation | Annual (Finance Act) |
| LHDN Public Rulings | Tax interpretations | As issued (~10-15/year) |
| LHDN Practice Notes | Operational guidance | As issued |
| Tax relief schedule (current YA) | Structured data | Annual (post-Budget) |
| e-Filing form specifications (e-BE, e-B, e-M) | Form schemas | Annual |
| LHDN FAQs and guidelines | Q&A pairs | Periodic |
| Budget announcements | Policy changes | Annual (usually Oct) |
| SST rulings (where relevant) | Tax guidance | As issued |
| Common tax scenarios & worked examples | Curated content | You create & maintain |

**How RAG works in this system:**

1. **Indexing (offline, periodic):**
   - Chunk documents intelligently (by section/ruling number, not fixed-size)
   - Generate embeddings using an embedding model (e.g., `text-embedding-3-small` from OpenAI at $0.02/1M tokens, or open-source `bge-m3` for multilingual BM/EN support)
   - Store vectors + metadata in Qdrant (self-hosted or cloud)
   - Metadata includes: source document, section number, year of assessment, language, topic tags

2. **Retrieval (per query):**
   - User asks: "Can I claim my laptop purchase as lifestyle relief?"
   - System embeds the query → searches Qdrant → retrieves top-k relevant chunks
   - Hybrid search: vector similarity + keyword matching (important for legal terms like "Seksyen 46" or specific relief names)

3. **Generation:**
   - Retrieved chunks are injected into Claude's prompt as context
   - System prompt instructs Claude to: cite sources, stay within retrieved context, flag uncertainty
   - Claude generates response: "Yes, laptop purchases qualify under Lifestyle Relief (Pelepasan Gaya Hidup) under Section 46(1)(p) of the ITA 1967, up to RM2,500 for YA 2025. [Source: LHDN Public Ruling No. 1/2024]"

**Why you don't need a custom model:**
- Claude Sonnet 4.5 is excellent at following instructions and staying grounded in provided context
- The RAG pattern means you control what knowledge the LLM has access to
- You curate and verify the knowledge base — the LLM just reasons over it
- Fine-tuning would be expensive, hard to update annually, and wouldn't give you source citations

#### C. Form Filler Engine

**Purpose:** Map extracted data + RAG-validated rules into actual e-Filing form fields.

**How it works:**
1. Aggregate all extracted document data for the user
2. For each form field, determine the correct value:
   - Simple mapping: EA field → e-BE field (e.g., gross employment income)
   - Calculated fields: total reliefs, tax payable, PCB balance
   - RAG-assisted: eligibility checks for reliefs (does user qualify for disabled spouse relief? check documents + rules)
3. Generate a draft form as structured JSON matching e-Filing field schema
4. Present to user for review (web UI or WhatsApp summary)
5. User confirms → export as PDF or provide field-by-field guide for manual e-Filing

**Important:** You are NOT submitting to LHDN on behalf of the user. You are generating a completed draft that the user reviews and submits themselves. This avoids regulatory issues around tax agent licensing (you need to be a licensed tax agent under Section 153 of the ITA 1967 to file on behalf of others).

#### D. Delivery Channels

**WhatsApp (primary for consumer market):**
- User sends photo of EA form → bot processes → asks clarifying questions → returns summary
- Uses WhatsApp Business API (via provider like Twilio or 360dialog)
- Good for: casual users, mobile-first Malaysian market
- Limitation: complex forms need web UI for review

**Web App (primary for detailed review):**
- Dashboard showing all uploaded documents, extracted data, relief calculations
- Side-by-side view: your data vs. draft form
- Download completed form as PDF
- Good for: detailed review, audit trail, multi-year history

---

## 3. Do You Need a Custom Model?

**Short answer: No.**

| Approach | When to Use | Your Case |
|----------|-------------|-----------|
| Hosted LLM API (Claude/GPT) + RAG | Domain knowledge that changes, needs citations, multi-tenant | ✅ This is you |
| Fine-tuned model | Specific output format, consistent style, reduce prompt size | ❌ Not needed — prompting + RAG handles this |
| Custom trained model | Proprietary task no existing model can do | ❌ Overkill — tax filing is a reasoning task over known rules |
| Local/self-hosted LLM | Data sovereignty requirements, offline operation | ⚠️ Maybe later for enterprise tier with KAZ encryption |

**Use Claude Sonnet 4.5 via API** as your primary LLM:
- $3 input / $15 output per million tokens
- 1M context window (useful for processing large documents)
- Excellent at structured extraction and following complex instructions
- With prompt caching, repeated system prompts (tax rules, form schemas) get 90% discount

**Use Claude Haiku 4.5** for simple tasks:
- $1 input / $5 output per million tokens
- Document classification, simple field extraction, chat routing

---

## 4. Hosting & Infrastructure Budget

### 4.1 MVP Phase (0-500 users) — Monthly Costs

Based on your existing plan to use Hetzner EU (Falkenstein) for MVP.

| Component | Service | Monthly Cost (USD) |
|-----------|---------|-------------------|
| **App Server** | Hetzner CPX31 (4 vCPU, 8GB RAM) | ~$15 |
| **Database** | PostgreSQL on same server | $0 (included) |
| **Vector DB** | Qdrant self-hosted on same server | $0 (open-source) |
| **Object Storage** | Hetzner Object Storage (documents) | ~$8 |
| **Redis** | Self-hosted on same server | $0 |
| **LLM API** | Claude Sonnet 4.5 (est. 500 users × 5 queries × 4K tokens avg) | ~$50-100 |
| **LLM API (extraction)** | Claude Vision for document processing | ~$30-60 |
| **Embedding** | OpenAI text-embedding-3-small or self-hosted BGE | ~$5-10 |
| **WhatsApp API** | 360dialog or Twilio (conversation-based pricing) | ~$50-100 |
| **Domain + SSL** | Cloudflare (free tier) | $0 |
| **Monitoring** | Sentry free tier + uptime monitoring | $0 |
| **Email** | Transactional (Resend free tier) | $0 |
| | | |
| **TOTAL MVP** | | **~$160-290/month** |

**Note on Hetzner price increase:** Hetzner is raising prices ~30-37% from April 1, 2026. The CPX31 in Germany will go from ~$12 to ~$15. Still very competitive.

### 4.2 Growth Phase (500-5,000 users) — Monthly Costs

| Component | Service | Monthly Cost (USD) |
|-----------|---------|-------------------|
| **App Server** | Hetzner CCX23 (4 dedicated vCPU, 16GB) | ~$45 |
| **Database** | Managed PostgreSQL (Hetzner or Supabase) | ~$25 |
| **Vector DB** | Qdrant Cloud (paid tier) or dedicated server | ~$29-50 |
| **Object Storage** | Hetzner Object Storage (larger) | ~$15 |
| **Redis** | Managed Redis (Upstash or self-hosted) | ~$10 |
| **LLM API** | Claude Sonnet 4.5 (higher volume) | ~$300-600 |
| **LLM API (extraction)** | Claude Vision | ~$150-300 |
| **Embedding** | Self-hosted BGE-M3 or OpenAI | ~$20-40 |
| **WhatsApp API** | Higher volume conversations | ~$200-400 |
| **CDN / WAF** | Cloudflare Pro | ~$20 |
| **Monitoring** | Sentry paid tier | ~$26 |
| | | |
| **TOTAL GROWTH** | | **~$840-1,530/month** |

### 4.3 Cost Per User Economics

| Phase | Users | Monthly Cost | Cost/User/Month |
|-------|-------|-------------|-----------------|
| MVP | 500 | ~$225 | ~$0.45 |
| Growth | 2,500 | ~$1,100 | ~$0.44 |
| Growth | 5,000 | ~$1,500 | ~$0.30 |

**Key insight:** LLM API costs scale linearly with usage but become more efficient with prompt caching. Infrastructure costs have high leverage — the jump from 500 to 5,000 users doesn't require 10× the infrastructure cost.

### 4.4 One-Time / Setup Costs

| Item | Cost (USD) |
|------|-----------|
| Domain registration (cukaiai.my or similar) | ~$15/year |
| WhatsApp Business API setup | ~$0-100 |
| LHDN knowledge base curation (your time) | Your labor |
| SSL certificates | $0 (Let's Encrypt / Cloudflare) |
| Initial embedding of knowledge base | ~$5 |

---

## 5. Business Model

### 5.1 Pricing Strategy

**Freemium + Seasonal Subscription** — tax filing is seasonal (March-April for individuals).

| Tier | Price (RM/month) | Features |
|------|------------------|----------|
| **Free** | RM 0 | Upload 1 EA form, basic relief calculator, no form generation |
| **Basic** | RM 19/month or RM 49/season | Full document processing, form generation for e-BE, up to 3 income sources |
| **Pro** | RM 39/month or RM 99/season | e-BE + e-B support, investment income, rental income, unlimited documents |
| **Tax Agent** | RM 149/month | Multi-client management, batch processing, white-label reports, API access |

**"Season" = 3 months (Feb-Apr)** — this matches the actual filing period and feels fair to users who only need it once a year.

**Why this works:**
- RM 49/season is roughly $11 USD — extremely accessible for Malaysian market
- A basic tax filing service from an agent costs RM 100-300+
- Price anchoring: "Save RM 200 vs. hiring a tax agent"
- Tax Agent tier captures B2B revenue from small accounting firms

### 5.2 Revenue Projections (Conservative)

**Year 1 targets (first tax season, March-April 2027):**

| Metric | Conservative | Moderate | Optimistic |
|--------|-------------|----------|-----------|
| Free users | 2,000 | 5,000 | 10,000 |
| Paid conversion | 5% | 8% | 12% |
| Paid users | 100 | 400 | 1,200 |
| Avg revenue/paid user | RM 49 | RM 59 | RM 69 |
| **Season revenue** | **RM 4,900** | **RM 23,600** | **RM 82,800** |
| | (~$1,100) | (~$5,300) | (~$18,600) |
| Monthly subscribers (year-round) | 20 | 80 | 200 |
| Monthly recurring | RM 380-780 | RM 1,520-3,120 | RM 3,800-7,800 |

**Break-even analysis:**
- Monthly costs at 500 users: ~$225/month = ~RM 1,000/month
- Need ~20 paying users at RM 49/season to cover season costs
- Need ~50 paying users to be profitable annually (accounting for off-season infra costs)

### 5.3 Revenue Streams

1. **Consumer subscriptions** (primary) — individual tax filers
2. **Tax Agent SaaS** (secondary) — recurring B2B revenue from accounting firms
3. **Employer partnerships** (growth) — companies buy bulk licenses for employees as a benefit
4. **Affiliate / referral** — partner with tax agents for complex cases you can't handle (rental income with complicated expenses, business income, etc.)

---

## 6. Go-To-Market Strategy

### 6.1 Pre-Launch (Now → Dec 2026)

**Build the knowledge base first.** This is your moat and takes time:
- Download and process all LHDN Public Rulings (available on LHDN website)
- Structure the Income Tax Act sections relevant to individual filing
- Build the YA 2026 relief schedule (after Budget 2026 announcement, typically Oct 2026)
- Create worked examples for common scenarios (salaried employee with EPF + SSPN + lifestyle, freelancer with business income, etc.)

**Build MVP:**
- Web app + WhatsApp bot
- Support e-BE form (salaried employees — largest segment)
- Support EA form upload and extraction

**Beta testing:**
- Recruit 50-100 beta testers (friends, colleagues, tech community)
- Offer free filing assistance for YA 2025 (filing period Mar-Apr 2026) in exchange for feedback
- If timing is tight for this season, target YA 2026 filing (Mar-Apr 2027) as launch

### 6.2 Launch Strategy (Jan-Feb 2027)

**Target: "Tax season panic" — January to March**

Malaysian tax filing opens March 1 (e-BE) and June 30 (e-B). Most people procrastinate until the last 2 weeks. This creates a natural urgency window.

**Channel Strategy:**

| Channel | Approach | Budget |
|---------|----------|--------|
| **Twitter/X (MY tech community)** | Launch thread, demo video, product hunt style | $0 |
| **Reddit (r/malaysia, r/MalaysianPF)** | Helpful posts during tax season, soft promotion | $0 |
| **Facebook Groups** | Malaysian personal finance groups (very active) | $0-50 |
| **TikTok/Reels** | Short videos: "I let AI do my tax filing" | $0 |
| **WhatsApp viral** | "Forward to friend" referral in the bot itself | $0 |
| **Google Ads** | Keywords: "cara isi e-filing", "pelepasan cukai 2026" | RM 500-1,000 |
| **Content SEO** | Blog: tax relief guides, e-filing tutorials (BM + EN) | $0 (your time) |
| **HR/payroll partnerships** | Offer as employee benefit to SMEs | $0 |

**Estimated launch marketing budget: RM 1,000-2,000 ($225-450)**

### 6.3 Content Marketing (Ongoing)

Create content that ranks for tax-related searches in Malaysia:

- "Senarai Pelepasan Cukai 2026" (Tax relief list 2026)
- "Cara Isi e-Filing LHDN 2027" (How to fill e-Filing)
- "Bolehkah claim laptop sebagai pelepasan cukai?" (Can I claim laptop as tax relief?)
- "Perbezaan e-BE dan e-B" (Difference between e-BE and e-B)

These pages drive organic traffic during tax season and establish authority. Each page naturally funnels to "Let CukaiAI help you file" CTA.

### 6.4 Growth Flywheel

```
User files tax with CukaiAI
        ↓
Saves RM 200+ vs tax agent
        ↓
Tells friends/colleagues via WhatsApp
        ↓
"Forward this bot to a friend, both get 20% off"
        ↓
Friend signs up → files → tells more friends
        ↓
(repeat every tax season)
```

Tax filing has a natural viral loop: it happens at the same time for everyone, people talk about it, and word-of-mouth in WhatsApp groups is extremely powerful in Malaysia.

---

## 7. Competitive Landscape

| Competitor | What They Do | Your Advantage |
|-----------|-------------|----------------|
| **Tax agents (traditional)** | Manual filing, RM 100-300+ | 10x cheaper, instant, available 24/7 |
| **LHDN e-Filing (direct)** | Free but complex, no guidance | CukaiAI provides guidance + auto-fills |
| **Generic AI (ChatGPT, Claude)** | Can answer tax questions but no Malaysian context, no document processing, no form filling | Grounded in verified MY tax law, end-to-end workflow |
| **Accounting software (SQL, AutoCount)** | Business accounting, not personal tax | Different segment — you're B2C personal tax |
| **Tax calculators (various)** | Simple relief calculators, no document processing | Full workflow: upload docs → get completed form |

**Your sustainable advantages:**
1. Curated, verified Malaysian tax knowledge base (hard to replicate, needs annual maintenance)
2. Bilingual BM/EN support (most AI tools are English-only)
3. WhatsApp-native experience (matches Malaysian user behavior)
4. KAZ encryption for document security (unique differentiator, especially for enterprise/government)
5. Annual relationship — users return every tax season

---

## 8. Legal & Regulatory Considerations

### What you CAN do:
- Provide tax information and guidance (citing LHDN sources)
- Process documents and extract data
- Generate draft tax forms for user review
- Operate as a software/SaaS product

### What you CANNOT do (without proper licensing):
- File tax returns on behalf of clients (requires Tax Agent license under Section 153 ITA 1967)
- Provide "tax advice" in the professional sense (requires licensed tax consultant)
- Guarantee accuracy of tax calculations (need clear disclaimers)

### Recommended approach:
- Position as a "tax filing assistant tool" not a "tax advisor"
- Include clear disclaimers: "CukaiAI is a tool to help you understand and organize your tax information. It does not constitute professional tax advice. Always verify your submission before filing with LHDN."
- Consider partnering with licensed tax agents for complex cases (referral model)
- PDPA compliance for handling personal financial data

---

## 9. Technical Decisions Summary

| Decision | Choice | Rationale |
|----------|--------|-----------|
| LLM | Claude Sonnet 4.5 API | Best price/performance, excellent at structured tasks, 1M context |
| Light tasks | Claude Haiku 4.5 | 3x cheaper for classification, routing |
| Vector DB | Qdrant (self-hosted → cloud) | Free tier, open source, great filtering, Rust-based performance |
| Embedding | BGE-M3 (self-hosted) or OpenAI | BGE-M3 is multilingual (BM+EN), free if self-hosted |
| App backend | .NET 10 (your expertise) | Matches your stack, good performance |
| Database | PostgreSQL | Proven, can add pgvector as backup, your expertise |
| Object storage | Hetzner Object Storage + KAZ encryption | Cost-effective, your encryption layer adds security moat |
| WhatsApp | 360dialog or Twilio | 360dialog cheaper for MY market, Twilio more features |
| Hosting | Hetzner EU (Falkenstein) for MVP | Your existing plan, best price/performance |
| Frontend | Next.js or Blazor | Next.js if targeting speed, Blazor if staying .NET |
| Custom model | NO | RAG + prompting handles everything, no training needed |

---

## 10. Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|-----------|
| LLM gives wrong tax advice | High — user files incorrectly | RAG grounding + mandatory citations + user review step + disclaimers |
| LHDN changes rules mid-season | Medium | Knowledge base update process, monitor LHDN announcements |
| Data breach of tax documents | Critical | KAZ encryption, zero-knowledge architecture, SOC 2 practices |
| Low conversion rate | Medium | Generous free tier drives adoption, optimize for tax season urgency |
| WhatsApp API policy changes | Medium | Multi-channel (web app as fallback), don't depend solely on WhatsApp |
| Competitor enters market | Low-Medium | Moat is curated knowledge base + local expertise, not the tech |
| Regulatory pushback (tax advice) | Medium | Clear positioning as "tool" not "advisor", legal disclaimers, partner with licensed agents |

---

## 11. Roadmap

| Phase | Timeline | Focus |
|-------|----------|-------|
| **Phase 0: Knowledge Base** | Now → Sep 2026 | Curate and index LHDN knowledge base, build embedding pipeline |
| **Phase 1: MVP** | Oct 2026 → Jan 2027 | Web app + WhatsApp bot, e-BE support, EA form extraction |
| **Phase 2: Launch** | Feb → Apr 2027 | First tax season (YA 2026 filing), gather feedback, iterate |
| **Phase 3: Expand** | May → Dec 2027 | Add e-B support, investment income, rental income, tax agent tier |
| **Phase 4: Scale** | 2028 | Employer partnerships, multi-year history, tax planning features |
| **Phase 5: Enterprise** | 2028+ | KAZ-encrypted enterprise tier, white-label for accounting firms, API |

---

*This document is a planning reference. All costs are estimates based on March 2026 pricing and should be validated before commitment.*

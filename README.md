# CukaiAI

RAG-powered tax filing assistant for Malaysian individual taxpayers.

## Overview

CukaiAI helps users upload tax documents (EA forms, receipts, investment statements) and generates draft LHDN e-Filing forms — citing specific tax rulings, relief categories, and applicable limits.

## Tech Stack

- **Backend:** .NET 10 (Modular Monolith)
- **Frontend:** Next.js 15, Tailwind CSS v4
- **Database:** PostgreSQL, Redis, Qdrant (vector DB)
- **AI:** Claude API (Vision + LLM), BGE-M3 embeddings
- **Infrastructure:** Docker, Nginx, Hetzner

## Project Structure

```
cukai-ai/
├── src/backend/          .NET 10 API (modular monolith)
├── src/frontend/         Next.js 15 web app
├── knowledge-base/       RAG knowledge base (LHDN sources)
├── tools/kb-indexer/     Knowledge base indexing pipeline
├── infra/                Docker, Nginx, deploy scripts
└── docs/                 Operations runbook
```

## License

Proprietary. All rights reserved.

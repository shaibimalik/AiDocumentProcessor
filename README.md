# AI Document Processor

A .NET 8 Web API that extracts **structured data** from invoices, receipts, and PDFs using an LLM (Claude or OpenAI). Upload a document, get back clean JSON — vendor, date, amounts, line items — ready to drop into a database, accounting system, or ERP.

Built to demonstrate **.NET + REST API + AI integration** in a single, production-shaped project.

---

## What it does

```
Upload (PDF / image / txt)  ─▶  Text extraction  ─▶  LLM extraction  ─▶  Clean JSON
```

- **PDFs** → text extracted locally with PdfPig, then sent to the model
- **Images** (jpg/png/webp) → sent to the model's **vision** endpoint directly
- **txt / csv** → read and sent as-is
- Returns a strict, typed JSON schema regardless of provider

### Example response

```json
{
  "success": true,
  "fileName": "sample-invoice.txt",
  "provider": "Claude",
  "processingTimeMs": 1840,
  "data": {
    "documentType": "invoice",
    "vendor": "ACME Office Supplies Ltd.",
    "invoiceNumber": "INV-2026-0417",
    "date": "2026-06-12",
    "dueDate": "2026-07-12",
    "currency": "PKR",
    "subtotal": 26000.00,
    "tax": 4420.00,
    "total": 30420.00,
    "lineItems": [
      { "description": "A4 Paper Ream (500)", "quantity": 10, "unitPrice": 850.00, "amount": 8500.00 },
      { "description": "Ballpoint Pens (box of 50)", "quantity": 4, "unitPrice": 600.00, "amount": 2400.00 }
    ]
  }
}
```

---

## Tech stack

| Concern            | Choice                                   |
|--------------------|------------------------------------------|
| Framework          | ASP.NET Core 8 (Web API)                 |
| AI providers       | Claude (Anthropic) & OpenAI — swappable  |
| PDF text           | PdfPig                                    |
| API docs           | Swagger / OpenAPI                         |
| Config             | Options pattern + `IHttpClientFactory`   |

---

## Architecture

Clean separation via interfaces so any piece can be swapped or unit-tested:

```
DocumentsController
      │
      ▼
IDocumentProcessingService   ── orchestrates the flow
      │
      ├── IDocumentTextExtractor   (PdfPig / plain text)
      └── IAiExtractor             (ClaudeExtractor | OpenAiExtractor)
                 │
                 └── JsonExtractionHelper  (robust JSON parsing)
```

The active provider is chosen in config (`Ai:Provider`) and wired up in `Program.cs`. Both providers share one prompt and one output schema, so the API contract never changes.

---

## Getting started

### 1. Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- An API key from Anthropic or OpenAI

### 2. Configure your key

Use **user secrets** (recommended — keeps keys out of source):

```bash
cd src/AiDocumentProcessor.Api
dotnet user-secrets init
dotnet user-secrets set "Ai:Claude:ApiKey" "sk-ant-..."
# or, for OpenAI:
dotnet user-secrets set "Ai:Provider" "OpenAI"
dotnet user-secrets set "Ai:OpenAi:ApiKey" "sk-..."
```

Or set environment variables:

```bash
export Ai__Claude__ApiKey="sk-ant-..."
```

### 3. Run

```bash
dotnet run --project src/AiDocumentProcessor.Api
```

Open **http://localhost:5080** for the Swagger UI.

### 4. Test

```bash
./test.sh
# or
curl -X POST http://localhost:5080/api/documents/process \
  -F "file=@samples/sample-invoice.txt"
```

---

## API

### `POST /api/documents/process`
Multipart form upload. Field name: `file`.
Accepts: `.pdf .png .jpg .jpeg .webp .gif .txt .csv` (max 10 MB).

### `GET /health`
Liveness probe.

---

## Design notes worth pointing out to clients

- **Provider-agnostic contract** — switching from Claude to OpenAI is a one-line config change; callers see identical JSON.
- **Robust parsing** — models sometimes wrap JSON in code fences or add stray text; `JsonExtractionHelper` isolates and parses the object safely.
- **Vision + text paths** — scanned receipts (images) and digital PDFs are both handled.
- **No keys in code** — configuration via user secrets / environment variables.
- **Typed, documented, Swagger-ready** — easy for a client to integrate.

---

## Possible extensions

- Confidence scores per field
- Batch upload endpoint
- Webhook / async processing for large volumes
- Persistence layer (EF Core) + review UI
- OCR fallback (Tesseract) for low-quality scans

---

## License

MIT — free to reuse.

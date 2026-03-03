# Submit Documents API

> Source: https://sdk.myinvois.hasil.gov.my/einvoicingapi/02-submit-documents/
> Last fetched: 2026-03-02

## Endpoint

**URL:** `POST /api/v1.0/documentsubmissions/`
**Success Status:** `202 Accepted`
**Rate Limit:** 100 RPM per Client ID

## Request Body

```json
{
  "documents": [
    {
      "format": "JSON|XML",
      "document": "base64-encoded-document",
      "documentHash": "SHA256-hash-value",
      "codeNumber": "INV12345"
    }
  ]
}
```

### Input Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| documents | Document[] | Yes | List of document objects (minimum 1) |
| format | String | Yes | `XML` or `JSON` |
| document | String | Yes | Base64-encoded document content |
| documentHash | String | Yes | SHA256 hash of the document |
| codeNumber | String | Yes | Internal reference number |

### How to Generate documentHash and document Values

- **documentHash**: SHA-256 hash of the XML/JSON document
- **document**: Same document encoded as Base64

## Supported Document Types

- Invoice (01)
- Credit Note (02)
- Debit Note (03)
- Refund Note (04)
- Self-Billed Invoice (11)
- Self-Billed Credit Note (12)
- Self-Billed Debit Note (13)
- Self-Billed Refund Note (14)

## Response — Success (202)

```json
{
  "submissionUID": "26-character-alphanumeric-id",
  "acceptedDocuments": [
    {
      "uuid": "26-character-alphanumeric-id",
      "invoiceCodeNumber": "INV12345"
    }
  ],
  "rejectedDocuments": [
    {
      "invoiceCodeNumber": "CN23456",
      "error": {
        "code": "error-code",
        "message": "error-description"
      }
    }
  ]
}
```

## Error Responses

| HTTP Status | Error Code | Description |
|------------|-----------|-------------|
| 400 | BadStructure | Structural errors in submission format |
| 400 | MaximumSizeExceeded | Submission exceeds size limits |
| 403 | IncorrectSubmitter | Unauthorized submitter or missing intermediary permissions |
| 422 | DuplicateSubmission | Identical submission detected within 10 minutes |

## File Size Constraints

- **Maximum submission size:** 5 MB
- **Maximum documents per submission:** 100
- **Maximum per document:** 300 KB

## Key Requirements

- All documents in a submission must use the same format (JSON or XML)
- Documents must conform to UBL 2.1 schema
- Minification of XML/JSON documents is recommended to optimize size and prevent validation errors
- Duplicate detection uses request payload hashing over 10-minute window
- Use batch processing for multiple documents rather than individual submissions
- Retry using `Retry-After` header value after duplicate submission errors

# API Endpoints Reference

> Sources: MyInvois SDK documentation pages
> Last fetched: 2026-03-02

## Get Submission API

**Endpoint:** `GET /api/v1.0/documentsubmissions/{submissionUid}?pageNo={pageNo}&pageSize={pageSize}`
**Rate Limit:** 300 RPM per Client ID

Retrieves submission details and document summaries after initial submission. Use to check processing status.

### Request Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| submissionUid | String | Yes | Unique submission identifier |
| pageNo | Number | No | Page number |
| pageSize | Number | No | Documents per page (max 100) |

### Response (HTTP 200)

| Field | Type | Description |
|-------|------|-------------|
| submissionUid | String | Unique submission ID |
| documentCount | Number | Total accepted documents |
| dateTimeReceived | DateTime | Submission receipt timestamp (UTC) |
| overallStatus | String | `in progress`, `valid`, `partially valid`, `invalid` |
| documentSummary | Array | Paginated document list (see Document Summary below) |

### Document Summary Fields

| Field | Type | Description |
|-------|------|-------------|
| uuid | String | Unique document ID |
| submissionUid | String | Parent submission ID |
| longId | String | Anonymous query ID (valid docs only) |
| internalId | String | Internal reference |
| typeName | String | Document type (e.g., `invoice`) |
| typeVersionName | String | Document type version |
| issuerTin / issuerName | String | Issuer details |
| receiverId / receiverName | String | Receiver details (optional) |
| dateTimeIssued / dateTimeReceived / dateTimeValidated | DateTime | Timestamps (UTC) |
| totalExcludingTax / totalDiscount / totalNetAmount / totalPayableAmount | Decimal | Financial amounts (MYR) |
| status | String | `Valid`, `Submitted`, `Invalid`, `Cancelled` |
| cancelDateTime / rejectRequestDateTime | DateTime | Status change timestamps |
| documentStatusReason | String | Cancellation/rejection reason |
| createdByUserId | String | User who created document |

**Important:** Use 3-5 second interval between requests to avoid throttling.

---

## Get Document API

**Endpoint:** `GET /api/v1.0/documents/{uuid}/raw`
**Rate Limit:** 60 RPM per Client ID

Retrieves complete document in original XML/JSON format with tax authority metadata.

### Response (HTTP 200) — DocumentExtended Object

Same fields as Document Summary above, plus:

| Field | Type | Description |
|-------|------|-------------|
| document | Document | Original raw submission content |

### Access Control

- **Receivers:** Can retrieve `Valid` or `Cancelled` documents only
- **Issuers:** Can retrieve documents in any status
- Invalid documents not returned — use Get Document Details API instead

### Public Sharing URL

Format: `{envbaseurl}/uuid-of-document/share/longid`

**Important:** Avoid repeated API calls; maintain local document copies instead.

---

## Get Document Details API

**Endpoint:** `GET /api/v1.0/documents/{uuid}/details`
**Rate Limit:** 125 RPM per Client ID

Returns comprehensive document info including validation outcomes.

### Additional Response Fields

| Field | Type | Description |
|-------|------|-------------|
| validationResults.status | String | `Submitted`, `Valid`, `Invalid` |
| validationResults.validationSteps | Array | Array of ValidationStepResult |
| validationSteps[].name | String | Validation rule name (e.g., `GS1 code validator`) |
| validationSteps[].status | String | `Submitted`, `Valid`, `Invalid` |
| validationSteps[].error | Object | Error details (if Invalid) |

**Important:** Use this API only to retrieve error details or exceptions in invalid documents.

---

## Get Recent Documents API

**Endpoint:** `GET /api/v1.0/documents/recent`
**Rate Limit:** 12 RPM per Client ID

Returns documents issued within the **last 31 days** only.

### Key Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| pageNo / pageSize | Number | No | Pagination |
| submissionDateFrom / submissionDateTo | DateTime | Conditional* | Submission date range |
| issueDateFrom / issueDateTo | DateTime | Conditional* | Issue date range |
| InvoiceDirection | Text | No | `Sent` or `Received` |
| status | Text | No | `Valid`, `Invalid`, `Cancelled`, `Submitted` |
| documentType | Text | No | Document type code (e.g., `01`) |
| receiverId / receiverIdType | Text | No | Only with Direction=Sent |
| issuerId / issuerIdType | Text | No | Only with Direction=Received |
| receiverTin / issuerTin | Text | No | TIN filters |

*Mandatory when paired parameter is provided.

**Warning:** This API is for troubleshooting only — not designed for ERP reconciliation. Max 10,000 documents per response.

---

## Search Documents API

**Endpoint:** `GET /api/v1.0/documents/search`
**Rate Limit:** 12 RPM per Client ID
**Throttling:** 1 request every 5 seconds per taxpayer

### Required: Provide either submission date range OR issue date range (max 31 days).

### Additional Parameters

| Parameter | Type | Description |
|-----------|------|-------------|
| uuid | String | Specific document ID |
| pageSize | Number | Max 100 |
| searchQuery | Text | Free text search (no special characters) |

### Document Type Codes

| Code | Type |
|------|------|
| 01 | Invoice |
| 02 | Credit Note |
| 03 | Debit Note |
| 04 | Refund Note |
| 11 | Self-billed Invoice |
| 12 | Self-billed Credit Note |
| 13 | Self-billed Debit Note |
| 14 | Self-billed Refund Note |

Results ordered by submission date (newest first). Max 10,000 documents. Cache results — this API is for auditing/troubleshooting, not reconciliation.

---

## Validate Taxpayer's TIN API

**Endpoint:** `GET /api/v1.0/taxpayer/validate/{tin}?idType={idType}&idValue={idValue}`

### Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| tin | String | Yes | The TIN to validate |
| idType | String | Yes | `NRIC`, `PASSPORT`, `BRN`, or `ARMY` |
| idValue | String | Yes | The actual identifier value |

### Responses

- **200:** TIN is valid
- **400 (BadArgument):** Parameters don't match expected structure
- **404:** TIN/ID combination invalid or not found

**Best practice:** Cache validation results. Validate buyer TINs during entity setup in ERP, not before every submission.

---

## Search Taxpayer's TIN API

**Endpoint:** `GET /api/v1.0/taxpayer/search/tin`
**Rate Limit:** 60 RPM

### Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| taxpayerName | String | Conditional | Business entity name |
| idType | String | Conditional | `NRIC`, `PASSPORT`, `BRN`, `ARMY` |
| idValue | String | Conditional | Actual ID number |
| fileType | String | No | `1` (individual), `2` (non-individual) |

### Valid Search Combinations

1. Taxpayer Name only
2. Taxpayer name + ID Type + ID Value
3. ID Type + ID Value
4. ID Type + ID Value + File Type
5. All parameters (AND logic)

### Response (HTTP 200)

```json
{ "tin": "C1234567890" }
```

Returns single matching TIN. Multiple matches trigger HTTP 400 error.

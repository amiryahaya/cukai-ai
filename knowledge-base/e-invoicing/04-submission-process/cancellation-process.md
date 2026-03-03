# Cancel Document API

> Source: https://sdk.myinvois.hasil.gov.my/einvoicingapi/03-cancel-document/
> Last fetched: 2026-03-02

## Endpoint

**HTTP Method:** PUT
**URL:** `/api/v1.0/documents/state/{UUID}/state`
**Rate Limit:** 12 RPM per Client ID

## Request

### URL Parameter

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| uuid | String | Yes | Unique document identifier |

### Request Body

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| status | String | Yes | Must be set to `cancelled` |
| reason | String | Yes | Cancellation rationale (max 300 characters) |

Example reasons: "Wrong buyer details", "Wrong invoice details"

## Response

### Success (HTTP 200)

| Parameter | Type | Description |
|-----------|------|-------------|
| uuid | String | Document identifier |
| status | String | Returns `Cancelled` |

### Error Responses

| HTTP Status | Error Code | Description |
|------------|-----------|-------------|
| 400 | OperationPeriodOver | Cancellation window expired (72 hours) |
| 400 | IncorrectState | Document already rejected or invalid |
| 400 | ActiveReferencingDocuments | Other documents reference this one |
| 403 | Forbidden | Caller did not issue the document |

## Key Constraints

- **Cancellation is permitted within 72 hours of validation**
- For self-billed invoices, the **buyer** performs cancellation, not the supplier
- Referencing documents (credit notes, debit notes) must be cancelled first before cancelling the referenced document

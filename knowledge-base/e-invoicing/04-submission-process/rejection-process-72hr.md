# Reject Document API

> Source: https://sdk.myinvois.hasil.gov.my/einvoicingapi/04-reject-document/
> Last fetched: 2026-03-02

## Endpoint

**Method:** `PUT`
**URL:** `/api/v1.0/documents/state/{UUID}/state`
**Rate Limit:** 12 RPM per Client ID

## Request

### URL Parameter

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| uuid | String | Yes | Unique document identifier |

### Body Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| status | String | Yes | Must be set to `Rejected` |
| reason | String | Yes | Explanation for rejection (e.g., "Wrong buyer details") |

## Response

### Success (HTTP 200)

Returns document UUID and status `"Requested for Rejection"`.

### Error Responses

| HTTP Code | Error Code | Description |
|-----------|-----------|-------------|
| 400 | OperationPeriodOver | Rejection window has expired |
| 400 | IncorrectState | Document not in valid state |
| 400 | ActiveReferencingDocuments | Document referenced by other docs; reject those first |
| 403 | Forbidden | Caller is not the document recipient |

## Key Constraints

- **Rejection permitted within 72 hours from validation**
- **One rejection per document maximum**
- Intermediaries must have proper taxpayer permissions
- Document remains "Valid" until the **seller cancels** it — rejection is a *request*, not automatic cancellation
- Referencing documents must be rejected first before the referenced document

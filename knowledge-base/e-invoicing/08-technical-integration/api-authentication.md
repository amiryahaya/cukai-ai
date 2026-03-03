# API Authentication

> Source: https://sdk.myinvois.hasil.gov.my/api/07-login-as-taxpayer-system/ and /api/08-login-as-intermediary-system/
> Last fetched: 2026-03-02

## Login as Taxpayer System

**Endpoint:** `POST /connect/token`
**Base URL:** Identity Service (not the main integration API service)
**Rate Limit:** 12 RPM per Client ID

### Request Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `client_id` | String | Yes | ERP system identifier |
| `client_secret` | String | Yes | ERP system credential |
| `grant_type` | String | Yes | Must be `client_credentials` |
| `scope` | String | No | Access scope (e.g., `InvoicingAPI`) |

### Success Response (HTTP 200)

| Field | Type | Description | Example |
|-------|------|-------------|---------|
| `access_token` | JWT | Encoded token for API access | Encoded value |
| `token_type` | String | Authentication scheme | `Bearer` |
| `expires_in` | Number | Token validity (seconds) | `3600` |
| `scope` | String | Granted access scope | `InvoicingAPI` |

### Error Response (HTTP 400)

| Field | Description |
|-------|-------------|
| `error` | `invalid_request`, `invalid_client`, `invalid_grant`, `unauthorised_client`, `unsupported_grant_type`, or `invalid_scope` |
| `error_description` | Human-readable explanation (optional) |
| `error_uri` | Additional information URI (optional) |

### Key Notes

- Token validity: 60 minutes — reuse across requests, do not regenerate per call
- Implement exponential backoff for failed login retries
- Use HTTPS for all calls
- Taxpayer information is embedded in issued tokens

---

## Login as Intermediary System

**Endpoint:** `POST /connect/token`
**Base URL:** Identity Service (not the main integration API service)
**Rate Limit:** 12 RPM per Client ID

Uses OAuth 2.0 client credentials flow.

### Additional Header

| Parameter | Type | Required | Description | Example |
|-----------|------|----------|-------------|---------|
| `onbehalfof` | String | Yes | TIN or ROB of represented taxpayer | `C25845632020` or `IG12345678912:201901234567` |

### Request Body

Same as Taxpayer login: `client_id`, `client_secret`, `grant_type`, `scope`.

### Response

Same format as Taxpayer login.

### Key Notes

- Use separate credentials from taxpayer credentials
- Authentication fails if credentials are invalid or user account is blocked/expired
- Different Client ID and Client Secret required for Production vs Sandbox
- Two Client Secrets are provided for redundancy with simultaneous expiration

## How to Obtain Credentials

Self-provision via MyInvois Portal under "View and Register ERP" section.

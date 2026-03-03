# MyInvois e-Invoice API Overview

> Source: https://sdk.myinvois.hasil.gov.my/einvoicingapi/
> Last fetched: 2026-03-02

## Environment URLs

| Environment | Portal | API |
|------------|--------|-----|
| Production | myinvois.hasil.gov.my | api.myinvois.hasil.gov.my |
| Sandbox | preprod.myinvois.hasil.gov.my | preprod-api.myinvois.hasil.gov.my |

## Available API Endpoints

| # | Endpoint | Description |
|---|----------|-------------|
| 1 | Validate Taxpayer's TIN | Verify Tax Identification Numbers prior to invoice creation and submission |
| 2 | Submit Documents | Transmit one or multiple signed documents to MyInvois |
| 3 | Cancel Document | Withdraw previously issued documents (self-initiated or buyer rejection acceptance) |
| 4 | Reject Document | Buyers decline received invoices and request supplier cancellation |
| 5 | Get Recent Documents | Search documents issued within last 31 days using various filters |
| 6 | Get Submission | Get details of a single submission to check processing status |
| 7 | Get Document | Retrieve document source in XML/JSON with tax authority metadata |
| 8 | Get Document Details | Comprehensive document info including validation outcomes |
| 9 | Search Documents | Search submitted/received documents using multiple filter parameters |
| 10 | Search Taxpayer's TIN | TIN lookup via name, ID details, or file type |
| 11 | Taxpayer's QR Code | Retrieve taxpayer info from Base64-encoded QR code strings |

## Rate Limits Summary

| API Endpoint | RPM/Client ID |
|---|---|
| Login as Taxpayer System | 12 |
| Login as Intermediary System | 12 |
| Submit Documents | 100 |
| Get Submission | 300 |
| Cancel Document | 12 |
| Reject Document | 12 |
| Get Document | 60 |
| Get Document Details | 125 |
| Get Recent Documents | 12 |
| Search Documents | 12 |
| Search Taxpayer's TIN | 60 |
| Taxpayer's QR Code | 60 |

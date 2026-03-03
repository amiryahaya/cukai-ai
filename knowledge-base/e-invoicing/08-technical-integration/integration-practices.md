# Integration Practices

> Source: https://sdk.myinvois.hasil.gov.my/integration-practices/
> Last fetched: 2026-03-02

## Recommended Integration Workflow (Polling Approach)

1. **Authentication:** Login and cache access tokens for 60 minutes
2. **Document Submission:** Submit documents via Submit Documents API → receive submission ID
3. **Status Checking:** Poll Get Submission API with 3-5 second intervals
4. **Completion:** Update internal ERP systems when processing finishes

### Pseudo-code

```
function main():
    token = getTokenFromLoginEndpoint(clientId, clientSecret)
    // Cache token based on expires_in parameter

    base64Document = encodeDocumentToBase64()
    requestBody = appendBase64TorequestBody()
    submissionUID = submitDocuments(requestBody, token)

    submissionStatus = pollSubmissionStatus(submissionUID)

function submitDocuments(requestBody, token):
    response = callSubmitDocumentsAPI(requestBody, token)
    return response.submissionUID

function pollSubmissionStatus(submissionUID):
    inProgress = true
    while inProgress is true:
        submission = callDocumentSubmissionsAPI(submissionUID)
        submissionStatus = submission.overallStatus
        if submissionStatus.isInProgress:
            waitForSomeTime()
        else:
            inProgress = false
            return submissionStatus
```

## Anti-patterns to Avoid

| Practice | Issue |
|----------|-------|
| New auth token per API call | Wastes resources; tokens valid 60 minutes |
| Checking individual document status during submission | Violates workflow; use Get Submission instead |
| Re-submitting without checking results | Triggers duplicate flagging and throttling |
| Excessive Get Recent Documents calls | Subject to throttling; use Search Documents |
| Invalid authentication parameters | Automatically blocked |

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

## Handling Rate Limit Exceeded (HTTP 429)

- Server returns `429 Too Many Requests`
- Response includes `Retry-After` header — wait that duration before retrying

## Sandbox Environment Notes

- Intended for **functional testing** only
- **Lower API rate limits** than production (effective April 28, 2025)
- Data retained for **maximum 3 months**
- Different Client ID and Client Secret required vs production

# Digital Signature Requirements

> Source: https://sdk.myinvois.hasil.gov.my/signature/
> Last fetched: 2026-03-02

## Overview

Documents submitted to MyInvois must be digitally signed using a valid digital certificate issued by a Certificate Authority (CA) in Malaysia. The implementation follows UBL 2.1 standards for both XML and JSON formats.

## Certificate Requirements

### Distinguished Name Elements

| Element | OID | Purpose | Example |
|---------|-----|---------|---------|
| Common Name (CN) | 2.5.4.3 | Company/organization identifier | Company Name Sdn Bhd |
| Country (C) | 2.5.4.6 | 2-letter ISO country code | MY |
| Email (E) | 1.2.840.113549.1.9.1 | Optional contact email | noemail@org.com.my |
| Organization (O) | 2.5.4.10 | Org name (matches CN) | Company Name Sdn Bhd |
| Organization Identifier | 2.5.4.97 | Tax Identification Number | C20830570210 |
| Organization Unit (OU) | 2.5.4.11 | Optional department identifier | — |
| Serial Number | 2.5.4.5 | Business registration number | 202005123456 |

### Key Usage Extensions

- **Key Usage:** Non-Repudiation (40) must be present
- **Enhanced Key Usage:** Document Signing (1.3.6.1.4.1.311.10.3.12) must be present

### Certificate Types

Both types acceptable:
- **Soft certificate** — stored on local machine
- **Roaming certificate** — stored on server

### Certificate Procurement

- Certificates must be issued by authorities listed on MCMC website (MCMC List of Licensees)
- **Organisation** digital certificate required for API submission (not individual)
- Service providers use their **own** certificate for all customers
- Subsidiaries can procure independently or designate headquarters as intermediary
- Certificates have expiration dates — renewal required

## Signature Algorithms & Methods

| Specification | Value |
|--------------|-------|
| Signature Standard | XAdES (XML Advanced Electronic Signature) with timestamp |
| Hashing Algorithm | SHA-256 |
| Signature Algorithm | RSA |
| Profile Type | Enveloped signature |
| Canonicalization | xml-c14n11 |
| Signature Method | `rsa-sha256` |
| Digest Method | `http://www.w3.org/2001/04/xmlenc#sha256` |

## Signature Structure (XML)

```xml
/ubl:Invoice
  /ext:UBLExtensions
    /ext:UBLExtension
      /ext:ExtensionContent
        /sig:UBLDocumentSignatures
          /sac:SignatureInformation
            /ds:Signature[@Id='DocSig']
```

**Extension URI:**
```xml
<ext:ExtensionURI>urn:oasis:names:specification:ubl:dsig:enveloped:xades</ext:ExtensionURI>
```

### Signature Element Components

| Component | Type | Purpose |
|-----------|------|---------|
| SignedInfo | Structure | Transform and digest specifications |
| SignatureValue | base64Binary | RSA-signed document hash |
| KeyInfo | Structure | X.509 certificate data |
| Object | Structure | XAdES qualified properties |

### SignedInfo Algorithms

```xml
<ds:CanonicalizationMethod Algorithm="https://www.w3.org/TR/xml-c14n11/#"/>
<ds:SignatureMethod Algorithm="http://www.w3.org/2001/04/xmldsig-more#rsa-sha256"/>
```

### Document Signed Data Transforms

The signature covers the entire document **except**:
- UBLExtensions section
- Signature elements

```xml
<ds:Transform Algorithm="http://www.w3.org/TR/1999/REC-xpath-19991116">
  <ds:XPath>not(//ancestor-or-self::ext:UBLExtensions)</ds:XPath>
</ds:Transform>
<ds:Transform Algorithm="http://www.w3.org/TR/1999/REC-xpath-19991116">
  <ds:XPath>not(//ancestor-or-self::cac:Signature)</ds:XPath>
</ds:Transform>
<ds:Transform Algorithm="http://www.w3.org/2006/12/xml-c14n11"/>
```

### Computed Properties

| Property | Description |
|----------|-------------|
| Sig | RSA signature of the document hash |
| DocDigest | SHA-256 hash of transformed document content, base64-encoded |
| PropsDigest | SHA-256 hash of XAdES properties object, base64-encoded |
| CertDigest | HEX-SHA256 of certificate information |

### Signing Certificate Properties

Required elements under QualifyingProperties:
- **SigningTime:** UTC timestamp (format: `2024-11-26T18:00:00Z`)
- **CertDigest DigestMethod:** `http://www.w3.org/2001/04/xmlenc#sha256`
- **CertDigest DigestValue:** HEX-SHA256 encoded certificate as base64
- **X509IssuerName:** Certificate CN
- **X509SerialNumber:** Digital certificate serial number

## Signature Validation Rules

1. Valid base64-encoded XAdES structure
2. Signing certificate valid at document submission date
3. Certificate issued to **either**:
   - Document issuer (taxpayer TIN and BRN match certificate and document)
   - Authorized intermediary with matching TIN/BRN and active representative status
4. Valid RSA signature created using Malaysian-approved certification authorities

## Document Versions

- **Version 1.0:** Signature validation disabled (deprecated — will be replaced by v1.1)
- **Version 1.1:** Signature validation enabled — **recommended**

> "Taxpayers may submit documents using document version 1.0 without the requirement for digital signature validation until such time as LHDNM issues an official notice."

## JSON Implementation

UBL 2.1 JSON does not define a specification for digital signatures — support uses transliterated XAdES extension structures.

## Sample Files

- XML with signature: `/files/one-doc-signed.xml`
- JSON with signature: `/files/sample-ul-invoice-2.1-signed.min.json`

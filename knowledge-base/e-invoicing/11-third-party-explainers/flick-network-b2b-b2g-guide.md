# Flick Network B2B & B2G e-Invoicing Malaysia Guide

> Source: https://www.flick.network/en-my/b2b-b2g-e-invoicing-malaysia-guide
> Authority: Third-party (e-invoicing platform provider)
> Last fetched: 2026-03-02
> Use: Reference material — cross-check against official LHDN sources

## Overview

B2B e-invoicing pertains to electronic invoicing among registered businesses, while B2G involves transactions between businesses and government bodies. LHDN requires suppliers to submit invoice data to the MyInvois system for validation before issuing final invoices to customers.

## Scope and Applicability

- All B2B transactions between registered businesses
- All B2G supplies to government ministries, departments, and agencies
- Document types: Standard invoices, credit notes, debit notes, and refund notes
- Transaction values: All values, with no minimum threshold exemptions

## Key Differences from Traditional Invoicing

- **Pre-clearance Requirement**: Invoices must be certified by LHDN before being issued
- Standardized data format (JSON or XML)
- Real-time reporting to tax authorities
- QR code-based authentication mechanism

## Complete Workflow Process

### Step 1: Data Preparation
Companies must assemble mandatory invoice details including:
- Supplier and buyer details with complete TIN information
- Invoice date and number
- Detailed line items with descriptions, quantities, and prices
- Tax calculations and totals
- Payment information

### Step 2: Submission to MyInvois
Two submission methods available:
- **MyInvois Portal**: Web-based interface for manual entry
- **API Integration**: Automated interface for bulk processing

### Step 3: Clearance and Validation
LHDN validates data for completeness and accuracy, generating:
- **Unique Identifier (UID)**: Transaction-specific reference number
- **QR Code**: Machine-readable validation information

### Step 4: Issuance of Invoice
The supplier issues the invoice to the buyer, with the UID and QR code provided by LHDN.

### Step 5: Record Keeping
Both the buyer and seller are required to retain the authenticated e-invoice details on record for a period of **seven years** from the end of the applicable assessment year.

## Technical Requirements

### Data Format Requirements
- Structured XML or JSON format
- Mandatory and optional fields as specified by LHDN
- Specific data validation rules and formats

### API Integration
- REST API architecture
- OAuth 2.0 authentication protocol
- Specific endpoint configurations

### Data Security
- Encryption requirements for data transmission
- Secure storage protocols for sensitive information
- Access control mechanisms

## Compliance Requirements

### Documentation Requirements
- Complete and accurate buyer/seller information
- Proper transaction classification
- Correct tax calculations and reporting

### Timeline Compliance
- Submission of consolidated e-invoices within seven calendar days after month end
- Proper sequencing of related documents (credit/debit notes)
- Timely response to validation errors

### Record Maintenance
- Digital preservation of original validated data
- Proper indexing and retrieval capabilities
- Secure backup and disaster recovery processes

## Validation Process

LHDN's system validates completeness, correct format, and logic of the data. If submitted properly, validation could take seconds.

## Penalties for Non-Compliance

- **Administrative Sanctions**: Fines for submitting late or incorrect information
- **Tax Penalty**: Refusal of input tax recoveries and allowance of expenses
- **Legal Penalties**: Imprisonment for severe violations
- **Business Impact**: Loss of trading privileges with government entities

## ERP Integration

Most leading ERP systems are developing integration modules. Companies should contact their software supplier for timeline of integration implementation.

## System Downtime Contingency

LHDN has established contingency procedures for system downtime, including extended submission deadlines. Businesses should monitor official announcements during such events.

## B2B Transaction Exemptions

The mandate applies to all B2B transactions regardless of value. However, certain specific transactions are exempted from issuing an e-invoice, as per LHDN's latest guidelines.

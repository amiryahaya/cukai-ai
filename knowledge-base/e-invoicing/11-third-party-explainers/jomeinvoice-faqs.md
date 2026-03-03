# JomeInvoice Malaysia e-Invoicing FAQs

> Source: https://jomeinvoice.my/latest-malaysia-e-invoicing-faqs/
> Authority: Third-party (e-invoicing solution provider)
> Last fetched: 2026-03-02
> Use: Reference material — cross-check against official LHDN sources

## Part 1: General FAQs

**Q1. What is an e-invoice?**
A machine-readable digital representation of transactions between supplier and buyer in XML or JSON format per IRBM requirements.

**Q2. What formats does IRBM accept?**
Only XML or JSON formats are acceptable following standards from the e-invoice SDK.

**Q3. What transmission methods exist?**
MyInvois Portal or API; taxpayers can use one or both while avoiding duplicates.

**Q4. Are tax deductions valid without e-invoices?**
Yes, existing documentation remains valid for tax deductions until relevant laws change.

**Q5. Is e-invoicing limited to domestic transactions?**
No, it applies to both domestic and cross-border transactions.

**Q6. Are all businesses required to issue e-invoices?**
Yes, all taxpayers in commercial activities must implement e-invoicing per phased timelines.

**Q7. Are any industries exempt?**
No industries are currently exempt; specific income/expense types may be excluded per guidelines.

**Q8. What's the revenue threshold for implementation?**
Taxpayers with annual turnover below RM1 million are exempt unless linked to related entities meeting RM1M threshold.

**Q9. What are the phased implementation dates?**
- Over RM100M: August 1, 2024
- RM25M–RM100M: January 1, 2025
- RM5M–RM25M: July 1, 2025
- RM1M–RM5M: January 1, 2026

**Q10. How should businesses prepare?**
Focus on assembling expertise, reviewing invoicing processes, and ensuring IT system compatibility.

**Q11. Will IRBM conduct engagement sessions?**
Yes, IRBM actively conducts sessions with industry players and professional bodies.

**Q12. Who to contact for queries?**
Email: einvoice@hasil.gov.my, customer feedback form, 24-hour helpdesk at 03-8682 8000, or MyInvois Live Chat.

**Q13. Are there implementation incentives?**
Yes, tax deductions up to RM50,000 annually for MSME e-invoice consultation fees (2025–2027).

## Part 2: Scope & Process FAQs

**Q14. Must foreign currency transactions convert to RM?**
No, e-invoices can be issued in any currency unless legal requirements mandate RM conversion.

**Q15. How to handle e-invoicing in areas with poor connectivity?**
Consult the nearest IRBM office to discuss solutions.

**Q16. Can self-billed e-invoices be issued without supplier invoice?**
Self-billing is allowed only for specific transactions listed in Section 8.3 of e-invoice guidelines.

**Q17. Are self-billed e-invoices allowed under special circumstances?**
Issuance is limited to scenarios specified in the e-invoice Specific Guideline.

**Q18. Must sales tax exemption details be included?**
Yes, C3 details from Sales Tax (Exemption) Order 2018 must be included when applicable.

**Q19. What buyer details are required?**
Buyers must provide relevant information to the supplier facilitating e-invoice issuance.

**Q20. What TIN format applies to individuals?**
Individual taxpayers must provide TIN with prefix "IG."

**Q21. How to issue e-invoices to non-TIN holders?**
Collect necessary details from foreign buyers and use general TIN code EI00000000020.

**Q22. What TIN applies to foreign suppliers?**
It is the taxpayer's responsibility to verify whether foreign suppliers have specific TINs.

**Q23. Which business registration numbers apply?**
SSM-registered businesses use new 12-digit registration numbers; validation temporarily disabled.

**Q24. What about non-SSM registered taxpayers?**
Use relevant registration numbers from other authorities.

**Q25. When must e-invoices be issued?**
No specific timing required except consolidated invoices (within seven days after month-end).

**Q26. Can consolidated e-invoices be issued?**
Yes, for all transactions unless restricted by specific guidelines.

**Q27. Are draft e-invoices allowed in MyInvois Portal?**
Yes, suppliers can create and store e-invoices in draft form until validation.

**Q28. What are consequences of non-compliance?**
Fines between RM200–RM20,000 or imprisonment up to six months.

**Q29. How long does e-invoice validation take?**
Validation in real-time, typically in less than two seconds.

**Q30. What's validated in e-invoices?**
Format and data structure conformance to IRBM standards.

**Q31. How do invoice numbers work?**
Supplier's invoice number remains unchanged while IRBM assigns Unique Identifier Number (UIN).

**Q32. How should e-invoices be shared?**
Share validated e-invoice or visual representation with embedded QR code.

**Q33. Is sharing with buyers mandatory?**
Suppliers can share either the validated e-invoice or a visual representation, or both.

**Q34. Can e-invoices be edited after validation?**
No, editing prohibited post-validation; cancel within 72 hours and reissue if corrections needed.

**Q35. What's the 72-hour adjustment window?**
Suppliers have 72 hours to cancel a validated e-invoice.

**Q36. How to handle mistakes within 72 hours?**
Cancel and reissue the e-invoice within the 72-hour window.

**Q37. How to adjust e-invoices after 72 hours?**
Issue credit, debit, or refund note e-invoices referencing original UIN.

**Q38. Are there timeframe restrictions on adjustment notes?**
No restrictions on issuing credit/debit/refund note e-invoices.

**Q39. Can one credit note adjust multiple invoices?**
Yes, single credit note e-invoice can adjust multiple original e-invoices.

**Q40. When are refund notes required?**
Refund note e-invoices required for returning money to buyers except overpayment/incorrect payment cases.

## Part 3: MSME FAQs

**Q41. Which MSMEs need e-invoicing?**
MSMEs with annual turnover exceeding RM500,000 must issue e-invoices.

**Q42. Does exemption apply uniformly?**
Exemption applies to all categories except subsidiaries/related companies exceeding RM500,000.

**Q43. MSME implementation timeline?**
Implementation begins January 1st of the second year after exceeding RM500,000.

**Q44. How is annual turnover calculated?**
Based on audited financial statements or tax returns.

**Q45. How do sole proprietors with multiple businesses calculate threshold?**
All sole proprietorship businesses aggregate for RM500,000 threshold calculation.

**Q46. What happens if turnover drops below threshold?**
Once mandated to implement e-invoice, MSMEs must continue even if turnover drops below RM500,000.

## Part 4: Interim Relaxation Period FAQs

**Q47. What's the interim relaxation period?**
6-month grace period allowing consolidated monthly e-invoices instead of individual ones during implementation phases.

**Q48. Does relaxation period timing differ?**
No, starts August 1, 2024 for all phases despite new Income Tax Rules in September 2024.

**Q49. Is the relaxation period mandatory?**
No, businesses ready can issue individual e-invoices immediately without using relaxation period.

**Q50. How often are e-invoices issued during relaxation?**
Businesses must issue consolidated e-invoices on a monthly basis not once at period-end.

**Q51. Self-billed e-invoices for imports during interim period?**
No self-billed e-invoice required if customs clearance obtained before mandatory date.

## Part 5: MyInvois Portal / API FAQs

**Q52. What API types are available?**
Two types: Actual APIs returning real responses and Stub APIs providing mock responses until full availability.

**Q53. How to resolve Error 400 (BadArgument)?**
Error indicates incorrect parameter format; verify TIN format meets required structure.

**Q54. How to fix Error 401 (Unauthorized)?**
Access token expired; generate new token by logging in as taxpayer or intermediary.

**Q55. What causes Error 429 (Too many requests)?**
API receives excessive requests in short timeframe; wait momentarily and retry.

**Q56. Can e-invoices contain negative values?**
Yes, negative values allowed for certain document fields.

**Q57. Are there limits on buyer email addresses?**
No limit provided field doesn't exceed 320 characters.

**Q58. How to reduce XML file size exceeding 300KB?**
Use minification techniques removing unnecessary whitespace, comments, and formatting.

**Q59. How does system detect duplicate e-invoices?**
System checks e-invoice type, issuance date/time, invoice number, and supplier/buyer TINs matching previous submissions.

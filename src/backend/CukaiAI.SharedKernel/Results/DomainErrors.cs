namespace CukaiAI.SharedKernel.Results;

public static class DomainErrors
{
    public static class Auth
    {
        public static Error EmailRequired() =>
            Error.Validation("auth.email_required", "Email is required.");

        public static Error PasswordRequired() =>
            Error.Validation("auth.password_required", "Password is required.");

        public static Error InvalidEmailFormat() =>
            Error.Validation("auth.invalid_email", "Invalid email format.");

        public static Error PasswordTooShort() =>
            Error.Validation("auth.password_too_short", "Password must be at least 8 characters long.");

        public static Error PasswordNoUppercase() =>
            Error.Validation("auth.password_no_uppercase", "Password must contain at least one uppercase letter.");

        public static Error PasswordNoDigit() =>
            Error.Validation("auth.password_no_digit", "Password must contain at least one digit.");

        public static Error EmailAlreadyExists() =>
            Error.Conflict("auth.email_exists", "A user with this email already exists.");

        public static Error InvalidCredentials() =>
            Error.Unauthorized("auth.invalid_credentials", "Invalid email or password.");

        public static Error InvalidRefreshToken() =>
            Error.Unauthorized("auth.invalid_refresh_token", "Invalid or expired refresh token.");

        public static Error UserInactive() =>
            Error.Unauthorized("auth.user_inactive", "User not found or inactive.");

        public static Error UserIdNotInToken() =>
            Error.Unauthorized("auth.user_id_missing", "User ID not found in token.");

        public static Error AccountLocked() =>
            Error.Forbidden("auth.account_locked", "Account temporarily locked due to too many failed login attempts. Try again in 15 minutes.");

        public static Error PasswordNoSpecialChar() =>
            Error.Validation("auth.password_no_special", "Password must contain at least one special character.");

        public static Error RefreshTokenRevoked() =>
            Error.Unauthorized("auth.refresh_token_revoked", "Refresh token has been revoked. Please log in again.");
    }

    public static class User
    {
        public static Error NotFound() =>
            Error.NotFound("user.not_found", "User not found.");

        public static Error InvalidLanguage() =>
            Error.Validation("user.invalid_language", "Invalid language. Use 'EN' or 'BM'.");
    }

    public static class Document
    {
        public static Error NotFound(Guid id) =>
            Error.NotFound("document.not_found", $"Document {id} not found.");

        public static Error NotOwned() =>
            Error.Forbidden("document.not_owned", "Document does not belong to the current user.");

        public static Error NoFileProvided() =>
            Error.Validation("document.no_file", "No file provided.");

        public static Error InvalidDocumentType(string type) =>
            Error.Validation("document.invalid_type", $"Invalid document type '{type}'. Valid types: EAForm, Receipt, InvestmentStatement, Other.");

        public static Error FileTooLarge(int maxMb) =>
            Error.Validation("document.file_too_large", $"File size exceeds the maximum allowed size of {maxMb}MB.");

        public static Error UnsupportedContentType(string contentType) =>
            Error.Validation("document.unsupported_type", $"Unsupported file type '{contentType}'. Allowed types: JPG, PNG, PDF.");

        public static Error NotExtracted() =>
            Error.Validation("document.not_extracted", "Document has not been extracted yet. Please extract first.");

        public static Error ExtractionNotFound() =>
            Error.NotFound("document.extraction_not_found", "Extraction result not found. The document may not have been extracted yet.");

        public static Error DeserializationFailed() =>
            Error.Internal("document.deserialization_failed", "Failed to deserialize extraction result.");

        public static Error ContentMismatch() =>
            Error.Validation("document.content_mismatch", "File content does not match declared content type.");
    }

    public static class FeatureGate
    {
        public static Error DocumentLimitReached(int limit) =>
            Error.RateLimited("feature_gate.document_limit", $"Monthly document upload limit reached ({limit}). Upgrade your plan for more uploads.",
                new Dictionary<string, object> { ["upgradeUrl"] = "/subscription/upgrade" });

        public static Error QueryLimitReached(int limit) =>
            Error.RateLimited("feature_gate.query_limit", $"Daily query limit reached ({limit}). Upgrade your plan for more queries.",
                new Dictionary<string, object> { ["upgradeUrl"] = "/subscription/upgrade" });

        public static Error FormLimitReached(int limit) =>
            Error.RateLimited("feature_gate.form_limit", $"Seasonal form generation limit reached ({limit}). Upgrade your plan for more forms.",
                new Dictionary<string, object> { ["upgradeUrl"] = "/subscription/upgrade" });

        public static Error FormNotAvailable() =>
            Error.Forbidden("feature_gate.form_not_available", "Form generation is not available on the Free plan. Upgrade to Basic or Pro.");

        public static Error PdfExportNotAvailable() =>
            Error.Forbidden("feature_gate.pdf_not_available", "PDF export is not available on the Free plan. Upgrade to Basic or Pro.");
    }

    public static class Form
    {
        public static Error DraftNotFound() =>
            Error.NotFound("form.draft_not_found", "Draft not found.");

        public static Error NoEaForms() =>
            Error.Validation("form.no_ea_forms", "At least one EA form is required.");
    }

    public static class Subscription
    {
        public static Error NotFound() =>
            Error.NotFound("subscription.not_found", "Subscription not found for user.");

        public static Error CannotUpgradeToFree() =>
            Error.Validation("subscription.cannot_upgrade_free", "Cannot upgrade to Free tier. Use downgrade instead.");

        public static Error AlreadyFree() =>
            Error.Validation("subscription.already_free", "Already on the Free plan.");

        public static Error InvalidTier(string tier) =>
            Error.Validation("subscription.invalid_tier", $"Invalid tier '{tier}'. Valid tiers: Basic, Pro.");
    }

    public static class Consent
    {
        public static Error Required() =>
            Error.Forbidden("consent.required", "You must provide PDPA consent before accessing this resource.");

        public static Error AllCategoriesMandatory() =>
            Error.Validation("consent.all_mandatory", "All three consent categories are mandatory. DataCollectionConsent, DataProcessingConsent, and DataStorageConsent must all be true.");

        public static Error AlreadyWithdrawn() =>
            Error.Validation("consent.already_withdrawn", "Consent has already been withdrawn.");
    }

    public static class Chat
    {
        public static Error QuestionRequired() =>
            Error.Validation("chat.question_required", "Question is required.");

        public static Error QuestionTooLong(int maxLength) =>
            Error.Validation("chat.question_too_long", $"Question exceeds maximum length of {maxLength} characters.");
    }
}

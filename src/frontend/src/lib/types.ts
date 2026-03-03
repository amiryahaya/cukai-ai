export interface User {
  id: string;
  email: string;
  fullName: string | null;
  language: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: User;
}

export interface ChatRequest {
  question: string;
  domain?: string;
  language?: string;
}

export interface ChatResponse {
  answer: string;
  citations: Citation[];
  confidence: string;
  disclaimer: string;
}

export interface Citation {
  sourceFile: string;
  sourceUrl: string | null;
}

export interface DocumentDto {
  id: string;
  fileName: string;
  contentType: string;
  fileSizeBytes: number;
  documentType: string;
  status: string;
  assessmentYear: number;
  createdAt: string;
}

export interface ExtractedEAForm {
  employerName: string | null;
  grossSalary: number | null;
  epfEmployee: number | null;
  socsoEmployee: number | null;
  pcbAmount: number | null;
  benefitsInKind: number | null;
  assessmentYear: number;
  fieldConfidence: Record<string, number>;
}

export interface ExtractionResult {
  data: ExtractedEAForm;
  warnings: ValidationWarning[];
}

export interface ValidationWarning {
  field: string;
  message: string;
  severity: string;
}

export interface EBEFormDraft {
  id: string;
  assessmentYear: number;
  employmentIncome: number;
  chargeableIncome: number;
  totalTax: number;
  taxPayable: number;
  reliefs: Record<string, number>;
  computationTrail: ComputationStep[];
}

export interface ComputationStep {
  step: string;
  description: string;
  amount: number;
  formula: string;
}

export interface FieldExplanation {
  fieldName: string;
  value: string;
  source: string;
  explanation: string;
}

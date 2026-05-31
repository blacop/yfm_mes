import http from './http'

export interface ReviewRequest {
  code: string
  language: string
  context?: string
}

export interface ReviewIssue {
  severity: 'Critical' | 'Warning' | 'Info'
  category: string
  line?: number
  message: string
  suggestion?: string
}

export interface ReviewResult {
  summary: string
  score: number
  issues: ReviewIssue[]
  aiProvider: string
  aiModel: string
  durationMs: number
  criticalCount: number
  warningCount: number
  infoCount: number
}

export interface AiStatus {
  activeProvider: string
  model: string
  hasKey: boolean
  maskedKey: string
}

export const codeReviewApi = {
  review: (req: ReviewRequest): Promise<{ data: ReviewResult }> =>
    http.post('/code-review/review', req),

  getAiStatus: (): Promise<{ data: AiStatus }> =>
    http.get('/ai-settings'),

  setApiKey: (apiKey: string): Promise<{ data: unknown }> =>
    http.put('/ai-settings/api-key', { apiKey }),
}

/** @deprecated use codeReviewApi.review */
export function reviewCode(req: ReviewRequest): Promise<{ data: ReviewResult }> {
  return codeReviewApi.review(req)
}

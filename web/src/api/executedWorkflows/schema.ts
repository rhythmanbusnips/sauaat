// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
export interface DownloadExecutedWorkflowParams {
  executionId?: string
  workflowId?: string
  jobId?: string
}

export interface DownloadExecutedWorkflowResult {
  blob: Blob
  filename: string
}

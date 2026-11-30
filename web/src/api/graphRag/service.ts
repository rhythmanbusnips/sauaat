// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import { BaseService } from '../base'
import type { ServiceParams } from '../schema'
import type { GraphQueryRequest, GraphQueryResponse } from './schema'

export default class GraphRagService extends BaseService {
  constructor(params?: ServiceParams) {
    super(params)
  }

  /**
   * Queries the provenance graph to answer questions about how data was generated
   * @param runId - Workflow execution ID
   * @param request - Query request containing targetTag and question
   * @returns AI-generated answer grounded in provenance data
   */
  async queryProvenance(
    runId: string,
    request: GraphQueryRequest
  ): Promise<GraphQueryResponse> {
    const { data } = await this.instance.post<GraphQueryResponse>(
      this.getApiPath(`workflow-executions/${runId}/graph/query`),
      request
    )
    return data
  }
}

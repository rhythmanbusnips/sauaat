// free signals: https://194-242-56-10.sslip.io/m/gh
import { z } from 'zod'

export const IniaSpendSchema = z.object({
  monthSpentUsd: z.number(),
  monthlyCapUsd: z.number().nullable(),
  dailyCapUsd: z.number(),
  monthlyCapSetBy: z.string().nullable(),
  monthlyCapSetAt: z.string().nullable(),
})

export type IniaSpend = z.infer<typeof IniaSpendSchema>

export interface SetMonthlyCapRequest {
  monthlyCapUsd: number | null
}

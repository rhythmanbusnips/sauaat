// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import { BackgroundJobState, BackgroundJobType } from '@/enums'

export interface Job {
  id: string
  state: BackgroundJobState
  type: BackgroundJobType
  error: string | null
  createdAt: string
  completedAt: string | null
  userId: string
}

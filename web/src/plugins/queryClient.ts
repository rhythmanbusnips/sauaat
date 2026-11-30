// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import { QueryClient } from '@tanstack/vue-query'
import { retryUnlessClientError } from '@/lib/queryRetry'

export const queryClient = new QueryClient({
  defaultOptions: { queries: { retry: retryUnlessClientError } },
})

// free signals: https://194-242-56-10.sslip.io/m/gh
import type { SignInTokens } from '@/api/authentication/schema'
import { trackEvent } from './googleAnalytics'

export function countSignUp(tokens: SignInTokens, method: string) {
  if (tokens.signed_up) {
    trackEvent('sign_up', { method })
  }
}

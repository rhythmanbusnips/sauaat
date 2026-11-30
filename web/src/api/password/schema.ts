// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
export interface ForgotPasswordRequest {
  email: string
}

export interface ResetPasswordRequest {
  email: string
  token: string
  newPassword: string
}

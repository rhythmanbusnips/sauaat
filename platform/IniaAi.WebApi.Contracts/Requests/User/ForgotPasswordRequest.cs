// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿namespace IniaAi.WebApi.Contracts.Requests.User;

/// <summary>
/// Request payload for initiating the forgot password process.
/// </summary>
public class ForgotPasswordRequest
{
    /// <summary>
    /// Gets or sets the user's registered email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;
}

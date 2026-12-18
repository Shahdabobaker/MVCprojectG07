namespace MVCprojectG02.Services;

public static class EmailTemplates
{
    public static string ResetPassword(string name, string link)
    {
        return $"""
            <div style="font-family:Arial,sans-serif;max-width:520px;margin:auto;padding:24px;border:1px solid #e5e7eb;border-radius:12px">
                <h2 style="color:#1B2A8A">Gym Management</h2>
                <h3>Reset your password</h3>
                <p>Hi {name}, we got a request to reset the password of your staff account.</p>
                <p>
                    <a href="{link}" style="background:#1B2A8A;color:#fff;padding:12px 22px;border-radius:8px;text-decoration:none">Reset password</a>
                </p>
                <p style="color:#6b7280;font-size:13px">If you didn't request this, ignore this email.</p>
            </div>
            """;
    }
}
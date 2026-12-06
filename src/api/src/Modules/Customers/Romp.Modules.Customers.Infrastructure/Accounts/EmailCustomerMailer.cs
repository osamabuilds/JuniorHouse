using Microsoft.Extensions.Options;
using Romp.BuildingBlocks.Email;
using Romp.Modules.Customers.Application;
using Romp.Modules.Customers.Application.Accounts;
using Romp.Modules.Customers.Domain.Accounts;

namespace Romp.Modules.Customers.Infrastructure.Accounts;

/// <summary>
/// Renders and sends the two link emails through the shared <see cref="IEmailSender"/> (ADR 0022). Links point at the storefront
/// (<c>Customers:PublicBaseUrl</c>), never at a host taken from a request. Every interpolated value is HTML-encoded; a plain-text twin is
/// always sent. These are transactional messages: no marketing content and no unsubscribe header.
/// </summary>
public sealed class EmailCustomerMailer(IEmailSender sender, IOptions<CustomersOptions> options) : ICustomerMailer
{
    public Task SendVerificationAsync(string toEmail, string firstName, SecretString token, CancellationToken cancellationToken)
    {
        var link = Link("account/verify-email", token);
        return Send(
            toEmail,
            "Confirm your email address",
            $"Hello {firstName}, please confirm your email",
            firstName,
            "Please confirm your email address so we can reach you about your orders.",
            "Confirm my email",
            link,
            "This link works once and expires in 24 hours. If you did not create an account, you can ignore this email.",
            cancellationToken);
    }

    public Task SendPasswordResetAsync(string toEmail, string firstName, SecretString token, CancellationToken cancellationToken)
    {
        var link = Link("account/reset-password", token);
        return Send(
            toEmail,
            "Set a new password",
            "Set a new password",
            firstName,
            "We received a request to set a new password for your account.",
            "Set a new password",
            link,
            "This link works once and expires in 60 minutes. If you did not ask for it, you can ignore this email; your password has not changed.",
            cancellationToken);
    }

    private string Link(string path, SecretString token) =>
        $"{options.Value.PublicBaseUrl.TrimEnd('/')}/{path}?token={Uri.EscapeDataString(token.Reveal())}";

    private Task Send(string to, string subject, string heading, string firstName, string intro, string action, string link, string footer, CancellationToken cancellationToken)
    {
        var text = $"Hello {firstName},\n\n{intro}\n\n{action}: {link}\n\n{footer}\n";
        // The brand shell from the shared building blocks (handoff/email): the heading, the sentence, the one marigold button, the small print.
        var html = BrandedEmail.Document(
            subject,
            footer,
            BrandedEmail.Heading(heading) + BrandedEmail.Paragraph(intro) + BrandedEmail.Button(action, link) + BrandedEmail.Paragraph(footer));
        return sender.SendAsync(new EmailMessage(to, subject, text, html), cancellationToken);
    }
}

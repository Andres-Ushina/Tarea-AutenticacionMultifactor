using System.Globalization;
using System.Text.Encodings.Web;
using NorthwindWeb.Models;

namespace NorthwindWeb.Services;

public static class CustomerCreatedEmailTemplate
{
    public static string Render(Customer customer, DateTimeOffset generatedAt)
    {
        var generatedDate = generatedAt.ToString(
            "yyyy-MM-dd HH:mm:ss 'UTC'", CultureInfo.InvariantCulture);

        return $$"""
            <!doctype html>
            <html lang="es">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
            </head>
            <body style="margin:0;padding:24px;background-color:#f3f4f6;font-family:Arial,sans-serif;color:#1f2937;">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:640px;margin:0 auto;background:#ffffff;border-collapse:collapse;">
                <tr>
                  <td style="padding:24px;background:#1f4e79;color:#ffffff;">
                    <h1 style="margin:0;font-size:24px;">Northwind</h1>
                    <p style="margin:8px 0 0;">Nuevo cliente registrado</p>
                  </td>
                </tr>
                <tr>
                  <td style="padding:24px;">
                    <h2 style="margin:0 0 16px;font-size:20px;">Cliente {{Encode(customer.CustomerId)}}</h2>
                    <p style="margin:0 0 20px;">Se registró correctamente un nuevo cliente en Northwind.</p>
                    <table role="presentation" width="100%" cellpadding="8" cellspacing="0" style="border-collapse:collapse;">
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Empresa</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(customer.CompanyName)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Contacto</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(customer.ContactName)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Cargo</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(customer.ContactTitle)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Ciudad / País</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(customer.City)}} / {{Encode(customer.Country)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Teléfono</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(customer.Phone)}}</td></tr>
                    </table>
                    <p style="margin:20px 0 0;color:#6b7280;font-size:13px;">Fecha de generación: {{generatedDate}}</p>
                  </td>
                </tr>
                <tr>
                  <td style="padding:16px 24px;background:#f9fafb;color:#6b7280;font-size:12px;">
                    Notificación automática de Northwind. Por favor, no respondas a este mensaje.
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;
    }

    private static string Encode(string? value) =>
        HtmlEncoder.Default.Encode(
            string.IsNullOrWhiteSpace(value) ? "No especificado" : value);
}

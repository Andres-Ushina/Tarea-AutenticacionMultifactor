using System.Globalization;
using System.Text.Encodings.Web;
using NorthwindWeb.Models;

namespace NorthwindWeb.Services;

public static class OrderCreatedEmailTemplate
{
    public static string Render(
        Order order, string customerName, DateTimeOffset generatedAt)
    {
        var orderDate = order.OrderDate?.ToString(
            "yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "No especificada";
        var freight = order.Freight?.ToString(
            "0.00", CultureInfo.InvariantCulture) ?? "No especificado";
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
                    <p style="margin:8px 0 0;">Nuevo pedido registrado</p>
                  </td>
                </tr>
                <tr>
                  <td style="padding:24px;">
                    <h2 style="margin:0 0 16px;font-size:20px;">Pedido #{{order.OrderId}}</h2>
                    <p style="margin:0 0 20px;">Se registró correctamente un nuevo pedido en Northwind.</p>
                    <table role="presentation" width="100%" cellpadding="8" cellspacing="0" style="border-collapse:collapse;">
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Cliente</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(customerName)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>ID del cliente</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(order.CustomerId)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Fecha del pedido</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{orderDate}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Destinatario</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(order.ShipName)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Dirección de envío</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(order.ShipAddress)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Ciudad / País</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{Encode(order.ShipCity)}} / {{Encode(order.ShipCountry)}}</td></tr>
                      <tr><td style="border-bottom:1px solid #e5e7eb;"><strong>Flete</strong></td><td style="border-bottom:1px solid #e5e7eb;">{{freight}}</td></tr>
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
            string.IsNullOrWhiteSpace(value) ? "Not specified" : value);
}

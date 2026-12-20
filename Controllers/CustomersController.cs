using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NorthwindWeb.Data;
using NorthwindWeb.Models;
using NorthwindWeb.Services;

namespace NorthwindWeb.Controllers
{
    public class CustomersController : Controller
    {
        private readonly NorthwindContext _context;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(
            NorthwindContext context,
            IEmailSender emailSender,
            IConfiguration configuration,
            ILogger<CustomersController> logger)
        {
            _context = context;
            _emailSender = emailSender;
            _configuration = configuration;
            _logger = logger;
        }

        // GET: Customers realiza las consultas a la base de datos y devuelve la lista de clientes que se encuentran en la ciudad de Londres

       
       
        public async Task<IActionResult> Index()
        {
            var clientes = _context.Customers
                .Where(c => (c.Country == "Germany" || c.Country == "France")
                            && c.CompanyName.StartsWith("A"))
                .OrderBy(c => c.Country)
                .ThenBy(c => c.City)
                .ThenByDescending(c => c.CompanyName)
                .Take(10);

            return View(await clientes.ToListAsync());
        }



        // GET: Customers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")]
            Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            await SendCustomerCreatedNotificationAsync(customer);
            return RedirectToAction(nameof(Details), new { id = customer.CustomerId });
        }

        private async Task SendCustomerCreatedNotificationAsync(Customer customer)
        {
            var recipient = _configuration["Email:NotificationRecipient"];
            if (string.IsNullOrWhiteSpace(recipient))
            {
                recipient = _configuration["Email:Username"];
            }

            if (string.IsNullOrWhiteSpace(recipient))
            {
                _logger.LogError(
                    "Customer {CustomerId} was saved, but no notification recipient is configured.",
                    customer.CustomerId);
                SetCustomerNotificationStatus(
                    "El cliente se guardó, pero no hay destinatario configurado.",
                    failed: true);
                return;
            }

            try
            {
                var html = CustomerCreatedEmailTemplate.Render(
                    customer, DateTimeOffset.UtcNow);
                await _emailSender.SendEmailAsync(
                    recipient,
                    $"Northwind: nuevo cliente {customer.CustomerId}",
                    html);

                SetCustomerNotificationStatus(
                    $"El cliente {customer.CustomerId} se guardó y se envió la notificación.",
                    failed: false);
            }
            catch (Exception ex) when (
                ex is SmtpCommandException
                or SmtpProtocolException
                or OperationCanceledException
                or TimeoutException
                or SocketException
                or IOException
                or AuthenticationException
                or InvalidOperationException
                or FormatException
                or MimeKit.ParseException)
            {
                _logger.LogError(
                    ex,
                    "Customer {CustomerId} was saved, but its notification email could not be sent.",
                    customer.CustomerId);
                SetCustomerNotificationStatus(
                    $"El cliente {customer.CustomerId} se guardó, pero no se pudo enviar el correo. Revise la conectividad y configuración SMTP.",
                    failed: true);
            }
        }

        private void SetCustomerNotificationStatus(string message, bool failed)
        {
            TempData["CustomerNotificationStatus"] = message;
            TempData["CustomerNotificationFailed"] = failed;
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(string id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
    }
}

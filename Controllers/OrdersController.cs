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
    public class OrdersController : Controller
    {
        private readonly NorthwindContext _context;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(
            NorthwindContext context,
            IEmailSender emailSender,
            IConfiguration configuration,
            ILogger<OrdersController> logger)
        {
            _context = context;
            _emailSender = emailSender;
            _configuration = configuration;
            _logger = logger;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var northwindContext = _context.Orders.Include(o => o.Customer).Include(o => o.Employee).Include(o => o.ShipViaNavigation);
            return View(await northwindContext.ToListAsync());
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId");
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId");
            return View();
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (ModelState.IsValid)
            {
                var customer = string.IsNullOrWhiteSpace(order.CustomerId)
                    ? null
                    : await _context.Customers
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);

                _context.Add(order);
                await _context.SaveChangesAsync();

                await SendOrderCreatedNotificationAsync(
                    order, customer?.CompanyName ?? order.CustomerId ?? "Not specified");
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            return View(order);
        }

        private async Task SendOrderCreatedNotificationAsync(
            Order order, string customerName)
        {
            var recipient = _configuration["Email:NotificationRecipient"];
            if (string.IsNullOrWhiteSpace(recipient))
            {
                recipient = _configuration["Email:Username"];
            }

            if (string.IsNullOrWhiteSpace(recipient))
            {
                _logger.LogError(
                    "Order {OrderId} was saved, but no notification recipient is configured.",
                    order.OrderId);
                SetOrderNotificationStatus(
                    "El pedido se guardó, pero no hay destinatario configurado. Configure Email:NotificationRecipient.",
                    failed: true);
                return;
            }

            try
            {
                var html = OrderCreatedEmailTemplate.Render(
                    order, customerName, DateTimeOffset.UtcNow);
                await _emailSender.SendEmailAsync(
                    recipient,
                    $"Northwind order #{order.OrderId} registered",
                    html);

                SetOrderNotificationStatus(
                    $"El pedido #{order.OrderId} se guardó y se envió el correo de notificación.",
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
                    "Order {OrderId} was saved, but its notification email could not be sent.",
                    order.OrderId);
                SetOrderNotificationStatus(
                    $"El pedido #{order.OrderId} se guardó, pero no se pudo enviar el correo. Revise la configuración y conectividad SMTP.",
                    failed: true);
            }
        }

        private void SetOrderNotificationStatus(string message, bool failed)
        {
            TempData["OrderNotificationStatus"] = message;
            TempData["OrderNotificationFailed"] = failed;
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(short id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
    }
}

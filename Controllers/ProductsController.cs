using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using NorthwindWeb.Data;
using NorthwindWeb.Models;

using Microsoft.AspNetCore.Authorization;

namespace NorthwindWeb.Controllers
{
    public class ProductsController : Controller
    {
        private readonly NorthwindContext _context;

        public ProductsController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
                
            //Ejercicio 32    
                // ViewBag.CategoryCant = await _context.Categories
                //     .Select(c => new
                //     {
                //         CategoryName = c.CategoryName,
                //         ProductCount = c.Products.Count()
                //     })
                //     .OrderByDescending(c => c.ProductCount)
                //     .ThenBy(c => c.CategoryName)
                //     .ToListAsync();
    
                // var products = await _context.Products
                // .Include(p => p.Category)
                // .Include(p => p.Supplier)
                // .Where(p => p.Category != null
                //     && p.Category.CategoryName == "Beverages")
                // .OrderByDescending(p => p.UnitPrice)
                // .Take(5)
                // .ToListAsync();
            
            //Ejercicio 33
            // ViewBag.concat = await _context.Suppliers
            //     .Select(s => new
            //     {
            //         CompanyName = s.CompanyName,
            //         ProductCount = s.Products.Count()

            //     })
            //     .OrderByDescending(s => s.ProductCount)
            //     .ThenBy(s => s.CompanyName)
            //     .Take(5)
            //     .ToListAsync();
            
            // var products = await _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Supplier != null
            //             && p.Supplier.Country == "France")
            //     .OrderBy(p => p.ProductName)
            //     .Take(5)
            //     .ToListAsync();

            //Ejercicio 34
        //    ViewBag.Reporte = await _context.Categories
        //         .Select(c => new
        //         {
        //             CategoryName = c.CategoryName,
        //             TotalUnitsInStock = c.Products.Sum(p => (int?)p.UnitsInStock) ?? 0,
        //             ProductCount = c.Products.Count()
        //         })
        //         .OrderByDescending(c => c.TotalUnitsInStock)
        //         .ThenBy(c => c.CategoryName)
        //         .ToListAsync();

        //     var products = await _context.Products
        //         .Include(p => p.Category)
        //         .Include(p => p.Supplier)
        //         .OrderByDescending(p => p.UnitsInStock)
        //         .ThenBy(p => p.ProductName)
        //         .Take(5)
        //         .ToListAsync();



        //Ejercicio 35
        // ViewBag.Reporte = await _context.Suppliers
        //     .Select(s => new
        //     {
                
        //     }) 
        //     .ToListAsync();


        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .Where(p => p.UnitPrice > 20m)
        //     .Take(5)
        //     .ToListAsync();

        //competencia
        // ViewBag.Reporte = await _context.Products
        //     .Where(p => p.Supplier != null && p.Supplier.Country != null)
        //     .GroupBy(p => p.Supplier!.Country)
        //     .Select(g => new
        //     {
        //         Country = g.Key,
        //         ProductCount = g.Count(),
        //         AveragePrice = g.Average(p => p.UnitPrice)
        //     })
        //     .OrderByDescending(x => x.ProductCount)
        //     .ThenBy(x => x.Country)
        //     .Take(5)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .Where(p => p.UnitPrice > 20m)
        //     .Take(5)
        //     .ToListAsync();


        //Ejercicio de competencia
        // var clientesFiltrados = _context.Customers.Where(c =>
        //     c.ContactName != null &&
        //     c.City != null &&
        //     c.ContactName.ToLower().Contains("a") &&
        //     (c.City.ToLower().StartsWith("s") ||
        //     c.City.ToLower().StartsWith("l")));

        // var clientes = await _context.Customers
        //     .OrderBy(c => c.Country)
        //     .ThenByDescending(c => c.City)
        //     .ThenBy(c => c.CompanyName)
        //     .Take(5)
        //     .ToListAsync();


        //Ejercicio de competencia
        // var products = await _context.Customers
        //     .Where(p => p.CustomerId != null
        //             &&  EF.Functions.ILike(p.CustomerId.CompanyName, "%s")
        //             &&  EF.Functions.ILike(p.Supplier.CompanyName, "%0" ))
        //     .OrderByDescending(p => p.Supplier!.Country)
        //     .ThenBy(p => p.Supplier!.City)
        //     .OrderBy(p => p.Supplier!.CompanyName)
        //     .Skip(1)
        //     .Take(3)


        // var products = await _context.Customers
        //     .Where(c => c.ContactTitle != null
        //             && c.ContactTitle == "%sales%"
        //             && c.CompanyName == "%a%")


        //     .ToListAsync();

        //Ejercicio de competencia
        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Where(p => p.Category != null
        //         && p.Category.Description != null
        //         && (EF.Functions.ILike(p.Category.Description, "%fish%")
        //             || EF.Functions.ILike(p.Category.Description, "%sweet%"))
        //         && p.UnitPrice <= 30m)
        //     .OrderBy(p => p.Category!.CategoryName)
        //     .ThenBy(p => p.UnitPrice)
        //     .ThenBy(p => p.ProductId)
        //     .Skip(3)
        //     .Take(3)
        //     .ToListAsync(); 

        //Ejercicio 35
        // ViewBag.Reporte35 = await _context.Products
        //     .Where(p => p.Supplier != null && p.Supplier.Country != null)
        //     .GroupBy(p => p.Supplier!.Country)
        //     .Select(g => new
        //     {
        //         Country = g.Key,
        //         ProductCount = g.Count(),
        //         AveragePrice = g.Average(p => p.UnitPrice)
        //     })
        //     .OrderByDescending(x => x.ProductCount)
        //     .ThenBy(x => x.Country)
        //     .Take(5)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .Where(p => p.UnitPrice > 20m)
        //     .OrderByDescending(p => p.UnitPrice)
        //     .ThenBy(p => p.ProductName)
        //     .Take(5)
        //     .ToListAsync();


        //Ejercicio 36
        // ViewBag.Reporte36 = await (from p in _context.Products
        //                            join c in _context.Categories on p.CategoryId equals (short?)c.CategoryId
        //                            orderby p.UnitPrice descending, p.ProductName ascending
        //                            select new
        //                            {
        //                                ProductName = p.ProductName,
        //                                CategoryName = c.CategoryName,
        //                                UnitPrice = p.UnitPrice
        //                            })
        //     .Take(7)
        //     .ToListAsync();
 


        //Ejercicio 37
        // ViewBag.Reporte37 = await (from p in _context.Products
        //     join s in _context.Suppliers on p.SupplierId equals (short?)s.SupplierId
        //     where s.Country == "UK"
        //     orderby s.City ascending, p.UnitPrice descending
        //     select new
        //     {
        //         ProductName = p.ProductName,
        //         SupplierName = s.CompanyName,
        //         City = s.City,
        //         UnitPrice = p.UnitPrice
        //     })
        //     .Take(5)
        //     .ToListAsync();

        //Ejercicio 38
        // ViewBag.Reporte38 = await _context.Categories
        //     .Select(c => new
        //     {
        //         CategoryName = c.CategoryName,
        //         ProductCount = c.Products.Count()
        //     })
        //     .OrderByDescending(x => x.ProductCount)
        //     .ThenBy(x => x.CategoryName)
        //     .ToListAsync();
        
        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();

        //Ejercicio 39
        // ViewBag.Reporte = await (from s in _context.Suppliers
        //     join p in _context.Products on (short?)s.SupplierId equals p.SupplierId
        //     where s.Country != null
        //     group p by s.Country into g
        //     select new
        //     {
        //         Country = g.Key,
        //         ProductCount = g.Count()
        //     })
        //     .OrderByDescending(x => x.ProductCount)
        //     .ThenBy(x => x.Country)
        //     .Take(5)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();




        //Ejercicio 40
        // ViewBag.Reporte = await (from p in _context.Products
        //     join s in _context.Suppliers on p.SupplierId equals (short?)s.SupplierId
        //     where s.Country == "Germany" && p.UnitPrice > 10m
        //     orderby s.CompanyName ascending, p.UnitPrice descending
        //     select new
        //     {
        //         ProductName = p.ProductName,
        //         SupplierName = s.CompanyName,
        //         City = s.City,
        //         ContactTitle = s.ContactTitle,
        //         UnitPrice = p.UnitPrice
        //     })
        //     .Take(6)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .Where(p => p.Supplier != null && p.Supplier.Country == "Germany" && p.UnitPrice > 10m)
        //     .OrderBy(p => p.Supplier!.CompanyName)
        //     .ThenByDescending(p => p.UnitPrice)
        //     .Take(6)
        //     .ToListAsync();



        //Ejercicio 41
        // ViewBag.Reporte = await (from o in _context.Orders
        //     join c in _context.Customers on o.CustomerId equals c.CustomerId
        //     where o.OrderDate != null
        //     orderby o.OrderDate descending, o.OrderId descending
        //     select new
        //     {
        //         OrderId = o.OrderId,
        //         OrderDate = o.OrderDate,
        //         CompanyName = c.CompanyName,
        //         Country = c.Country
        //     })
        //     .Take(8)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();




        //Ejercicio 42
        // ViewBag.Reporte = await (from o in _context.Orders
        //     join s in _context.Shippers on o.ShipVia equals (short?)s.ShipperId
        //     where o.OrderDate != null
        //     orderby o.OrderDate descending, o.OrderId descending
        //     select new
        //     {
        //         OrderId = o.OrderId,
        //         OrderDate = o.OrderDate,
        //         ShipperName = s.CompanyName,
        //         ShipCity = o.ShipCity
        //     })
        //     .Take(10)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();



        //Ejercicio 43
        // ViewBag.Reporte = await (from o in _context.Orders
        //     join e in _context.Employees on o.EmployeeId equals (short?)e.EmployeeId
        //     where o.OrderDate != null
        //     orderby o.OrderDate descending, o.OrderId descending
        //     select new
        //     {
        //         OrderId = o.OrderId,
        //         OrderDate = o.OrderDate,
        //         FirstName = e.FirstName,
        //         LastName = e.LastName
        //     })
        //     .Take(7)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();



        //Ejercicio 44
        // ViewBag.Reporte = await (from d in _context.OrderDetails
        //     join p in _context.Products on d.ProductId equals p.ProductId
        //     orderby d.Quantity descending, d.OrderId ascending
        //     select new
        //     {
        //         OrderId = d.OrderId,
        //         ProductName = p.ProductName,
        //         Quantity = d.Quantity,
        //         UnitPrice = d.UnitPrice
        //     })
        //     .Take(8)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();



        //Ejercicio 45
        // ViewBag.Reporte = await (from d in _context.OrderDetails
        //     join p in _context.Products on d.ProductId equals p.ProductId
        //     group d by new { p.ProductId, p.ProductName } into g
        //     orderby g.Sum(d => d.Quantity) descending, g.Key.ProductName ascending
        //     select new
        //     {
        //         ProductId = g.Key.ProductId,
        //         ProductName = g.Key.ProductName,
        //         TotalUnits = g.Sum(d => d.Quantity)
        //     })
        //     .Take(5)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();




        //Ejercicio 46
        // ViewBag.Reporte = await (from c in _context.Customers
        //     join o in _context.Orders on c.CustomerId equals o.CustomerId
        //     group o by new { c.CustomerId, c.CompanyName } into g
        //     orderby g.Count() descending, g.Key.CompanyName ascending
        //     select new
        //     {
        //         CompanyName = g.Key.CompanyName,
        //         OrderCount = g.Count()
        //     })
        //     .Take(5)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();





        //Ejercicio 47
        // ViewBag.Reporte = await (from p in _context.Products
        //     join c in _context.Categories on p.CategoryId equals (short?)c.CategoryId
        //     join s in _context.Suppliers on p.SupplierId equals (short?)s.SupplierId
        //     where c.CategoryName == "Seafood"
        //     orderby s.Country ascending, s.CompanyName descending, p.UnitPrice descending
        //     select new
        //     {
        //         ProductName = p.ProductName,
        //         CategoryName = c.CategoryName,
        //         SupplierName = s.CompanyName,
        //         Country = s.Country,
        //         UnitPrice = p.UnitPrice
        //     })
        //     .Take(7)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .Where(p => p.Category != null && p.Category.CategoryName == "Seafood")
        //     .OrderBy(p => p.Supplier!.Country)
        //     .ThenByDescending(p => p.Supplier!.CompanyName)
        //     .ThenByDescending(p => p.UnitPrice)
        //     .Take(7)
        //     .ToListAsync();



        //Ejercicio 48
        // var recentOrderIds = _context.Orders
        //     .Where(o => o.OrderDate != null)
        //     .OrderByDescending(o => o.OrderDate)
        //     .ThenByDescending(o => o.OrderId)
        //     .Select(o => o.OrderId)
        //     .Take(3);

        // ViewBag.Reporte = await (from o in _context.Orders
        //     join d in _context.OrderDetails on o.OrderId equals d.OrderId
        //     join p in _context.Products on d.ProductId equals p.ProductId
        //     where recentOrderIds.Contains(o.OrderId)
        //     orderby o.OrderDate descending, o.OrderId descending, p.ProductName ascending
        //     select new
        //     {
        //         OrderId = o.OrderId,
        //         OrderDate = o.OrderDate,
        //         ProductName = p.ProductName,
        //         Quantity = d.Quantity
        //     })
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();




        //Ejercicio 49
        // ViewBag.Reporte = await (from c in _context.Customers
        //     join o in _context.Orders on c.CustomerId equals o.CustomerId
        //     join d in _context.OrderDetails on o.OrderId equals d.OrderId
        //     group d by new { c.CustomerId, c.CompanyName } into g
        //     orderby g.Sum(d => d.Quantity) descending, g.Key.CompanyName ascending
        //     select new
        //     {
        //         CompanyName = g.Key.CompanyName,
        //         TotalUnits = g.Sum(d => d.Quantity)
        //     })
        //     .Take(5)
        //     .ToListAsync();

        // var products = await _context.Products
        //     .Include(p => p.Category)
        //     .Include(p => p.Supplier)
        //     .ToListAsync();




        //Ejercicio 50
        var mostSoldProduct = _context.OrderDetails
            .GroupBy(d => d.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalUnits = g.Sum(d => d.Quantity)
            })
            .OrderByDescending(x => x.TotalUnits)
            .ThenBy(x => x.ProductId)
            .Take(1);

        ViewBag.Reporte = await (from total in mostSoldProduct
            join p in _context.Products on total.ProductId equals p.ProductId
            join d in _context.OrderDetails on p.ProductId equals d.ProductId
            join o in _context.Orders on d.OrderId equals o.OrderId
            join c in _context.Customers on o.CustomerId equals c.CustomerId
            group new { d, p.ProductName } by new
            {
                total.ProductId,
                total.TotalUnits,
                p.ProductName,
                c.CustomerId,
                c.CompanyName
            } into g
            orderby g.Sum(x => x.d.Quantity) descending,
                g.Key.CompanyName ascending,
                g.Key.CustomerId ascending
            select new
            {
                ProductName = g.Key.ProductName,
                CustomerCompany = g.Key.CompanyName,
                UnitsAcquired = g.Sum(x => x.d.Quantity),
                ProductTotalUnits = g.Key.TotalUnits,
                Explanation = "Se elige el producto con mayor venta total y, para ese producto, el cliente con mayor suma de unidades."
            })
            .Take(1)
            .ToListAsync();

        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .ToListAsync();


            return View(products);

            

        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        [Authorize(Roles = "Administrador,Vendedor")] // Solo usuarios con rol "Administrador" o "Vendedor" pueden acceder a esta acción
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "CompanyName");
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Vendedor")] // Solo usuarios con rol "Administrador" o "Vendedor" pueden acceder a esta acción
        public async Task<IActionResult> Create([Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "CompanyName", product.SupplierId);
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "CompanyName", product.SupplierId);
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId))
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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "CompanyName", product.SupplierId);
            return View(product);
        }

        // GET: Products/Delete/5
        [Authorize(Roles = "Administrador")] // Solo usuarios con rol "Administrador" pueden acceder a esta acción

        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")] // Solo usuarios con rol "Administrador" pueden acceder a esta acción
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(short id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}

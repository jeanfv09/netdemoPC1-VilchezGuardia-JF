using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using netdemoPC1_VilchezGuardia_JF.Data;
using netdemoPC1_VilchezGuardia_JF.ViewModels;

namespace netdemoPC1_VilchezGuardia_JF.Controllers
{
    public class SimuladorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CultureInfo _esPE = new("es-PE");

        public SimuladorController(ApplicationDbContext context) => _context = context;

        // GET: /Simulador?productId=5
        [HttpGet]
        public async Task<IActionResult> Index(int productId)
        {
            var producto = await _context.ProductosCredito
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (producto == null) return NotFound();

            var vm = new SimulacionViewModel
            {
                ProductId = producto.Id,
                Nombre = producto.Nombre,
                Tea = producto.Tea,
                ComisionPct = producto.ComisionPct,
                MinMeses = producto.MinMeses,
                MaxMeses = producto.MaxMeses
            };

            return View(vm);
        }

        // POST: /Simulador
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SimulacionViewModel vm)
        {
            var producto = await _context.ProductosCredito
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == vm.ProductId);

            if (producto == null) return NotFound();

            // Rehidratar
            vm.Nombre = producto.Nombre;
            vm.Tea = producto.Tea;
            vm.ComisionPct = producto.ComisionPct;
            vm.MinMeses = producto.MinMeses;
            vm.MaxMeses = producto.MaxMeses;

            // Validar rango de meses
            if (vm.Meses.HasValue && (vm.Meses < vm.MinMeses || vm.Meses > vm.MaxMeses))
            {
                ModelState.AddModelError(nameof(vm.Meses), $"Los meses deben estar entre {vm.MinMeses} y {vm.MaxMeses}");
            }

            if (!ModelState.IsValid) return View(vm);

            // Cálculo TEM (6 decimales)
            decimal tasaAnual = vm.Tea;
            decimal tem = Math.Round((decimal)Math.Pow((double)(1 + tasaAnual), 1.0 / 12.0) - 1, 6, MidpointRounding.AwayFromZero);
            vm.Tem = tem;

            // Cálculo cuota (sistema francés)
            decimal P = vm.Monto!.Value;
            int n = vm.Meses!.Value;
            decimal factor = (decimal)Math.Pow((double)(1 + tem), n);
            decimal cuota = P * (tem * factor) / (factor - 1);
            vm.Cuota = Math.Round(cuota, 2, MidpointRounding.AwayFromZero);

            // Comisión y costo total
            vm.Comision = Math.Round(vm.ComisionPct * P, 2, MidpointRounding.AwayFromZero);
            vm.CostoTotal = Math.Round(vm.Cuota.Value * n + vm.Comision.Value, 2, MidpointRounding.AwayFromZero);

            return View(vm);
        }
    }
}

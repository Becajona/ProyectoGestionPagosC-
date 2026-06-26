using ClassBLL;
using ClassModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoGestionPagos.Controllers
{
    public class DetallesPagoController : Controller
    {
        BLLDetallesPago repositorio = new BLLDetallesPago();
        BLLPago pagoRepositorio = new BLLPago();

        // GET: Detalles
        public ActionResult Index()
        {
            string msj = "";
            var Detalles = repositorio.MostrarDetalleTabla(ref msj);
            return View(Detalles);
        }

        // GET: detalle/Crear
        public ActionResult CrearDetalle()
        {
            string msj = "";
            var pago = pagoRepositorio.MostrarPagoTabla(ref msj);

            var pagosSelectList = pago.Select(c => new SelectListItem
            {
                Text = $"{c.Fecha} - {c.FormaPago} - {c.MontoPago}",
                Value = c.IdPago.ToString()
            }).ToList();

            ViewBag.Pagos = pagosSelectList;

            var detallesPago = repositorio.MostrarDetalleTabla(ref msj);
            var notasCompra = repositorio.MostrarNotaTabla(ref msj);
            var detallesContrarecibo = repositorio.MostrarDetalleContraTabla(ref msj);

            var informacionCombinada = from dp in detallesPago
                                       join dc in detallesContrarecibo on dp.NotaPaga equals dc.Nota
                                       join nc in notasCompra on dc.Nota equals nc.IdNotaCompra
                                       select new SelectListItem
                                       {
                                           Text = $"id: {nc.IdNotaCompra} - NumeroNota: {nc.NumeroNota} - {nc.Fecha} - Total: {dc.Total}",
                                           Value = dp.IdDetallePago.ToString()
                                       };

            ViewBag.NotaPaga = informacionCombinada.ToList();

            return View();
        }

        // POST: Detalle/Crear
        [HttpPost]
        public ActionResult Crear(DetallesPago detalles)
        {
            string msj = "";
            repositorio.CrearDetallePago(detalles, ref msj);
            return RedirectToAction(nameof(Index));
        }

        // GET: DetallesPagos/Detalles/5
        public ActionResult DetallesDetallesPagos(int? id)
        {
            if (id == null)
            {
                //return HttpNotFound();
                return Content("Error de id");
            }

            string msj = "";
            var obra = repositorio.MostrarDetalleTabla(ref msj)
                .FirstOrDefault(o => o.IdDetallePago == id.Value);

            if (obra == null)
            {
                //return HttpNotFound();
                return Content("Error de pagina");
            }

            return View(obra);
        }

        // GET: detalles/Editar/
        public ActionResult EditarDetalle(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            string msj = "";
            var obra = repositorio.MostrarDetalleTabla(ref msj)
                .FirstOrDefault(o => o.IdDetallePago == id.Value);
            if (obra == null)
            {
                return HttpNotFound();
            }


            var pago = pagoRepositorio.MostrarPagoTabla(ref msj);

            var pagosSelectList = pago.Select(c => new SelectListItem
            {
                Text = $"{c.Fecha} - {c.FormaPago} - {c.MontoPago}",
                Value = c.IdPago.ToString()
            }).ToList();

            ViewBag.Pagos = pagosSelectList;

            var detallesPago = repositorio.MostrarDetalleTabla(ref msj);
            var notasCompra = repositorio.MostrarNotaTabla(ref msj);
            var detallesContrarecibo = repositorio.MostrarDetalleContraTabla(ref msj);

            var informacionCombinada = from dp in detallesPago
                                       join dc in detallesContrarecibo on dp.NotaPaga equals dc.Nota
                                       join nc in notasCompra on dc.Nota equals nc.IdNotaCompra
                                       select new SelectListItem
                                       {
                                           Text = $"id: {nc.IdNotaCompra} - NumeroNota: {nc.NumeroNota} - {nc.Fecha} - Total: {dc.Total}",
                                           Value = dp.IdDetallePago.ToString()
                                       };

            ViewBag.NotaPaga = informacionCombinada.ToList();

            return View(obra);
        }

        // POST: Obra/Editar/
        [HttpPost]
        public ActionResult Editar(DetallesPago detalle)
        {
            if (ModelState.IsValid)
            {
                string msj = "";
                repositorio.ActualizarDetallePago(detalle, ref msj);
                return RedirectToAction("Index");
            }
            return View(detalle);
        }

        public ActionResult EliminarDetalle(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            string msj = "";
            var obra = repositorio.MostrarDetalleTabla(ref msj)
               .FirstOrDefault(o => o.IdDetallePago == id.Value);
            if (obra == null)
            {
                return HttpNotFound();
            }

            return View(obra);
        }

        // POST: Obra/EliminarConfirmado/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            string msj = "";
            repositorio.EliminarDetallePago(id, ref msj);
            return RedirectToAction("Index");
        }
    }
}
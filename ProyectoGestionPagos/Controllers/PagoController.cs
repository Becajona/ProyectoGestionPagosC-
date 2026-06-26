using ClassBLL;
using ClassModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoGestionPagos.Controllers
{
    public class PagoController : Controller
    {
        BLLPago repositorio = new BLLPago();

        // GET: Material
        public ActionResult Index()
        {
            string msj = "";
            var materiales = repositorio.MostrarPagoTabla(ref msj);
            return View(materiales);
        }

        // GET: Obra/Crear
        public ActionResult CrearPago()
        {
            return View();
        }

        // POST: Obra/Crear
        [HttpPost]
        public ActionResult Crear(Pago pago)
        {
            string msj = "";
            repositorio.CrearPago(pago, ref msj);
            return RedirectToAction(nameof(Index));
        }

        // GET: Obra/Detalles/5
        public ActionResult DetallesPagos(int? id)
        {
            if (id == null)
            {
                //return HttpNotFound();
                return Content("Error de id");
            }

            string msj = "";
            var obra = repositorio.MostrarPagoTabla(ref msj)
                .FirstOrDefault(o => o.IdPago == id.Value);

            if (obra == null)
            {
                //return HttpNotFound();
                return Content("Error de pagina");
            }

            return View(obra);
        }

        // GET: Obra/Editar/
        public ActionResult EditarPago(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            string msj = "";
            var obra = repositorio.MostrarPagoTabla(ref msj)
                .FirstOrDefault(o => o.IdPago == id.Value);
            if (obra == null)
            {
                return HttpNotFound();
            }

            return View(obra);
        }

        // POST: Obra/Editar/
        [HttpPost]
        public ActionResult Editar(Pago pago)
        {
            if (ModelState.IsValid)
            {
                string msj = "";
                repositorio.ActualizarPago(pago, ref msj);
                return RedirectToAction("Index");
            }
            return View(pago);
        }

        public ActionResult EliminarPago(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            string msj = "";
            var obra = repositorio.MostrarPagoTabla(ref msj)
               .FirstOrDefault(o => o.IdPago == id.Value);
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
            repositorio.EliminarPago(id, ref msj);
            return RedirectToAction("Index");
        }
    }
}
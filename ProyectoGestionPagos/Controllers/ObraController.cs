using ClassBLL;
using ClassModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoGestionPagos.Controllers
{
    public class ObraController : Controller
    {
        BLLObra repositorio = new BLLObra();

        // GET: Obra
        public ActionResult Index()
        {
            string msj = "";
            var obras = repositorio.MostrarObraTabla(ref msj);
            return View(obras);
        }


        // GET: Obra/Crear
        public ActionResult Crear()
        {
            return View();
        }

        // POST: Obra/Crear
        [HttpPost]
        public ActionResult Crear(Obra obra)
        {
            string msj = "";
            repositorio.CrearObra(obra, ref msj);
            return RedirectToAction(nameof(Index));
        }

        // GET: Obra/Detalles/5
        public ActionResult Detalles(int? id)
        {
            if (id == null)
            {
                //return HttpNotFound();
                return Content("Error de id");
            }

            string msj = "";
            var obra = repositorio.MostrarObraTabla(ref msj)
                .FirstOrDefault(o => o.IdObra == id.Value);

            if (obra == null)
            {
                //return HttpNotFound();
                return Content("Error de pagina");
            }

            return View(obra);
        }

        // GET: Obra/Editar/
        public ActionResult Editar(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            string msj = "";
            var obra = repositorio.MostrarObraTabla(ref msj)
                .FirstOrDefault(o => o.IdObra == id.Value);
            if (obra == null)
            {
                return HttpNotFound();
            }

            return View(obra);
        }

        // POST: Obra/Editar/
        [HttpPost]
        public ActionResult Editar(Obra obra)
        {
            if (ModelState.IsValid)
            {
                string msj = "";
                repositorio.ActualizarObra(obra, ref msj);
                return RedirectToAction("Index");
            }
            return View(obra);
        }

        public ActionResult Eliminar(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            string msj = "";
            var obra = repositorio.MostrarObraTabla(ref msj)
               .FirstOrDefault(o => o.IdObra == id.Value);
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
            repositorio.EliminarObra(id, ref msj);
            return RedirectToAction("Index");
        }
    }
}
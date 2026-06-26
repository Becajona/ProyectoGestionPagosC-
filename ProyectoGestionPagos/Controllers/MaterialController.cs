using ClassBLL;
using ClassModelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoGestionPagos.Controllers
{
    public class MaterialController : Controller
    {
        BLLMaterial repositorio = new BLLMaterial();
        BLLCategoriaMaterial categoriaRepositorio = new BLLCategoriaMaterial();

        // GET: Material
        public ActionResult Index()
        {
            string msj = "";
            var materiales = repositorio.MostrarMaterialTabla(ref msj);
            return View(materiales);
        }
        // GET: Obra/Crear
        public ActionResult CrearMaterial()
        {
            string msj = "";
            var categorias = categoriaRepositorio.MostrarCategoriaTabla(ref msj);

            var categoriasSelectList = categorias.Select(c => new SelectListItem
            {
                Text = c.NombreCategoria,
                Value = c.IdCategoria.ToString()
            }).ToList();

            ViewBag.Categorias = categoriasSelectList;

            return View();
        }

        // POST: Obra/Crear
        [HttpPost]
        public ActionResult Crear(Material material)
        {
            string msj = "";
            repositorio.CrearMaterial(material, ref msj);
            return RedirectToAction(nameof(Index));
        }

        // GET: Obra/Detalles/5
        public ActionResult DetallesMaterial(int? id)
        {
            if (id == null)
            {
                //return HttpNotFound();
                return Content("Error de id");
            }

            string msj = "";
            var obra = repositorio.MostrarMaterialTabla(ref msj)
                .FirstOrDefault(o => o.IdMaterial == id.Value);

            if (obra == null)
            {
                //return HttpNotFound();
                return Content("Error de pagina");
            }

            return View(obra);
        }

        // GET: Material/Editar/
        public ActionResult EditarMaterial(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            string msj = "";
            var material = repositorio.MostrarMaterialTabla(ref msj)
                .FirstOrDefault(o => o.IdMaterial == id.Value);
            if (material == null)
            {
                return HttpNotFound();
            }

            var categorias = categoriaRepositorio.MostrarCategoriaTabla(ref msj);

            var categoriasSelectList = categorias.Select(c => new SelectListItem
            {
                Text = c.NombreCategoria,
                Value = c.IdCategoria.ToString(),
                Selected = c.IdCategoria == material.Categoria
            }).ToList();

            ViewBag.Categorias = categoriasSelectList;

            return View(material);
        }

        // POST: Obra/Editar/
        [HttpPost]
        public ActionResult Editar(Material material)
        {
            if (ModelState.IsValid)
            {
                string msj = "";
                repositorio.ActualizarMaterial(material, ref msj);
                return RedirectToAction("Index");
            }
            return View(material);
        }

        public ActionResult EliminarMaterial(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            string msj = "";
            var obra = repositorio.MostrarMaterialTabla(ref msj)
               .FirstOrDefault(o => o.IdMaterial == id.Value);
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
            repositorio.EliminarMaterial(id, ref msj);
            return RedirectToAction("Index");
        }

    }
}
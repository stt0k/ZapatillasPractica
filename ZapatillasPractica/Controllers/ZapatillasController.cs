using Microsoft.AspNetCore.Mvc;
using ZapatillasPractica.Models;
using ZapatillasPractica.Repositories;

namespace ZapatillasPractica.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoryZapatillas repo;

        public ZapatillasController(RepositoryZapatillas repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapatillas = await repo.GetZapatillasAsync();
            return View(zapatillas);
        }

        public async Task<IActionResult> Details(int zapa, int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }

            int numRegistros = await this.repo.GetZapatillasCountAsync(zapa);
            int siguiente = posicion.Value + 1;
            if (siguiente > numRegistros)
            {
                siguiente = numRegistros;
            }
            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }
            ViewData["ULTIMO"] = numRegistros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            ViewData["POSICION"] = posicion;
            ImagenZapatilla imagen =
            await this.repo.GetImagenesZapatillasOutAsync(posicion.Value, zapa);
            ViewData["IMAGEN"] = imagen;
            Zapatilla zapatilla = await this.repo.FindZapatilla(zapa);
            return View(zapatilla);
        }

        public async Task<IActionResult> GetImagenes(int posicion, int zapa)
        {
            int numRegistros = await repo.GetZapatillasCountAsync(zapa);
            int siguiente = posicion + 1;
            if (siguiente > numRegistros)
            {
                siguiente = numRegistros;
            }
            int anterior = posicion - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }
            ViewData["ULTIMO"] = numRegistros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;
            ViewData["POSICION"] = posicion;
            ImagenZapatilla imagen = await repo.GetImagenesZapatillasOutAsync(posicion, zapa);
            return PartialView("_ZapatillasPartial", imagen);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ZapasPractica.Models;
using ZapasPractica.Repositories;

namespace ZapasPractica.Controllers
{
    public class ZapasController : Controller
    {
        private ZapatillasRepository repo;

        public ZapasController(ZapatillasRepository repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapas = await this.repo.GetZapatillasAsync();
            return View(zapas);
        }

        public async Task<IActionResult> Details(int id, int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            Zapatilla zap = await this.repo.GetZapatillaByIdAsync(id);
            ViewBag.Posicion = posicion;
            return View(zap);
        }

        public async Task<IActionResult> _PartialPaginacion(int? posicion, int id)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            ImagenZapatilla imagen = await this.repo.GetImagenProcedureAsync(id, posicion.Value);
            int numRegistros = await this.repo.GetNumeroRegistroImagenesAsync(id);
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
            ViewBag.Posicion = posicion;
            ViewBag.Ultimo = numRegistros;
            ViewBag.Siguiente = siguiente;
            ViewBag.Anterior = anterior;
            return PartialView("_PartialPaginacion", imagen);
        }

    }
}

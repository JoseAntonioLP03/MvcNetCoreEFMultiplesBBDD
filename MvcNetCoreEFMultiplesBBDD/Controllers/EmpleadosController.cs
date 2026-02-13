using Microsoft.AspNetCore.Mvc;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories;
namespace MvcNetCoreEFMultiplesBBDD.Controllers
{
    public class EmpleadosController : Controller
    {
        private RepositoryEmpleado repo;

        public EmpleadosController(RepositoryEmpleado repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<EmpleadosModel> model = await this.repo.GetEmpleadosAsync();
            return View(model);
        }
        public async Task<IActionResult> Details(int id)
        {
            EmpleadosModel emp = await this.repo.GetEmpleadoDetailsAsync(id);
            return View(emp);
        }
    }
}

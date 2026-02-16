using Microsoft.AspNetCore.Mvc;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories;
namespace MvcNetCoreEFMultiplesBBDD.Controllers
{
    public class EmpleadosController : Controller
    {
        private IRepositoryEmpleados repo;
        

        public EmpleadosController(IRepositoryEmpleados repo)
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
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create (Empleado e)
        {
            await this.repo.CreateEmpleadoAsync(e.Apellido,e.Oficio,e.Salario,e.Direccion,e.Comision,e.NDept);
            return RedirectToAction("Index");
        }
    }
}

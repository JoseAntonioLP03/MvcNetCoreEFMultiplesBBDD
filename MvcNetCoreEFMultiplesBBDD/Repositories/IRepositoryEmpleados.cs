using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public interface IRepositoryEmpleados
    {
        Task<List<EmpleadosModel>> GetEmpleadosAsync();
        Task<EmpleadosModel> GetEmpleadoDetailsAsync(int id);
        Task CreateEmpleadoAsync(string apellido, string oficio, int salario, int direccion, int comision, int ndept);
    }
}

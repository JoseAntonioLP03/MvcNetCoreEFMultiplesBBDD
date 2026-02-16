using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using MySql.Data.MySqlClient;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosMySql : IRepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleadosMySql(EmpleadosContext context)
        {
            this.context = context;
        }

        public async Task CreateEmpleadoAsync(string apellido, string oficio, int salario, int direccion, int comision, int ndept)
        {

            string sql = "CALL INSERT_EMP(@apellido, @oficio, @salario, @dir, @comision, @ndept)";

            MySqlParameter pamApellido = new MySqlParameter("@apellido", apellido);
            MySqlParameter pamOficio = new MySqlParameter("@oficio", oficio);
            MySqlParameter pamSalario = new MySqlParameter("@salario", salario);
            MySqlParameter pamDir = new MySqlParameter("@dir", direccion);
            MySqlParameter pamComision = new MySqlParameter("@comision", comision);
            MySqlParameter pamDeptNo = new MySqlParameter("@ndept", ndept);

            await this.context.Database.ExecuteSqlRawAsync(sql,
                pamApellido, pamOficio, pamSalario, pamDir, pamComision, pamDeptNo);
        }

        public async Task<EmpleadosModel> GetEmpleadoDetailsAsync(int id)
        {
            var consulta = from datos in this.context.Empleados
                           where datos.IdEmpleado == id
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<List<EmpleadosModel>> GetEmpleadosAsync()
        {
            //var consulta = from datos in this.context.Empleados
            //               select datos;
            //return await consulta.ToListAsync();
            string sql = "call V_ALL_EMPLEADOS";
            var consulta = this.context.Empleados.FromSqlRaw(sql);
            List<EmpleadosModel> data = await consulta.ToListAsync();
            return data;
        }
    }
}

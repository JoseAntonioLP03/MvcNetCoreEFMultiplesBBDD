using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using System.Data;

#region PROCEDURES
//CREATE VIEW V_EMPLEADOS 
//AS
//	SELECT E.EMP_NO AS IDEMPLEADO,
//    E.APELLIDO, E.OFICIO, E.SALARIO,
//    D.DEPT_NO AS IDDEPARTAMENTO,
//    D.DNOMBRE AS NOMBRE,
//    D.LOC AS LOCALIDAD
//	FROM EMP AS E INNER JOIN DEPT AS D ON
//	E.DEPT_NO = D.DEPT_NO
//GO

//create procedure SP_ALL_VEMPLEADOS
//as
//	select * from V_EMPLEADOS
//go
#endregion


namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosSQLServer : IRepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleadosSQLServer(EmpleadosContext context)
        {
            this.context = context;
        }
        public async Task<List<EmpleadosModel>> GetEmpleadosAsync()
        {
            string sql = "SP_ALL_VEMPLEADOS";
            var consulta = this.context.Empleados.FromSqlRaw(sql);
            List<EmpleadosModel> data = await consulta.ToListAsync();
            return data;
            //var consulta
            //    = from datos in this.context.Empleados
            //      select datos;
            //return await consulta.ToListAsync();
        }

        public async Task<EmpleadosModel> GetEmpleadoDetailsAsync(int id)
        {
            var consulta = from datos in this.context.Empleados
                           where datos.IdEmpleado == id
                            select datos;
            return await consulta.FirstOrDefaultAsync();
        }
        //COMENTARIO PARA PUSH

        public async Task CreateEmpleadoAsync(string apellido, string oficio, int salario, int direccion, int comision, int ndept)
        {
            string sql = "INSERT_EMP @apellido, @oficio, @salario, @dir, @comision, @ndept";
            SqlParameter pamApellido = new SqlParameter("@apellido", apellido);
            SqlParameter pamOficio = new SqlParameter("@oficio", oficio);
            SqlParameter pamSalario = new SqlParameter("@salario", salario);
            SqlParameter pamDir = new SqlParameter("@dir", direccion);
            SqlParameter pamComision = new SqlParameter("@comision", comision);
            SqlParameter pamNdept = new SqlParameter("@ndept", ndept);

            await this.context.Database.ExecuteSqlRawAsync(sql, pamApellido
                 , pamOficio, pamSalario, pamDir, pamComision, pamNdept);
        }

    }
}

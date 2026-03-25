using ApiCoreEmpleadosRoutes.Data;
using NugetApiModels.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ApiCoreEmpleadosRoutes.Repositories
{
    public class RepositoryEmpleados
    {
        private EmpleadoContext context;
        public RepositoryEmpleados(EmpleadoContext context)
        {
            this.context = context;
        }

        public async Task<List<Empleado>> GetAllEmpleadosAsync()
        {
            return await this.context.Empleados.ToListAsync();
        }
        public async Task<Empleado> FindEmpleadoById(int idemp)
        {
            return await this.context.Empleados.FirstOrDefaultAsync(e => e.IdEmpleado == idemp);
        }

        public async Task<List<string>> GetOficiosAsync()
        {
            var consulta = (from datos in this.context.Empleados select datos.Oficio).Distinct();
            return await consulta.ToListAsync(); ;
        }

        public async Task<List<Empleado>> GetEmpleadosOficiosAsync(string oficio)
        {
            return await this.context.Empleados.Where(e=>e.Oficio==oficio).ToListAsync(); ;
        }

        public async Task<List<Empleado>> GetEmpleadosSalarioDepartamentoAsync(int salario,int iddepartamento)
        {
            return await this.context.Empleados
                .Where(x => x.Salario >= salario &&  x.IdDept == iddepartamento).ToListAsync();
        }

    }
}

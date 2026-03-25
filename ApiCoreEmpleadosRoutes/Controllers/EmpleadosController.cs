using NugetApiModels.Models;//CAMBIAMOS
using ApiCoreEmpleadosRoutes.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ApiCoreEmpleadosRoutes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : ControllerBase
    {
        private RepositoryEmpleados repo;
        public EmpleadosController(RepositoryEmpleados repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Empleado>>> GetEmpleados()
        {
            return await this.repo.GetAllEmpleadosAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Empleado>> FindEmpleados(int id)
        {
            return await this.repo.FindEmpleadoById(id);
        }
        //IMPLEMENTAMOS LOS NUEVO MÉTODOS
        [HttpGet]
        [Route("[action]")]//si usamos [action] coge el nombre de método
        public async Task<ActionResult<List<string>>> GetOficios()
        {
            return await this.repo.GetOficiosAsync();
        }

        [HttpGet]
        [Route("[action]/{oficio}")]//si usamos params se tiene que llamar igual y nada de mayúsculas!!
        public async Task<ActionResult<List<Empleado>>> EmpleadosByOficio(string oficio)
        {
            return await this.repo.GetEmpleadosOficiosAsync(oficio);
        }

        [HttpGet]
        [Route("[action]/{salario}/{iddepartamento}")]//si usamos params se tiene que llamar igual y nada de mayúsculas!!
        public async Task<ActionResult<List<Empleado>>> EmpleadosByOficio(int salario,int iddepartamento)
        {
            return await this.repo.GetEmpleadosSalarioDepartamentoAsync(salario,iddepartamento);
        }


    }
}

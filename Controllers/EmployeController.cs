using GesEmpAspNet.DTO;
using GesEmpAspNet.Services;
using GesEmpAspNet.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace GesEmpAspNet.Controllers
{
    [Route("employe")]
    public class EmployeController : Controller
    {
        private readonly IEmployeService _employeService;
        private readonly IDepartementService _departementService;
        private readonly IGenerateNumeroService _numService;
        
        private readonly IConfiguration _configuration;

        private int LimitParPage => _configuration.GetValue<int>("LimitParPage", 5);

        public EmployeController(
            IEmployeService employeService,
            IDepartementService departementService,
            IGenerateNumeroService numService,
            IConfiguration configuration)
        {
            _employeService = employeService;
            _departementService = departementService;
            _numService = numService;
            _configuration = configuration;
        }

        [HttpGet("list/{idDept?}")]
        public IActionResult List(int? idDept, [FromQuery] EmployeSearchFormDto search, int page = 1)
        {
            
            DTO.DepartementListDto? departementDto = null;
            if (idDept.HasValue)
            {
                var departement = _departementService.GetById(idDept.Value);
                if (departement != null)
                {
                    departementDto = DTO.DepartementListDto.FromEntity(departement);
                }
            }

            // Recherche + pagination
            var (items, totalCount) = _employeService.Search(
                search,
                idDept,
                page,
                LimitParPage
            );

            var vm = new EmployeListViewModel
            {
                Employes = EmployeListDto.FromEntities(items),
                Departement = departementDto,
                PageEncours = page,
                NbrePage = (int)Math.Ceiling(totalCount / (double)LimitParPage),
                Search = search
            };

            return View(vm);
        }

    }
}

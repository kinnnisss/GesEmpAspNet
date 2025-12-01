using GesEmpAspNet.Models;
using GesEmpAspNet.DTO;

namespace GesEmpAspNet.Services
{
    public interface IEmployeService
    {
        List<Employe> GetAll();
        Employe? GetById(int id);
        (List<Employe> Items, int TotalCount) Search(
            EmployeSearchFormDto filter,
            int? defaultDepartementId,
            int page,
            int pageSize
        );

        Employe Create(Employe employe);
        Employe? Update(Employe employe);
        bool Archive(int id);
    }
}

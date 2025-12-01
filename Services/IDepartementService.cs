using GesEmpAspNet.Models;

namespace GesEmpAspNet.Services
{
    public interface IDepartementService
    {
        List<Departement> GetAll();
        Departement? GetById(int id);
        (List<Departement> Items, int TotalCount) GetPaged(int page, int pageSize);
        Departement Create(Departement departement);
        Departement? Update(Departement departement);
        bool Archive(int id);
    }
}

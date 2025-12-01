using GesEmpAspNet.Data;
using GesEmpAspNet.Models;
using Microsoft.EntityFrameworkCore;
using GesEmpAspNet.DTO;

namespace GesEmpAspNet.Services.Impl
{
    public class EmployeService : IEmployeService
    {
        private readonly GesEmpDbContext _context;

        public EmployeService(GesEmpDbContext context)
        {
            _context = context;
        }

        public List<Employe> GetAll()
        {
            return _context.Employes
                .Include(e => e.Departement)
                .Where(e => !e.IsArchived)
                .ToList();
        }

        public Employe? GetById(int id)
        {
            return _context.Employes
                .Include(e => e.Departement)
                .FirstOrDefault(e => e.Id == id && !e.IsArchived);
        }

        public (List<Employe> Items, int TotalCount) Search(
            EmployeSearchFormDto filter,
            int? defaultDepartementId,
            int page,
            int pageSize
        )
        {
            var query = _context.Employes
                .Include(e => e.Departement)
                .AsQueryable();

            
            var isArchived = filter.IsArchived ?? false;
            query = query.Where(e => e.IsArchived == isArchived);

            
            var deptId = filter.DepartementId ?? defaultDepartementId;
            if (deptId.HasValue)
            {
                query = query.Where(e => e.DepartementId == deptId.Value);
            }

            // Numero
            if (!string.IsNullOrWhiteSpace(filter.Numero))
            {
                query = query.Where(e => e.Numero == filter.Numero);
            }

            var totalCount = query.Count();

            var items = query
                .OrderByDescending(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (items, totalCount);
        }

        public Employe Create(Employe employe)
        {
            _context.Employes.Add(employe);
            _context.SaveChanges();
            return employe;
        }

        public Employe? Update(Employe employe)
        {
            var existing = _context.Employes.Find(employe.Id);
            if (existing == null) return null;

            existing.NomComplet    = employe.NomComplet;
            existing.Telephone     = employe.Telephone;
            existing.Adresse       = employe.Adresse;
            existing.Numero        = employe.Numero;
            existing.EmbaucheAt    = employe.EmbaucheAt;
            existing.DepartementId = employe.DepartementId;
            existing.UpdateAt      = DateTime.Now;

            _context.SaveChanges();
            return existing;
        }

        public bool Archive(int id)
        {
            var emp = _context.Employes.Find(id);
            if (emp == null) return false;

            emp.IsArchived = true;
            emp.UpdateAt = DateTime.Now;
            _context.SaveChanges();
            return true;
        }
    }
}

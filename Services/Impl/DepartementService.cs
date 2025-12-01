using GesEmpAspNet.Data;
using GesEmpAspNet.Models;
using Microsoft.EntityFrameworkCore;

namespace GesEmpAspNet.Services.Impl
{
    public class DepartementService : IDepartementService
    {
        private readonly GesEmpDbContext _context;

        public DepartementService(GesEmpDbContext context)
        {
            _context = context;
        }

        public List<Departement> GetAll()
        {
            return _context.Departements
                .Where(d => !d.IsArchived)
                .ToList();
        }

        public Departement? GetById(int id)
        {
            return _context.Departements
                .Include(d => d.Employes)
                .FirstOrDefault(d => d.Id == id && !d.IsArchived);
        }

        public (List<Departement> Items, int TotalCount) GetPaged(int page, int pageSize)
        {
            var query = _context.Departements
                .Include(d => d.Employes)
                .OrderByDescending(d => d.Id);

            var totalCount = query.Count();

            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (items, totalCount);
        }

        public Departement Create(Departement departement)
        {
            _context.Departements.Add(departement);
            _context.SaveChanges();
            return departement;
        }

        public Departement? Update(Departement departement)
        {
            var existing = _context.Departements.Find(departement.Id);
            if (existing == null) return null;

            existing.Name = departement.Name;
            existing.UpdateAt = DateTime.Now;

            _context.SaveChanges();
            return existing;
        }

        public bool Archive(int id)
        {
            var dep = _context.Departements.Find(id);
            if (dep == null) return false;

            dep.IsArchived = true;
            dep.UpdateAt = DateTime.Now;
            _context.SaveChanges();
            return true;
        }
    }
}

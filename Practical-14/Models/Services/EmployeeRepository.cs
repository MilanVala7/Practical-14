using Practical_14.Models.Interfaces;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Practical_14.Models.Services
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDBContext db = new AppDBContext();
        public IEnumerable<Employee> GetAll()
        {
            return db.Employees.ToList();
        }

        public Employee GetById(int? id)
        {
            return db.Employees.Find(id);
        }
        void IEmployeeRepository.Insert(Employee emp)
        {
            db.Employees.Add(emp);
        }

        void IEmployeeRepository.Update(Employee emp)
        {
            db.Entry(emp).State = EntityState.Modified;
        }

        void IEmployeeRepository.Delete(int id)
        {
            var emp = db.Employees.Find(id);
            if (emp != null)
                db.Employees.Remove(emp);
        }

        int IEmployeeRepository.GetSearchCount(string s)
        {
            return db.Employees
                .Count(e => string.IsNullOrEmpty(s) || e.Name.Contains(s));
        }

        IEnumerable<Employee> IEmployeeRepository.Search(string s, int page, int pageSize)
        {
            return db.Employees
                .Where(e => string.IsNullOrEmpty(s) || e.Name.Contains(s))
                .OrderBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        void IEmployeeRepository.Save()
        {
            db.SaveChanges();
        }
    }
}
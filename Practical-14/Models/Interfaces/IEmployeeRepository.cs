using System.Collections.Generic;

namespace Practical_14.Models.Interfaces
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAll();
        Employee GetById(int? id);
        void Insert(Employee emp);
        void Update(Employee emp);
        void Delete(int id);

        IEnumerable<Employee> Search(string s, int page, int pageSize);
        int GetSearchCount(string s);

        void Save();
    }
}

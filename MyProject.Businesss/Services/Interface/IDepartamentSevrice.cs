using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProject.Entity.Entity;

namespace MyProject.Businesss.Services.Interface;

public interface IDepartmentService
{
    Task<Department> CreateAsync(Department department);
    Task<bool> DeleteAsync(int id);
    Task<List<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(int id, Department department);
}

using Microsoft.EntityFrameworkCore;
using MyProject.Businesss.Services.Interface;
using MyProject.DataAccess.Context;
using MyProject.Entity.Entity;

namespace MyProject.Businesss.Services.Implementations;

public class DepartmentService : IDepartmentService
{
    public readonly MyProjectContext _context;
    public DepartmentService(MyProjectContext context)
    {
        _context = context;
    }
    // CREATE
    public async Task<Department> CreateAsync(Department department)
    {
        department.CreatedAt = DateTime.UtcNow;

        await _context.Departments.AddAsync(department);
        await _context.SaveChangesAsync();

        return department;
    }
    // READ - Get All
    public async Task<List<Department>> GetAllAsync()
    {
        return await _context.Departments
            .AsNoTracking()
            .ToListAsync();
    }
    // READ - Get By Id
    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }
    // UPDATE
    public async Task<bool> UpdateAsync(int id, Department department)
    {
        var existingDepartment = await _context.Departments
            .FirstOrDefaultAsync(x => x.Id == id);

        if (existingDepartment == null)
            return false;

        existingDepartment.Name = department.Name;
        existingDepartment.Description = department.Description;
        existingDepartment.Limit = department.Limit;
        existingDepartment.Location = department.Location;
        existingDepartment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(x => x.Id == id);

        if (department == null)
            return false;

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return true;
    }
}

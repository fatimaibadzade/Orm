using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProject.Entity.Entities;
using MyProject.Entity.Entities.Common;

namespace MyProject.Entity.Entity;

public class Department : AuditEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int Limit { get; set; }
    public string? Location { get; set; }
    public List<Employee> Employees { get; set; }

}

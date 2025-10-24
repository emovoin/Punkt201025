using System;
using System.Collections.Generic;

namespace Punkt201025.DB;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

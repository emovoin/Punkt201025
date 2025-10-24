using System;
using System.Collections.Generic;

namespace Punkt201025.DB;

public partial class ApplicationType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
}

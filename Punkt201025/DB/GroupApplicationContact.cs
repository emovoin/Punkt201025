using System;
using System.Collections.Generic;

namespace Punkt201025.DB;

public partial class GroupApplicationContact
{
    public int Id { get; set; }

    public int ApplicationId { get; set; }

    public string ContactName { get; set; } = null!;

    public string ContactEmail { get; set; } = null!;

    public string? ContactPhone { get; set; }

    public string? Organization { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Application Application { get; set; } = null!;
}

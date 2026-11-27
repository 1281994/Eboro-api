using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class CustomerFile
{
    public int FilesId { get; set; }

    public int ProspectId { get; set; }

    public string? UrlFrontCardnumber { get; set; }

    public string? UrlBackCardnumber { get; set; }

    public string? UrlDocEvidencia { get; set; }

    public DateTime CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public virtual Prospect Prospect { get; set; } = null!;
}

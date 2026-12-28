using System.Collections.Generic;

namespace SamplePeteService.EntityModels;

public partial class LutPosition
{
    public string PositionId { get; set; }

    public string Position { get; set; }

    public virtual ICollection<TblEmployeeInfo> TblEmployeeInfo { get; set; } = [];
}

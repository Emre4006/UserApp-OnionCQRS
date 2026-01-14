using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserApp.Domain.Entities.Common;

public class BaseEntity
{
    public Guid id { get; set; }
    public DateTime create_date { get; set; }
    public int? create_user { get; set; }
    public bool is_deleted { get; set; }
    public DateTime? update_date { get; set; }
    public int? update_user { get; set; }
}

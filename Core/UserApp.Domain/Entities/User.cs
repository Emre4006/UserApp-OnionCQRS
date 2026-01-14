using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserApp.Domain.Entities.Common;

namespace UserApp.Domain.Entities;

public class User : BaseEntity
{
    public string address { get; set; }
    public bool is_employed { get; set; }
    public string surname { get; set; }
    public string email { get; set; }
    public decimal height_metre { get; set; }
    public string name { get; set; }
    public DateTime dateofbirth { get; set; }
}

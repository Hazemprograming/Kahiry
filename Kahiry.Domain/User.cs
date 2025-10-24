using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kahiry.Domain;
internal class User : BaseEntity
{
    public string Name { get; set; }
    public string Phone { get; set; }
}

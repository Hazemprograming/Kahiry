using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Kahiry.Domain;
internal class Orphan : BaseEntity
{
    public string Name { get; set; } 
    public string Address { get; set; }
    public string Phone { get; set; }
    public string? Notes { get; set; }

}

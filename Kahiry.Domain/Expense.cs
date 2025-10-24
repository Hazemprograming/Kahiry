using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kahiry.Domain;
internal class Expense : BaseEntity
{
    public decimal Amount { get; set; }
    public int OrphanId { get; set; } // Forigne key 


}

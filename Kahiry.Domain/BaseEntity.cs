using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kahiry.Domain;
internal class BaseEntity
{
    public long Id { get; set; }
    public DateTime LastUpdatedOn { get; set; }
    public long LastUpdatedById { get; set; }
    public DateTime CreatedOn { get; set; }= DateTime.Now;
    public long? CreatedById { get; set; }

   // public ApplicationUser? CreatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }






}

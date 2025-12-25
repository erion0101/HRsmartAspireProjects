using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Description
    {
        public Guid Id { get; set; }
        public string RoleDescription { get; set; }
        public string Requirements { get; set; }
        public string Accountability { get; set; }
        public string PreferredQualifications { get; set; }
        public string Benefits { get; set; }
    }
}

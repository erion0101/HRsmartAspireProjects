using HRsmartAspireProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Departament
    {
        public Guid Id { get; set; }

        public string DepartamentName { get; set; }

        public ICollection<Job> JobColletions { get; set; }

    }
}

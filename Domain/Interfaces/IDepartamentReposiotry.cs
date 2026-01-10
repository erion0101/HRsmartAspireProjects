using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IDepartamentReposiotry
    {
        Task AddNewDepartament(string departamentName, CancellationToken token);
        Task<List<Departament>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}

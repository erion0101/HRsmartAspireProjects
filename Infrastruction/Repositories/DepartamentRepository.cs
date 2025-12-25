using Domain.Entities;
using Domain.Interfaces;
using Infrastruction.dbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastruction.Repositories
{
    public class DepartamentRepository(ApplicationDbContext dbcontex) : IDepartamentReposiotry
    {
        private readonly ApplicationDbContext _dbcontex = dbcontex;

        public async Task AddNewDepartament(string departamentName, CancellationToken token)=>
            await _dbcontex.Departament.AddAsync(new Departament
                {
                    DepartamentName = departamentName
                }, token);
        
    }
}

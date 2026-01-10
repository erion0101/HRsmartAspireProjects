using Domain.Entities;
using Domain.Interfaces;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Departament>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbcontex.Departament.ToListAsync(cancellationToken);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositories.UnitOfWorkItem
{
    public class UnitOfWork(AppDbContext context):IUnitOfWork
    {
        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}

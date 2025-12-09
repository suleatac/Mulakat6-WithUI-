using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositories.UnitOfWorkItem
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
    }
}

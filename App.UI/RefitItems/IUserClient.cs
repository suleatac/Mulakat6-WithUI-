using Microsoft.AspNetCore.Mvc;
using Refit;

namespace App.UI.RefitItems
{
    public interface IUserClient
    {
        [Get("/api/User")]
        public Task<List<GetAllUserResponse>> GetAllUsers();
    }
}

using RandomUserResponse.Models;

namespace RandomUserResponse.Services
{
    public interface IRandomUserService
    {
        Task<PaginationViewModel<UserViewModel>> GetUsersAsync(int page = 1, int pageSize = 10);
        Task<UserViewModel?> GetUserByIdAsync(string id, int page = 1, int pageSize = 10);
    }
}

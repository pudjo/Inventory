using Application.DTO.Request.ActivityTracker;
using Application.DTO.Request.Identity;
using Application.DTO.Response;
using Application.DTO.Response.ActivityTracker;
using Application.DTO.Response.Identity;
using Application.Interface.Identity;


namespace Application.Service.Identity
{
    public class AccountService(IAccount account) : IAccountService
    {
        public async Task<ServiceResponse> CreateUserAsync(CreateUserRequestDTO model)
            => await account.CreateUserAsync(model);

        public Task<IEnumerable<ActivityTrackerResponseDTO>> GetActivityAsync()
            => account.GetActivityAsync();

        public async Task<IEnumerable<GetUserWithClaimResponseDTO>> GetUserWithClaimAsync()
            => await account.GetUserWithClaimAsync();
    
        public async Task<ServiceResponse> LoginAsync(LoginUserRequestDTO model)
        => await account.LoginAsync(model);

        public Task SaveActivityAsync(ActivityTrackerRequestDTO model)
            => account.SaveActivityAsync(model);


        public async Task SetupAsync()
        => await account.SetupAsync();

        public async Task<ServiceResponse> UpdateUserAsync(ChangeUserClaimRequestDTO model)
        => await account.UpdateUserAsync(model);

    }
}

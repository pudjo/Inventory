using Application.DTO.Request.Identity;
using Application.DTO.Response.Identity;
using Application.DTO.Response;
using Application.DTO.Request.ActivityTracker;
using Application.DTO.Response.ActivityTracker;


namespace Application.Service.Identity
{
    public  interface IAccountService
    {
        public Task<ServiceResponse> LoginAsync(LoginUserRequestDTO model);
        public Task<ServiceResponse> CreateUserAsync(CreateUserRequestDTO model);
        public Task<IEnumerable<GetUserWithClaimResponseDTO>> GetUserWithClaimAsync();
        public Task SetupAsync();

        public Task<ServiceResponse> UpdateUserAsync(ChangeUserClaimRequestDTO model);
        public Task SaveActivityAsync(ActivityTrackerRequestDTO model);
        public Task<IEnumerable<ActivityTrackerResponseDTO>> GetActivityAsync();




    }
}

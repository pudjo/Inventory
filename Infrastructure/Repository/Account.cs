using Application.DTO.Request.ActivityTracker;
using Application.DTO.Request.Identity;
using Application.DTO.Response;
using Application.DTO.Response.ActivityTracker;
using Application.DTO.Response.Identity;
using Application.Extension.Identity;
using Application.Interface.Identity;
using Domain.Entities.ActivityTracker;
using Infrastructure.DataAccess;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


//using System.IdentityModel.Claims;
using System.Security.Claims;


namespace Infrastructure.Repository
{
    public class Account(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, AppDbContext context) : IAccount
    {
        public async Task<ServiceResponse> CreateUserAsync(CreateUserRequestDTO model)
        {
            var user = await FindUserByEmail (model.Email);
            if (user != null)
            {
                return new ServiceResponse(false, "Email/User always used ");
            }
            var newUser = new ApplicationUser()
            {
                UserName = model.Email,
                PasswordHash = model.Password,
                Email = model.Email,
                Name = model.Name,
            };
            var result = CheckResult(await userManager.CreateAsync(newUser,model.Password));
            if (!result.Flag ) {
                return result;
            }
            return await CreateUserClaim(model);
        }

        private  async Task<ServiceResponse> CreateUserClaim(CreateUserRequestDTO model)
        {
            if (string.IsNullOrEmpty(model.Policy))
            {
                return new ServiceResponse(false, "No policy specofoed");
            }
            Claim[] userClaim = [];
            if (model.Policy.Equals(Policy.AdminPolicy, StringComparison.OrdinalIgnoreCase))
            {
                userClaim = [
                    new Claim( ClaimTypes.Email ,model.Email),
                    new Claim ( ClaimTypes.Role ,"Admin"),
                    new Claim( ClaimTypes.Name, model.Name),
                    new Claim("Create", "true"),
                    new Claim("Update", "true"),
                    new Claim("Delete", "true"),
                    new Claim("Read", "true"),
                    new Claim("ManageUser", "true"),
                    ];
             }
            if (model.Policy.Equals(Policy.ManagerPolicy, StringComparison.OrdinalIgnoreCase))
            {
                userClaim = [
                    new Claim ( ClaimTypes.Email,model.Email),
                    new Claim ( ClaimTypes.Role,"Manager"),
                    new Claim( ClaimTypes.Name, model.Name),
                    new Claim("Create", "true"),
                    new Claim("Update", "true"),
                    new Claim("Delete", "false"),
                    new Claim("Read", "true"),
                    new Claim("ManageUser", "false"),
                    ];
            }
            if (model.Policy.Equals(Policy.UserPolicy, StringComparison.OrdinalIgnoreCase))
            {
                userClaim = [
                    new Claim ( ClaimTypes.Email , model.Email),
                    new Claim ( ClaimTypes.Role ,"User"),
                    new Claim( ClaimTypes.Name, model.Name),
                    new Claim("Create", "true"),
                    new Claim("Update", "true"),
                    new Claim("Delete", "false"),
                    new Claim("Read", "true"),
                    new Claim("ManageUser", "false"),
                    ];
            }
            var result = CheckResult(await userManager.AddClaimsAsync (await FindUserByEmail( model.Email), userClaim));
            if (result.Flag)

                return new ServiceResponse(true, "User created");
            else
                return result;

        }
        private async Task<ApplicationUser> FindUserByEmail(string email)
            => await userManager.FindByEmailAsync(email);
        private async Task<ApplicationUser> FindUserById(string id)
            => await userManager.FindByIdAsync(id);
        private static ServiceResponse CheckResult(IdentityResult result)
        { if (result.Succeeded) return new ServiceResponse(true, null);
            var errors = result.Errors.Select(_ => _.Description);
            return new ServiceResponse(false , string.Join(Environment.NewLine, errors));

        }
            


        public async Task<IEnumerable<GetUserWithClaimResponseDTO>> GetUserWithClaimAsync()
        {
            var ListUser = new List<GetUserWithClaimResponseDTO>();
            var allUser = await userManager.Users.ToListAsync();
            if (allUser.Count == 0)
                return ListUser;
            foreach(var user in allUser) {
                var currentUser = await userManager.FindByIdAsync(user.Id);
                var getCurrentUserClaims = await userManager.GetClaimsAsync(currentUser);
                if (getCurrentUserClaims.Any())
                {
                    ListUser.Add(new GetUserWithClaimResponseDTO()
                    {
                        UserId= user.Id,
                        Email = getCurrentUserClaims.FirstOrDefault(_ => _.Type == ClaimTypes.Email).Value,
                        RoleName = getCurrentUserClaims.FirstOrDefault(_ => _.Type == ClaimTypes.Role).Value,
                        Name = getCurrentUserClaims.FirstOrDefault(_ => _.Type == ClaimTypes.Name).Value,
                        Create= Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Create").Value),
                        ManageUser = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "ManageUser").Value),
                        Update = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Update").Value),
                        Delete = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Delete").Value),
                        Read = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Read").Value),

                    });
                }
            }
            return ListUser;


        }

        public async Task<ServiceResponse> LoginAsync(LoginUserRequestDTO model)
        {
            var user = await FindUserByEmail(model.Email);

            if (user is null )
                return new ServiceResponse(false, "User/Email not found");
            

            var verifiedpassword = await signInManager.CheckPasswordSignInAsync(user, model.Password,false);
            if (!verifiedpassword.Succeeded) return new ServiceResponse(false, "Incorrext credintial ");
            var result = await signInManager.PasswordSignInAsync(user, model.Password, false, false);
            if (!result.Succeeded)
                return new ServiceResponse(false, "Unknown error when ypu log in");
            else 

                return new ServiceResponse(true, null);




        }

        public async Task SetupAsync() => await CreateUserAsync(new CreateUserRequestDTO()
        {
            Name = "admin",
            Email = "admin@gmail.com",
            Password = "Unclejo007!",
            Policy = Policy.AdminPolicy
        }
        );
        
        public async Task<ServiceResponse> UpdateUserAsync(ChangeUserClaimRequestDTO model)
        {
            var user = await userManager.FindByIdAsync(model.UserId);
            if (user is null) return new ServiceResponse(false, "User not found");
            var oldUserclaims = await userManager.GetClaimsAsync(user);

            Claim[] newUserClaims = 
            [
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, model.RoleName),
                new Claim("Name", model.Name),
                new Claim("Create",model.Create.ToString()),
                new Claim("Update",model.Update.ToString()),
                new Claim("Read",model.Read.ToString()),
                new Claim("ManegeUser",model.ManageUser.ToString()),
                new Claim("Delete",model.Delete.ToString()),
            ];
            var result =await userManager.RemoveClaimsAsync(user, newUserClaims);
            var respone = CheckResult(result);
            if (!respone.Flag)
                return new ServiceResponse(false, respone.message);
            var addNewClaims= await userManager.AddClaimsAsync(user,newUserClaims);
            var outcom = CheckResult(addNewClaims);
            if (outcom.Flag)
                return new ServiceResponse(true, "User updated");
            else
                return outcom;



        }

        public async Task SaveActivityAsync(ActivityTrackerRequestDTO model)
        {
            context.ActivityTracker.Add(model.Adapt(new Tracker()));
            await context.SaveChangesAsync();

        }
        public async Task<IEnumerable<ActivityTrackerResponseDTO>> GetActivityAsync()
        {
            var list = new List<ActivityTrackerResponseDTO>();
            var data= (await context.ActivityTracker.ToListAsync ()).Adapt<List<ActivityTrackerResponseDTO>>();
            foreach (var activity in data)
            {
                activity.UserName = (await FindUserById(activity.UserId)).Name;
                list.Add(activity);
            }
            return list;

            
        }
    }
}

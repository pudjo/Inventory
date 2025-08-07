

namespace Application.DTO.Response.Identity
{
    public class BaseUserClaimDTO
    {
        public string UserId { set; get; }
        public string Name { set; get; }
        public string RoleName { set; get; }
        public bool ManageUser { set; get; }

        public bool Read{ set; get; }
        public bool Delete { set; get; }
        public bool Update{ set; get; }

        public bool Create { set; get; }


    }
}

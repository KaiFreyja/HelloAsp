using MyWebAPI.Model;

namespace MyWebAPI.DTO
{
    public class RoleDto : Role
    {
        public string? profession_name { set; get; }
        public string? gender_name { set; get; }
    }
}

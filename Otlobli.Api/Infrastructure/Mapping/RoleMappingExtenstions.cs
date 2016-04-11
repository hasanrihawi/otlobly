using Otlobli.Authentication;
using Otlobli.Model;

namespace Otlobli.Infrastructure
{
    public static class RoleMappingExtenstions
    {
        public static RoleReturnModel GetRoleReturnModel(this Role role)
        {
            return new RoleReturnModel
            {
                Id = role.Id.ToString(),
                Name = role.Name
            };
        }
    }
}
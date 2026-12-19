using System.Collections.Generic;
namespace SCG.UI.Web.Models
{
    public class AdminUserRoleRowViewModel
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string CurrentRole { get; set; }
        public IReadOnlyList<string> AvailableRoles { get; set; }
    }
}

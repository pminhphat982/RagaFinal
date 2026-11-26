namespace Afrodite.DTOs
{
    public class EditUserRolesDto // Dto này dùng để chỉnh role của User trong giao diện điều chỉnh User chứ không phải giao diện tuỳ chỉnh role
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}
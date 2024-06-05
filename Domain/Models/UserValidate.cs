using Microsoft.AspNetCore.Identity;

namespace EduServer_Plataform.Domain.Models
{
    public class UserValidate : IdentityUser
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}

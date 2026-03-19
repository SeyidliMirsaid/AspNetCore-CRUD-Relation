using System;
using System.Collections;
using System.Collections.Generic;

namespace AspNetCore_CRUD_Relation.Models
{
    public class UserRole
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;  // Navigation property to User

        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;  // Navigation property to Role

        public DateTime AssignedAt { get; set; }

        // Navigation properties

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}

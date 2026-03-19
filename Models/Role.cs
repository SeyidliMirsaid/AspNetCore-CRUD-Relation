using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AspNetCore_CRUD_Relation.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Navigation properties
        // JsonIgnore - Swagger-də görünməyəcək!
        [JsonIgnore]
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}

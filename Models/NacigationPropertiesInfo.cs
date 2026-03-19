namespace AspNetCore_CRUD_Relation.Models
{
    public class NacigationPropertiesInfo
    {
        /*
            Navigation property-ləri yazmasaq: 
            Tutaq ki, class-larımız belədir:

            public class User
            {
                public int Id { get; set; }
                public string UserName { get; set; } = string.Empty;
                // Navigation property yoxdur
            }

            public class Role
            {
                public int Id { get; set; }
                public string Name { get; set; } = string.Empty;
                // Navigation property yoxdur
            }

            public class UserRole
            {
                public int UserId { get; set; }
                public int RoleId { get; set; }
                public DateTime AssignedAt { get; set; }
                // Navigation property-lər yoxdur
            }

            Birinci problem - Foreign Key-lər yaranmayacaq: yeni UserRole cədvəli yaradılarkən, 
            Entity Framework Core UserId və RoleId sahələrini foreign key kimi tanımayacaq. 
            Bu, məlumatların bütövlüyünü təmin etmək üçün vacibdir, çünki foreign key-lər 
            əlaqəli cədvəllər arasında əlaqəni qoruyur. Foreign key-lərin olmaması, 
            məlumatların uyğunsuzluğuna və silinmiş və ya dəyişdirilmiş məlumatlara səbəb ola bilər.

        -- UserRole cədvəli belə yaranacaq:
            CREATE TABLE UserRoles (
                UserId int NOT NULL,  -- Foreign Key DEYİL!
                RoleId int NOT NULL,  -- Foreign Key DEYİL!
                AssignedAt datetime2 NOT NULL
            )

            İkinci problem - Navigation property-lər olmadığı üçün, 
            əlaqəli məlumatlara daxil olmaq çətin olacaq. Məsələn, 
            bir User-ın hansı Role-lara sahib olduğunu görmək istədikdə, 
            UserRole cədvəlini əl ilə join etmək lazım gələcək.
            JOIN əməliyyatları edə bilməyəcəyik:

        // Bu kod işləməyəcək:
        var user = await _context.Users
            .Include(u => u.UserRoles)  // Error! UserRoles property-si yoxdur
            .ThenInclude(ur => ur.Role)  // Error! Role property-si yoxdur
            .ToListAsync();


            Üçüncü problem - Lazy Loading və Eager Loading kimi xüsusiyyətlərdən 
            istifadə edə bilməyəcəyik.

            
        */
    }
}

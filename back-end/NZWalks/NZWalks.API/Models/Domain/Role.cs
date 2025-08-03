namespace NZWalks.API.Models.Domain
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigation property
        public List<User_Role> UserRoles { get; set; }
    }
}

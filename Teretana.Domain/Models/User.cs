namespace Teretana.Domain.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = "";

        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public string Role { get; set; } = "Member";

        public ICollection<Workout> Workouts { get; set; }
        = new List<Workout>();
    }
}

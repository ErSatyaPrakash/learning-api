using Microsoft.EntityFrameworkCore;

namespace learning_api.Models
{
    public class StudentDbContext :DbContext
    {
        public StudentDbContext(DbContextOptions options):  base(options)
        {

        }
       
        public DbSet<Student> Students { get; set; } = null!;
    }
}

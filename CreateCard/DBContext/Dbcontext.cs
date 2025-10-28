using CreateCard.Model;
using Microsoft.EntityFrameworkCore;

namespace CreateCard.DBContext
{
    public class Dbcontext:DbContext
    {
        public Dbcontext(DbContextOptions<Dbcontext> options) : base(options) { }
       public DbSet<Student> Students { get; set; }
    }
}

using DemoWeb.MVC.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoWeb.MVC.Data
{
	public class DemoWebDbContext : DbContext
	{
		// Constructor
		public DemoWebDbContext(DbContextOptions<DemoWebDbContext> options)
			: base(options)
		{
		}

		// Tables
		//public DbSet<Student> Students { get; set; }
		public DbSet<Product> Products { get; set; }
	}
}

using Koko.Web.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Data;

// IdentityDbContext adds the Identity tables (users, roles, ...) to our database.
// Our own tables (Day 2) will be added here as DbSet properties.
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
}

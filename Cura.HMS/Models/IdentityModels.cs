using Cura.HMS.Models.Tables;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class IdentityModels
    {
    }

    //public class EmployeeDbContext : DbContext
    //{
    //    public EmployeeDbContext(DbContextOptions options) : base(options)
    //    {
    //    }

    //    public DbSet<Employee> Employees { get; set; }
    //}

    //public class ApplicationUser : IdentityUser
    //{
    //    public int DepartmentId { get; set; }
    //    public int UserId { get; set; }
    //    public bool IsEnable { get; set; }
    //    //public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
    //    //{
    //    //    // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
    //    //  //  var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
    //    //    var userIdentity = await manager.CreateAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
    //    //    // Add custom user claims here
    //    //    return userIdentity;
    //    //}
    //}



    //   public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    //public class ApplicationDbContext : DbContext
    //{
    //    //public ApplicationDbContext()
    //    //    : base("DefaultConnection", throwIfV1Schema: false)
    //    //{
    //    //}
    //    public ApplicationDbContext(DbContextOptions options) : base(options)
    //    {
    //    }
    //    public DbSet<Table_TestTable> Table_TestTable { get; set; }
    //    public DbSet<Tb_DataList> Tb_DataList { get; set; }


    //}

}

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roventa.Database.Models
{
    public partial class RoventaContext
    {
        public class RoventaContext()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source = (localdb)\\MSSQLLocalDB;Initial Catalog = Roventa; Integrated Security = True");
            base.OnConfiguring(optionsBuilder);
        }
    }
}

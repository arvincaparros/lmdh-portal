using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace lmdh_portal.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Model.Registration> Registrations { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=SQL9001.site4now.net;Initial Catalog=db_abdf56_lmdh;User Id=db_abdf56_lmdh_admin;Password=Lmdhadmin2025",
                sqlOptions => sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,                 // number of retries
                    maxRetryDelay: TimeSpan.FromSeconds(10), // delay between retries
                    errorNumbersToAdd: null           // retry for all transient errors
                ));
        }

    }
}

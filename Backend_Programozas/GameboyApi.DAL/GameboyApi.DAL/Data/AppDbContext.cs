using System;
using System.Collections.Generic;
using System.Text;
using GameboyApi.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameboyApi.DAL.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Game> Games { get; set; }
    }
}
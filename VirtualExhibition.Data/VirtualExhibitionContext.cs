using Agrin2.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using VirtualExhibition.Core.DomainModels.Blog;
using VirtualExhibition.Core.DomainModels.Commudity;
using VirtualExhibition.Core.DomainModels.Setting;

namespace VirtualExhibition.Data
{
    public class VirtualExhibitionContext : DbContext
    {
        public VirtualExhibitionContext(DbContextOptions<VirtualExhibitionContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("exhibition");
            base.OnModelCreating(modelBuilder);
        }

        void LoadEntities(Assembly asm, ModelBuilder modelBuilder, string nameSpace)
        {
            EntityHelper.LoadEntities(asm, modelBuilder, nameSpace);
        }

        public DbSet<News> News { get; set; }
        public DbSet<Exhibition> Exhibition { get; set; }
        public DbSet<Payment> Payment { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<Plan> Plan { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<JobOpportunity> JobOpportunity { get; set; }
        public DbSet<JobOpportunityRequest> JobOpportunityRequest { get; set; }
        public DbSet<Document> Document { get; set; }
        public DbSet<HallOption> HallOption { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;

namespace Curriculum_Vitae.Models
{

    public class MyDBContext : DbContext
    {                                      // المشيد هذا هو اول شيء يظهر بعد تشغيل البرنامج 
        public MyDBContext(DbContextOptions<MyDBContext> options)
        : base(options) { }

        public DbSet<User> TBUser { get; set; }
        public DbSet<JOB> TBJOB { get; set; }
        public DbSet<CV> TBCV { get; set; }
        public DbSet<Application> TBApplication { get; set; }
        public DbSet<Condition_Type> TBCondition_Type { get; set; }
        public DbSet<JobCondition> TBJobCondition { get; set; }
        


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Application>()
                .HasOne(r=>r.us1_obj)
                .WithMany()
                .HasForeignKey(r=>r.UserID)
                .OnDelete(DeleteBehavior.Cascade);

           
            modelBuilder.Entity<Application>()
                .HasOne(r => r.jo_obj)
                .WithMany()
                .HasForeignKey(r => r.JobID)
                .OnDelete(DeleteBehavior.Cascade);
        }


    }
}

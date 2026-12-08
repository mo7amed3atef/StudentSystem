using Microsoft.EntityFrameworkCore;
using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Data
{
    internal class StudentSystemContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Homework> HomeworkSubmissions { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.; initial catalog = StudentSystem ;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Student>()
                        .Property(s => s.Name)
                        .HasMaxLength(100)
                        .IsUnicode(true);

            modelBuilder.Entity<Student>()
                        .Property(s => s.PhoneNumber)
                        .HasMaxLength(10)
                        .IsUnicode(false)
                        .IsRequired(false);

            modelBuilder.Entity<Student>()
                        .Property(s => s.Birthday)
                        .IsRequired(false);


            modelBuilder.Entity<Course>()
                        .Property(c => c.Name)
                        .HasMaxLength(80)
                        .IsUnicode(true);

            modelBuilder.Entity<Course>()
                        .Property(c => c.Description)
                        .IsUnicode(true)
                        .IsRequired(false);


            modelBuilder.Entity<Resource>()
                        .Property(r => r.Name)
                        .HasMaxLength(50)
                        .IsUnicode(true);

            modelBuilder.Entity<Resource>()
                        .Property(r => r.Url)
                        .IsUnicode(false);


            modelBuilder.Entity<Homework>()
                        .Property(h => h.Content)
                        .IsUnicode(false);


            modelBuilder.Entity<StudentCourse>()
                        .HasKey(sc => new { sc.StudentId, sc.CourseId });


            // Student and StudentCourse
            modelBuilder.Entity<StudentCourse>()
                        .HasOne<Student>()
                        .WithMany()
                        .HasForeignKey(sc => sc.StudentId);

            // Course and StudentCourse
            modelBuilder.Entity<StudentCourse>()
                        .HasOne<Course>()
                        .WithMany()
                        .HasForeignKey(sc => sc.CourseId);

            // Student and Homework
            modelBuilder.Entity<Homework>()
                        .HasOne<Student>()
                        .WithMany()
                        .HasForeignKey(h => h.StudentId);

            // Course and Homework
            modelBuilder.Entity<Homework>()
                        .HasOne<Course>()
                        .WithMany()
                        .HasForeignKey(h => h.CourseId);

            // Course and Resource
            modelBuilder.Entity<Resource>()
                        .HasOne<Course>()
                        .WithMany()
                        .HasForeignKey(r => r.CourseId);


        }

    }
}

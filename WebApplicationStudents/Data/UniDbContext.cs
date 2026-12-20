using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebApplicationStudents.Models;

namespace WebApplicationStudents.Data;

public partial class UniDbContext : DbContext
{
    public UniDbContext(DbContextOptions<UniDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("grades_pkey");

            entity.ToTable("grades");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Algeom).HasColumnName("algeom");
            entity.Property(e => e.AvgGrade).HasColumnName("avg_grade");
            entity.Property(e => e.Calculus).HasColumnName("calculus");
            entity.Property(e => e.DiscretMath).HasColumnName("discret_math");
            entity.Property(e => e.Fhl).HasColumnName("fhl");
            entity.Property(e => e.Physics).HasColumnName("physics");
            entity.Property(e => e.Programming).HasColumnName("programming");
            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.UkrainianLang).HasColumnName("ukrainian_lang");

            entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("grades_student_id_fkey");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("students_pkey");

            entity.ToTable("students");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CourseTitle)
                .HasMaxLength(6)
                .IsFixedLength()
                .HasColumnName("course_title");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.FirstName)
                .HasMaxLength(15)
                .HasColumnName("first_name");
            entity.Property(e => e.GroupTitle)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("group_title");
            entity.Property(e => e.LastName)
                .HasMaxLength(15)
                .HasColumnName("last_name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

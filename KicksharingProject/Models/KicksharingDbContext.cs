using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KicksharingProject.Models;

public partial class KicksharingDbContext : DbContext
{
    public KicksharingDbContext()
    {
    }

    public KicksharingDbContext(DbContextOptions<KicksharingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<PaymentStatus> PaymentStatuses { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Scooter> Scooters { get; set; }

    public virtual DbSet<ScooterModel> ScooterModels { get; set; }

    public virtual DbSet<ScooterStatus> ScooterStatuses { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<TripStatus> TripStatuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=kicksharing_db;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PaymentStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("payment_statuses_pkey");

            entity.ToTable("payment_statuses");

            entity.HasIndex(e => e.StatusName, "payment_statuses_status_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .HasColumnName("status_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RoleName, "roles_role_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<Scooter>(entity =>
        {
            entity.HasKey(e => e.SerialNumber).HasName("scooters_pkey");

            entity.ToTable("scooters");

            entity.Property(e => e.SerialNumber)
                .HasMaxLength(50)
                .HasColumnName("serial_number");
            entity.Property(e => e.CurrentBattery).HasColumnName("current_battery");
            entity.Property(e => e.CurrentLocation)
                .HasMaxLength(200)
                .HasColumnName("current_location");
            entity.Property(e => e.CurrentMileage).HasColumnName("current_mileage");
            entity.Property(e => e.IdModel).HasColumnName("id_model");
            entity.Property(e => e.IdStatus).HasColumnName("id_status");
            entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");

            entity.HasOne(d => d.IdModelNavigation).WithMany(p => p.Scooters)
                .HasForeignKey(d => d.IdModel)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("scooters_id_model_fkey");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Scooters)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("scooters_id_status_fkey");
        });

        modelBuilder.Entity<ScooterModel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("scooter_models_pkey");

            entity.ToTable("scooter_models");

            entity.HasIndex(e => e.ModelName, "scooter_models_model_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MaxSpeed).HasColumnName("max_speed");
            entity.Property(e => e.ModelName)
                .HasMaxLength(100)
                .HasColumnName("model_name");
            entity.Property(e => e.PowerWatt).HasColumnName("power_watt");
            entity.Property(e => e.PricePerMinute).HasColumnName("price_per_minute");
            entity.Property(e => e.RangeKm).HasColumnName("range_km");
            entity.Property(e => e.WeightKg).HasColumnName("weight_kg");
        });

        modelBuilder.Entity<ScooterStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("scooter_statuses_pkey");

            entity.ToTable("scooter_statuses");

            entity.HasIndex(e => e.StatusName, "scooter_statuses_status_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .HasColumnName("status_name");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("trips_pkey");

            entity.ToTable("trips");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.DistanceMeters).HasColumnName("distance_meters");
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.IdPaymentStatus).HasColumnName("id_payment_status");
            entity.Property(e => e.IdTripStatus).HasColumnName("id_trip_status");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(50)
                .HasColumnName("serial_number");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.StartTime).HasColumnName("start_time");

            entity.HasOne(d => d.IdPaymentStatusNavigation).WithMany(p => p.Trips)
                .HasForeignKey(d => d.IdPaymentStatus)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("trips_id_payment_status_fkey");

            entity.HasOne(d => d.IdTripStatusNavigation).WithMany(p => p.Trips)
                .HasForeignKey(d => d.IdTripStatus)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("trips_id_trip_status_fkey");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Trips)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("trips_id_user_fkey");
        });

        modelBuilder.Entity<TripStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("trip_statuses_pkey");

            entity.ToTable("trip_statuses");

            entity.HasIndex(e => e.StatusName, "trip_statuses_status_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .HasColumnName("status_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Phone, "users_phone_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("full_name");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.Pass)
                .HasMaxLength(100)
                .HasColumnName("pass");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.RegistrationDate).HasColumnName("registration_date");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_id_role_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

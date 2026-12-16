using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using project.Models;

namespace project.Data;

public partial class PosDbContext : DbContext
{
    public PosDbContext(DbContextOptions<PosDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Inv_Tran> Inv_Trans { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<Purchase_Detail> Purchase_Details { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<Sale_Detail> Sale_Details { get; set; }

    public virtual DbSet<Stock_Tran> Stock_Trans { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Trans_Detail> Trans_Details { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>("Seq_Branches_B_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Categories_C_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Customer_C_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Inv_Trans_T_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Inventory_Inv_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Payment_Pay_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Product_P_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Purchase_P_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Purchase_Details_PD_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Roles_R_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Sales_S_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Sale_Details_SD_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Stock_Trans_Trans_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Suppliers_S_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Trans_Detail_TD_Id", "dbo");
        modelBuilder.HasSequence<int>("Seq_Users_User_Id", "dbo");

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.B_Id);

            entity.Property(e => e.B_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Branches_B_Id]");
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.B_Name)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Manager).WithMany(p => p.Branches)
                .HasForeignKey(d => d.Manager_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Branches_Users");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.C_Id);

            entity.Property(e => e.C_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Categories_C_Id]");
            entity.Property(e => e.C_Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.C_Id);

            entity.ToTable("Customer");

            entity.Property(e => e.C_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Customer_C_Id]");
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.HasOne(d => d.B_IdNavigation).WithMany()
                .HasForeignKey(d => d.B_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Customer_Branches");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Inv_Tran>(entity =>
        {
            entity.HasKey(e => e.T_Id);

            entity.Property(e => e.T_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Inv_Trans_T_Id]");
            entity.Property(e => e.Created_At)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Current_Balance).HasPrecision(18, 3);
            entity.Property(e => e.Quantity).HasPrecision(18, 3);
            entity.ToTable("Inv_Trans", table =>
            {
                table.HasCheckConstraint("CK_Inv_Trans_Quantity_Positive", "[Quantity] > 0");
                table.HasCheckConstraint("CK_Inv_Trans_Current_Balance_NonNegative", "[Current_Balance] >= 0");
            });
            entity.Property(e => e.Trans_Type)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.B_IdNavigation).WithMany(p => p.Inv_Trans)
                .HasForeignKey(d => d.B_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inv_Trans_Branches");

            entity.HasOne(d => d.P_IdNavigation).WithMany(p => p.Inv_Trans)
                .HasForeignKey(d => d.P_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inv_Trans_Product");

            entity.HasOne(d => d.User).WithMany(p => p.Inv_Trans)
                .HasForeignKey(d => d.User_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inv_Trans_Users");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(e => e.Inv_Id);

            entity.Property(e => e.Inv_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Inventory_Inv_Id]");
            entity.Property(e => e.Quantity).HasPrecision(18, 3);

            entity.HasIndex(e => new { e.B_Id, e.P_Id }).IsUnique();

            entity.ToTable("Inventory", table =>
                table.HasCheckConstraint("CK_Inventory_Quantity_NonNegative", "[Quantity] >= 0"));

            entity.HasOne(d => d.B_IdNavigation).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.B_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_Branches");

            entity.HasOne(d => d.P_IdNavigation).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.P_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_Product");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Pay_Id);

            entity.ToTable("Payment");

            entity.Property(e => e.Pay_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Payment_Pay_Id]");
            entity.Property(e => e.Notes)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.S_IdNavigation).WithMany(p => p.Payments)
                .HasForeignKey(d => d.S_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payment_Sales");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.P_Id);

            entity.ToTable("Product");

            entity.Property(e => e.P_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Product_P_Id]");
            entity.Property(e => e.P_Name)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.C_IdNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.C_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Categories");
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.P_Id);

            entity.ToTable("Purchase");

            entity.Property(e => e.P_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Purchase_P_Id]");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.S_IdNavigation).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.S_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Purchase_Suppliers");

            entity.HasOne(d => d.B_IdNavigation).WithMany()
                .HasForeignKey(d => d.B_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Purchase_Branches");
        });

        modelBuilder.Entity<Purchase_Detail>(entity =>
        {
            entity.HasKey(e => e.PD_Id);

            entity.Property(e => e.PD_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Purchase_Details_PD_Id]");
            entity.Property(e => e.Quantity).HasPrecision(18, 3);
            entity.ToTable("Purchase_Details", table =>
                table.HasCheckConstraint("CK_Purchase_Details_Quantity_Positive", "[Quantity] > 0"));

            entity.HasOne(d => d.Product_P).WithMany(p => p.Purchase_Details)
                .HasForeignKey(d => d.Product_P_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Purchase_Details_Product");

            entity.HasOne(d => d.Product_PNavigation).WithMany(p => p.Purchase_Details)
                .HasForeignKey(d => d.Purchase_P_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Purchase_Details_Purchase");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.R_Id);

            entity.Property(e => e.R_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Roles_R_Id]");
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.R_Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.S_Id);

            entity.Property(e => e.S_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Sales_S_Id]");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.B_IdNavigation).WithMany(p => p.Sales)
                .HasForeignKey(d => d.B_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Branches");

            entity.HasOne(d => d.C_IdNavigation).WithMany(p => p.Sales)
                .HasForeignKey(d => d.C_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Customer");

            entity.HasOne(d => d.User).WithMany(p => p.Sales)
                .HasForeignKey(d => d.User_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Users");
        });

        modelBuilder.Entity<Sale_Detail>(entity =>
        {
            entity.HasKey(e => e.SD_Id);

            entity.Property(e => e.SD_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Sale_Details_SD_Id]");
            entity.Property(e => e.Quantity).HasPrecision(18, 3);
            entity.ToTable("Sale_Details", table =>
                table.HasCheckConstraint("CK_Sale_Details_Quantity_Positive", "[Quantity] > 0"));

            entity.HasOne(d => d.P_IdNavigation).WithMany(p => p.Sale_Details)
                .HasForeignKey(d => d.P_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sale_Details_Product");

            entity.HasOne(d => d.S_IdNavigation).WithMany(p => p.Sale_Details)
                .HasForeignKey(d => d.S_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sale_Details_Sales");
        });

        modelBuilder.Entity<Stock_Tran>(entity =>
        {
            entity.HasKey(e => e.Trans_Id);

            entity.Property(e => e.Trans_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Stock_Trans_Trans_Id]");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.From_B).WithMany(p => p.Stock_Trans)
                .HasForeignKey(d => d.From_B_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stock_Trans_Purchase");

            entity.HasOne(d => d.To_B).WithMany(p => p.Stock_Trans)
                .HasForeignKey(d => d.To_B_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stock_Trans_Branches");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.S_Id);

            entity.Property(e => e.S_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Suppliers_S_Id]");
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.S_Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Trans_Detail>(entity =>
        {
            entity.HasKey(e => e.TD_Id);

            entity.Property(e => e.TD_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Trans_Detail_TD_Id]");
            entity.Property(e => e.Quantity).HasPrecision(18, 3);
            entity.ToTable("Trans_Detail", table =>
                table.HasCheckConstraint("CK_Trans_Detail_Quantity_Positive", "[Quantity] > 0"));

            entity.HasOne(d => d.P_IdNavigation).WithMany(p => p.Trans_Details)
                .HasForeignKey(d => d.P_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trans_Detail_Product");

            entity.HasOne(d => d.Trans).WithMany(p => p.Trans_Details)
                .HasForeignKey(d => d.Trans_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trans_Detail_Stock_Trans");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.User_Id);

            entity.Property(e => e.User_Id).ValueGeneratedOnAdd().HasDefaultValueSql("NEXT VALUE FOR [dbo].[Seq_Users_User_Id]");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.F_Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.L_Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

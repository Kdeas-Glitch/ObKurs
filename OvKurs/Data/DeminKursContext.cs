using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using OvKurs.Models;

namespace OvKurs.Data;

public partial class DeminKursContext : DbContext
{
    public DeminKursContext()
    {
    }

    public DeminKursContext(DbContextOptions<DeminKursContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ВидыОбъектов> ВидыОбъектовs { get; set; }

    public virtual DbSet<Клиенты> Клиентыs { get; set; }

    public virtual DbSet<Компании> Компанииs { get; set; }

    public virtual DbSet<Контракты> Контрактыs { get; set; }

    public virtual DbSet<Объекты> Объектыs { get; set; }

    public virtual DbSet<Предложения> Предложенияs { get; set; }

    public virtual DbSet<Риелторы> Риелторыs { get; set; }

    public virtual DbSet<Услуги> Услугиs { get; set; }

    public virtual DbSet<Характеристика> Характеристикаs { get; set; }

    public virtual DbSet<ХарактеристикиОбъекта> ХарактеристикиОбъектаs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=Demin_Kurs;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ВидыОбъектов>(entity =>
        {
            entity.HasKey(e => e.IdTypeObj);

            entity.ToTable("Виды Объектов");

            entity.Property(e => e.IdTypeObj)
                .ValueGeneratedNever()
                .HasColumnName("id_Type_obj");
            entity.Property(e => e.Название).IsUnicode(false);
        });

        modelBuilder.Entity<Клиенты>(entity =>
        {
            entity.HasKey(e => e.IdClient).HasName("PK__Клиенты__F08F1F761B2C4947");

            entity.ToTable("Клиенты");

            entity.Property(e => e.IdClient).HasColumnName("id_Client");
            entity.Property(e => e.ПаспортныеДанные)
                .HasMaxLength(100)
                .HasColumnName("Паспортные данные");
            entity.Property(e => e.Телефон)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Фио)
                .HasMaxLength(150)
                .HasColumnName("ФИО");
        });

        modelBuilder.Entity<Компании>(entity =>
        {
            entity.HasKey(e => e.IdComp);

            entity.ToTable("Компании");

            entity.Property(e => e.IdComp)
                .ValueGeneratedNever()
                .HasColumnName("id_Comp");
            entity.Property(e => e.Название).IsUnicode(false);
            entity.Property(e => e.ЮрАдресс)
                .IsUnicode(false)
                .HasColumnName("Юр адресс");
        });

        modelBuilder.Entity<Контракты>(entity =>
        {
            entity.HasKey(e => e.IdCont);

            entity.ToTable("Контракты");

            entity.Property(e => e.IdCont)
                .ValueGeneratedNever()
                .HasColumnName("Id_Cont");
            entity.Property(e => e.IdClient).HasColumnName("id_Client");
            entity.Property(e => e.IdOffer).HasColumnName("id_Offer");
            entity.Property(e => e.IdRiel).HasColumnName("Id_Riel");
            entity.Property(e => e.ДатаРасторжения)
                .HasColumnType("datetime")
                .HasColumnName("Дата расторжения");
            entity.Property(e => e.ДатаРегистрации)
                .HasColumnType("datetime")
                .HasColumnName("Дата регистрации");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Контрактыs)
                .HasForeignKey(d => d.IdClient)
                .HasConstraintName("FK_Contracts_Clients");

            entity.HasOne(d => d.IdOfferNavigation).WithMany(p => p.Контрактыs)
                .HasForeignKey(d => d.IdOffer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Контракты_Предложения");
        });

        modelBuilder.Entity<Объекты>(entity =>
        {
            entity.HasKey(e => e.IdObj);

            entity.ToTable("Объекты");

            entity.Property(e => e.IdObj).HasColumnName("id_Obj");
            entity.Property(e => e.IdClient).HasColumnName("id_Client");
            entity.Property(e => e.IdTypeObj).HasColumnName("id_Type_obj");
            entity.Property(e => e.Адрес).IsUnicode(false);

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Объектыs)
                .HasForeignKey(d => d.IdClient)
                .HasConstraintName("FK_Objects_Clients");

            entity.HasOne(d => d.IdTypeObjNavigation).WithMany(p => p.Объектыs)
                .HasForeignKey(d => d.IdTypeObj)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Объекты_Виды Объектов");
        });

        modelBuilder.Entity<Предложения>(entity =>
        {
            entity.HasKey(e => e.IdOffer);

            entity.ToTable("Предложения");

            entity.Property(e => e.IdOffer).HasColumnName("id_Offer");
            entity.Property(e => e.IdObj).HasColumnName("id_Obj");
            entity.Property(e => e.IdRiel).HasColumnName("id_Riel");
            entity.Property(e => e.IdUsl).HasColumnName("id_Usl");
            entity.Property(e => e.ДатаДобавления)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Дата добавления");
            entity.Property(e => e.Описание).IsUnicode(false);

            entity.HasOne(d => d.IdObjNavigation).WithMany(p => p.Предложенияs)
                .HasForeignKey(d => d.IdObj)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Предложения_Объекты");

            entity.HasOne(d => d.IdRielNavigation).WithMany(p => p.Предложенияs)
                .HasForeignKey(d => d.IdRiel)
                .HasConstraintName("FK_Предложения_Риелторы");

            entity.HasOne(d => d.IdUslNavigation).WithMany(p => p.Предложенияs)
                .HasForeignKey(d => d.IdUsl)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Предложения_Услуги");
        });

        modelBuilder.Entity<Риелторы>(entity =>
        {
            entity.HasKey(e => e.IdRiel);

            entity.ToTable("Риелторы");

            entity.Property(e => e.IdRiel)
                .ValueGeneratedNever()
                .HasColumnName("Id_Riel");
            entity.Property(e => e.IdComp).HasColumnName("id_Comp");
            entity.Property(e => e.ПроцентнаяСтавка).HasColumnName("Процентная ставка");
            entity.Property(e => e.Фио)
                .IsUnicode(false)
                .HasColumnName("ФИО");

            entity.HasOne(d => d.IdCompNavigation).WithMany(p => p.Риелторыs)
                .HasForeignKey(d => d.IdComp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Риелторы_Компании");

            entity.HasMany(d => d.IdTypeObjs).WithMany(p => p.IdRiels)
                .UsingEntity<Dictionary<string, object>>(
                    "РиелторыВидыОбъектов",
                    r => r.HasOne<ВидыОбъектов>().WithMany()
                        .HasForeignKey("IdTypeObj")
                        .HasConstraintName("FK_Риелторы_Виды_Объектов_Виды_Объектов"),
                    l => l.HasOne<Риелторы>().WithMany()
                        .HasForeignKey("IdRiel")
                        .HasConstraintName("FK_Риелторы_Виды_Объектов_Риелторы"),
                    j =>
                    {
                        j.HasKey("IdRiel", "IdTypeObj");
                        j.ToTable("Риелторы_Виды_Объектов");
                        j.IndexerProperty<int>("IdRiel").HasColumnName("Id_Riel");
                        j.IndexerProperty<int>("IdTypeObj").HasColumnName("id_Type_obj");
                    });
        });

        modelBuilder.Entity<Услуги>(entity =>
        {
            entity.HasKey(e => e.IdUsl);

            entity.ToTable("Услуги");

            entity.Property(e => e.IdUsl)
                .ValueGeneratedNever()
                .HasColumnName("Id_Usl");
            entity.Property(e => e.Название).IsUnicode(false);
        });

        modelBuilder.Entity<Характеристика>(entity =>
        {
            entity.HasKey(e => e.IdHar).HasName("PK_Haracte");

            entity.ToTable("Характеристика");

            entity.Property(e => e.IdHar)
                .ValueGeneratedNever()
                .HasColumnName("id_Har");
            entity.Property(e => e.Type).IsUnicode(false);
        });

        modelBuilder.Entity<ХарактеристикиОбъекта>(entity =>
        {
            entity.HasKey(e => e.IdObjHar);

            entity.ToTable("Характеристики_Объекта");

            entity.Property(e => e.IdObjHar).HasColumnName("id_Obj_Har");
            entity.Property(e => e.IdHar).HasColumnName("id_Har");
            entity.Property(e => e.IdObj).HasColumnName("id_Obj");

            entity.HasOne(d => d.IdHarNavigation).WithMany(p => p.ХарактеристикиОбъектаs)
                .HasForeignKey(d => d.IdHar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Характеристики_Объекта_Характеристика");

            entity.HasOne(d => d.IdObjNavigation).WithMany(p => p.ХарактеристикиОбъектаs)
                .HasForeignKey(d => d.IdObj)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Характеристики_Объекта_Объекты");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

namespace Test
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;
    using System.Data.Entity.Validation;
    using System.Text;

    public partial class УчебнаяEntities : DbContext
    {
        public УчебнаяEntities()
            : base("name=УчебнаяEntities")
        {
            // Отключаем для предотвращения ошибок
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;
            this.Configuration.AutoDetectChangesEnabled = true;

            // Для дебага
            this.Database.Log = s => System.Diagnostics.Debug.WriteLine(s);
        }

        public static УчебнаяEntities GetContext()
        {
            return new УчебнаяEntities();
        }

        // Переопределяем SaveChanges для лучшей обработки ошибок
        public override int SaveChanges()
        {
            try
            {
                return base.SaveChanges();
            }
            catch (DbEntityValidationException ex)
            {
                // Собираем все ошибки валидации
                var sb = new StringBuilder();

                foreach (var failure in ex.EntityValidationErrors)
                {
                    sb.AppendFormat("{0} failed validation\n", failure.Entry.Entity.GetType());
                    foreach (var error in failure.ValidationErrors)
                    {
                        sb.AppendFormat("- {0} : {1}", error.PropertyName, error.ErrorMessage);
                        sb.AppendLine();
                    }
                }

                throw new DbEntityValidationException(
                    "Entity Validation Failed - errors follow:\n" +
                    sb.ToString(), ex);
            }
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }

        public virtual DbSet<Пользователи> Пользователи { get; set; }
        public virtual DbSet<Товары> Товары { get; set; }
    }
}
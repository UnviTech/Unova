namespace Unova.Infrastructure.Configurations;

public class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> builder)
    {
        builder.ToTable("AspNetLanguages");

        builder.HasKey(x => x.ID);

        builder.Property(x => x.Iso639Code)
            .HasMaxLength(5)
            .IsRequired();

        builder.HasIndex(x => x.Iso639Code)
            .IsUnique();

        builder.Property(x => x.Name)
            .HasMaxLength(55)
            .IsRequired();
    }
}

using DealWise.Domain.Saved;
using DealWise.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DealWise.Infrastructure.Persistence.Configurations;

internal sealed class SearchRecordConfiguration : IEntityTypeConfiguration<SearchRecord>
{
    public void Configure(EntityTypeBuilder<SearchRecord> row)
    {
        row.ToTable("search_history", table =>
            table.HasCheckConstraint("ck_search_history_query", "TRIM(query) <> ''"));
        row.Property(x => x.Query).HasMaxLength(SearchPhrase.MaximumLength).UseCollation("utf8mb4_bin");
        row.HasIndex(x => x.PublicId).IsUnique();
        row.HasIndex(x => new { x.UserId, x.Query }).IsUnique();
        row.HasIndex(x => new { x.UserId, x.SearchedAt });
        row.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

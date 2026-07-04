using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SyncContentDecksModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No-op: Decks/Cards already exist from AddDecksTable/AddCardsTable (T1's promoted
            // migrations). This migration exists only to reconcile the EF model snapshot with the
            // Domain entities added afterwards (T2/T3) — the schema itself does not change.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No-op — see Up().
        }
    }
}

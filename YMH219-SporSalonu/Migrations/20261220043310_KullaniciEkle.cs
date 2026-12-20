using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YMH219_SporSalonu.Migrations
{
    /// <inheritdoc />
    public partial class KullaniciEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Adı ve soyadı"
                    ),
                    Rol = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Yonetici, Resepsiyon ya da Antrenor"
                    ),
                    AntrenorId = table.Column<int>(
                        type: "INTEGER",
                        nullable: true,
                        comment: "Rolü antrenör ise bağlı antrenör kaydı"
                    ),
                    PinOzeti = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "PIN'in PBKDF2 özeti (Base64); PIN belirlenmediyse NULL"
                    ),
                    PinTuzu = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Özet için rastgele tuz (Base64)"
                    ),
                    YanlisDeneme = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Art arda yanlış PIN denemesi"
                    ),
                    BeklemeBitis = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Çok yanlış denemeden sonra bekletmenin bittiği an"
                    ),
                    Aktif = table.Column<bool>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Kullanıcı aktif mi; ayrılan personel silinmez, pasife alınır"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Antrenorler_AntrenorId",
                        column: x => x.AntrenorId,
                        principalTable: "Antrenorler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull
                    );
                },
                comment: "Programı kullanan personel"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_AntrenorId",
                table: "Kullanicilar",
                column: "AntrenorId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Kullanicilar");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YMH219_SporSalonu.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Antrenorler",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    Uzmanlik = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Uzmanlık alanı (ör. fitness, pilates)"
                    ),
                    SaatUcreti = table.Column<decimal>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Özel ders saat ücreti (TL)"
                    ),
                    Ad = table.Column<string>(type: "TEXT", nullable: false, comment: "Adı"),
                    Soyad = table.Column<string>(type: "TEXT", nullable: false, comment: "Soyadı"),
                    Telefon = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Cep telefonu"
                    ),
                    Aktif = table.Column<bool>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Kişi aktif mi; ayrılan kişi silinmez, pasife alınır"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Antrenorler", x => x.Id);
                },
                comment: "Salonun antrenörleri"
            );

            migrationBuilder.CreateTable(
                name: "Paketler",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false, comment: "Paket adı"),
                    SureGun = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Paketin süresi (gün)"
                    ),
                    Fiyat = table.Column<decimal>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Güncel satış fiyatı (TL)"
                    ),
                    GirisHakki = table.Column<int>(
                        type: "INTEGER",
                        nullable: true,
                        comment: "Toplam giriş hakkı; NULL ise sınırsız"
                    ),
                    PtSeansSayisi = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Pakete dahil özel ders (PT) seansı sayısı"
                    ),
                    DondurmaHakkiGun = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Üyeliğin en çok kaç gün dondurulabileceği"
                    ),
                    Aktif = table.Column<bool>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Satışta mı; satıştan kalkan paket eski üyeliklerde görünmeye devam eder"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paketler", x => x.Id);
                },
                comment: "Satılan üyelik paketleri"
            );

            migrationBuilder.CreateTable(
                name: "Uyeler",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    UyeNo = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Üye numarası, benzersiz"
                    ),
                    Eposta = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "E-posta adresi"
                    ),
                    DogumTarihi = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Doğum tarihi"
                    ),
                    Cinsiyet = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Kadin, Erkek ya da Belirtilmedi"
                    ),
                    AcilKisi = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Acil durumda aranacak kişi"
                    ),
                    AcilTelefon = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Acil durumda aranacak kişinin telefonu"
                    ),
                    SaglikNotu = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Antrenörün bilmesi gereken sağlık durumu"
                    ),
                    Hedef = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Üyenin hedefi: KiloVerme, KasKazanma, Kondisyon ya da Saglik"
                    ),
                    KayitTarihi = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Salona ilk kayıt tarihi"
                    ),
                    AntrenorId = table.Column<int>(
                        type: "INTEGER",
                        nullable: true,
                        comment: "Sorumlu antrenör; atanmamışsa NULL"
                    ),
                    Ad = table.Column<string>(type: "TEXT", nullable: false, comment: "Adı"),
                    Soyad = table.Column<string>(type: "TEXT", nullable: false, comment: "Soyadı"),
                    Telefon = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Cep telefonu"
                    ),
                    Aktif = table.Column<bool>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Kişi aktif mi; ayrılan kişi silinmez, pasife alınır"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uyeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Uyeler_Antrenorler_AntrenorId",
                        column: x => x.AntrenorId,
                        principalTable: "Antrenorler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull
                    );
                },
                comment: "Salonun üyeleri"
            );

            migrationBuilder.CreateTable(
                name: "AntrenmanProgramlari",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    UyeId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Programın hazırlandığı üye"
                    ),
                    OlusturmaTarihi = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Programın üretildiği an"
                    ),
                    Hedef = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Program hedefi: KiloVerme, KasKazanma, Kondisyon ya da Saglik"
                    ),
                    Seviye = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Üyenin antrenman seviyesi"
                    ),
                    HaftalikGun = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Haftada kaç gün antrenman yapılacağı"
                    ),
                    Model = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Programı üreten Ollama modeli"
                    ),
                    Istem = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Modele gönderilen istem, değiştirilmeden"
                    ),
                    Cevap = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Modelin cevabı, değiştirilmeden"
                    ),
                    Onaylandi = table.Column<bool>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Antrenör programı onayladı mı"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AntrenmanProgramlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AntrenmanProgramlari_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                },
                comment: "Ollama ile üretilen antrenman programları"
            );

            migrationBuilder.CreateTable(
                name: "Uyelikler",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    UyeId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Üyeliğin sahibi"
                    ),
                    PaketId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Satılan paket"
                    ),
                    OncekiUyelikId = table.Column<int>(
                        type: "INTEGER",
                        nullable: true,
                        comment: "Bu üyelik bir yenilemeyse yenilenen üyelik; ilk üyelikte NULL. Tahmin modelinin etiketi bu zincirden çıkarılır"
                    ),
                    Baslangic = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Başlangıç tarihi"
                    ),
                    Bitis = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Bitiş tarihi; dondurulan gün kadar uzar"
                    ),
                    KalanGiris = table.Column<int>(
                        type: "INTEGER",
                        nullable: true,
                        comment: "Kalan giriş hakkı; NULL ise sınırsız"
                    ),
                    KalanPtSeans = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Kalan özel ders seansı"
                    ),
                    Durum = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Bekliyor, Aktif, Donduruldu, Bitti ya da IptalEdildi"
                    ),
                    IptalNedeni = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "İptal edildiyse nedeni"
                    ),
                    SatisTarihi = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Satış anı"
                    ),
                    Fiyat = table.Column<decimal>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Satış anındaki fiyat (TL); paketin fiyatı sonradan değişebilir"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uyelikler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Uyelikler_Paketler_PaketId",
                        column: x => x.PaketId,
                        principalTable: "Paketler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Uyelikler_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Uyelikler_Uyelikler_OncekiUyelikId",
                        column: x => x.OncekiUyelikId,
                        principalTable: "Uyelikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                },
                comment: "Üyelere satılan paketler"
            );

            migrationBuilder.CreateTable(
                name: "VucutOlcumleri",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    UyeId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Ölçülen üye"
                    ),
                    OlcenAntrenorId = table.Column<int>(
                        type: "INTEGER",
                        nullable: true,
                        comment: "Ölçümü yapan antrenör"
                    ),
                    Tarih = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Ölçüm tarihi"
                    ),
                    KiloKg = table.Column<double>(
                        type: "REAL",
                        nullable: false,
                        comment: "Kilo (kg)"
                    ),
                    BoyCm = table.Column<double>(
                        type: "REAL",
                        nullable: false,
                        comment: "Boy (cm)"
                    ),
                    YagOrani = table.Column<double>(
                        type: "REAL",
                        nullable: true,
                        comment: "Vücut yağ oranı (%)"
                    ),
                    KasKutlesiKg = table.Column<double>(
                        type: "REAL",
                        nullable: true,
                        comment: "Kas kütlesi (kg)"
                    ),
                    BelCm = table.Column<double>(
                        type: "REAL",
                        nullable: true,
                        comment: "Bel çevresi (cm)"
                    ),
                    KalcaCm = table.Column<double>(
                        type: "REAL",
                        nullable: true,
                        comment: "Kalça çevresi (cm)"
                    ),
                    GogusCm = table.Column<double>(
                        type: "REAL",
                        nullable: true,
                        comment: "Göğüs çevresi (cm)"
                    ),
                    KolCm = table.Column<double>(
                        type: "REAL",
                        nullable: true,
                        comment: "Kol çevresi (cm)"
                    ),
                    Not = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Antrenörün notu"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VucutOlcumleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VucutOlcumleri_Antrenorler_OlcenAntrenorId",
                        column: x => x.OlcenAntrenorId,
                        principalTable: "Antrenorler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull
                    );
                    table.ForeignKey(
                        name: "FK_VucutOlcumleri_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                },
                comment: "Üyelerin vücut ölçümleri"
            );

            migrationBuilder.CreateTable(
                name: "ProgramSatirlari",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    AntrenmanProgramiId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Satırın ait olduğu program"
                    ),
                    Gun = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Programın kaçıncı günü"
                    ),
                    Sira = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Gün içindeki sıra"
                    ),
                    Egzersiz = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Egzersiz adı"
                    ),
                    Set = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Set sayısı"
                    ),
                    Tekrar = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Tekrar sayısı ya da aralığı (ör. 8-12)"
                    ),
                    AgirlikKg = table.Column<double>(
                        type: "REAL",
                        nullable: true,
                        comment: "Önerilen ağırlık (kg); vücut ağırlığıyla yapılıyorsa NULL"
                    ),
                    DinlenmeSn = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Setler arası dinlenme (sn)"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramSatirlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProgramSatirlari_AntrenmanProgramlari_AntrenmanProgramiId",
                        column: x => x.AntrenmanProgramiId,
                        principalTable: "AntrenmanProgramlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                },
                comment: "Antrenman programlarının egzersiz satırları"
            );

            migrationBuilder.CreateTable(
                name: "Dondurmalar",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    UyelikId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Dondurulan üyelik"
                    ),
                    Baslangic = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Dondurmanın ilk günü"
                    ),
                    Bitis = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Dondurmanın son günü"
                    ),
                    Neden = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Hastalik, Sakatlik, Seyahat ya da Diger"
                    ),
                    BelgeVar = table.Column<bool>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Rapor ya da belge getirildi mi"
                    ),
                    Ucret = table.Column<decimal>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Dondurma ücreti (TL); ücretsizse 0"
                    ),
                    Aciklama = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Açıklama"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dondurmalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dondurmalar_Uyelikler_UyelikId",
                        column: x => x.UyelikId,
                        principalTable: "Uyelikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                },
                comment: "Üyelik dondurmaları"
            );

            migrationBuilder.CreateTable(
                name: "Girisler",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    UyeId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Giriş yapan üye"
                    ),
                    UyelikId = table.Column<int>(
                        type: "INTEGER",
                        nullable: true,
                        comment: "Girişin sayıldığı üyelik; geçerli üyeliği olmadığı için reddedilen girişte NULL"
                    ),
                    GirisZamani = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Giriş anı"
                    ),
                    CikisZamani = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Çıkış anı; çıkış yapılmadıysa NULL"
                    ),
                    Sonuc = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Kabul ya da Red"
                    ),
                    RedNedeni = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Reddedildiyse nedeni"
                    ),
                    Yontem = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Elle ya da QR"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Girisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Girisler_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Girisler_Uyelikler_UyelikId",
                        column: x => x.UyelikId,
                        principalTable: "Uyelikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull
                    );
                },
                comment: "Salon giriş kayıtları"
            );

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    UyelikId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Ödemenin yapıldığı üyelik"
                    ),
                    Tutar = table.Column<decimal>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Tutar (TL)"
                    ),
                    Tarih = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Ödeme tarihi"
                    ),
                    Yontem = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Nakit, Kart ya da Havale"
                    ),
                    Tur = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Odeme ya da Iade"
                    ),
                    Aciklama = table.Column<string>(
                        type: "TEXT",
                        nullable: true,
                        comment: "Açıklama (ör. 2. taksit)"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odemeler_Uyelikler_UyelikId",
                        column: x => x.UyelikId,
                        principalTable: "Uyelikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                },
                comment: "Üyelik ödemeleri ve iadeler"
            );

            migrationBuilder.CreateTable(
                name: "TahminSonuclari",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false, comment: "Kayıt numarası")
                        .Annotation("Sqlite:Autoincrement", true),
                    UyeId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Tahminin yapıldığı üye"
                    ),
                    UyelikId = table.Column<int>(
                        type: "INTEGER",
                        nullable: false,
                        comment: "Tahminin yapıldığı üyelik"
                    ),
                    Tarih = table.Column<DateTime>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Tahmin anı"
                    ),
                    Olasilik = table.Column<float>(
                        type: "REAL",
                        nullable: false,
                        comment: "Üyeliğin yenilenmeme olasılığı (0–1)"
                    ),
                    RiskSinifi = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Dusuk, Orta ya da Yuksek"
                    ),
                    ModelSurumu = table.Column<string>(
                        type: "TEXT",
                        nullable: false,
                        comment: "Tahmini yapan modelin sürümü"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TahminSonuclari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TahminSonuclari_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_TahminSonuclari_Uyelikler_UyelikId",
                        column: x => x.UyelikId,
                        principalTable: "Uyelikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                },
                comment: "ML.NET modelinin yenilememe tahminleri"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AntrenmanProgramlari_UyeId",
                table: "AntrenmanProgramlari",
                column: "UyeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Dondurmalar_UyelikId",
                table: "Dondurmalar",
                column: "UyelikId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Girisler_UyeId",
                table: "Girisler",
                column: "UyeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Girisler_UyelikId",
                table: "Girisler",
                column: "UyelikId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_UyelikId",
                table: "Odemeler",
                column: "UyelikId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ProgramSatirlari_AntrenmanProgramiId",
                table: "ProgramSatirlari",
                column: "AntrenmanProgramiId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TahminSonuclari_UyeId",
                table: "TahminSonuclari",
                column: "UyeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TahminSonuclari_UyelikId",
                table: "TahminSonuclari",
                column: "UyelikId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Uyeler_AntrenorId",
                table: "Uyeler",
                column: "AntrenorId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Uyeler_UyeNo",
                table: "Uyeler",
                column: "UyeNo",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Uyelikler_OncekiUyelikId",
                table: "Uyelikler",
                column: "OncekiUyelikId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Uyelikler_PaketId",
                table: "Uyelikler",
                column: "PaketId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Uyelikler_UyeId",
                table: "Uyelikler",
                column: "UyeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_VucutOlcumleri_OlcenAntrenorId",
                table: "VucutOlcumleri",
                column: "OlcenAntrenorId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_VucutOlcumleri_UyeId",
                table: "VucutOlcumleri",
                column: "UyeId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Dondurmalar");

            migrationBuilder.DropTable(name: "Girisler");

            migrationBuilder.DropTable(name: "Odemeler");

            migrationBuilder.DropTable(name: "ProgramSatirlari");

            migrationBuilder.DropTable(name: "TahminSonuclari");

            migrationBuilder.DropTable(name: "VucutOlcumleri");

            migrationBuilder.DropTable(name: "AntrenmanProgramlari");

            migrationBuilder.DropTable(name: "Uyelikler");

            migrationBuilder.DropTable(name: "Paketler");

            migrationBuilder.DropTable(name: "Uyeler");

            migrationBuilder.DropTable(name: "Antrenorler");
        }
    }
}

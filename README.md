 <p align="center">
  <img src="docs/images/logo-paw.png" alt="The Paw Paw Logo" width="150">
</p>

<h1 align="center">The Paw Paw</h1>

<p align="center">
  Veteriner Kliniği Randevu ve Hasta Takip Sistemi
</p>

<p align="center">
  ASP.NET Core MVC · REST API · Model Context Protocol
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4" alt="ASP.NET Core MVC">
  <img src="https://img.shields.io/badge/EF_Core-10-512BD4" alt="Entity Framework Core">
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white" alt="SQL Server">
  <img src="https://img.shields.io/badge/JWT-Authentication-black" alt="JWT">
  <img src="https://img.shields.io/badge/MCP-Model_Context_Protocol-6B8E23" alt="MCP">
</p>

---

## Proje Bilgileri

- **Öğrenci No:** B241200047
- **Ad Soyad:** Feyza Tokat
- **Ders Grubu:** A
- **GitHub:** [FeyzaTokat/VetClinic](https://github.com/FeyzaTokat/VetClinic)

## İçindekiler

- [Proje Hakkında](#proje-hakkında)
- [Proje Özellikleri](#proje-özellikleri)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Proje Mimarisi](#proje-mimarisi)
- [Veritabanı Tasarımı](#veritabanı-tasarımı)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [REST API](#rest-api)
- [MCP Entegrasyonu](#mcp-entegrasyonu)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [Test Hesapları](#test-hesapları)

---

## Proje Hakkında

**The Paw Paw**, çok şubeli veteriner kliniklerinin yönetimini kolaylaştırmak ve hayvan sahiplerinin veterinerlik hizmetlerine çevrim içi erişimini sağlamak amacıyla geliştirilmiş bir veteriner kliniği randevu ve hasta takip sistemidir.

Uygulama; klinik, veteriner, hizmet, evcil hayvan ve randevu süreçlerini tek bir platformda bir araya getirir. Hayvan sahipleri evcil hayvanlarını sisteme kaydedebilir, uygun veteriner ve hizmetleri inceleyebilir, randevu oluşturabilir ve aşı geçmişlerini takip edebilir.

Sistem; Admin, Veterinarian ve Member olmak üzere üç farklı kullanıcı rolü içerir. Ayrıca uygulamanın işlevlerinin yapay zekâ asistanları tarafından kullanılabilmesini sağlayan bir **Model Context Protocol (MCP) sunucusu** bulunmaktadır.

## Proje Özellikleri

### Kullanıcı Yönetimi

- ASP.NET Core Identity ile kullanıcı kaydı ve girişi.
- Admin, Veterinarian ve Member rollerine göre yetkilendirme.
- Kullanıcıların yetkileri doğrultusunda erişim kontrolü.

### Klinik ve Veteriner Yönetimi

- Birden fazla kliniğin yönetilmesi.
- Veterinerlerin kliniklere atanması.
- Uzmanlık alanları ve sunulan hizmetlerin tanımlanması.
- Veterinerlerin çalışma gün ve saatlerinin yönetilmesi.

### Evcil Hayvan Yönetimi

- Kullanıcıların birden fazla evcil hayvan kaydedebilmesi.
- Hayvan bilgileri ve sağlık geçmişinin takip edilmesi.
- Aşı kayıtlarının ve sonraki doz tarihlerinin yönetilmesi.

### Randevu Yönetimi

- Evcil hayvan, hizmet, veteriner ve klinik seçerek randevu oluşturma.
- Veterinerin çalışma saatlerine göre uygun zamanların belirlenmesi.
- Randevu çakışmalarının kontrol edilmesi.
- Randevuların onaylanması, reddedilmesi ve takip edilmesi.

### REST API ve MCP

- DTO tabanlı REST API uç noktaları.
- LINQ ile veri filtreleme ve raporlama.
- Swagger üzerinden API dokümantasyonu.
- MCP araçları aracılığıyla uygun saat sorgulama, aşı takvimini görüntüleme ve randevu oluşturma.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama geliştirme dili |
| .NET 10 | Uygulama platformu |
| ASP.NET Core MVC | Web uygulaması ve kullanıcı arayüzü |
| Entity Framework Core 10 | ORM ve Code First veritabanı yönetimi |
| SQL Server | İlişkisel veritabanı |
| ASP.NET Core Identity | Kimlik doğrulama ve rol yönetimi |
| Bootstrap 5 | Duyarlı kullanıcı arayüzü |
| Razor Views (.cshtml), HTML, CSS, JavaScript | Frontend geliştirme |
| Swagger / OpenAPI | REST API dokümantasyonu |
| ModelContextProtocol.AspNetCore | MCP sunucusu |
| JWT Bearer | MCP erişiminde token tabanlı kimlik doğrulama |

---

## Proje Mimarisi

The Paw Paw, katmanlı mimari yaklaşımıyla beş ayrı .NET projesi olarak yapılandırılmıştır. Bu yapı sayesinde veri erişimi, iş kuralları, web arayüzü ve MCP entegrasyonu birbirinden ayrılarak daha sürdürülebilir ve yönetilebilir bir uygulama geliştirilmiştir.

### Çözüm Yapısı

| Proje | Sorumluluk |
|---|---|
| **VetClinic.Core** | Entity sınıfları, DTO'lar, enum yapıları ve arayüzler |
| **VetClinic.Infrastructure** | Entity Framework Core, DbContext, repository uygulamaları, Unit of Work ve veritabanı işlemleri |
| **VetClinic.Services** | İş kuralları, randevu kontrolleri ve uygulama servisleri |
| **VetClinic.Web** | ASP.NET Core MVC arayüzü, REST API controller'ları ve Swagger dokümantasyonu |
| **VetClinic.MCP** | Yapay zekâ asistanlarının uygulama işlevlerine erişmesini sağlayan MCP sunucusu |

### Katmanlar Arasındaki İlişkiler

Uygulamanın temel bağımlılık yapısı aşağıdaki gibidir:

<p align="center">
  <img src="docs/images/mermaid-diagram.png" alt="VetClinic Katmanlar Arasındaki İlişkiler" width="100%">
</p>

### Mimari Yaklaşım

- **Core:** Uygulamanın temel veri modellerini, DTO'larını, enum yapılarını ve arayüzlerini içerir. Diğer projelere bağımlı değildir.
- **Infrastructure:** Entity Framework Core, veritabanı işlemleri ve repository uygulamalarını yönetir. Core katmanındaki arayüzleri uygular.
- **Services:** Uygulamanın iş kurallarını ve servis işlemlerini barındırır. Core katmanındaki arayüzlerden yararlanır.
- **Web:** MVC kullanıcı arayüzünü, REST API controller'larını ve Swagger dokümantasyonunu içerir. Services ve Infrastructure katmanlarını kullanır.
- **MCP:** Yapay zekâ asistanlarının uygulama işlevlerine erişmesini sağlayan MCP sunucusudur. Services ve Infrastructure katmanlarından yararlanır.

Web ve MCP projeleri, bağımlılıkların yapılandırıldığı giriş noktaları olarak çalışır. Böylece her iki proje de ortak servis ve veri erişim yapılarını kullanabilir.

---

## Veritabanı Tasarımı

The Paw Paw, Entity Framework Core Code First yaklaşımı kullanılarak ilişkisel veritabanı yapısıyla geliştirilmiştir.

Veritabanında kullanıcılar, klinikler, veterinerler, hayvan sahipleri, evcil hayvanlar, hizmetler, uzmanlık alanları, çalışma saatleri, randevular ve aşı kayıtları birbirleriyle ilişkili şekilde modellenmiştir.

### ER Diyagramı

Veritabanı tabloları ve aralarındaki ilişkiler aşağıdaki ER diyagramında gösterilmiştir.

<p align="center">
  <img src="docs/images/er-diagram.png" alt="The Paw Paw Veritabanı ER Diyagramı" width="100%">
</p>

### Temel Varlıklar

| Varlık | Açıklama |
|---|---|
| ApplicationUser (AspNetUsers) | ASP.NET Core Identity tarafından yönetilen kullanıcı hesaplarının bilgilerini tutar. |
| AspNetRoles | Sistemde tanımlı kullanıcı rollerini tutar. |
| AspNetUserRoles | Kullanıcılarla roller arasındaki çoktan çoğa ilişkiyi kurar. |
| Owner | Hayvan sahiplerine ait bilgileri tutar. |
| Veterinarian | Veteriner bilgilerini ve klinik bağlantısını tutar. |
| Clinic | Klinik bilgilerini ve klinik bağlantılarını tutar. |
| Pet | Hayvan sahiplerinin kayıtlı evcil hayvanlarını tutar. |
| Appointment | Randevu bilgilerini, durumunu ve hizmet bilgilerini tutar. |
| VaccineRecord | Evcil hayvanların aşı kayıtlarını tutar. |
| Service | Kliniklerde sunulan hizmetleri ve hizmet bilgilerini tutar. |
| Specialization | Veterinerlerin uzmanlık alanlarını tanımlar. |
| VeterinarianService | Veterinerler ile sundukları hizmetler arasındaki ilişkiyi kurar. |
| VeterinarianSpecialization | Veterinerler ile uzmanlık alanları arasındaki ilişkiyi kurar. |
| WorkingHours | Veterinerlerin çalışma gün ve saatlerini tutar. |

### Önemli İlişkiler

- ASP.NET Core Identity kullanıcı hesapları `AspNetUsers` tablosunda tutulur. C# tarafındaki karşılığı `ApplicationUser` sınıfıdır.
- Kullanıcılar ve roller arasındaki çoktan çoğa ilişki `AspNetUserRoles` üzerinden kurulur.
- Bir ApplicationUser hesabı, Owner veya Veterinarian profiliyle ilişkilendirilebilir.
- Bir Owner birden fazla Pet kaydına sahip olabilir.
- Bir Pet için birden fazla Appointment ve VaccineRecord kaydı tutulabilir.
- Bir Clinic birden fazla Veterinarian barındırabilir.
- Veterinarian ve Service arasındaki çoktan çoğa ilişki VeterinarianService üzerinden kurulur.
- Veterinarian ve Specialization arasındaki çoktan çoğa ilişki VeterinarianSpecialization üzerinden kurulur.
- Bir Veterinarian birden fazla WorkingHours kaydına sahip olabilir.

---

## Ekran Görüntüleri

The Paw Paw uygulamasının kullanıcı arayüzü ve temel yönetim ekranlarından örnekler aşağıda sunulmuştur.

### Ana Sayfa

<p align="center">
  <img src="docs/screenshots/home.png" alt="The Paw Paw Ana Sayfa" width="100%">
</p>

### Kullanıcı Girişi

<p align="center">
  <img src="docs/screenshots/login.png" alt="Kullanıcı Giriş Ekranı" width="85%">
</p>

### Admin Paneli

<p align="center">
  <img src="docs/screenshots/admin-dashboard.png" alt="Admin Yönetim Paneli" width="100%">
</p>

### Hayvanlarım

<p align="center">
  <img src="docs/screenshots/member-pets.png" alt="Üye Hayvan Yönetimi Ekranı" width="100%">
</p>

### Randevu Paneli

<p align="center">
  <img src="docs/screenshots/appointment.png" alt="Randevu Paneli" width="100%">
</p>

### Veteriner Paneli

<p align="center">
  <img src="docs/screenshots/vet.png" alt="Veteriner Paneli" width="100%">
</p>

---

## REST API

The Paw Paw, uygulama içerisindeki temel verilere REST API üzerinden erişim sağlar. API endpoint'leri JSON formatında yanıt döndürür ve Swagger/OpenAPI üzerinden test edilebilir.

### API Endpoint'leri

| HTTP Metodu | Endpoint | Açıklama |
|---|---|---|
| GET | `/api/veterinarians` | Sistemdeki aktif veterinerleri listeler. |
| GET | `/api/veterinarians/available?serviceId={serviceId}&date={date}` | Belirtilen hizmet ve tarihe göre uygun veterinerleri ve randevu saatlerini getirir. |
| GET | `/api/pets/{id}/vaccines` | Belirtilen hayvana ait aşı kayıtlarını listeler. |
| GET | `/api/appointments/report?serviceId={serviceId}` | Admin yetkisiyle hizmete göre randevu raporunu getirir. |

**Not:** Uygun veteriner endpoint'inde `date` parametresi `yyyy-MM-dd` formatında gönderilmelidir. Randevu raporu endpoint'i yalnızca Admin rolüne sahip kullanıcılar tarafından erişilebilir.

### Veteriner Listesi

Sistemde kayıtlı aktif veterinerlerin bilgilerini JSON formatında döndürür.

**İstek:**

`GET /api/veterinarians`

<p align="center">
  <img src="docs/images/api-veteriner-liste-istek.png" alt="Veteriner listesi API isteği" width="100%">
</p>

**Yanıt:**

<p align="center">
  <img src="docs/images/api-veteriner-liste-yanit.png" alt="Veteriner listesi API yanıtı" width="100%">
</p>

### Uygun Veterinerleri Getirme

Belirtilen hizmet ve tarih için uygun veterinerleri ve müsait randevu saatlerini getirir.

**İstek:**

`GET /api/veterinarians/available?serviceId={serviceId}&date={date}`

<p align="center">
  <img src="docs/images/api-uygun-veteriner-istek.png" alt="Uygun veterinerler API isteği" width="100%">
</p>

**Yanıt:**

<p align="center">
  <img src="docs/images/api-uygun-veteriner-yanit.png" alt="Uygun veterinerler API yanıtı" width="100%">
</p>

### Hayvanların Aşı Kayıtları

Belirtilen hayvana ait aşı kayıtlarını getirir.

**İstek:**

`GET /api/pets/{id}/vaccines`

<p align="center">
  <img src="docs/images/api-asi-kayitlari-istek.png" alt="Aşı kayıtları API isteği" width="100%">
</p>

**Yanıt:**

<p align="center">
  <img src="docs/images/api-asi-kayitlari-yanit.png" alt="Aşı kayıtları API yanıtı" width="100%">
</p>

### Randevu Raporu

Belirtilen hizmete ait randevu raporunu getirir. Bu endpoint yalnızca Admin rolüne sahip kullanıcılar tarafından kullanılabilir.

**İstek:**

`GET /api/appointments/report?serviceId={serviceId}`

<p align="center">
  <img src="docs/images/api-randevu-rapor-istek.png" alt="Randevu raporu API isteği" width="100%">
</p>

**Yanıt:**

<p align="center">
  <img src="docs/images/api-randevu-rapor-yanit.png" alt="Randevu raporu API yanıtı" width="100%">
</p>

---

## MCP Entegrasyonu

The Paw Paw, yapay zekâ asistanlarının uygulamanın belirli işlevlerine güvenli bir şekilde erişebilmesini sağlamak amacıyla **Model Context Protocol (MCP)** entegrasyonu içermektedir.

Proje kapsamında ASP.NET Core kullanılarak ayrı bir MCP sunucusu geliştirilmiştir. MCP sunucusu, uygulamanın iş mantığı ve veritabanı katmanlarıyla entegre çalışarak tanımlanan araçların yapay zekâ asistanları tarafından kullanılmasına olanak tanır.

### MCP Araçları

Projede üç temel MCP aracı bulunmaktadır:

| Araç | Açıklama | İşlem Türü |
|---|---|---|
| `uygun_saatler` | Belirtilen hizmet ve tarih için uygun randevu saatlerini getirir. | Okuma |
| `asi_takvimi` | Belirtilen hayvana ait aşı takvimini getirir. | Okuma |
| `randevu_olustur` | Belirtilen hayvan, veteriner, hizmet ve başlangıç zamanı bilgileriyle randevu oluşturur. | Yazma |

### MCP Inspector ile Testler

MCP araçları, MCP Inspector kullanılarak test edilmiştir. Testlerde araçların çağrılması, dönen sonuçların incelenmesi ve güvenlik kontrolleri doğrulanmıştır.

#### Uygun Randevu Saatlerini Sorgulama

`uygun_saatler` aracı kullanılarak seçilen hizmet ve tarih için uygun randevu saatleri sorgulanır.

<p align="center">
  <img src="docs/images/mcp-uygun-saatler.png" alt="MCP uygun randevu saatleri testi" width="100%">
</p>

#### Aşı Takvimini Sorgulama

`asi_takvimi` aracı aracılığıyla ilgili hayvanın aşı takvimi görüntülenir.

<p align="center">
  <img src="docs/images/mcp-asi-takvimi-pamuk.png" alt="Pamuk için MCP aşı takvimi testi" width="100%">
</p>

#### Randevu Oluşturma

`randevu_olustur` aracı, gerekli bilgiler sağlandığında randevu oluşturma işlemini gerçekleştirir. Oluşturulan randevu başlangıçta beklemede (Pending) durumundadır.

<p align="center">
  <img src="docs/images/mcp-randevu-olustur.png" alt="MCP randevu oluşturma testi" width="100%">
</p>

### Güvenlik ve Kimlik Doğrulama

MCP sunucusunda JWT Bearer tabanlı kimlik doğrulama kullanılmaktadır.

- MCP istekleri yetkilendirme mekanizması üzerinden kontrol edilir.
- Kullanıcıların yalnızca kendi yetkileri kapsamındaki işlemleri gerçekleştirmesi hedeflenir.
- Hayvan sahipliği kontrolü ile kullanıcıların başka kullanıcılara ait hayvanlar üzerinde işlem yapması engellenir.
- Randevu oluşturma sırasında mevcut randevularla çakışma kontrolleri uygulanır.

<p align="center">
  <img src="docs/images/mcp-sahiplik-kontrolu.png" alt="MCP hayvan sahipliği güvenlik kontrolü" width="100%">
</p>

---

## Kurulum ve Çalıştırma

### Gereksinimler

Projeyi çalıştırabilmek için aşağıdaki araçların bilgisayarınızda kurulu olması gerekir:

- .NET 10 SDK
- SQL Server LocalDB
- Visual Studio 2026 veya Visual Studio Code
- Git
- Node.js ve npm (MCP Inspector için)

### Projeyi Klonlama

Terminal üzerinden aşağıdaki komutları çalıştırın:

```bash
git clone https://github.com/FeyzaTokat/VetClinic.git
cd VetClinic
```

### Veritabanı Bağlantısı

`VetClinic.Web` ve `VetClinic.MCP` projeleri aynı SQL Server LocalDB veritabanını (`VetClinicDb`) kullanmaktadır.

Her iki projenin kendi `appsettings.json` dosyasında bulunan `ConnectionStrings` bölümündeki `DefaultConnection` değerini kendi veritabanı bağlantı ayarlarınıza göre yapılandırın.

- `VetClinic.Web/appsettings.json`
- `VetClinic.MCP/appsettings.json`

**Not:** Her iki projede de aynı veritabanına bağlantı kurulmalıdır.

### JWT Anahtarının Yapılandırılması

MCP sunucusunda kullanılan JWT imzalama anahtarı, güvenlik amacıyla .NET User Secrets üzerinden saklanmaktadır.

Kendi güçlü ve benzersiz gizli anahtarınızı tanımlamak için:

```bash
dotnet user-secrets set "Jwt:Key" "YOUR_SECRET_KEY" --project VetClinic.MCP
```

`YOUR_SECRET_KEY` ifadesini kendi gizli anahtarınızla değiştirin.

Anahtarın doğru tanımlandığını kontrol etmek için:

```bash
dotnet user-secrets list --project VetClinic.MCP
```

**Not:** Gerçek JWT anahtarınızı GitHub deposuna veya `appsettings.json` dosyasına eklemeyin. User Secrets çıktısını paylaşırken de gizli anahtarınızı göstermeyin.

### Veritabanını Oluşturma

Entity Framework Core migration'larını uygulamak için:

```bash
dotnet ef database update --project VetClinic.Infrastructure --startup-project VetClinic.Web
```

### Uygulamayı Çalıştırma

Web uygulamasını başlatmak için:

```bash
dotnet run --project VetClinic.Web
```

MCP sunucusunu ayrı bir terminal üzerinden başlatmak için:

```bash
dotnet run --project VetClinic.MCP
```

### MCP Inspector ile Test Etme

MCP araçlarını test etmek için ayrı bir terminal açarak aşağıdaki komutu çalıştırın:

```bash
npx @modelcontextprotocol/inspector@0.16.0
```

Komut çalıştırıldığında MCP Inspector arayüzü tarayıcıda açılır. Arayüz üzerinden çalışan MCP sunucusuna bağlanarak MCP araçları test edilebilir.

---

## Test Hesapları

Projeyi farklı kullanıcı rolleriyle test etmek için aşağıdaki demo hesapları kullanılabilir.

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | b241200047@sakarya.edu.tr | sau |
| Veterinarian | ahmet.yilmaz@vetclinic.com | Vet123! |
| Member | test@test.com | Test123! |
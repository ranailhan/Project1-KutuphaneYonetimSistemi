<h1 align="center">📚 Library Borrow (Kütüphane Ödünç Yönetim Sistemi)</h1>

<p align="center">
  <strong>SoftITO Backend Developer Eğitimi - Kütüphane Projesi / SoftITO Backend Developer Training - Library Project</strong><br>
  ASP.NET Core MVC (Code First) tabanlı modern, çift temalı ve 3D kitaplık destekli Kütüphane Yönetim ve Ödünç Sistemi.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET%2010.0-512BD4?style=for-the-badge&logo=.net&logoColor=white" alt=".NET 10.0" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core%20MVC-512BD4?style=for-the-badge&logo=.net&logoColor=white" alt="ASP.NET Core MVC" />
  <img src="https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=for-the-badge&logo=.net&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/Microsoft%20SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/QuestPDF-Blue?style=for-the-badge&logo=pdf&logoColor=white" alt="QuestPDF" />
  <img src="https://img.shields.io/badge/EPPlus%20(Excel)-Green?style=for-the-badge&logo=microsoft-excel&logoColor=white" alt="EPPlus" />
</p>

<p align="center">
  <a href="#-türkçe">🇹🇷 Türkçe</a> • <a href="#-english">🇬🇧 English</a>
</p>

---

# 📸 Screenshots / Ekran Görüntüleri

### 🔑 Giriş Ekranı (Login Page)
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/KullanıcıGiris.png" width="850" alt="Login Page" />
</p>

### 📚 Üye Kitap Kataloğu - Koyu Tema (Mahogany Dark Theme)
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/KitapKatologuKoyuTema.png" width="850" alt="Catalog Dark Theme" />
</p>

### 📄 Üye Kitap Kataloğu - Açık Tema (Ivory Light Theme)
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/KitapKatologuAcikTema.png" width="850" alt="Catalog Light Theme" />
</p>

### 📖 Üyenin Ödünç Aldığı Kitaplar Listesi
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/OduncAlinanKitaplar.png" width="850" alt="My Borrowed Books" />
</p>

### 📊 Yönetici Paneli (Admin Dashboard)
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/adminDashboard.png" width="850" alt="Admin Dashboard" />
</p>

### 📋 Yönetici Kitap Listesi Yönetimi
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/AdminKitapListe.png" width="850" alt="Admin Book Management" />
</p>

### 📈 Kitap Raporları (JOIN + GROUP BY İstatistikleri)
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/KitapRaporlari.png" width="850" alt="Book Reports" />
</p>

### 👥 Kullanıcı Ödünç Raporları ve Pasta Grafik
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/KullaniciRaporlari.png" width="850" alt="User Reports" />
</p>

### 📥 İndirilen Kullanıcı Raporu Excel Çıktısı
<p align="center">
  <img src="KutuphaneYonetimSistemiScreenshots/KullaniciRaporuExcel.png" width="850" alt="Excel Export Report" />
</p>

---

## 🇹🇷 Türkçe

Bu proje, **SoftITO Backend Developer Eğitimi** kapsamında geliştirilen kütüphane ve ödünç yönetim sistemidir. Code First yaklaşımıyla ve ASP.NET Core Identity altyapısıyla geliştirilen sistem, üyelerin kitapları interaktif şekilde listelemesini, ödünç almasını ve yöneticilerin tüm kütüphane envanterini, raporları ve Excel/PDF çıktılarını yönetmesini sağlar.

### 🌟 Öne Çıkan Özellikler

* **Çift Tema Desteği:** Sağ üstteki butondan Koyu Ahşap (Mahogany) ve Açık Fildişi (Ivory) temaları arasında anında geçiş desteği. Tercihler `localStorage` üzerinde saklanır.
* **3D İnteraktif Kitaplık:** Üye kataloğunun üst kısmında kitap başlıklarını barındıran, üzerine gelindiğinde pürüzsüzce yükselen ve 3D gölgelenen interaktif kitaplık rafı.
* **Akıllı Ödünç & İade Yönetimi:**
  * Üyenin beklemedeki veya teslim etmediği bir kitap için mükerrer talep yapması engellenir.
  * Kitap ödünç verildiğinde stok sayısı otomatik `-1` azaltılır.
  * İade tarihi sisteme işlendiğinde statü otomatik olarak `Returned` yapılır ve stok sayısı `+1` artırılır.
* **Excel & PDF Raporları (QuestPDF & EPPlus):** Sunucu tarafında (server-side) oluşturulan yüksek performanslı PDF ve Excel çıktıları:
  * Kitap listesi, filtreli ödünç detay listeleri ve kullanıcı ödünç istatistik raporları.
* **Gelişmiş Raporlama:**
  * **Kitap Analizleri:** JOIN + GROUP BY sorguları ile kategori bazlı dağılımlar, yazar bazlı kitap sayıları ve en popüler kitaplar.
  * **Kullanıcı Analizleri:** Aktif ödünçler, gecikmiş iadeler ve doughnut (pasta) grafik desteği ile genel istatistikler.
* **Silme Kısıtlamaları (Veri Güvenliği):**
  * Kitabı bulunan yazarların ve kategorilerin silinmesi engellenir.
  * Ödünç geçmişi olan kitapların ve aktif ödünç kaydı olan üyelerin silinmesi engellenerek veri tabanı bütünlüğü korunur (Cascade Delete hataları önlenir).

### 🔑 Test Kullanıcı Bilgileri

* **Yönetici (Admin):**
  * **E-posta:** `admin@kutuphane.com`
  * **Şifre:** `Admin123!`
* **Üye (Member):**
  * Kayıt ol ekranından kendi hesabınızı oluşturabilirsiniz (varsayılan olarak Member rolü atanır).

### 🚀 Kurulum Adımları

1. Projeyi klonlayın:
   ```bash
   git clone https://github.com/kullaniciadi/KutuphaneYonetimSistemiMVC.git
   cd KutuphaneYonetimSistemiMVC
   ```
2. Veritabanı bağlantı ayarını yapın:
   * Kök dizindeki `appsettings.Example.json` dosyasını kopyalayıp `appsettings.json` adıyla kaydedin.
   * `ConnectionStrings:Default` altındaki `Server=YOUR_SERVER_NAME` alanına kendi local MSSQL Server adresinizi yazın.
3. Bağımlılıkları geri yükleyin ve veritabanını oluşturun (Migrations uygulanır ve Admin seed verileri yüklenir):
   ```bash
   dotnet restore
   dotnet ef database update
   ```
4. Projeyi çalıştırın:
   ```bash
   dotnet run
   ```

---

## 🇬🇧 English

This project is a library and loan management system developed under the **SoftITO Backend Developer Training**. Built with C# Code First and ASP.NET Core Identity, the system allows members to browse books on an interactive shelf, request loans, and permits administrators to manage the library inventory, user lists, detailed reports, and generate server-side Excel/PDF exports.

### 🌟 Key Features

* **Dual-Theme Support:** Toggle instantly between Mahogany Dark Theme and Ivory Light Theme. User choices are persisted using `localStorage`.
* **3D Interactive Bookshelf:** An interactive shelf displaying books that tilt, lift, and expand on hover with realistic shadows and text boundaries.
* **Smart Loan & Return Workflows:**
  * Duplicate loan requests for the same book from the same user are blocked.
  * Book stock counts decrement automatically (`-1`) upon admin approval.
  * Entering a return date transitions the request status to `Returned` and increments the book stock count (`+1`).
* **High-Performance Excel & PDF Exports (QuestPDF & EPPlus):** Server-side generated exports:
  * Export book lists, status-filtered borrow records, and user borrowing reports to Excel (.xlsx) and PDF (.pdf).
* **Advanced Analytics:**
  * **Book Reports:** JOIN + GROUP BY queries listing book counts by category, author statistics, and top 10 popular books.
  * **User Reports:** Detailed breakdowns of total, active, and overdue loans per user accompanied by a clean dashboard doughnut chart.
* **Safe Deletions (Referential Integrity):**
  * Deleting categories or authors with active books is blocked.
  * Deleting books with borrowing history or users with active loans is blocked to prevent accidental Cascade Delete data loss.

### 🔑 Test Credentials

* **Administrator (Admin):**
  * **Email:** `admin@kutuphane.com`
  * **Password:** `Admin123!`
* **Member:**
  * Create your own account via the Register screen (assigned the Member role by default).

### 🚀 Installation Steps

1. Clone the project:
   ```bash
   git clone https://github.com/username/KutuphaneYonetimSistemiMVC.git
   cd KutuphaneYonetimSistemiMVC
   ```
2. Configure the database connection:
   * Copy `appsettings.Example.json` and rename it to `appsettings.json`.
   * Replace `Server=YOUR_SERVER_NAME` under `ConnectionStrings:Default` with your local MSSQL Server connection name.
3. Restore packages and update the database (this applies migrations and seeds roles and the admin user):
   ```bash
   dotnet restore
   dotnet ef database update
   ```
4. Run the application:
   ```bash
   dotnet run
   ```
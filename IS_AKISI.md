# Ticket İş Akışı (Workflow)

Bu doküman, bir ticket oluşturulduktan sonra hangi rollerin ne yapması gerektiğini açıklar.

## 📋 Ticket Oluşturma

**Kim Yapar:** Student (Öğrenci/Akademisyen/İdari Personel)

**Adımlar:**
1. "Yeni Ticket Aç" butonuna tıklar
2. Formu doldurur:
   - Başlık
   - Açıklama
   - Departman seçer (örn: Bilgi İşlem, Yapı İşleri)
   - Öncelik seçer (Low, Medium, High)
3. "Ticket Aç" butonuna tıklar

**Sonuç:**
- Ticket oluşturulur
- Durum: **Open** (Açık)
- Atanan: **Yok** (Henüz atanmamış)
- Departmana gönderilir

---

## 🔄 İş Akışı Adımları

### ADIM 1: Ticket Oluşturuldu (Status: Open)

```
Student → Ticket Oluşturur
         ↓
    [Open Status]
    Atanan: Yok
```

**Kim Ne Yapabilir:**

#### 👤 Student (Oluşturan)
- ✅ Ticket'ını görebilir
- ✅ Ticket detaylarını görüntüleyebilir
- ✅ Durumunu takip edebilir
- ❌ Ticket'ı düzenleyemez
- ❌ Durumunu değiştiremez

#### 🏢 Department (Departman Yöneticisi)
- ✅ Departmanındaki tüm ticket'ları görebilir
- ✅ Ticket detaylarını görüntüleyebilir
- ✅ Ticket'ı Support Personeline atayabilir
- ✅ Ticket'a yorum ekleyebilir
- ❌ Ticket durumunu değiştiremez (sadece atama yapar)

#### 🎧 Support (Destek Personeli)
- ✅ Departmanındaki **açık** ticket'ları görebilir
- ✅ Ticket detaylarını görüntüleyebilir
- ✅ Ticket'a yorum ekleyebilir (henüz atanmamış olsa bile)
- ❌ Ticket'ı kendine atayamaz (Department yapar)
- ❌ Durumunu değiştiremez (henüz atanmamış)

#### 👑 Admin
- ✅ Tüm ticket'ları görebilir
- ✅ Her şeyi yapabilir

---

### ADIM 2: Department Ticket'ı Support'a Atar (Status: In Progress)

```
Department → Support Personeline Atar
            ↓
    [In Progress Status]
    Atanan: Support Personeli
```

**Department Ne Yapar:**
1. Ticket listesinden ticket'ı seçer
2. "Atama Yap" butonuna tıklar
3. Departmanındaki Support personellerinden birini seçer
4. "Ata" butonuna tıklar

**Otomatik Değişiklikler:**
- Status: **Open** → **In Progress**
- AssignedTo: Seçilen Support Personeli
- UpdatedAt: Şu anki zaman

**Kim Ne Yapabilir:**

#### 🎧 Support (Atanan Personel)
- ✅ Ticket'ı görebilir (kendine atanan)
- ✅ Ticket durumunu değiştirebilir:
  - In Progress → Resolved
  - In Progress → Closed
- ✅ Ticket'a yorum ekleyebilir
- ✅ Ticket'ı düzenleyebilir (başlık, açıklama, öncelik)
- ✅ "İşleme Al", "Çözüldü", "Kapat" butonlarını kullanabilir

#### 🏢 Department
- ✅ Ticket'ı görebilir
- ✅ Atamayı değiştirebilir (başka Support'a atayabilir)
- ✅ Ticket'a yorum ekleyebilir
- ✅ Raporları görüntüleyebilir

#### 👤 Student (Oluşturan)
- ✅ Ticket'ını görebilir
- ✅ Durum değişikliğini görebilir (In Progress)
- ✅ Support personelinin yorumlarını görebilir
- ✅ Kendi ticket'ına yorum ekleyebilir

---

### ADIM 3: Support Ticket'ı Çözer (Status: Resolved)

```
Support → Ticket'ı Çözer
        ↓
    [Resolved Status]
    ResolvedAt: Şu anki zaman
```

**Support Ne Yapar:**
1. Ticket detay sayfasına gider
2. "✅ Çözüldü" butonuna tıklar
   - VEYA "Detaylı Düzenle" → Status: Resolved seçer

**Otomatik Değişiklikler:**
- Status: **In Progress** → **Resolved**
- ResolvedAt: Şu anki zaman
- UpdatedAt: Şu anki zaman

**Kim Ne Yapabilir:**

#### 👤 Student (Oluşturan)
- ✅ Ticket'ın çözüldüğünü görebilir
- ✅ Support'un yorumlarını görebilir
- ✅ Ticket'a yorum ekleyebilir (teşekkür, onay vb.)

#### 🎧 Support
- ✅ Ticket durumunu değiştirebilir:
  - Resolved → Closed (kapatabilir)
  - Resolved → In Progress (geri alabilir)
- ✅ Yorum ekleyebilir

#### 🏢 Department
- ✅ Ticket'ın çözüldüğünü görebilir
- ✅ Raporlarda tamamlanan ticket olarak görünür
- ✅ Yorum ekleyebilir

---

### ADIM 4: Ticket Kapatılır (Status: Closed)

```
Support → Ticket'ı Kapatır
        ↓
    [Closed Status]
    ClosedAt: Şu anki zaman
```

**Support Ne Yapar:**
1. Ticket detay sayfasına gider
2. "🔒 Kapat" butonuna tıklar
   - VEYA "Detaylı Düzenle" → Status: Closed seçer

**Otomatik Değişiklikler:**
- Status: **Resolved** → **Closed**
- ClosedAt: Şu anki zaman
- UpdatedAt: Şu anki zaman

**Kim Ne Yapabilir:**

#### 👤 Student
- ✅ Ticket'ın kapandığını görebilir
- ✅ Tüm geçmişi görüntüleyebilir
- ❌ Kapalı ticket'a yorum ekleyemez (genellikle)

#### 🎧 Support
- ✅ Ticket durumunu değiştirebilir:
  - Closed → Resolved (geri açabilir)
  - Closed → Open (tamamen geri alabilir)

#### 🏢 Department
- ✅ Kapalı ticket'ları görebilir
- ✅ Raporlarda tamamlanan ticket olarak görünür

---

## 📊 Özet İş Akışı

```
1. Student → Ticket Oluşturur
   Status: Open
   Atanan: Yok
   
2. Department → Support Personeline Atar
   Status: In Progress
   Atanan: Support Personeli
   
3. Support → Ticket'ı Çözer
   Status: Resolved
   ResolvedAt: Zaman
   
4. Support → Ticket'ı Kapatır
   Status: Closed
   ClosedAt: Zaman
```

## 🔄 Durum Değişiklikleri

### Support Personeli Yapabileceği Durum Değişiklikleri:

- **Open** → **In Progress** (kendine atandığında otomatik)
- **In Progress** → **Resolved** (çözüldü)
- **In Progress** → **Closed** (direkt kapatma)
- **Resolved** → **Closed** (kapatma)
- **Resolved** → **In Progress** (geri alma)
- **Closed** → **Resolved** (geri açma)
- **Closed** → **Open** (tamamen geri alma)

### Department Yapabilecekleri:

- Ticket'ı Support'a atama (Open → In Progress)
- Atamayı değiştirme
- Atamayı kaldırma (In Progress → Open)

## 💡 Örnek Senaryo

1. **Öğrenci** ticket açar: "Wi-Fi çekmiyor" → Status: Open
2. **Department** (Bilgi İşlem) ticket'ı görür
3. **Department** ticket'ı **Support1**'e atar → Status: In Progress
4. **Support1** ticket'ı görür, çalışmaya başlar
5. **Support1** yorum ekler: "Wi-Fi router'ı kontrol ediyorum"
6. **Support1** sorunu çözer → Status: Resolved
7. **Öğrenci** çözümü görür, teşekkür yorumu ekler
8. **Support1** ticket'ı kapatır → Status: Closed

## 📝 Notlar

- Her adımda yorum eklenebilir (yetkiye göre)
- Department her zaman ticket'ı görebilir ve atama yapabilir
- Support sadece kendine atanan ticket'ları yönetebilir
- Student sadece kendi ticket'larını görebilir
- Admin her şeyi yapabilir


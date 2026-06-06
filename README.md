# C# Tek Yönlü Bağlı Liste (Singly Linked List) ve İnteraktif Menü Uygulaması

Bu proje, bilgisayar bilimlerinin en temel dinamik veri yapılarından biri olan **Tek Yönlü Bağlı Liste (Singly Linked List)** yapısının C# dili ile nesne yönelimli programlama (OOP) prensiplerine uygun olarak geliştirilmiş dinamik bir konsol uygulamasıdır.

Uygulama, kullanıcının konsol üzerinden listeyi canlı olarak manipüle edebileceği interaktif bir menü altyapısına sahiptir.

---

## 🧠 Tek Yönlü Bağlı Liste Mantığı

Bu yapıda her bir düğüm (Node) iki temel parçadan oluşur:
1. **Data:** Düğümün taşıdığı veri değeri.
2. **Next:** Bir sonraki düğümün bellekteki adresini gösteren referans pointer (Listenin son elemanında bu değer `null` olur).

Elemanlar bellekte ardışık olarak tutulmazlar; birbirlerine `next` referansları üzerinden zincirleme şekilde bağlanırlar.

---

## 🚀 Proje İçeriğindeki Fonksiyonlar ve Menü Özellikleri

Konsol arayüzünde kullanıcıya sunulan ve arka planda dinamik referans kaydırmalarıyla çalışan operasyonlar:

1. **Başa Eleman Ekleme (`basaEkle`):** Listenin başlangıç referansını (`head`) güncelleyerek anında başa ekleme yapar.
2. **Sona Eleman Ekleme (`sonaEkle`):** Listeyi doğrusal olarak son elemana kadar tarar ve son elemanın arkasına yeni düğümü bağlar.
3. **Baştan Silme (`bastanSil`):** `head` referansını bir sonraki düğüme kaydırarak ilk elemanı boşa çıkarır.
4. **Sondan Silme (`sondanSil`):** Listenin son iki elemanını takip ederek son eleman bağını koparır.
5. **Araya Eleman Ekleme (`arayaEkle`):** Belirtilen indise kadar giderek aradaki `next` bağlarını güvenli bir şekilde günceller.
6. **Aradan Silme (`aradanSil`):** İstenen indisteki elemanı atlayarak, bir önceki elemanı bir sonraki elemana doğrudan bağlar.

---

## 🛠️ Teknolojiler

* **Dil:** C#
* **Platform:** .NET / Console Application
* **Konsept:** Veri Yapıları, Pointer/Referans Yönetimi, İnteraktif Menü Tasarımı (Switch-Case).

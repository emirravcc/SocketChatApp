# 💬 C# Socket Chat Application (Server & Client)

Bu proje, C# programlama dili ve .NET Socket kütüphanesi kullanılarak geliştirilmiş, TCP/IP protokolü üzerinden haberleşen bir anlık mesajlaşma uygulamasıdır. Proje, bir **Sunucu (Server)** ve birden fazla **İstemci (Client)** arasında veri transferi mantığını kavratmak amacıyla geliştirilmiştir.

## 🚀 Proje Özellikleri
* **TCP/IP Protokolü:** Verilerin güvenli ve sıralı bir şekilde iletilmesi için TCP bağlantısı kullanılmıştır.
* **Çoklu Bağlantı:** Sunucu, aynı anda birden fazla istemciyi dinleyebilir ve mesajları kabul edebilir.
* **Anlık Mesajlaşma:** İstemciler ve sunucu arasında gerçek zamanlı metin transferi yapılır.
* **IP & Port Yönetimi:** Kullanıcılar belirli bir IP adresi ve Port üzerinden bağlantı kurabilir.

## 🛠️ Teknik Detaylar
* **Dil:** C#
* **Platform:** Windows Forms (.NET Framework)
* **Kütüphaneler:** `System.Net.Sockets`, `System.Net`, `System.Text`, `System.Threading`
* **Thread Yönetimi:** Bağlantı dinleme ve mesaj alma işlemleri ana arayüzü dondurmamak için ayrı Thread'ler üzerinde yürütülür.

## 🎮 Nasıl Kullanılır?
1.  **Sunucuyu Başlatın:** `Server` projesini çalıştırın ve dinlemek istediğiniz Port numarasını girip "Start Server" butonuna basın.
2.  **İstemciyi Bağlayın:** `Client` projesini çalıştırın, Sunucu IP (Örn: `127.0.0.1`) ve Port numarasını girip "Connect" butonuna basın.
3.  **Mesajlaşın:** Bağlantı kurulduktan sonra mesajınızı yazıp "Send" butonu ile iletebilirsiniz.

## 📁 Dosya Yapısı
* `ServerApp/`: Sunucu tarafındaki socket dinleme ve mesaj dağıtma kodlarını içerir.
* `ClientApp/`: Sunucuya bağlanma ve kullanıcı arayüzü kodlarını içerir.

## 👨‍💻 Geliştirici
* **Emir**

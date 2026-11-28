# \# YMH219-ChatApp

# 

# Windows Forms ve TCP soketleri kullanılarak geliştirilmiş, istemci-sunucu mimarisine sahip basit bir sohbet uygulaması.

# 

# \## Kullanılan Teknolojiler

# 

# \- C# / .NET 10

# \- Windows Forms

# \- Visual Studio 2026



# 

# \## Proje Yapısı

# 

# \- \*\*ChatServer:\*\* Belirtilen portu dinler, bağlanan istemcileri listeler, gelen mesajları diğer istemcilere iletir.

# \- \*\*ChatClient:\*\* Kullanıcı adı ile sunucuya bağlanır, mesaj gönderir ve alır.

# 

# \## Kurulum ve Çalıştırma

# 

# 1\. Repoyu klonlayın: `git clone https://github.com/esmanuryilmaz3012/YMH219-ChatApp.git`

# 2\. `ChatApp.sln` dosyasını Visual Studio 2026 ile açın.

# 3\. Çözüm Özellikleri'nden iki projenin de başlatma projesi olarak ayarlı olduğundan emin olun.

# 4\. F5 ile çalıştırın.

# 5\. \*\*ChatServer\*\* penceresinde portu (varsayılan 5000) girip \*\*Başlat\*\*'a basın.

# 6\. \*\*ChatClient\*\* penceresinde kullanıcı adınızı yazın, sunucu IP'sini (`127.0.0.1`) ve portu (5000) girin, \*\*Bağlan\*\*'a basın.

# 7\. Mesajınızı yazıp \*\*Mesaj Gönder\*\*'e basın.

# 

# \## Temel Özellikler

# 

# \- Sunucu başlatma ve durdurma

# \- Kullanıcı adı ile bağlanma

# \- Mesajların zaman bilgisiyle listelenmesi

# \- Mesajların diğer bağlı istemcilere iletilmesi

# \- Bağlı istemcilerin sunucu penceresinde listelenmesi

# \- Bağlantı kesme ve hata durumlarında kullanıcıya bildirim

# 

# \## Ekran Görüntüleri

# 

# !\[Sunucu ekranı](screenshots/sunucu.png)

# !\[İstemci ekranı](screenshots/istemci.png)

# 

# \## Bilinen Sınırlamalar

# 

# \- Mesajlar kalıcı olarak kaydedilmez, uygulama kapanınca geçmiş silinir.

# \- Test yalnızca aynı bilgisayarda (127.0.0.1) yapılmıştır.

# \- Kullanıcı adı tekrarı kontrol edilmez.

# \- Şifreleme yoktur, mesajlar düz metin olarak iletilir.

# 

# \--------------



# \- \*\*Öğrenci:\*\* Esmanur Yılmaz - 250541033


# Yelkanat · Flappy Bird

Kanyon geçitleri arasında uçan özgün bir yalıçapkınını yönettiğiniz tek oyunculu masaüstü oyunu. Kuşu, taş sütunları ve katmanlı manzarayı uygulama her karede kendisi çizer.

**Ahmed Kannavi** · Öğrenci no. **240541603** · YMH219 Nesne Tabanlı Programlama

## Kullanılan teknolojiler

C#, .NET 10, Windows Forms, GDI+ (System.Drawing), Stopwatch ve WinForms Timer. Harici NuGet paketi gerektirmez.

## Kurulum ve çalıştırma

Windows 10/11 x64 üzerinde Git ve [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) kurulu olmalıdır. PowerShell'de aşağıdaki komutları sırayla çalıştırın.

```powershell
git clone https://github.com/Ahmetkannavi/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet restore .\FlappyBird.csproj
dotnet run --project .\FlappyBird.csproj -c Release
```

Visual Studio'da **.NET masaüstü geliştirme** iş yükü ve .NET 10 desteğiyle `FlappyBird.csproj` dosyasını açıp **F5** tuşuna basabilirsiniz.

## Nasıl oynanır?

| Kontrol | İşlev |
|---|---|
| Boşluk, ↑ veya sol tık | Uçuşu başlatır ve kanat çırpar. |
| R | Puanı sıfırlayıp başlangıç kartına döner. |
| Oyun bittikten sonra boşluk veya tık | Yeni uçuş başlatır. |

Her geçit bir puan kazandırır. Zemin, tavan veya taş sütunla temas uçuşu bitirir. Hız puanla birlikte artar. Pencere odağı kaybettiğinde uçuş bekler ve geri dönünce devam eder. Pencere yeniden boyutlandırıldığında sahne en-boy oranını korur.

## Kod ve doğrulama

`Flight` ve `Gate` konumu, hızı, çarpışmaları ve puanı yönetir. `Landscape` yalnızca sahneyi çizer. `MainForm` tuş olaylarını ve zamanlayıcıyı modele bağlar. Bir gecikmiş kare küçük zaman adımlarına bölünür.

```powershell
dotnet run --project Kontroller -c Release
```

Kontroller başlangıç, yükselme, yer çekimiyle zemine iniş, sütun çarpışması, puanlama, engellerin ekran dışında yenilenmesi ve yeniden başlatmayı doğrular. Masaüstünde iki pencere boyutunda klavye kontrolleri denendi.

**Sınırlama.** Rekor, açık oturum boyunca saklanır. Çarpışma hesabında kuşun gövdesi kullanılır.

## Ekran görüntüleri

![Kanyon rotasının başlangıç ekranı](docs/ekranlar/01-kanyon.png)

![Yeniden boyutlandırılan pencerede uçuş sonucu](docs/ekranlar/02-ucus-sonu.png)


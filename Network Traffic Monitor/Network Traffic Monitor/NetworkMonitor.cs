// NetworkMonitor.cs

using System;
using System.Diagnostics;

public class NetworkMonitor
{
    private PerformanceCounter bytesSentCounter;
    private PerformanceCounter bytesReceivedCounter;

    // Ağ arayüzünü (Ethernet, Wi-Fi adı) bulmak için kullanılır
    private string networkInterfaceName;
    S
    public NetworkMonitor()
    {
        // 1. Ağ Arayüzü Adını Bulma:
        // Bilgisayarda aktif kullanılan ağ adaptörünü bulmalıyız. 
        // Genellikle 'Realtek PCIe GbE Family Controller' gibi bir isim olur.
        // Basitlik için, örnek olarak "Ağ Arayüzünüzün Adı" yazılmıştır.
        // GERÇEK ADI BULMAK İÇİN: Windows'ta Perfmon (Performans İzleyicisi) uygulamasını açın
        // ve 'Ağ Arayüzü' sayacı altındaki alt nesnelere bakın.
        networkInterfaceName = GetActiveNetworkInterfaceName();

        if (string.IsNullOrEmpty(networkInterfaceName))
        {
            Console.WriteLine("Hata: Aktif bir ağ arayüzü bulunamadı veya manuel düzeltme gerekiyor.");
            return;
        }

        // 2. Performans Sayaçlarını Tanımlama:
        bytesSentCounter = new PerformanceCounter("Network Interface", "Bytes Sent/sec", networkInterfaceName);
        bytesReceivedCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", networkInterfaceName);
    }

    // Gerçek bir uygulamada bu metot dinamik olarak aktif arayüzü bulmalıdır.
    // Şimdilik, kopyala yapıştır kolaylığı için sabit bir değer döndürüyoruz.
    private string GetActiveNetworkInterfaceName()
    {
        // Örnek bir Windows arayüz adı:
        // Kendi sisteminizde 'Ethernet', 'Wi-Fi' veya 'Realtek' gibi bir değerle değiştirin!
        // Not: İngilizce sistemlerde "Network Interface" kategorisi, Türkçe sistemlerde "Ağ Arabirimi" olarak geçer.
        return "Wi-Fi"; // LÜTFEN KENDİ AĞ BAĞLANTI ADINIZLA DEĞİŞTİRİN!
    }

    public (float sent, float received) GetNetworkTraffic()
    {
        try
        {
            // İlk okuma her zaman 0 döndürür, bu yüzden iki kez okumak gerekir.
            bytesSentCounter.NextValue();
            bytesReceivedCounter.NextValue();

            // Kodu bekletiyoruz ki sayaçlar güncellensin.
            System.Threading.Thread.Sleep(500);

            float sent = bytesSentCounter.NextValue();
            float received = bytesReceivedCounter.NextValue();

            return (sent, received);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ağ verisi okunurken hata: {ex.Message}");
            return (0f, 0f);
        }
    }

    public string FormatBytes(float bytes)
    {
        if (bytes > 1024 * 1024)
            return $"{bytes / (1024 * 1024):N2} MB/s";
        if (bytes > 1024)
            return $"{bytes / 1024:N2} KB/s";
        return $"{bytes:N2} B/s";
    }
}
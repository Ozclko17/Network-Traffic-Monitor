// Program.cs

class Program
{
    static async Task Main(string[] args)
    {
        NetworkMonitor monitor = new NetworkMonitor();

        if (string.IsNullOrEmpty(monitor.GetActiveNetworkInterfaceName()))
        {
            Console.WriteLine("Lütfen NetworkMonitor.cs içindeki GetActiveNetworkInterfaceName metodunu kendi aktif ağ arayüzünüzün adı ile güncelleyin.");
            return;
        }

        Console.Clear();
        Console.WriteLine("--- AĞ TRAFİĞİ İZLEYİCİ BAŞLATILDI (Çıkış: CTRL+C) ---");

        // Sonsuz döngüde veriyi sürekli güncelle
        while (true)
        {
            var (sent, received) = monitor.GetNetworkTraffic();

            // Konsol temizlenmeden imleci en başa getirir
            Console.SetCursorPosition(0, 2);

            Console.WriteLine($"Gönderilen (SENT): {monitor.FormatBytes(sent)}    ");
            Console.WriteLine($"Alınan (RECEIVED): {monitor.FormatBytes(received)}    ");

            // 1 saniye bekle
            await Task.Delay(1000);
        }
    }
}
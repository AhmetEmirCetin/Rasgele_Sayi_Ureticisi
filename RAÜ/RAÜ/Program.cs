using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RasgeleSayiUreteci
{
    public class RasgeleUretec
    {
        // LCG Algoritması Parametreleri (Knuth'un kullandığı standart değerler)
        private readonly long m = 4294967296; // 2^32 (Modül)
        private readonly long a = 1664525;    // Çarpan
        private readonly long c = 1013904223; // Artış miktarı
        private long sonSayi;

        public RasgeleUretec(long seed)
        {
            // Seed: Üretimin başlangıç noktası
            this.sonSayi = seed;
        }

        public long SonrakiSayi()
        {
            // Matematiksel Formül: X(n+1) = (a * Xn + c) mod m
            sonSayi = (a * sonSayi + c) % m;
            return sonSayi;
        }

        public static void Main(string[] args)
        {
            // Sistem saatinin tik değerini tohum (seed) olarak kullanıyoruz
            RasgeleUretec rng = new RasgeleUretec(DateTime.Now.Ticks);

            Console.WriteLine("=== LCG Algoritması ile Sayı Üretimi ===");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"{i + 1}. Sayı: {rng.SonrakiSayi()}");
            }

            // Konsolun hemen kapanmaması için
            Console.WriteLine("\nÇıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}

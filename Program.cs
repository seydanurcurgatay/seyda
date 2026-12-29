
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== HESAP MAKİNESİ =====");

        Console.Write("Birinci sayıyı giriniz: ");
        double sayi1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("İkinci sayıyı giriniz: ");
        double sayi2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nİŞLEM SEÇİNİZ");
        Console.WriteLine("1 - Toplama");
        Console.WriteLine("2 - Çıkarma");
        Console.WriteLine("3 - Çarpma");
        Console.WriteLine("4 - Bölme");

        Console.Write("Seçiminiz: ");
        int secim = Convert.ToInt32(Console.ReadLine());

        double sonuc = 0;

        switch (secim)
        {
            case 1:
                sonuc = sayi1 + sayi2;
                Console.WriteLine("Toplama sonucu: " + sonuc);
                break;

            case 2:
                sonuc = sayi1 - sayi2;
                Console.WriteLine("Çıkarma sonucu: " + sonuc);
                break;

            case 3:
                sonuc = sayi1 * sayi2;
                Console.WriteLine("Çarpma sonucu: " + sonuc);
                break;

            case 4:
                if (sayi2 != 0)
                {
                    sonuc = sayi1 / sayi2;
                    Console.WriteLine("Bölme sonucu: " + sonuc);
                }
                else
                {
                    Console.WriteLine("Sıfıra bölme yapılamaz!");
                }
                break;

            default:
                Console.WriteLine("Geçersiz işlem seçtiniz!");
                break;
        }

        Console.WriteLine("\nİşlem tamamlandı.");
        Console.ReadKey();
    }
}

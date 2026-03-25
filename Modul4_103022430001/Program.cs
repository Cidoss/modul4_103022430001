// See https://aka.ms/new-console-template for more information
using Modul4_103022430001;

public class Program
{
    public static void Main(string[] args)
    {
        KodePaket objKode = new KodePaket();
        Console.Write("Masukkan nama paket: ");
        String namaPaket = Console.ReadLine();
        if (objKode.getKodePaket(namaPaket) != null)
        {
            Console.WriteLine("Kode paket: " + objKode.getKodePaket(namaPaket));
        }
        else
        {
            Console.WriteLine("Nama paket tidak ditemukan.");
        }

    }
}

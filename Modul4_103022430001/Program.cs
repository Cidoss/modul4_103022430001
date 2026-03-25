// See https://aka.ms/new-console-template for more information
using System.Linq.Expressions;
using Modul4_103022430001;

public class Program
{
    enum MesinKopi { Off, Standby, Brewing, Maintanance, End };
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
        MesinKopi statusMesin = MesinKopi.Off;
        String[] ScreenName = { "Off", "Standby", "Brewing", "Maintanance", "END" };
        while(statusMesin != MesinKopi.End)
        {
            Console.WriteLine("Status mesin kopi: " + ScreenName[(int)statusMesin] + " Screen");
            Console.Write("pilih status mesin : ");
            string status = Console.ReadLine();

            switch (statusMesin)
            {
                case MesinKopi.Off:
                    if (status == "POWER_ON")
                    {
                        statusMesin = MesinKopi.Standby;
                        Console.WriteLine("Mesin Off berubah menjadi Standby");
                    }
                    else
                    {
                        statusMesin = MesinKopi.Off;
                    }
                    break;

                case MesinKopi.Standby:
                    if (status == "START_BREW")
                    {
                        statusMesin = MesinKopi.Brewing;
                        Console.WriteLine("Mesin Standby berubah menjadi Brewing");
                    }
                    else if(status == "POWER_OFF")
                    {
                        statusMesin = MesinKopi.Off;
                        Console.WriteLine("Mesin Standby berubah menjadi Off");
                    }
                    else if(status == "START_MAINTANANCE")
                    {
                        statusMesin = MesinKopi.Maintanance;
                        Console.WriteLine("Mesin Standby berubah menjadi Maintanance");
                    }
                    else
                    {
                        statusMesin = MesinKopi.Standby;
                    }
                    break;

                case MesinKopi.Brewing:
                    if (status == "FINISH_BREW")
                    {
                        statusMesin = MesinKopi.Standby;
                        Console.WriteLine("Mesin Brewing berubah menjadi Standby");
                    }
                    else
                    {
                        statusMesin = MesinKopi.Brewing;
                    }
                    break;

                case MesinKopi.Maintanance:
                    if (status == "FINISH_MAINTANANCE")
                    {
                        statusMesin = MesinKopi.Standby;
                        Console.WriteLine("Mesin Maintanance berubah menjadi Standby");
                    }
                    else
                    {
                        statusMesin = MesinKopi.Maintanance;
                    }
                    break;
            }
            Console.WriteLine("EXIT SCREEN");
        }


    }
}

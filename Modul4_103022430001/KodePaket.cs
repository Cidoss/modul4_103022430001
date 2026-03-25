using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022430001
{
    public class KodePaket
    {
        private Dictionary<String, String> tabelkodePaket = new Dictionary<String, String>()
        {
            {"Basic ", " P201"},
            {"Standard", "P202" },
            {"Premium ", " P203"},
            {"Unlimited", "P204"},
            {"Gaming", "P205"},
            {"Streaming", "P206"},
            {"Family", "P207"},
            {"Business", "P208"},
            {"Student", "P209"},
            {"Traveler", "P210"}
        };

        public String getKodePaket(String namaPaket)
        {
            if(tabelkodePaket.ContainsKey(namaPaket))
            {
                return tabelkodePaket[namaPaket];
            }
            else
            {
                return "Kode paket tidak ditemukan.";
            }
        }
    }
}

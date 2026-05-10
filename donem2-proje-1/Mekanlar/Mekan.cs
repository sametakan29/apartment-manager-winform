
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace donem2_proje_1.Mekanlar
{
    internal class Mekan
    {
        public static void Olustur()
        {
            string txt1 = "daire";
            string txt2 = "fitness";
            string txt3 = "havuz";

            File.WriteAllText("Mekan.txt", txt1 + txt2 + txt3);
        }
    }
}

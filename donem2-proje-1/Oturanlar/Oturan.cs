
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace donem2_proje_1.Oturanlar
{
    internal class Oturan
    {
        public static void OlusturOturan(string txt1, string txt2, string txt3)
        {
            File.AppendAllText("Oturan.txt", txt1 + txt2 + txt3+Environment.NewLine);
        }
    }
}

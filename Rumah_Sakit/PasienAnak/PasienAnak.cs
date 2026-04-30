using System;
using System.Collections.Generic;
using System.Text;

namespace Rumah_Sakit
{
    public class PasienAnak : Pasien
    {
        public PasienAnak (string nama, int umur,string keluhan) : base(nama,umur,keluhan)
        {
        }

        public void Menangis()
        {
            Console.WriteLine($"{nama} sedang menangis karna kesakitan dengan keluhan {keluhan}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang berobat sambil menangis digendongan ayahnya.");
        }
    }
}


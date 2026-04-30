using System;
using System.Collections.Generic;
using System.Text;

namespace Rumah_Sakit
{
    public class Dokter : TenagaMedis 
    {
        public Dokter(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) { }

        public void Diagnosa ()
        {
            Console.WriteLine($"Dr.{nama} mendiagnosa penyakit pasien");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"Dr.{nama} sedang di ruangan Spesialis.");
        }
    }
}

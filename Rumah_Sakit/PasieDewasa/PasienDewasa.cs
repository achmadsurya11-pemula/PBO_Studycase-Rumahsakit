using System;
using System.Collections.Generic;
using System.Text;

namespace Rumah_Sakit
{
    public class PasienDewasa : Pasien
    {
        public PasienDewasa(string nama, int umur, string keluhan) : base(nama, umur, keluhan)
        {
        }
        public void Konsultasi()
        {
            Console.WriteLine($"{nama} sedang menuju ruangan untuk konsultasi dengan Dokter Spesialis.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang berobat diantar Keluarga.");
        }
    }

}

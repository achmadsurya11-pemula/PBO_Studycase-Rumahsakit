using System;
using System.Collections.Generic;
using System.Text;

namespace Rumah_Sakit
{
    public class Perawat : TenagaMedis
    {
        public Perawat(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) { }

        public void CekPasien()
        {
            Console.WriteLine($"{nama} mengecek list pasien yang terdata hari itu.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang berada di ruangan unutk membantu dokter.");
        }
    }
}

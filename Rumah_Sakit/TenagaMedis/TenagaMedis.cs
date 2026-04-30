using System;
using System.Collections.Generic;
using System.Text;

namespace Rumah_Sakit
{
    public class TenagaMedis : Orang
    {
        public string spesialisasi { get; set; }

        public TenagaMedis (string nama, int umur, string spesialisasi) : base(nama,umur)
        {
            this.spesialisasi = spesialisasi;
        }

        public void CekSpesialis ()
        {
            Console.WriteLine($"{nama} memiliki spesialisasi {spesialisasi}");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} bekerja sebagai tenaga medis profesional."); 
        }
    }
}

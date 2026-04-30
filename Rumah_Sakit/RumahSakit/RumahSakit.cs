using System;
using System.Collections.Generic;
using System.Text;

namespace Rumah_Sakit
{
    public class RumahSakit
    {
        private List<Orang> daftarOrang = new List<Orang>();

        public void TambahOrang(Orang Orang)
        {
            daftarOrang.Add(Orang);
            Console.WriteLine("Berhasil Ditambahkan");
        }
        public void TampilkanDaftarOrang()
        {
            Console.WriteLine("\n======== DAFTAR ORANG DI RUMAH SAKIT ========");
            foreach (var Orang in daftarOrang)
            {
                Orang.InfoOrang();
                Orang.Aktivitas();
                Console.WriteLine("=============================================");

            }
        }
    }
}




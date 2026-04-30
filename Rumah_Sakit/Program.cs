using System;
using Rumah_Sakit;

RumahSakit rsWava = new RumahSakit();

Dokter d1 = new Dokter("Rudi", 40, "Umum");
PasienAnak pa1 = new PasienAnak("Fani", 10, "Demam");
Perawat pr1 = new Perawat("Alin", 25, "Perawat ICU");
PasienDewasa pd1 = new PasienDewasa("Fawa", 41, "Asma");
TenagaMedis tm1 = new TenagaMedis("Suci", 35, "THT");
Pasien p = new Pasien("Jarjit", 21, "Flu");

rsWava.TambahOrang(d1);
rsWava.TambahOrang(pr1);
rsWava.TambahOrang(pa1);
rsWava.TambahOrang(pd1);

rsWava.TampilkanDaftarOrang();

Console.WriteLine("\n==== AKTIVITAS ====");
tm1.Aktivitas();
p.Aktivitas();
pd1.Aktivitas();
pa1.Aktivitas();
d1.Aktivitas();
pr1.Aktivitas();

Console.WriteLine("\n==== METHOD ====");
p.CekKeluhan();
pa1.Menangis();
pd1.Konsultasi();
tm1.CekSpesialis();
d1.Diagnosa();
pr1.CekPasien();
Console.WriteLine("================");






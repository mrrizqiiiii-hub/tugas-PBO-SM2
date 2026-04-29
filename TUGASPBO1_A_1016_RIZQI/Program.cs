using System.Reflection.Metadata.Ecma335;
using System.Xml.Serialization;

namespace TugasPBO
{
    class Kendaraan
    {
        public string Nama;
        public int Kecepatan;

        public Kendaraan(string Nama, int Kecepatan)
        {
            this.Nama = Nama;
            this.Kecepatan = Kecepatan;
        }

        public virtual void Bergerak()
        {
            Console.WriteLine($" {Nama} sedang melaju ");
        }
        public virtual void InfoKendaraan()
        {
            Console.WriteLine($" {Nama} sedang melaju dengan kecepatan {Kecepatan} km/jam.");
        }

    }
    //done
    class Darat : Kendaraan
    {
        public int jumlahRoda;


        public Darat(int jumlahRoda, string Nama, int Kecepatan) : base(Nama, Kecepatan)
        {
            this.jumlahRoda = jumlahRoda;
        }
        public override void InfoKendaraan()
        {
            base.InfoKendaraan();
            Console.WriteLine($"{Nama} yang sedang melaju, memiliki {jumlahRoda} roda.");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"dijalan raya {Nama} sedang melaju sangat kencang");
        }
        public void HitungRoda()
        {
            Console.WriteLine($"{Nama} itu memiliki {jumlahRoda} roda.");
        }

    }

    class Air : Kendaraan
    {
        public string jenisAir;

        public Air(string jenisAir, string Nama, int Kecepatan) : base(Nama, Kecepatan)
        {
            this.jenisAir = jenisAir;
        }

        public override void Bergerak()
        {
            Console.WriteLine($"{Nama} sedang berjalan di atas air");
        }
        public void CekKondisiAir()
        {
            Console.WriteLine($"{Nama} sedang berjalan di atas air {jenisAir} ");
        }

    }

    class Mobil : Darat
    {

        public Mobil(int jumlahRoda, string Nama, int Kecepatan) : base(jumlahRoda, Nama, Kecepatan)
        {
        }
        public void Klakson()
        {
            Console.WriteLine($"{Nama}itu sedang mengklakson kendaraan di depan nya ");
        }



    }
    class Motor : Darat
    {

        public Motor(int jumlahRoda, string Nama, int Kecepatan) : base(jumlahRoda, Nama, Kecepatan)
        {
        }

        public void Gaspol()
        {
            Console.WriteLine($"{Nama}Sedang melaju sangat kencang ");
        }

    }
    class Kapal : Air
    {

        public Kapal(string jenisAir, string Nama, int Kecepatan) : base(jenisAir, Nama, Kecepatan)
        {
        }

        public void Berlayar()
        {
            Console.WriteLine($"{Nama} sedang berlayar mengarungi samudra");
        }

    }

    class Perahu : Air
    {

        public Perahu(string jenisAir, string Nama, int Kecepatan) : base(jenisAir, Nama, Kecepatan)
        {
        }
        public void Dayung()
        {
            Console.WriteLine($"{Nama} sedang didayung menuju hulu sungai");
        }

    }

    class Garasi
    {
        public List<Kendaraan> KoleksiKendaraan = new List<Kendaraan>();

        public void TambahKendaraan(Kendaraan kendaraan)
        {
            KoleksiKendaraan.Add(kendaraan);
            Console.WriteLine($"Berhasil menambahkan {kendaraan.Nama} ke garasi ");
        }
        public void DaftarKendaraan()
        {
            Console.WriteLine("\n*** DAFTAR KENDARAAN ***");

            if (KoleksiKendaraan.Count == 0)
            {
                Console.WriteLine("Garasi kosong!");
                return;
            }

            foreach (Kendaraan vehicle in KoleksiKendaraan)
            {
                Console.WriteLine($" Nama : {vehicle.Nama}, Kecepatan Maks : {vehicle.Kecepatan} km/jam");
            }

            Console.WriteLine("********************************");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Garasi garasiku = new Garasi(); 
            Mobil mobil1 = new Mobil(4, "lamborgini", 250);
            Motor sepedamotor1 = new Motor(2, "ZX 25R", 150);
            Kapal kapal1 = new Kapal("Asin", "USS Ronald", 30);
            Perahu perahu1 = new Perahu("Tawar", "kayak", 20);
            Kendaraan sepedamotor = new Motor(2, "mio", 50);



            
            garasiku.TambahKendaraan(mobil1);
            garasiku.TambahKendaraan(sepedamotor1);
            garasiku.TambahKendaraan(kapal1);
            garasiku.TambahKendaraan(perahu1);
            garasiku.TambahKendaraan(sepedamotor);

            
            garasiku.DaftarKendaraan();

            
            Console.WriteLine("=== INFORMASI KENDARAAN ===");

            mobil1.InfoKendaraan();

            Console.WriteLine("================================================\n");
            


            
            Console.WriteLine("=== DEMONSTRASI POLIMORFISME (Bergerak) ===");

            foreach (Kendaraan k in garasiku.KoleksiKendaraan)
            {
                k.Bergerak();
            }
            Console.WriteLine("================================================\n");

            Console.WriteLine("=== METHOD KHUSUS ===");

            mobil1.Klakson();
            sepedamotor1.Gaspol();
            kapal1.Berlayar();
            perahu1.Dayung();
            Console.WriteLine("================================================\n");

        }
    }
}
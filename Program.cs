namespace Tugas_5
{
    public class Produk 
    {
        public string Nama {get;set;}
        public double Harga {get;set;}

        public Produk(string nama, double harga)
        {
            this.Nama = nama;
            this.Harga = harga;
        }

        public void InfoProduk()
        {
            Console.WriteLine($"Produk = {Nama}");
            Console.WriteLine($"Harga = {Harga}");
            Console.WriteLine($"Kategori Produk = {Kategori()}");
        }

        public virtual string Kategori()
        {
            return($"-");
        }
    }

    public class Elektronik : Produk
    {
        public int Garansi {get;set;}

        public Elektronik(string nama, double harga, int garansi) : base(nama, harga)
        {
            this.Garansi = garansi;
        }

        public void CekGaransi()
        {
            Console.WriteLine($"Garansi = {Garansi} bulan");
        }
        public override string Kategori()
        {
            return ($"Elektronik");
        }

    }

    public class Makanan : Produk
    {
        public DateOnly TanggalKadaluarsa { get; set;}

        public Makanan(string nama, double harga, DateOnly tanggalkadaluarsa) : base(nama, harga)
        {
            this.TanggalKadaluarsa = tanggalkadaluarsa;
        }

        public void CekKadaluarsa()
        {
            Console.WriteLine($"Tanggal Kadaluarsa {TanggalKadaluarsa}");
        }
        public override string Kategori()
        {
            return($"Makanan");
        }
    }

    public class Laptop : Elektronik
    {
        public Laptop(string nama, double harga, int garansi) : base(nama, harga, garansi){ }

        public void InstallSoftware()
        {
            Console.WriteLine($"Laptop sudah terinstall software");
        }
    }

    public class HP : Elektronik
    {

        public HP(string nama, double harga, int garansi) : base(nama, harga, garansi) { }
        public void Telepon()
        {
            Console.WriteLine($"HP dapat digunakan menelpon");
        }
    }

    public class Snack : Makanan
    {
        public string makan { get; set; }

        public Snack(string nama, double harga, DateOnly tanggalkadaluarsa) : base(nama, harga, tanggalkadaluarsa) { }

        public void Makan()
        {
            Console.WriteLine($"Sedang makan {Nama}");
        }
    }

    public class Minuman : Makanan
    {
        public Minuman(string nama, double harga, DateOnly tanggalkadaluarsa) : base(nama, harga, tanggalkadaluarsa) { }
        public void Dinginkan()
        {
            Console.WriteLine($"Minuman {Nama} dinginkan");
        }
    }

    public class Toko
    {
        public List<Produk> listproduk = new List<Produk>();

        public void TambahProduk(Produk produk)
        {
            listproduk.Add(produk);
        }

        public void DaftarProduk()
        {
            foreach (Produk produk in listproduk)
            {
                produk.InfoProduk();
                Console.WriteLine(" ");
            }
        }
    }

    //Class Program
    class Program
    {
        static void Main(string[] args)
        {
            Toko toko = new Toko();
            DateOnly waktu = new DateOnly(2026, 3, 11);

            Laptop laptop = new Laptop("ROG", 50000000, 20);
            HP hp = new HP("Iphone", 25000000, 12);
            Snack snack = new Snack("Oreo", 5000, waktu);
            Minuman minuman = new Minuman("Pocari", 7000, waktu);

            toko.TambahProduk(laptop);
            toko.TambahProduk(hp);
            toko.TambahProduk(snack);
            toko.TambahProduk(minuman);

            toko.DaftarProduk();

            laptop.InstallSoftware();
            hp.Telepon();
            snack.Makan();
            minuman.Dinginkan();

            //1 
            Console.WriteLine($"1");
            Console.WriteLine($"Kategori Produk = " + laptop.Kategori());
            Console.WriteLine($"Kategori Produk = " + snack.Kategori());

            //2
            Console.WriteLine($"2");
            laptop.InstallSoftware();

            //3
            Console.WriteLine($"3");
            laptop.InfoProduk();
            laptop.CekGaransi();

            //4
            Console.WriteLine($"4");
            minuman.Dinginkan();

            //5
            Console.WriteLine($"5");
            Produk hp_baru = new HP("Xiaomi", 6000000, 12);
            Console.WriteLine(hp_baru.Kategori());
        }
    }
}
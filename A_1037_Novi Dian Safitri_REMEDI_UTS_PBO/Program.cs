// Nama : Novi Dian Safitri
// NIM  : 242410101037
// Kelas : A

namespace WarehouseApp
{
    // Interface untuk transaksi
    interface ITransaksi
    {
        void BarangMasuk(int jumlah);
        void BarangKeluar(int jumlah);
    }

    // Kelas induk
    class Barang : ITransaksi
    {
        // Enkapsulasi
        private string kode;
        private string nama;
        private int stok;

        public string Kode { get { return kode; } }
        public string Nama { get { return nama; } set { nama = value; } }
        public int Stok { get { return stok; } }

        public Barang(string kode, string nama, int stok)
        {
            this.kode = kode;
            this.nama = nama;
            this.stok = stok;
        }

        public virtual void BarangMasuk(int jumlah)
        {
            if (jumlah > 0)
            {
                stok += jumlah;
                Console.WriteLine("Stok barang {0} bertambah {1}", nama, jumlah);
            }
        }

        public virtual void BarangKeluar(int jumlah)
        {
            if (jumlah <= 0)
            {
                Console.WriteLine("Jumlah keluar harus lebih dari 0");
            }
            else if (jumlah > stok)
            {
                Console.WriteLine("Stok tidak mencukupi!");
            }
            else
            {
                stok -= jumlah;
                Console.WriteLine("Stok barang {0} berkurang {1}", nama, jumlah);
            }
        }

        public virtual void TampilInfo()
        {
            Console.WriteLine("{0} - {1} | Stok: {2}", kode, nama, stok);
        }
    }

    // Kelas turunan
    class BarangMudahPecah : Barang
    {
        public BarangMudahPecah(string kode, string nama, int stok) : base(kode, nama, stok) { }

        // Polymorphism (override)
        public override void BarangKeluar(int jumlah)
        {
            if (jumlah > 10)
            {
                Console.WriteLine("Barang mudah pecah, maksimal 10 unit per transaksi!");
            }
            else
            {
                base.BarangKeluar(jumlah);
            }
        }

        public override void TampilInfo()
        {
            Console.WriteLine("[MUDAH PECAH] ");
            base.TampilInfo();
        }
    }

    class Program
    {
        static List<Barang> daftarBarang = new List<Barang>();
        static List<string> riwayat = new List<string>();

        static void Main(string[] args)
        {
            int pilihan;
            do
            {
                Console.WriteLine("\n=== SISTEM WAREHOUSE ===");
                Console.WriteLine("1. Tambah Barang");
                Console.WriteLine("2. Ubah Nama Barang");
                Console.WriteLine("3. Lihat Semua Barang");
                Console.WriteLine("4. Barang Masuk");
                Console.WriteLine("5. Barang Keluar");
                Console.WriteLine("6. Lihat Riwayat Transaksi");
                Console.WriteLine("0. Keluar");
                Console.Write("Pilih menu: ");
                pilihan = int.Parse(Console.ReadLine());

                switch (pilihan)
                {
                    case 1:
                        TambahBarang();
                        break;
                    case 2:
                        UbahBarang();
                        break;
                    case 3:
                        TampilBarang();
                        break;
                    case 4:
                        TransaksiMasuk();
                        break;
                    case 5:
                        TransaksiKeluar();
                        break;
                    case 6:
                        LihatRiwayat();
                        break;
                    case 0:
                        Console.WriteLine("Keluar program...");
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak valid!");
                        break;
                }
            } while (pilihan != 0);
        }

        static void TambahBarang()
        {
            Console.Write("Kode Barang: ");
            string kode = Console.ReadLine();
            Console.Write("Nama Barang: ");
            string nama = Console.ReadLine();
            Console.Write("Stok Awal: ");
            int stok = int.Parse(Console.ReadLine());
            Console.Write("Jenis (1. Umum / 2. Mudah Pecah): ");
            int jenis = int.Parse(Console.ReadLine());

            Barang barang;
            if (jenis == 2)
                barang = new BarangMudahPecah(kode, nama, stok);
            else
                barang = new Barang(kode, nama, stok);

            daftarBarang.Add(barang);
            Console.WriteLine("Barang berhasil ditambahkan!");
        }

        static void UbahBarang()
        {
            Console.Write("Masukkan kode barang yang ingin diubah: ");
            string kode = Console.ReadLine();
            Barang barang = daftarBarang.Find(b => b.Kode == kode);
            if (barang != null)
            {
                Console.Write("Nama baru: ");
                barang.Nama = Console.ReadLine();
                Console.WriteLine("Nama barang berhasil diubah!");
            }
            else
            {
                Console.WriteLine("Barang tidak ditemukan!");
            }
        }

        static void TampilBarang()
        {
            Console.WriteLine("\n=== DAFTAR BARANG ===");
            foreach (var b in daftarBarang)
            {
                b.TampilInfo();
            }
        }

        static void TransaksiMasuk()
        {
            Console.Write("Kode barang: ");
            string kode = Console.ReadLine();
            Barang barang = daftarBarang.Find(b => b.Kode == kode);
            if (barang != null)
            {
                Console.Write("Jumlah masuk: ");
                int jml = int.Parse(Console.ReadLine());
                barang.BarangMasuk(jml);
                riwayat.Add($"IN - {barang.Nama} : {jml}");
            }
            else
            {
                Console.WriteLine("Barang tidak ditemukan!");
            }
        }

        static void TransaksiKeluar()
        {
            Console.Write("Kode barang: ");
            string kode = Console.ReadLine();
            Barang barang = daftarBarang.Find(b => b.Kode == kode);
            if (barang != null)
            {
                Console.Write("Jumlah keluar: ");
                int jml = int.Parse(Console.ReadLine());
                barang.BarangKeluar(jml);
                riwayat.Add($"OUT - {barang.Nama} : {jml}");
            }
            else
            {
                Console.WriteLine("Barang tidak ditemukan!");
            }
        }

        static void LihatRiwayat()
        {
            Console.WriteLine("\n=== RIWAYAT TRANSAKSI ===");
            foreach (string r in riwayat)
            {
                Console.WriteLine(r);
            }
        }
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        Buku buku;
        IDenda denda;

        Console.WriteLine("================================");
        Console.WriteLine(" SISTEM MANAJEMEN PERPUSTAKAAN");
        Console.WriteLine("================================");
        Console.WriteLine();

        // novel
        buku = new Novel(
            "Laskar Pelangi",
            "Andrea Hirata",
            "Drama"
        );

        buku.TampilkanInfo();
        buku.CekKetersediaan();
        buku.PinjamBuku();
        buku.CekKetersediaan();

        denda = buku;

        Console.WriteLine(
            "Denda keterlambatan 3 hari : Rp.{0}",
            denda.HitungDenda(3)
        );

        Console.WriteLine();

        // majalah
        buku = new Majalah(
            "Teknologi Masa Kini",
            "Tim Redaksi",
            12
        );

        buku.TampilkanInfo();
        buku.CekKetersediaan();
        buku.PinjamBuku();
        buku.CekKetersediaan();

        denda = buku;

        Console.WriteLine(
            "Denda keterlambatan 3 hari : Rp.{0}",
            denda.HitungDenda(3)
        );

        Console.WriteLine();

        buku.KembalikanBuku();
        buku.CekKetersediaan();

        Console.ReadKey();
    }
}
public abstract class Buku : IDenda
{
    public string Judul { get; set; }
    public string Penulis { get; set; }

    // Encapsulation
    private bool tersedia;

    public Buku(string judul, string penulis)
    {
        this.Judul = judul;
        this.Penulis = penulis;
        this.tersedia = true;
    }

    // Abstraction
    public abstract void TampilkanInfo();

    public void PinjamBuku()
    {
        if (tersedia == true)
        {
            tersedia = false;
            Console.WriteLine("Buku {0} berhasil dipinjam", Judul);
        }
        else
        {
            Console.WriteLine("Buku {0} sedang tidak tersedia", Judul);
        }
    }

    public void KembalikanBuku()
    {
        tersedia = true;
        Console.WriteLine("Buku {0} berhasil dikembalikan", Judul);
    }

    public void CekKetersediaan()
    {
        if (tersedia == true)
        {
            Console.WriteLine("Status buku : Tersedia");
        }
        else
        {
            Console.WriteLine("Status buku : Sedang dipinjam");
        }
    }

    // Polymorphism
    public virtual int HitungDenda(int hariTerlambat)
    {
        return hariTerlambat * 1000;
    }
}
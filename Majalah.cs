// Inheritance
public class Majalah : Buku
{
    public int Edisi { get; set; }

    public Majalah(
        string judul,
        string penulis,
        int edisi
    ) : base(judul, penulis)
    {
        this.Edisi = edisi;
    }

    public override void TampilkanInfo()
    {
        Console.WriteLine("Jenis buku : Majalah");
        Console.WriteLine("Judul      : {0}", Judul);
        Console.WriteLine("Penulis    : {0}", Penulis);
        Console.WriteLine("Edisi      : {0}", Edisi);
    }

    public override int HitungDenda(int hariTerlambat)
    {
        return hariTerlambat * 1500;
    }
}
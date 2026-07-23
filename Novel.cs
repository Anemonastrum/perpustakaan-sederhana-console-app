public class Novel : Buku
{
    public string Genre { get; set; }

    public Novel(
        string judul,
        string penulis,
        string genre
    ) : base(judul, penulis)
    {
        this.Genre = genre;
    }

    public override void TampilkanInfo()
    {
        Console.WriteLine("Jenis buku : Novel");
        Console.WriteLine("Judul      : {0}", Judul);
        Console.WriteLine("Penulis    : {0}", Penulis);
        Console.WriteLine("Genre      : {0}", Genre);
    }

    public override int HitungDenda(int hariTerlambat)
    {
        return hariTerlambat * 1000;
    }
}
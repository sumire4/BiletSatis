// KoltukDoluException.cs
namespace BiletSatis.Business;

public class KoltukDoluException : Exception
{
    public KoltukDoluException(int koltukNo)
        : base($"{koltukNo} numaralı koltuk bu sefer için dolu.") { }
}
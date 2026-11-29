// Yolcu.cs
namespace BiletSatis.Data.Entities;

public class Yolcu : Kisi
{
    private string _tcNo = "";
    public string TcNo
    {
        get => _tcNo;
        set => _tcNo = (value.Length == 11 && value.All(char.IsDigit))
            ? value
            : throw new ArgumentException("TC kimlik no 11 haneli rakam olmalı.");
    }

    public string Cinsiyet { get; set; } = "";
    public List<Bilet> Biletler { get; set; } = new();
}
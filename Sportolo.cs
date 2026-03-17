class Sportolo
{
    public int Helyezes { get; set; }
    public float Eredmeny { get; set; }
    public string Nev { get; set; }
    public string Orszag { get; set; }
    public string Helyszin { get; set; }
    public DateOnly Datum { get; set; }

    public Sportolo(string s)
    {
        var tmp = s.Split(';');
        Helyezes = int.Parse(tmp[0]);
        Eredmeny = float.Parse(tmp[1]);
        Nev = tmp[2];
        Orszag = tmp[3];
        Helyszin = tmp[4];
        Datum = DateOnly.Parse(tmp[5]); 
    }

}
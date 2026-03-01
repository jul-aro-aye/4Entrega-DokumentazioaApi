namespace API.DTO
{

    /// <summary>
    /// Plater baten eta bere osagaiaren arteko loturaren datuak eramateko erabiltzen den DTOa.
    /// </summary>
    public class PlaterakOsagaiaDto
    {
        public int Id { get; set; }
        public int OsagaiakId { get; set; }
        public int PlaterakId { get; set; }
        public int Kopurua { get; set; }
        public string OsagaiaIzena { get; set; }
        public double OsagaiaPrezioa { get; set; }
    }

    /// <summary>
    /// Komanda baten informazio zabala biltzen duen DTOa, faktura eta bezero datuekin.
    /// </summary>
    public class KomandaInfoDto
    {
        public int Id { get; set; }
        public int FakturaId { get; set; }
        public int Kopurua { get; set; }
        public double Totala { get; set; }
        public int Egoera { get; set; }
        public string Oharrak { get; set; }
        public double FakturaTotala { get; set; }
        public int FakturaEgoera { get; set; }
        public string BezeroIzena { get; set; }
        public int BezeroTelefonoa { get; set; }
    }
}
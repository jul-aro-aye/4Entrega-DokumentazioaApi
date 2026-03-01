namespace API.DTO
{

    /// <summary>
    /// Komanda berria sortzeko behar diren datuak biltzen dituen DTO sinplea.
    /// </summary>
    public class KomandaSortuDto
    {
        public int FakturakId { get; set; }
        public int PlaterakId { get; set; }
        public int Kopurua { get; set; }
        public double Totala { get; set; }
    }

    /// <summary>
    /// Komanda baten informazio osoa ordezkatzen duen DTOa, plater eta faktura erreferentziekin.
    /// </summary>
    public class KomandaDto
    {
        public int Id { get; set; }
        public int FakturakId { get; set; }
        public int PlaterakId { get; set; }
        public int Kopurua { get; set; }
        public double Totala { get; set; }
        public string Oharrak { get; set; }
        public bool Egoera { get; set; }
        public PlaterakRefDto Platerak { get; set; }
        public FakturaRefDto Faktura { get; set; }
    }

    /// <summary>
    /// Plater baten identifikatzaile sinplea eramateko DTOa.
    /// </summary>
    public class PlaterakRefDto
    {
        public int Id { get; set; }
    }

    /// <summary>
    /// Faktura baten identifikatzaile sinplea eramateko DTOa.
    /// </summary>
    public class FakturaRefDto
    {
        public int Id { get; set; }
    }

    /// <summary>
    /// Komanda baten oharrak eguneratzeko erabiltzen den DTO sinplea.
    /// </summary>
    public class OharrakUpdateDto
    {
        public string Oharrak { get; set; }
    }
}
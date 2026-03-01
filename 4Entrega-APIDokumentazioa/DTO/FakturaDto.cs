namespace API.DTO
{

    /// <summary>
    /// Faktura baten oinarrizko datuak eramateko erabiltzen den DTO sinplea.
    /// </summary>
    public class FakturaDto
    {
        public int Id { get; set; }
        public double Totala { get; set; }
        public bool Egoera { get; set; }
        public int ErreserbaId { get; set; }
    }
}

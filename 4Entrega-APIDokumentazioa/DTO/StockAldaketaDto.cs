namespace API.DTO
{

    /// <summary>
    /// Plater baten stock aldaketa adierazteko erabiltzen den DTO sinplea.
    /// </summary>
    public class StockAldaketaDto
    {
        public int PlaterId { get; set; }
        public int Kopurua { get; set; }
    }
}
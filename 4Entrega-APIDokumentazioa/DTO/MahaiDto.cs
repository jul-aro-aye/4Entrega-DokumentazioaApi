namespace API.DTO
{

    /// <summary>
    /// Mahaien egoera eta konfigurazioari buruzko oinarrizko datuak eramateko erabiltzen den DTOa.
    /// </summary>
    public class MahaiDto
    {
        public int Id { get; set; }
        public int MahaiZenbakia { get; set; }
        public int PertsonaMax { get; set; }
        public bool Occupied { get; set; }
        public int? ErreserbaId { get; set; }
        public int? PertsonaKopurua { get; set; }
    }

    /// <summary>
    /// Mahai berriak sortzeko behar diren datuak biltzen dituen DTO sinplea.
    /// </summary>
    public class MahaiCreateDto
    {
        public int MahaiZenbakia { get; set; }
        public int PertsonaMax { get; set; }
    }

    /// <summary>
    /// Mahai baten datuak eguneratzeko erabiltzen den DTOa.
    /// </summary>
    public class MahaiUpdateDto
    {
        public int Id { get; set; }
        public int MahaiZenbakia { get; set; }
        public int PertsonaMax { get; set; }
    }
}
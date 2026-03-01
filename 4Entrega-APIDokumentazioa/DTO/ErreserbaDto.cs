using System;

namespace API.DTO
{
    /// <summary>
    /// Erreserba baten oinarrizko datuak eramateko erabiltzen den DTO sinplea.
    /// </summary>
    public class ErreserbaDto
    {
        public int Id { get; set; }
        public string Izena { get; set; }
        public string Telefonoa { get; set; }
        public int PertsonaKopurua { get; set; }
        public DateTime Data { get; set; }
        public string Txanda { get; set; }
    }
}
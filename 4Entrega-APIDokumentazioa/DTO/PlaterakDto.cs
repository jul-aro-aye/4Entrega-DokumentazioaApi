using System.Collections.Generic;

namespace API.DTO
{
    /// <summary>
    /// Plater baten datu orokorrak eramateko erabiltzen den DTOa, prezioa, stocka eta kategoriaren informazioa barne.
    /// </summary>
    public class PlaterakDto
    {
        public int Id { get; set; }
        public string Izena { get; set; }
        public double Prezioa { get; set; }
        public int Stock { get; set; }
        public int KategoriaId { get; set; }
        public string KategoriaIzena { get; set; }
    }

    /// <summary>
    /// Plater berria sortzeko behar diren datuak biltzen dituen DTO sinplea.
    /// </summary>
    public class PlateraPostDto
    {
        public string Izena { get; set; }
        public double Prezioa { get; set; }
        public int Stock { get; set; }
        public KategoriaRefDto Kategoria { get; set; }
    }

    /// <summary>
    /// Plater baten datuak eguneratzeko erabiltzen den DTOa, kategoriaren eta osagaien informazioarekin.
    /// </summary>
    public class PlateraPutDto
    {
        public int Id { get; set; }
        public string Izena { get; set; }
        public double Prezioa { get; set; }
        public int Stock { get; set; }
        public KategoriaDto Kategoria { get; set; }
        public List<OsagaiDto> Osagaiak { get; set; }
    }

    /// <summary>
    /// Kategoria baten identifikatzaile sinplea eramateko DTOa.
    /// </summary>
    public class KategoriaRefDto
    {
        public int Id { get; set; }
    }

    /// <summary>
    /// Plater baten stock kopurua eguneratzeko erabiltzen den DTOa.
    /// </summary>
    public class StockEguneratuDto
    {
        public int Kopurua { get; set; }
    }

    /// <summary>
    /// Plater bat desaktibatzeko edo bere egoera aldatzeko erabiltzen den DTOa.
    /// </summary>
    public class PlateraDesaktibatuDto
    {
        public bool Desaktibatua { get; set; }
        public string Arrazoia { get; set; }
    }

    /// <summary>
    /// Plater baten osagai baten identifikatzailea eta behar den kopurua eramateko DTOa.
    /// </summary>
    public class OsagaiDto
    {
        public int Id { get; set; }
        public int Kopurua { get; set; }
    }
}
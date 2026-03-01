using Microsoft.AspNetCore.Mvc;
using NHibernate;
using NHibernate.Linq;
using System.Linq;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class KategoriakController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public KategoriakController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Kategoria guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden kategoria guztiak itzultzen ditu
    /// KategoriaDto formatuan.
    /// </remarks>
    /// <returns>
    /// KategoriaDto objektuen zerrenda.
    /// </returns>
    [HttpGet]
    public IActionResult GetAll()
    {
        using var session = _sessionFactory.OpenSession();

        var kategoriak = session.Query<Kategoriak>()
            .Select(k => new KategoriaDto
            {
                Id = k.Id,
                Izena = k.Izena
            })
            .ToList();

        return Ok(kategoriak);
    }

    /// <summary>
    /// ID bidez kategoria bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko kategoriaren ID-a.</param>
    /// <remarks>
    /// Ruta honek ID jakin baten arabera kategoria bat bilatzen du.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Aurkitutako kategoria edo errore mezua.
    /// </returns>
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        using var session = _sessionFactory.OpenSession();

        var kategoria = session.Get<Kategoriak>(id);

        if (kategoria == null)
            return NotFound(new { message = "Kategoria ez da existitzen" });

        return Ok(kategoria);
    }

    /// <summary>
    /// Kategoria berria sortzen du.
    /// </summary>
    /// <param name="dto">Sortu beharreko kategoriaren datuak.</param>
    /// <remarks>
    /// Ruta honek kategoria berri bat gordetzen du, baldin eta izen bera duen beste kategoriarik ez badago.
    /// </remarks>
    /// <returns>
    /// Sortutako kategoria edo errore mezua.
    /// </returns>
    [HttpPost]
    public IActionResult Create([FromBody] Kategoriak dto)
    {
        using var session = _sessionFactory.OpenSession();
        using var tx = session.BeginTransaction();

        var exists = session.Query<Kategoriak>()
                            .FirstOrDefault(x => x.Izena == dto.Izena);

        if (exists != null)
            return BadRequest(new { message = "Kategoria dagoeneko existitzen da" });

        var kategoria = new Kategoriak
        {
            Izena = dto.Izena
        };

        session.Save(kategoria);
        tx.Commit();

        return Ok(new { message = "Sortuta!", data = kategoria });
    }

    /// <summary>
    /// Existitzen den kategoria bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko kategoriaren ID-a.</param>
    /// <param name="dto">Eguneratzeko datuak dituen objektua.</param>
    /// <remarks>
    /// Ruta honek kategoria baten izena eguneratzen du.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Eguneratutako kategoria edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Kategoriak dto)
    {
        using var session = _sessionFactory.OpenSession();
        using var tx = session.BeginTransaction();

        var existing = session.Get<Kategoriak>(id);
        if (existing == null)
            return NotFound(new { message = "Ez da existitzen" });

        existing.Izena = dto.Izena;

        session.Update(existing);
        tx.Commit();

        return Ok(new { message = "Eguneratua!", data = existing });
    }

    /// <summary>
    /// Kategoria bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko kategoriaren ID-a.</param>
    /// <remarks>
    /// Ruta honek kategoria bat ezabatzen du datu-basean.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Ezabaketaren baieztapen mezua edo errore mezua.
    /// </returns>
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        using var session = _sessionFactory.OpenSession();
        using var tx = session.BeginTransaction();

        var kategoria = session.Get<Kategoriak>(id);
        if (kategoria == null)
            return NotFound(new { message = "Kategoria ez da existitzen" });

        session.Delete(kategoria);
        tx.Commit();

        return Ok(new { message = "Kategoria ezabatuta!" });
    }
}
}
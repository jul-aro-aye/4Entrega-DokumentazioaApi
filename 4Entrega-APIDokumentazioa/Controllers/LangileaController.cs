using Microsoft.AspNetCore.Mvc;
using NHibernate;
using NHibernate.Linq;
using System.Linq;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class LangileaController : ControllerBase
{
    /// <summary>
    /// Langile guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden langile guztiak itzultzen ditu,
    /// bakoitzaren lanpostuarekin batera.
    /// </remarks>
    /// <returns>
    /// Langileen zerrenda JSON formatuan.
    /// </returns>
    [HttpGet]
    public IActionResult GetAll()
    {
        using var session = NHibernateHelper.OpenSession();
        var data = session.Query<Langilea>()
                          .Fetch(x => x.Lanpostua)
                          .ToList();
        return Ok(data);
    }

    /// <summary>
    /// ID bidez langile bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko langilearen ID-a.</param>
    /// <remarks>
    /// Ruta honek ID jakin baten arabera langile bat bilatzen du.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Aurkitutako langilea edo errore mezua.
    /// </returns>
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        using var session = NHibernateHelper.OpenSession();
        var entity = session.Get<Langilea>(id);

        if (entity == null)
            return NotFound(new { message = "Langilea ez da existitzen" });

        return Ok(entity);
    }

    /// <summary>
    /// Langile berria sortzen du.
    /// </summary>
    /// <param name="model">Sortu beharreko langile objektua.</param>
    /// <remarks>
    /// Ruta honek langile berri bat gordetzen du datu-basean.
    /// </remarks>
    /// <returns>
    /// Sortutako langilea edo baieztapen mezua.
    /// </returns>
    [HttpPost]
    public IActionResult Create([FromBody] Langilea model)
    {
        using var session = NHibernateHelper.OpenSession();
        using var tx = session.BeginTransaction();

        session.Save(model);
        tx.Commit();

        return Ok(new { message = "Langilea sortuta!", data = model });
    }

    /// <summary>
    /// Existitzen den langile bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko langilearen ID-a.</param>
    /// <param name="data">Eguneratzeko datuak dituen langile objektua.</param>
    /// <remarks>
    /// Ruta honek langile baten datu pertsonalak eta lanpostua eguneratzen ditu.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Eguneratutako langilea edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Langilea data)
    {
        using var session = NHibernateHelper.OpenSession();
        using var tx = session.BeginTransaction();

        var existing = session.Get<Langilea>(id);
        if (existing == null)
            return NotFound(new { message = "Langilea ez da existitzen" });

        existing.Izena = data.Izena;
        existing.Abizena1 = data.Abizena1;
        existing.Abizena2 = data.Abizena2;
        existing.Telefonoa = data.Telefonoa;
        existing.Lanpostua = data.Lanpostua;

        session.Update(existing);
        tx.Commit();

        return Ok(new { message = "Langilea eguneratua!", data = existing });
    }

    /// <summary>
    /// Langile bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko langilearen ID-a.</param>
    /// <remarks>
    /// Ruta honek langile bat ezabatzen du datu-basean.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Ezabaketaren baieztapen mezua edo errore mezua.
    /// </returns>
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        using var session = NHibernateHelper.OpenSession();
        using var tx = session.BeginTransaction();

        var entity = session.Get<Langilea>(id);
        if (entity == null)
            return NotFound(new { message = "Langilea ez da existitzen" });

        session.Delete(entity);
        tx.Commit();

        return Ok(new { message = "Langilea ezabatuta!" });
    }
}
}
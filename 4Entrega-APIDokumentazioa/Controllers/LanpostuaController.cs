using Microsoft.AspNetCore.Mvc;
using NHibernate;
using NHibernate.Linq;
using System.Linq;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class LanpostuaController : ControllerBase
{
    /// <summary>
    /// Lanpostu guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden lanpostu guztiak itzultzen ditu,
    /// Id eta Izena eremuekin.
    /// </remarks>
    /// <returns>
    /// Lanpostuen zerrenda JSON formatuan.
    /// </returns>
    [HttpGet]
    public IActionResult GetAll()
    {
        using var session = NHibernateHelper.OpenSession();

        var data = session.Query<Lanpostua>()
                          .Select(l => new {
                              l.Id,
                              l.Izena
                          })
                          .ToList();

        return Ok(data);
    }

    /// <summary>
    /// ID bidez lanpostu bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko lanpostuaren ID-a.</param>
    /// <remarks>
    /// Ruta honek ID jakin baten arabera lanpostu bat bilatzen du.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Aurkitutako lanpostua edo errore mezua.
    /// </returns>
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        using var session = NHibernateHelper.OpenSession();
        var entity = session.Get<Lanpostua>(id);

        if (entity == null)
            return NotFound(new { message = "Lanpostua ez da existitzen" });

        return Ok(entity);
    }

    /// <summary>
    /// Lanpostu berria sortzen du.
    /// </summary>
    /// <param name="model">Sortu beharreko lanpostu objektua.</param>
    /// <remarks>
    /// Ruta honek lanpostu berri bat gordetzen du datu-basean.
    /// </remarks>
    /// <returns>
    /// Sortutako lanpostua edo baieztapen mezua.
    /// </returns>
    [HttpPost]
    public IActionResult Create([FromBody] Lanpostua model)
    {
        using var session = NHibernateHelper.OpenSession();
        using var tx = session.BeginTransaction();

        session.Save(model);
        tx.Commit();

        return Ok(new { message = "Lanpostua sortuta!", data = model });
    }

    /// <summary>
    /// Existitzen den lanpostu bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko lanpostuaren ID-a.</param>
    /// <param name="data">Eguneratzeko datuak dituen objektua.</param>
    /// <remarks>
    /// Ruta honek lanpostu baten Izena eguneratzen du.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Eguneratutako lanpostua edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Lanpostua data)
    {
        using var session = NHibernateHelper.OpenSession();
        using var tx = session.BeginTransaction();

        var existing = session.Get<Lanpostua>(id);
        if (existing == null)
            return NotFound(new { message = "Lanpostua ez da existitzen" });

        existing.Izena = data.Izena;

        session.Update(existing);
        tx.Commit();

        return Ok(new { message = "Lanpostua eguneratua!", data = existing });
    }

    /// <summary>
    /// Lanpostu bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko lanpostuaren ID-a.</param>
    /// <remarks>
    /// Ruta honek lanpostu bat ezabatzen du datu-basean.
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

        var entity = session.Get<Lanpostua>(id);
        if (entity == null)
            return NotFound(new { message = "Lanpostua ez da existitzen" });

        session.Delete(entity);
        tx.Commit();

        return Ok(new { message = "Lanpostua ezabatuta!" });
    }
}
}
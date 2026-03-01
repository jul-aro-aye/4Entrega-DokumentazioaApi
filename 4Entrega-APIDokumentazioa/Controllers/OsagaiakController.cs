using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class OsagaiakController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public OsagaiakController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Osagai guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden osagai guztiak itzultzen ditu OsagaiaDto formatuan.
    /// </remarks>
    /// <returns>
    /// OsagaiaDto objektuen zerrenda.
    /// </returns>
    [HttpGet]
    public IActionResult Get()
    {
        using var session = _sessionFactory.OpenSession();

        var osagaiak = session.Query<Osagaia>()
            .Select(o => new OsagaiaDto
            {
                Id = o.Id,
                Izena = o.Izena,
                AzkenPrezioa = o.AzkenPrezioa,
                Stock = o.Stock,
                GutxienekoStock = o.GutxienekoStock,
                Eskatu = o.Eskatu
            })
            .ToList();

        return Ok(osagaiak);
    }

    /// <summary>
    /// ID bidez osagai bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek ID jakin baten arabera osagai bat bilatzen du datu-basean.
    /// </remarks>
    /// <returns>
    /// Aurkitutako osagaia edo NotFound errorea.
    /// </returns>
    [HttpGet("{id}")]
    public ActionResult<Osagaia> Get(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var osagaia = session.Get<Osagaia>(id);
            if (osagaia == null)
                return NotFound();
            return Ok(osagaia);
        }
    }

    /// <summary>
    /// Stock gutxieneko balioa baino txikiagoa edo berdina duten osagaiak eskuratzen ditu.
    /// </summary>
    /// <remarks>
    /// Ruta honek stock baxua duten osagaiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Stock gutxiko osagaien zerrenda.
    /// </returns>
    [HttpGet("stock-gutxi")]
    public ActionResult<IEnumerable<Osagaia>> GetStockGutxi()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var osagaiak = session.Query<Osagaia>()
                .Where(o => o.Stock <= o.GutxienekoStock)
                .ToList();
            return Ok(osagaiak);
        }
    }

    /// <summary>
    /// Eskatzeko markatuta dauden osagaiak eskuratzen ditu.
    /// </summary>
    /// <remarks>
    /// Ruta honek Eskatu balioa true duten osagai guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Eskatzeko dauden osagaien zerrenda.
    /// </returns>
    [HttpGet("eskatzeko")]
    public ActionResult<IEnumerable<Osagaia>> GetEskatzeko()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var osagaiak = session.Query<Osagaia>()
                .Where(o => o.Eskatu)
                .ToList();
            return Ok(osagaiak);
        }
    }

    /// <summary>
    /// Osagai berria sortzen du.
    /// </summary>
    /// <param name="osagaia">Sortu beharreko osagai objektua.</param>
    /// <remarks>
    /// Ruta honek osagai berri bat gordetzen du datu-basean.
    /// </remarks>
    /// <returns>
    /// Sortutako osagaia edo errore mezua.
    /// </returns>
    [HttpPost]
    public ActionResult<Osagaia> Post([FromBody] Osagaia osagaia)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                session.Save(osagaia);
                transaction.Commit();
                return CreatedAtAction(nameof(Get), new { id = osagaia.Id }, osagaia);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Osagai bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko osagaiaren ID-a.</param>
    /// <param name="osagaia">Eguneratzeko datuak dituen osagai objektua.</param>
    /// <remarks>
    /// Ruta honek existitzen den osagai baten datuak eguneratzen ditu.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Osagaia osagaia)
    {
        if (id != osagaia.Id)
            return BadRequest("ID-ak ez datoz bat");

        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existing = session.Get<Osagaia>(id);
                if (existing == null)
                    return NotFound();

                existing.Izena = osagaia.Izena;
                existing.AzkenPrezioa = osagaia.AzkenPrezioa;
                existing.Stock = osagaia.Stock;
                existing.GutxienekoStock = osagaia.GutxienekoStock;
                existing.Eskatu = osagaia.Eskatu;

                session.Update(existing);
                transaction.Commit();
                return NoContent();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Osagai bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek osagai bat ezabatzen du, baldin eta beste entitate batzuekin erlazionatuta ez badago.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var osagaia = session.Get<Osagaia>(id);
                if (osagaia == null)
                    return NotFound();

                var platerakCount = session.Query<Platerak>()
                    .Count(p => p.Osagaiak.Any(o => o.Id == id));

                if (platerakCount > 0)
                    return BadRequest($"Ezin da osagaia ezabatu, {platerakCount} platan erabiltzen da");

                var eskaerakCount = session.Query<Eskaera>()
                    .Count(e => e.Osagaiak.Any(o => o.Id == id));

                if (eskaerakCount > 0)
                    return BadRequest($"Ezin da osagaia ezabatu, {eskaerakCount} eskaritan erabiltzen da");

                var hornitzaileakCount = session.Query<Hornitzailea>()
                    .Count(h => h.Osagaiak.Any(o => o.Id == id));

                if (hornitzaileakCount > 0)
                    return BadRequest($"Ezin da osagaia ezabatu, {hornitzaileakCount} hornitzailekin erlazionatuta dago");

                osagaia.Platerak.Clear();
                osagaia.Hornitzaileak.Clear();

                session.Update(osagaia);
                session.Delete(osagaia);

                transaction.Commit();
                return NoContent();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Osagai baten stock-a eguneratzen du.
    /// </summary>
    /// <param name="id">Osagaiaren ID-a.</param>
    /// <param name="update">Stock-aren aldaketa adierazten duen objektua.</param>
    /// <remarks>
    /// Ruta honek osagai baten stock kopurua handitu edo murrizten du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPatch("{id}/stock")]
    public ActionResult UpdateStock(int id, [FromBody] StockUpdateDto update)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var osagaia = session.Get<Osagaia>(id);
                if (osagaia == null)
                    return NotFound();

                if (update.Kopurua == 0)
                    return BadRequest("Kopurua ezin da 0 izan");

                osagaia.Stock += update.Kopurua;

                if (osagaia.Stock <= osagaia.GutxienekoStock)
                    osagaia.Eskatu = true;

                session.Update(osagaia);
                transaction.Commit();
                return NoContent();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Osagai baten Eskatu balioa aldatzen du.
    /// </summary>
    /// <param name="id">Osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek osagai baten Eskatu balioa true edo false bihurtzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPatch("{id}/eskatu")]
    public ActionResult ToggleEskatu(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var osagaia = session.Get<Osagaia>(id);
                if (osagaia == null)
                    return NotFound();

                osagaia.Eskatu = !osagaia.Eskatu;
                session.Update(osagaia);
                transaction.Commit();
                return NoContent();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Osagai jakin bat duten platerak eskuratzen ditu.
    /// </summary>
    /// <param name="id">Osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek osagai jakin bat duten plater guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Plateren zerrenda edo errore mezua.
    /// </returns>
    [HttpGet("{id}/platerak")]
    public ActionResult<IEnumerable<Platerak>> GetPlaterak(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var osagaia = session.Get<Osagaia>(id);
            if (osagaia == null)
                return NotFound();

            var platerakIds = session.Query<PlaterakOsagaia>()
                .Where(po => po.OsagaiakId == id)
                .Select(po => po.PlaterakId)
                .ToList();

            var platerak = session.Query<Platerak>()
                .Where(p => platerakIds.Contains(p.Id))
                .ToList();

            return Ok(platerak);
        }
    }
}

public class StockUpdateDto
{
    public int Kopurua { get; set; }
}

public class OsagaiaDto
{
    public int Id { get; set; }
    public string Izena { get; set; }
    public double AzkenPrezioa { get; set; }
    public int Stock { get; set; }
    public int GutxienekoStock { get; set; }
    public bool Eskatu { get; set; }
}
}
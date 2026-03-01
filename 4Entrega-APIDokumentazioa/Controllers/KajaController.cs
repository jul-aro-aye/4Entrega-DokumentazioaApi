using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class KajaController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public KajaController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Kaja guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden kaja guztiak itzultzen ditu,
    /// dataren arabera beheranzko ordenean.
    /// </remarks>
    /// <returns>
    /// Kaja objektuen zerrenda.
    /// </returns>
    [HttpGet]
    public ActionResult<IEnumerable<Kaja>> Get()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var kaja = session.Query<Kaja>().OrderByDescending(k => k.Data).ToList();
            return Ok(kaja);
        }
    }

    /// <summary>
    /// ID bidez kaja bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko kajaren ID-a.</param>
    /// <remarks>
    /// Ruta honek ID jakin baten arabera kaja bat bilatzen du.
    /// </remarks>
    /// <returns>
    /// Aurkitutako kaja edo NotFound errorea.
    /// </returns>
    [HttpGet("{id}")]
    public ActionResult<Kaja> Get(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var kaja = session.Get<Kaja>(id);
            if (kaja == null)
                return NotFound();
            return Ok(kaja);
        }
    }

    /// <summary>
    /// Data jakin bateko kaja eskuratzen du.
    /// </summary>
    /// <param name="data">Bilatu beharreko data.</param>
    /// <remarks>
    /// Ruta honek data jakin baterako kaja bilatzen du.
    /// Ez bada existitzen, NotFound errorea itzultzen du.
    /// </remarks>
    /// <returns>
    /// Aurkitutako kaja edo errore mezua.
    /// </returns>
    [HttpGet("data/{data}")]
    public ActionResult<Kaja> GetByData(DateTime data)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var kaja = session.Query<Kaja>()
                .FirstOrDefault(k => k.Data.Date == data.Date);

            if (kaja == null)
                return NotFound($"Ez dago kajarik {data:yyyy-MM-dd} datarako");
            return Ok(kaja);
        }
    }

    /// <summary>
    /// Gaurko kaja eskuratzen du edo existitzen ez bada sortzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek gaurko data duen kaja bilatzen du.
    /// Existitzen ez bada, automatikoki sortzen du.
    /// </remarks>
    /// <returns>
    /// Gaurko kaja.
    /// </returns>
    [HttpGet("gaur")]
    public ActionResult<Kaja> GetGaurkoKaja()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var kaja = session.Query<Kaja>()
                .FirstOrDefault(k => k.Data.Date == DateTime.Today);

            if (kaja == null)
            {
                var kajaBerria = new Kaja
                {
                    Data = DateTime.Today,
                    KajaHasiera = 0,
                    KajaBukaera = 0
                };

                using (var transaction = session.BeginTransaction())
                {
                    session.Save(kajaBerria);
                    transaction.Commit();
                    return Ok(kajaBerria);
                }
            }

            return Ok(kaja);
        }
    }

    /// <summary>
    /// Kaja berri bat sortzen du.
    /// </summary>
    /// <param name="kaja">Sortu beharreko kaja objektua.</param>
    /// <remarks>
    /// Ruta honek kaja berri bat gordetzen du,
    /// baldin eta data bereko beste kaja bat ez badago.
    /// </remarks>
    /// <returns>
    /// Sortutako kaja edo errore mezua.
    /// </returns>
    [HttpPost]
    public ActionResult<Kaja> Post([FromBody] Kaja kaja)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existing = session.Query<Kaja>()
                    .FirstOrDefault(k => k.Data.Date == kaja.Data.Date);

                if (existing != null)
                    return BadRequest($"Badago dagoeneko kaja bat {kaja.Data:yyyy-MM-dd} datarako");

                session.Save(kaja);
                transaction.Commit();
                return CreatedAtAction(nameof(Get), new { id = kaja.Id }, kaja);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Kaja bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko kajaren ID-a.</param>
    /// <param name="kaja">Eguneratzeko datuak dituen objektua.</param>
    /// <remarks>
    /// Ruta honek existitzen den kaja baten datuak eguneratzen ditu.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Kaja kaja)
    {
        if (id != kaja.Id)
            return BadRequest("ID-ak ez datoz bat");

        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existing = session.Get<Kaja>(id);
                if (existing == null)
                    return NotFound();

                existing.Data = kaja.Data;
                existing.KajaHasiera = kaja.KajaHasiera;
                existing.KajaBukaera = kaja.KajaBukaera;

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
    /// Kaja bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko kajaren ID-a.</param>
    /// <remarks>
    /// Ruta honek kaja bat ezabatzen du datu-basean.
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
                var kaja = session.Get<Kaja>(id);
                if (kaja == null)
                    return NotFound();

                session.Delete(kaja);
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
    /// Kaja bat ixteko bukaerako dirua ezartzen du.
    /// </summary>
    /// <param name="id">Itxi beharreko kajaren ID-a.</param>
    /// <param name="bukaerakoDirua">Kaja ixtean dagoen diru kopurua.</param>
    /// <remarks>
    /// Ruta honek kaja baten KajaBukaera balioa eguneratzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPatch("{id}/itxi")]
    public ActionResult ItxiKaja(int id, [FromBody] double bukaerakoDirua)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var kaja = session.Get<Kaja>(id);
                if (kaja == null)
                    return NotFound();

                kaja.KajaBukaera = bukaerakoDirua;
                session.Update(kaja);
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
    /// Kaja baten irabaziak kalkulatzen ditu.
    /// </summary>
    /// <param name="id">Kalkulatu beharreko kajaren ID-a.</param>
    /// <remarks>
    /// Ruta honek KajaBukaera eta KajaHasiera arteko diferentzia kalkulatzen du.
    /// </remarks>
    /// <returns>
    /// Kalkulatutako irabazi kopurua.
    /// </returns>
    [HttpGet("{id}/irabaziak")]
    public ActionResult<double> KalkulatuIrabaziak(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var kaja = session.Get<Kaja>(id);
            if (kaja == null)
                return NotFound();

            var irabaziak = kaja.KajaBukaera - kaja.KajaHasiera;
            return Ok(irabaziak);
        }
    }
}
}
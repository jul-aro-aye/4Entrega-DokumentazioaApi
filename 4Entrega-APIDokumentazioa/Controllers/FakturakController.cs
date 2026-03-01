using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using API.DTO;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class FakturakController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public FakturakController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Faktura guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden faktura guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Faktura objektuen zerrenda.
    /// </returns>
    [HttpGet]
    public ActionResult<IEnumerable<Faktura>> Get()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var fakturak = session.Query<Faktura>().ToList();
            return Ok(fakturak);
        }
    }

    /// <summary>
    /// Faktura guztien oinarrizko informazioa eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek FakturaDto formatuan fakturen zerrenda itzultzen du.
    /// </remarks>
    /// <returns>
    /// FakturaDto objektuen zerrenda.
    /// </returns>
    [HttpGet("items")]
    public ActionResult<IEnumerable<FakturaDto>> GetItems()
    {
        using var session = _sessionFactory.OpenSession();

        var fakturak = session.Query<Faktura>()
            .Fetch(f => f.Erreserba)
            .Select(MapToDto)
            .ToList();

        return Ok(fakturak);
    }

    /// <summary>
    /// ID bidez faktura bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko fakturaren ID-a.</param>
    /// <remarks>
    /// Ruta honek ID bidez faktura bat bilatzen du.
    /// </remarks>
    /// <returns>
    /// Faktura edo NotFound errorea.
    /// </returns>
    [HttpGet("{id}")]
    public ActionResult<Faktura> Get(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var faktura = session.Get<Faktura>(id);
            if (faktura == null)
                return NotFound();
            return Ok(faktura);
        }
    }

    /// <summary>
    /// ID bidez faktura baten DTOa eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko fakturaren ID-a.</param>
    /// <remarks>
    /// Ruta honek faktura baten informazio laburtua itzultzen du.
    /// </remarks>
    /// <returns>
    /// FakturaDto objektua edo NotFound.
    /// </returns>
    [HttpGet("{id}/item")]
    public ActionResult<FakturaDto> GetItem(int id)
    {
        using var session = _sessionFactory.OpenSession();

        var faktura = session.Query<Faktura>()
            .Fetch(f => f.Erreserba)
            .FirstOrDefault(f => f.Id == id);

        if (faktura == null)
            return NotFound();

        return Ok(MapToDto(faktura));
    }

    /// <summary>
    /// Erreserba baten faktura aktiboa eskuratzen du.
    /// </summary>
    /// <param name="erreserbaId">Erreserbaren ID-a.</param>
    /// <remarks>
    /// Ruta honek egoera false duen faktura bilatzen du erreserba jakin baterako.
    /// </remarks>
    /// <returns>
    /// Faktura edo NotFound errorea.
    /// </returns>
    [HttpGet("erreserba/{erreserbaId}")]
    public ActionResult<Faktura> GetByErreserba(int erreserbaId)
    {
        using var session = _sessionFactory.OpenSession();

        var faktura = session.Query<Faktura>()
            .FirstOrDefault(f => f.Erreserba.Id == erreserbaId && !f.Egoera);

        if (faktura == null)
            return NotFound();

        return Ok(faktura);
    }

    /// <summary>
    /// Erreserba baten faktura aktiboaren DTOa eskuratzen du.
    /// </summary>
    /// <param name="erreserbaId">Erreserbaren ID-a.</param>
    /// <remarks>
    /// Ruta honek faktura aktiboaren informazio laburtua itzultzen du.
    /// </remarks>
    /// <returns>
    /// FakturaDto edo NotFound errorea.
    /// </returns>
    [HttpGet("erreserba/{erreserbaId}/item")]
    public ActionResult<FakturaDto> GetItemByErreserba(int erreserbaId)
    {
        using var session = _sessionFactory.OpenSession();

        var faktura = session.Query<Faktura>()
            .Fetch(f => f.Erreserba)
            .FirstOrDefault(f => f.Erreserba.Id == erreserbaId && !f.Egoera);

        if (faktura == null)
            return NotFound();

        return Ok(MapToDto(faktura));
    }

    /// <summary>
    /// Erreserba batetik faktura bat sortzen du.
    /// </summary>
    /// <param name="dto">Erreserbaren ID-a duen objektua.</param>
    /// <remarks>
    /// Ruta honek faktura berri bat sortzen du edo existitzen bada aktiboa berreskuratzen du.
    /// </remarks>
    /// <returns>
    /// Sortutako edo existitzen zen FakturaDto.
    /// </returns>
    [HttpPost("sortu-erreserbatik")]
    public ActionResult<FakturaDto> SortuFakturaErreserbatik([FromBody] SortuFakturaDto dto)
    {
        using var session = _sessionFactory.OpenSession();
        using var tx = session.BeginTransaction();

        try
        {
            var erreserba = session.Get<Erreserba>(dto.ErreserbaId);
            if (erreserba == null)
                return BadRequest("Erreserba ez da existitzen");

            var existing = session.Query<Faktura>()
                .FirstOrDefault(f => f.Erreserba.Id == dto.ErreserbaId && !f.Egoera);

            var faktura = existing ?? new Faktura
            {
                Erreserba = erreserba,
                Totala = 0,
                Egoera = false
            };

            if (existing == null)
                session.Save(faktura);

            tx.Commit();

            return Ok(new FakturaDto
            {
                Id = faktura.Id,
                Totala = faktura.Totala,
                Egoera = faktura.Egoera,
                ErreserbaId = erreserba.Id
            });
        }
        catch (Exception ex)
        {
            tx.Rollback();
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Faktura bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko fakturaren ID-a.</param>
    /// <param name="faktura">Eguneratzeko datuak dituen faktura objektua.</param>
    /// <remarks>
    /// Ruta honek faktura baten datuak eguneratzen ditu.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Faktura faktura)
    {
        if (id != faktura.Id)
            return BadRequest("ID-ak ez datoz bat");

        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existing = session.Get<Faktura>(id);
                if (existing == null)
                    return NotFound();

                existing.Totala = faktura.Totala;
                existing.Egoera = faktura.Egoera;
                existing.FakturaPdf = faktura.FakturaPdf;
                existing.Erreserba.Id = faktura.Erreserba.Id;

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
    /// Faktura bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko fakturaren ID-a.</param>
    /// <remarks>
    /// Ruta honek faktura ezabatzen du baldin eta komandaririk ez badu.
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
                var faktura = session.Get<Faktura>(id);
                if (faktura == null)
                    return NotFound();

                var komandakCount = session.Query<Komanda>()
                    .Count(k => k.Faktura.Id == id);

                if (komandakCount > 0)
                    return BadRequest($"Ezin da faktura ezabatu, {komandakCount} komanda dauzka");

                session.Delete(faktura);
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
    /// Faktura ordaindutzat markatzen du.
    /// </summary>
    /// <param name="id">Ordaindu beharreko fakturaren ID-a.</param>
    /// <remarks>
    /// Ruta honek fakturaren egoera true bihurtzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPatch("{id}/ordaindu")]
    public ActionResult MarkAsPaid(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var faktura = session.Get<Faktura>(id);
                if (faktura == null)
                    return NotFound();

                faktura.Egoera = true;
                session.Update(faktura);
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
    /// Faktura baten totala kalkulatzen du.
    /// </summary>
    /// <param name="id">Fakturaren ID-a.</param>
    /// <remarks>
    /// Ruta honek faktura bati lotutako komanden guztizko zenbatekoa kalkulatzen du.
    /// </remarks>
    /// <returns>
    /// Fakturaren totala edo NotFound errorea.
    /// </returns>
    [HttpGet("{id}/totala-kalkulatu")]
    public ActionResult<double> KalkulatuTotala(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var faktura = session.Get<Faktura>(id);
            if (faktura == null)
                return NotFound();

            var totala = session.Query<Komanda>()
                .Where(k => k.Faktura.Id == id)
                .Sum(k => k.Totala);

            return Ok(totala);
        }
    }

    public class SortuFakturaDto
    {
        public int ErreserbaId { get; set; }
    }
}
}
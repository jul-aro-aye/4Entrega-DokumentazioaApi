using Microsoft.AspNetCore.Mvc;
using NHibernate;
using NHibernate.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using API.DTO;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class KomandakController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public KomandakController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Komanda guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden komanda guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Komanden zerrenda.
    /// </returns>
    [HttpGet]
    public ActionResult<IEnumerable<Komanda>> Get()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var komandak = session.Query<Komanda>().ToList();
            return Ok(komandak);
        }
    }

    /// <summary>
    /// ID bidez komanda bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko komanda ID-a.</param>
    /// <remarks>
    /// Ruta honek ID jakin baten arabera komanda bat bilatzen du.
    /// </remarks>
    /// <returns>
    /// Aurkitutako komanda edo NotFound errorea.
    /// </returns>
    [HttpGet("{id}")]
    public ActionResult<Komanda> Get(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var komanda = session.Get<Komanda>(id);
            if (komanda == null)
                return NotFound();
            return Ok(komanda);
        }
    }

    /// <summary>
    /// Faktura jakin bati lotutako komandak eskuratzen ditu.
    /// </summary>
    /// <param name="fakturaId">Fakturaren ID-a.</param>
    /// <remarks>
    /// Ruta honek faktura baten ID-aren arabera komanda guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Faktura horri dagozkion komanden zerrenda.
    /// </returns>
    [HttpGet("faktura/{fakturaId}")]
    public ActionResult<IEnumerable<Komanda>> GetByFaktura(int fakturaId)
    {
        using var session = _sessionFactory.OpenSession();

        var komandak = session.Query<Komanda>()
            .Where(k => k.Faktura.Id == fakturaId)
            .ToList();

        return Ok(komandak);
    }

    /// <summary>
    /// Faktura bateko item guztiak DTO formatuan eskuratzen ditu.
    /// </summary>
    /// <param name="fakturaId">Fakturaren ID-a.</param>
    /// <remarks>
    /// Ruta honek faktura jakin bati lotutako komandak itzultzen ditu,
    /// erlazioak kargatuta eta DTO formatura mapatuta.
    /// </remarks>
    /// <returns>
    /// KomandaDto objektuen zerrenda.
    /// </returns>
    [HttpGet("faktura/{fakturaId}/items")]
    public ActionResult<IEnumerable<KomandaDto>> GetItemsByFaktura(int fakturaId)
    {
        using var session = _sessionFactory.OpenSession();

        var komandak = session.Query<Komanda>()
            .Fetch(k => k.Platerak)
            .Fetch(k => k.Faktura)
            .Where(k => k.Faktura.Id == fakturaId)
            .Select(MapToDto)
            .ToList();

        return Ok(komandak);
    }

    /// <summary>
    /// Komanda berri bat sortzen du.
    /// </summary>
    /// <param name="dto">Sortu beharreko komanda datuak.</param>
    /// <remarks>
    /// Ruta honek komanda berri bat sortzen du, stock-a eguneratzen du
    /// eta fakturaren totala kalkulatzen du.
    /// </remarks>
    /// <returns>
    /// Ok edo errore mezua.
    /// </returns>
    [HttpPost]
    public IActionResult SortuKomanda([FromBody] KomandaSortuDto dto)
    {
        using var session = _sessionFactory.OpenSession();
        using var tx = session.BeginTransaction();

        var platera = session.Get<Platerak>(dto.PlaterakId);
        if (platera == null)
            return BadRequest("Platera ez da existitzen");

        var faktura = session.Get<Faktura>(dto.FakturakId);
        if (faktura == null)
            return BadRequest("Faktura ez da existitzen");

        if (platera.Stock < dto.Kopurua)
            return BadRequest("Ez dago stock nahikorik");

        var komanda = new Komanda
        {
            Platerak = platera,
            Faktura = faktura,
            Kopurua = dto.Kopurua,
            Totala = dto.Kopurua * platera.Prezioa,
            Egoera = false
        };

        session.Save(komanda);

        platera.Stock -= dto.Kopurua;
        session.Update(platera);

        faktura.Totala += komanda.Totala;
        session.Update(faktura);

        tx.Commit();
        return Ok();
    }

    /// <summary>
    /// Komanda bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko komanda ID-a.</param>
    /// <param name="komanda">Eguneratzeko komanda objektua.</param>
    /// <remarks>
    /// Ruta honek komanda baten datuak eta stock aldaketak eguneratzen ditu.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Komanda komanda)
    {
        if (id != komanda.Id)
            return BadRequest("ID-ak ez datoz bat");

        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existing = session.Get<Komanda>(id);
                if (existing == null)
                    return NotFound();

                existing.Platerak = komanda.Platerak;
                existing.Faktura = komanda.Faktura;
                existing.Kopurua = komanda.Kopurua;
                existing.Totala = komanda.Totala;
                existing.Oharrak = komanda.Oharrak;
                existing.Egoera = komanda.Egoera;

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
    /// Komanda bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko komanda ID-a.</param>
    /// <remarks>
    /// Ruta honek komanda ezabatzen du eta stock-a leheneratzen du.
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
                var komanda = session.Get<Komanda>(id);
                if (komanda == null)
                    return NotFound();

                session.Delete(komanda);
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
    /// Komanda baten egoera eguneratzen du.
    /// </summary>
    /// <param name="id">Komandaren ID-a.</param>
    /// <param name="egoera">Egoera berria (true/false).</param>
    /// <remarks>
    /// Ruta honek komanda baten Egoera eremua eguneratzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPatch("{id}/egoera")]
    public ActionResult UpdateEgoera(int id, [FromBody] bool egoera)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var komanda = session.Get<Komanda>(id);
                if (komanda == null)
                    return NotFound();

                komanda.Egoera = egoera;
                session.Update(komanda);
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
    /// Komanda baten oharrak eguneratzen ditu.
    /// </summary>
    /// <param name="id">Komandaren ID-a.</param>
    /// <param name="update">Oharrak dituen objektua.</param>
    /// <remarks>
    /// Ruta honek komanda baten Oharrak eremua eguneratzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPut("{id}/oharrak")]
    public ActionResult UpdateOharrak(int id, [FromBody] OharrakUpdateDto update)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var komanda = session.Get<Komanda>(id);
                if (komanda == null)
                    return NotFound();

                komanda.Oharrak = update?.Oharrak;
                session.Update(komanda);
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
}
}
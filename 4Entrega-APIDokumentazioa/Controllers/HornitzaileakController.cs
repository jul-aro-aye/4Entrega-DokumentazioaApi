using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HornitzaileakController : ControllerBase
    {
        private readonly ISessionFactory _sessionFactory;

    public HornitzaileakController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Hornitzaile guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden hornitzaile guztien informazio laburtua itzultzen du.
    /// </remarks>
    /// <returns>
    /// HornitzaileDto objektuen zerrenda.
    /// </returns>
    [HttpGet]
    public ActionResult<IEnumerable<HornitzaileDto>> Get()
    {
        using var session = _sessionFactory.OpenSession();

        var hornitzaileak = session.Query<Hornitzailea>()
            .Select(h => new HornitzaileDto
            {
                Id = h.Id,
                Izena = h.Izena,
                Cif = h.Cif,
                Helbidea = h.Helbidea,
                Sektorea = h.Sektorea,
                Telefonoa = h.Telefonoa,
                Email = h.Email
            })
            .ToList();

        return Ok(hornitzaileak);
    }

    /// <summary>
    /// ID bidez hornitzaile bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko hornitzailearen ID-a.</param>
    /// <remarks>
    /// Ruta honek hornitzaile bat bilatzen du bere ID-aren arabera.
    /// </remarks>
    /// <returns>
    /// Hornitzailea edo NotFound errorea.
    /// </returns>
    [HttpGet("{id}")]
    public ActionResult<Hornitzailea> Get(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var hornitzailea = session.Get<Hornitzailea>(id);
            if (hornitzailea == null)
                return NotFound($"Hornitzailea ez da existitzen ID: {id}");
            return Ok(hornitzailea);
        }
    }

    /// <summary>
    /// Izena edo sektorearen arabera hornitzaileak bilatzen ditu.
    /// </summary>
    /// <param name="izena">Bilaketarako testua.</param>
    /// <remarks>
    /// Ruta honek izena edo sektorea parametroan oinarrituta hornitzaileak filtratzen ditu.
    /// </remarks>
    /// <returns>
    /// Hornitzaileen zerrenda.
    /// </returns>
    [HttpGet("search/{izena}")]
    public ActionResult<IEnumerable<Hornitzailea>> Search(string izena)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var hornitzaileak = session.Query<Hornitzailea>()
                .Where(h => h.Izena.Contains(izena) || h.Sektorea.Contains(izena))
                .ToList();
            return Ok(hornitzaileak);
        }
    }

    /// <summary>
    /// Hornitzaile berria sortzen du.
    /// </summary>
    /// <param name="hornitzailea">Sortu beharreko hornitzailearen datuak.</param>
    /// <remarks>
    /// Ruta honek hornitzaile berri bat sortzen du, baldin eta CIF errepikatua ez bada.
    /// </remarks>
    /// <returns>
    /// Sortutako hornitzailea edo errore mezua.
    /// </returns>
    [HttpPost]
    public ActionResult<Hornitzailea> Post([FromBody] Hornitzailea hornitzailea)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existingCif = session.Query<Hornitzailea>()
                    .FirstOrDefault(h => h.Cif == hornitzailea.Cif);

                if (existingCif != null)
                    return BadRequest($"CIF {hornitzailea.Cif} dagoeneko erregistratuta dago");

                session.Save(hornitzailea);
                transaction.Commit();
                return CreatedAtAction(nameof(Get), new { id = hornitzailea.Id }, hornitzailea);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Hornitzaile bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko hornitzailearen ID-a.</param>
    /// <param name="hornitzailea">Eguneratzeko datuak dituen objektua.</param>
    /// <remarks>
    /// Ruta honek hornitzaile baten informazioa eguneratzen du eta CIF-a errepikatua ez dela egiaztatzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Hornitzailea hornitzailea)
    {
        if (id != hornitzailea.Id)
            return BadRequest("ID-ak ez datoz bat");

        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existing = session.Get<Hornitzailea>(id);
                if (existing == null)
                    return NotFound($"Hornitzailea ez da existitzen ID: {id}");

                if (existing.Cif != hornitzailea.Cif)
                {
                    var existingCif = session.Query<Hornitzailea>()
                        .FirstOrDefault(h => h.Cif == hornitzailea.Cif && h.Id != id);

                    if (existingCif != null)
                        return BadRequest($"CIF {hornitzailea.Cif} beste hornitzaile batena da");
                }

                existing.Cif = hornitzailea.Cif;
                existing.Helbidea = hornitzailea.Helbidea;
                existing.Izena = hornitzailea.Izena;
                existing.Sektorea = hornitzailea.Sektorea;
                existing.Telefonoa = hornitzailea.Telefonoa;
                existing.Email = hornitzailea.Email;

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
    /// Hornitzaile bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko hornitzailearen ID-a.</param>
    /// <remarks>
    /// Ruta honek hornitzailea ezabatzen du baldin eta osagaiekin erlazionatuta ez badago.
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
                var hornitzailea = session.Get<Hornitzailea>(id);
                if (hornitzailea == null)
                    return NotFound($"Hornitzailea ez da existitzen ID: {id}");

                var osagaiakCount = session.Query<OsagaiaHornitzailea>()
                    .Count(oh => oh.Hornitzailea.Id == id);

                if (osagaiakCount > 0)
                    return BadRequest($"Ezin da hornitzailea ezabatu, {osagaiakCount} osagairekin dago erlazionatuta");

                session.Delete(hornitzailea);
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

    ///// <summary>
    ///// Hornitzaile baten osagai guztiak eskuratzen ditu.
    ///// </summary>
    ///// <param name="id">Hornitzailearen ID-a.</param>
    ///// <remarks>
    ///// Ruta honek hornitzaile jakin bati lotutako osagai guztiak itzultzen ditu.
    ///// </remarks>
    ///// <returns>
    ///// OsagaiaHornitzaileDto objektuen zerrenda.
    ///// </returns>
    //[HttpGet("{id}/osagaiak")]
    //public ActionResult<IEnumerable<OsagaiaHornitzaileDto>> GetOsagaiak(int id)
    //{
    //    using var session = _sessionFactory.OpenSession();

    //    var hornitzailea = session.Get<Hornitzailea>(id);
    //    if (hornitzailea == null)
    //        return NotFound($"Hornitzailea ez da existitzen ID: {id}");

    //    var osagaiak = session.Query<OsagaiaHornitzailea>()
    //        .Where(oh => oh.Hornitzailea.Id == id)
    //        .Select(oh => new OsagaiaHornitzaileDto
    //        {
    //            Id = oh.Osagaia.Id,
    //            Izena = oh.Osagaia.Izena,
    //            AzkenPrezioa = oh.Osagaia.AzkenPrezioa,
    //            Stock = oh.Osagaia.Stock,
    //            GutxienekoStock = oh.Osagaia.GutxienekoStock,
    //            Eskatu = oh.Osagaia.Eskatu
    //        })
    //        .ToList();

    //    return Ok(osagaiak);
    //}

    /// <summary>
    /// Hornitzaile bati osagai bat gehitzen dio.
    /// </summary>
    /// <param name="id">Hornitzailearen ID-a.</param>
    /// <param name="osagaiaId">Gehitu beharreko osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek hornitzaile baten eta osagai baten arteko erlazioa sortzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPost("{id}/osagaiak/{osagaiaId}")]
    public ActionResult AddOsagaia(int id, int osagaiaId)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var hornitzailea = session.Get<Hornitzailea>(id);
                var osagaia = session.Get<Osagaia>(osagaiaId);

                if (hornitzailea == null)
                    return NotFound($"Hornitzailea ez da existitzen ID: {id}");

                if (osagaia == null)
                    return NotFound($"Osagaia ez da existitzen ID: {osagaiaId}");

                var exists = session.Query<OsagaiaHornitzailea>()
                    .Any(oh => oh.Hornitzailea.Id == id && oh.Osagaia.Id == osagaiaId);

                if (exists)
                    return BadRequest("Osagaia dagoeneko hornitzaile honetan dago");

                var rel = new OsagaiaHornitzailea
                {
                    Hornitzailea = hornitzailea,
                    Osagaia = osagaia
                };

                session.Save(rel);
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
    /// Hornitzaile bati osagai bat kentzen dio.
    /// </summary>
    /// <param name="id">Hornitzailearen ID-a.</param>
    /// <param name="osagaiaId">Kendu beharreko osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek hornitzaile baten eta osagai baten arteko erlazioa ezabatzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpDelete("{id}/osagaiak/{osagaiaId}")]
    public ActionResult RemoveOsagaia(int id, int osagaiaId)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var rel = session.Query<OsagaiaHornitzailea>()
                    .FirstOrDefault(oh => oh.Hornitzailea.Id == id && oh.Osagaia.Id == osagaiaId);

                if (rel == null)
                    return NotFound("Erlazioa ez da existitzen");

                session.Delete(rel);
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

public class HornitzaileDto
    {
        public int Id { get; set; }
        public string Izena { get; set; }
        public string Cif { get; set; }
        public string Helbidea { get; set; }
        public string Sektorea { get; set; }
        public string Telefonoa { get; set; }
        public string Email { get; set; }
    }
}
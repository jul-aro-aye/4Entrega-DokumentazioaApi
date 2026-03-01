using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class OsagaiaHornitzaileaController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public OsagaiaHornitzaileaController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Osagaia-Hornitzailea erlazio guztiak eskuratzen ditu.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-baseko OsagaiaHornitzailea erlazio guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// OsagaiaHornitzailea objektuen zerrenda.
    /// </returns>
    [HttpGet]
    public ActionResult<IEnumerable<OsagaiaHornitzailea>> Get()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var relations = session.Query<OsagaiaHornitzailea>().ToList();
            return Ok(relations);
        }
    }

    /// <summary>
    /// Osagai baten erlazioak eskuratzen ditu.
    /// </summary>
    /// <param name="osagaiaId">Osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek osagai zehatz baten erlazioak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// OsagaiaHornitzailea objektuen zerrenda.
    /// </returns>
    [HttpGet("osagaia/{osagaiaId}")]
    public ActionResult<IEnumerable<OsagaiaHornitzailea>> GetByOsagaia(int osagaiaId)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var relations = session.Query<OsagaiaHornitzailea>()
                .Where(oh => oh.Osagaia.Id == osagaiaId)
                .ToList();
            return Ok(relations);
        }
    }

    /// <summary>
    /// Hornitzaile baten erlazioak eskuratzen ditu.
    /// </summary>
    /// <param name="hornitzaileaId">Hornitzailearen ID-a.</param>
    /// <remarks>
    /// Ruta honek hornitzaile zehatz baten erlazioak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// OsagaiaHornitzailea objektuen zerrenda.
    /// </returns>
    [HttpGet("hornitzailea/{hornitzaileaId}")]
    public ActionResult<IEnumerable<OsagaiaHornitzailea>> GetByHornitzailea(int hornitzaileaId)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var relations = session.Query<OsagaiaHornitzailea>()
                .Where(oh => oh.Hornitzailea.Id == hornitzaileaId)
                .ToList();
            return Ok(relations);
        }
    }

    /// <summary>
    /// Osagaia-Hornitzailea erlazio berria sortzen du.
    /// </summary>
    /// <param name="dto">Sortu beharreko erlazioaren datuak dituen DTO objektua.</param>
    /// <remarks>
    /// Ruta honek osagaia eta hornitzaile baten arteko erlazio berria sortzen du datu-basean.
    /// </remarks>
    /// <returns>
    /// Sortutako OsagaiaHornitzailea objektua edo errore mezua.
    /// </returns>
    [HttpPost]
    public ActionResult<OsagaiaHornitzailea> Post([FromBody] OsagaiaHornitzaileaDto dto)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var osagaia = session.Get<Osagaia>(dto.OsagaiaId);
                var hornitzailea = session.Get<Hornitzailea>(dto.HornitzaileaId);

                if (osagaia == null || hornitzailea == null)
                    return BadRequest("Osagaia edo hornitzailea ez da existitzen");

                var existing = session.Query<OsagaiaHornitzailea>()
                    .FirstOrDefault(oh => oh.Osagaia.Id == dto.OsagaiaId &&
                                         oh.Hornitzailea.Id == dto.HornitzaileaId);

                if (existing != null)
                    return BadRequest("Erlazioa dagoeneko existitzen da");

                var relation = new OsagaiaHornitzailea
                {
                    Osagaia = osagaia,
                    Hornitzailea = hornitzailea
                };

                session.Save(relation);
                transaction.Commit();
                return Ok(relation);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Osagaia-Hornitzailea erlazioa ezabatzen du ID bidez.
    /// </summary>
    /// <param name="id">Ezabatu beharreko erlazioaren ID-a.</param>
    /// <remarks>
    /// Ruta honek ID bidez OsagaiaHornitzailea erlazioa ezabatzen du datu-basean.
    /// </remarks>
    /// <returns>
    /// Ezabatutako mezua edo errore mezua.
    /// </returns>
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var relation = session.Get<OsagaiaHornitzailea>(id);
                if (relation == null)
                    return NotFound();

                session.Delete(relation);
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
    /// Osagaia eta hornitzailearen arabera erlazioa ezabatzen du.
    /// </summary>
    /// <param name="osagaiaId">Osagaiaren ID-a.</param>
    /// <param name="hornitzaileaId">Hornitzailearen ID-a.</param>
    /// <remarks>
    /// Ruta honek osagai eta hornitzaile zehatz baten arteko erlazioa ezabatzen du.
    /// </remarks>
    /// <returns>
    /// Ezabatutako mezua edo errore mezua.
    /// </returns>
    [HttpDelete("osagaia/{osagaiaId}/hornitzailea/{hornitzaileaId}")]
    public ActionResult DeleteByOsagaiaAndHornitzailea(int osagaiaId, int hornitzaileaId)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var relation = session.Query<OsagaiaHornitzailea>()
                    .FirstOrDefault(oh => oh.Osagaia.Id == osagaiaId &&
                                         oh.Hornitzailea.Id == hornitzaileaId);

                if (relation == null)
                    return NotFound();

                session.Delete(relation);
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
    /// Osagai baten hornitzaileak eskuratzen ditu.
    /// </summary>
    /// <param name="osagaiaId">Osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek osagai zehatz baten hornitzaileak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Hornitzaile objektuen zerrenda.
    /// </returns>
    [HttpGet("{osagaiaId}/hornitzaileak")]
    public ActionResult<IEnumerable<Hornitzailea>> GetHornitzaileakByOsagaia(int osagaiaId)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var osagaia = session.Get<Osagaia>(osagaiaId);
            if (osagaia == null)
                return NotFound();

            return Ok(osagaia.Hornitzaileak);
        }
    }

    /// <summary>
    /// Hornitzaile baten osagaiak eskuratzen ditu.
    /// </summary>
    /// <param name="hornitzaileaId">Hornitzailearen ID-a.</param>
    /// <remarks>
    /// Ruta honek hornitzaile zehatz baten osagaiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Osagaia objektuen zerrenda.
    /// </returns>
    [HttpGet("hornitzailea/{hornitzaileaId}/osagaiak")]
    public ActionResult<IEnumerable<Osagaia>> GetOsagaiakByHornitzailea(int hornitzaileaId)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var hornitzailea = session.Get<Hornitzailea>(hornitzaileaId);
            if (hornitzailea == null)
                return NotFound();

            return Ok(hornitzailea.Osagaiak);
        }
    }
}

public class OsagaiaHornitzaileaDto
{
    public int OsagaiaId { get; set; }
    public int HornitzaileaId { get; set; }
}
}
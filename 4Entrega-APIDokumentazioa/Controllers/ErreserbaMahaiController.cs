using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class ErreserbaMahaiakController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public ErreserbaMahaiakController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Erreserba bati lotutako mahai ID guztiak eskuratzen ditu.
    /// </summary>
    /// <param name="erreserbaId">Erreserbaren ID-a.</param>
    /// <remarks>
    /// Ruta honek erreserba jakin bati esleitutako mahai guztien ID-ak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Mahai ID-en zerrenda.
    /// </returns>
    [HttpGet("erreserba/{erreserbaId}")]
    public ActionResult<List<int>> GetMahaiakByErreserba(int erreserbaId)
    {
        using var session = _sessionFactory.OpenSession();

        var mahaiIds = session.Query<ErreserbaMahai>()
            .Where(em => em.Erreserba.Id == erreserbaId)
            .Select(em => em.Mahai.Id)
            .ToList();

        return Ok(mahaiIds);
    }

    /// <summary>
    /// Erreserba eta mahai baten arteko erlazioa sortzen du.
    /// </summary>
    /// <param name="dto">ErreserbaMahai erlazioaren datuak.</param>
    /// <remarks>
    /// Ruta honek erreserba bati mahai bat esleitzen dio.
    /// </remarks>
    /// <returns>
    /// Ok edo errore mezua.
    /// </returns>
    [HttpPost]
    public IActionResult Post([FromBody] ErreserbaMahai dto)
    {
        using var session = _sessionFactory.OpenSession();
        using var tx = session.BeginTransaction();

        try
        {
            var erreserba = session.Get<Erreserba>(dto.ErreserbakId);
            var mahai = session.Get<Mahai>(dto.MahaiakId);

            if (erreserba == null || mahai == null)
                return BadRequest("Erreserba edo Mahai ez da existitzen");

            var erreserbaMahai = new ErreserbaMahai
            {
                Erreserba = erreserba,
                Mahai = mahai
            };

            session.Save(erreserbaMahai);
            tx.Commit();

            return Ok();
        }
        catch (Exception ex)
        {
            tx.Rollback();
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Erreserba bati lotutako mahai guztiak ezabatzen ditu.
    /// </summary>
    /// <param name="erreserbaId">Erreserbaren ID-a.</param>
    /// <remarks>
    /// Ruta honek erreserba jakin baten eta bere mahaien arteko erlazio guztiak ezabatzen ditu.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpDelete("erreserba/{erreserbaId}")]
    public IActionResult DeleteByErreserba(int erreserbaId)
    {
        using var session = _sessionFactory.OpenSession();
        using var tx = session.BeginTransaction();

        try
        {
            var erlazioak = session.Query<ErreserbaMahai>()
                .Where(em => em.Erreserba.Id == erreserbaId)
                .ToList();

            foreach (var r in erlazioak)
                session.Delete(r);

            tx.Commit();
            return NoContent();
        }
        catch (Exception ex)
        {
            tx.Rollback();
            return StatusCode(500, ex.Message);
        }
    }
}
}
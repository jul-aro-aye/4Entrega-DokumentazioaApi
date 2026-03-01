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
public class ErreserbakController : ControllerBase
{
        private readonly ISessionFactory _sessionFactory;

        public ErreserbakController(ISessionFactory sessionFactory)
        {
            _sessionFactory = sessionFactory;
        }
    /// ErreserbaDto objektuen zerrenda.
    /// </returns>
    [HttpGet]
    public ActionResult<IEnumerable<ErreserbaDto>> Get()
    {
        using var session = _sessionFactory.OpenSession();

        var erreserbak = session.Query<Erreserba>()
            .Select(e => new ErreserbaDto
            {
                Id = e.Id,
                Izena = e.Izena,
                Telefonoa = e.Telefonoa,
                PertsonaKopurua = e.PertsonaKopurua,
                Data = e.Data,
                Txanda = e.Txanda
            })
            .ToList();

        return Ok(erreserbak);
    }

    /// <summary>
    /// ID bidez erreserba eskuratzen du.
    /// </summary>
    /// <param name="id">Erreserbaren ID-a.</param>
    /// <remarks>
    /// Ruta honek ID bidez erreserba bilatzen du.
    /// </remarks>
    /// <returns>
    /// Aurkitutako erreserba edo errore mezua.
    /// </returns>
    [HttpGet("{id}")]
    public ActionResult<Erreserba> Get(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var erreserba = session.Get<Erreserba>(id);
            if (erreserba == null)
                return NotFound();
            return Ok(erreserba);
        }
    }

    /// <summary>
    /// Data jakin bateko erreserbak eskuratzen ditu.
    /// </summary>
    /// <param name="data">Bilatu beharreko data.</param>
    /// <remarks>
    /// Ruta honek data jakin batean egindako erreserbak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Data horretako erreserben zerrenda.
    /// </returns>
    [HttpGet("data/{data}")]
    public ActionResult<IEnumerable<Erreserba>> GetByData(DateTime data)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var erreserbak = session.Query<Erreserba>()
                .Where(e => e.Data.Date == data.Date)
                .ToList();
            return Ok(erreserbak);
        }
    }

    /// <summary>
    /// Gaurko erreserbak eskuratzen ditu.
    /// </summary>
    /// <remarks>
    /// Ruta honek gaurko erreserbak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Gaurko erreserben zerrenda.
    /// </returns>
    [HttpGet("gaur")]
    public ActionResult<IEnumerable<Erreserba>> GetGaurkoak()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var erreserbak = session.Query<Erreserba>()
                .Where(e => e.Data.Date == DateTime.Today)
                .ToList();
            return Ok(erreserbak);
        }
    }

    /// <summary>
    /// Erreserba berria sortzen du.
    /// </summary>
    /// <param name="erreserba">Sortu beharreko erreserba objektua.</param>
    /// <remarks>
    /// Ruta honek erreserba berria sortzen du datu-basean.
    /// </remarks>
    /// <returns>
    /// Sortutako erreserba edo errore mezua.
    /// </returns>
    [HttpPost]
    public ActionResult<Erreserba> Post([FromBody] Erreserba erreserba)
    {
        using var session = _sessionFactory.OpenSession();
        using var transaction = session.BeginTransaction();

        try
        {
            if (erreserba.Mahaiak == null)
                erreserba.Mahaiak = new List<Mahai>();

            session.Save(erreserba);
            transaction.Commit();

            return Ok(erreserba);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            return StatusCode(500, ex.Message);
        }
    }

    /// <summary>
    /// Erreserba eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko erreserbaren ID-a.</param>
    /// <param name="erreserba">Eguneratzeko datuak dituen erreserba objektua.</param>
    /// <remarks>
    /// Ruta honek erreserba eguneratzen du datu-basean.
    /// </remarks>
    /// <returns>
    /// Eguneratutako erreserba edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Erreserba erreserba)
    {
        if (id != erreserba.Id)
            return BadRequest("ID-ak ez datoz bat");

        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existing = session.Get<Erreserba>(id);
                if (existing == null)
                    return NotFound();

                existing.Izena = erreserba.Izena;
                existing.Telefonoa = erreserba.Telefonoa;
                existing.Txanda = erreserba.Txanda;
                existing.PertsonaKopurua = erreserba.PertsonaKopurua;
                existing.Data = erreserba.Data;

                existing.Mahaiak.Clear();
                if (erreserba.Mahaiak != null)
                {
                    foreach (var mahai in erreserba.Mahaiak)
                    {
                        var mahaiDb = session.Get<Mahai>(mahai.Id);
                        if (mahaiDb != null)
                            existing.Mahaiak.Add(mahaiDb);
                    }
                }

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
    /// Erreserba ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko erreserbaren ID-a.</param>
    /// <remarks>
    /// Ruta honek erreserba eta bere erlazioak ezabatzen ditu datu-basean.
    /// </remarks>
    /// <returns>
    /// Ezabatutako mezua edo errore mezua.
    /// </returns>
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        using var session = _sessionFactory.OpenSession();
        using var tx = session.BeginTransaction();

        try
        {
            var erreserba = session.Get<Erreserba>(id);
            if (erreserba == null)
                return NotFound();

            var relaciones = session.Query<ErreserbaMahai>()
                .Where(em => em.Erreserba.Id == id)
                .ToList();

            foreach (var r in relaciones)
                session.Delete(r);

            session.Delete(erreserba);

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
    /// Mahaia(k) erreserba bati gehitzen dizkio.
    /// </summary>
    /// <param name="id">Erreserbaren ID-a.</param>
    /// <param name="mahaiIds">Gehitu beharreko mahaien ID zerrenda.</param>
    /// <remarks>
    /// Ruta honek mahaia(k) erreserba bati gehitzen dizkio.
    /// </remarks>
    /// <returns>
    /// Eguneratutako erreserba edo errore mezua.
    /// </returns>
    [HttpPost("{id}/mahaiak")]
    public ActionResult AddMahaiak(int id, [FromBody] List<int> mahaiIds)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var erreserba = session.Get<Erreserba>(id);
                if (erreserba == null)
                    return NotFound();

                foreach (var mahaiId in mahaiIds)
                {
                    var mahai = session.Get<Mahai>(mahaiId);
                    if (mahai != null && !erreserba.Mahaiak.Contains(mahai))
                    {
                        erreserba.Mahaiak.Add(mahai);
                    }
                }

                session.Update(erreserba);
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
    /// Mahaia erreserba batetik kentzen du.
    /// </summary>
    /// <param name="id">Erreserbaren ID-a.</param>
    /// <param name="mahaiId">Kendu beharreko mahaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek mahaia erreserba batetik kentzen du.
    /// </remarks>
    /// <returns>
    /// Eguneratutako erreserba edo errore mezua.
    /// </returns>
    [HttpDelete("{id}/mahaiak/{mahaiId}")]
    public ActionResult RemoveMahai(int id, int mahaiId)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var erreserba = session.Get<Erreserba>(id);
                if (erreserba == null)
                    return NotFound();

                var mahai = erreserba.Mahaiak.FirstOrDefault(m => m.Id == mahaiId);
                if (mahai != null)
                {
                    erreserba.Mahaiak.Remove(mahai);
                    session.Update(erreserba);
                }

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

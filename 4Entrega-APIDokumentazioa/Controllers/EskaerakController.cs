using Microsoft.AspNetCore.Mvc;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class EskaerakController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public EskaerakController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Eskaera guztien zerrenda eskuratzen du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-basean dauden eskaera guztiak itzultzen ditu,
    /// eskaera zenbakiaren arabera beheranzko ordenean.
    /// </remarks>
    /// <returns>
    /// EskaeraDto objektuen zerrenda.
    /// </returns>
    [HttpGet]
    public ActionResult<IEnumerable<EskaeraDto>> Get()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var eskaerak = session.Query<Eskaera>()
                .OrderByDescending(e => e.EskaeraZenbakia)
                .Select(e => new EskaeraDto
                {
                    Id = e.Id,
                    EskaeraZenbakia = e.EskaeraZenbakia,
                    Totala = e.Totala,
                    Egoera = e.Egoera,
                    EskaeraPdf = e.EskaeraPdf
                })
                .ToList();

            return Ok(eskaerak);
        }
    }

    /// <summary>
    /// ID bidez eskaera baten xehetasunak eskuratzen ditu.
    /// </summary>
    /// <param name="id">Bilatu beharreko eskaeraren ID-a.</param>
    /// <remarks>
    /// Ruta honek eskaera baten informazio osoa itzultzen du,
    /// barnean dituen osagaiekin batera.
    /// </remarks>
    /// <returns>
    /// EskaeraDetailDto objektua edo NotFound errorea.
    /// </returns>
    [HttpGet("{id}")]
    public ActionResult<EskaeraDetailDto> Get(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var eskaeraExists = session.Query<Eskaera>()
                .Any(e => e.Id == id);

            if (!eskaeraExists)
                return NotFound();

            var eskaeraDto = new EskaeraDetailDto();

            var eskaera = session.Get<Eskaera>(id);
            if (eskaera != null)
            {
                eskaeraDto.Id = eskaera.Id;
                eskaeraDto.EskaeraZenbakia = eskaera.EskaeraZenbakia;
                eskaeraDto.Totala = eskaera.Totala;
                eskaeraDto.Egoera = eskaera.Egoera;
                eskaeraDto.EskaeraPdf = eskaera.EskaeraPdf;
            }

            var osagaiak = session.Query<EskaeraOsagaia>()
                .Where(eo => eo.Eskaera.Id == id)
                .Select(eo => new EskaeraOsagaiaDto
                {
                    Id = eo.Id,
                    OsagaiaId = eo.Osagaia.Id,
                    OsagaiaIzena = eo.Osagaia.Izena,
                    Kopurua = eo.Kopurua,
                    Prezioa = eo.Prezioa,
                    Totala = eo.Totala
                })
                .ToList();

            eskaeraDto.Osagaiak = osagaiak;

            return Ok(eskaeraDto);
        }
    }

    /// <summary>
    /// Bukatu gabe dauden eskaerak eskuratzen ditu.
    /// </summary>
    /// <remarks>
    /// Ruta honek Egoera = false duten eskaera guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Pendiente dauden eskaeren zerrenda.
    /// </returns>
    [HttpGet("pendienteak")]
    public ActionResult<IEnumerable<EskaeraDto>> GetPendienteak()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var eskaerak = session.Query<Eskaera>()
                .Where(e => !e.Egoera)
                .OrderByDescending(e => e.EskaeraZenbakia)
                .Select(e => new EskaeraDto
                {
                    Id = e.Id,
                    EskaeraZenbakia = e.EskaeraZenbakia,
                    Totala = e.Totala,
                    Egoera = e.Egoera,
                    EskaeraPdf = e.EskaeraPdf
                })
                .ToList();

            return Ok(eskaerak);
        }
    }

    /// <summary>
    /// Bukatutako eskaerak eskuratzen ditu.
    /// </summary>
    /// <remarks>
    /// Ruta honek Egoera = true duten eskaera guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// Bukatutako eskaeren zerrenda.
    /// </returns>
    [HttpGet("bukatuak")]
    public ActionResult<IEnumerable<EskaeraDto>> GetBukatuak()
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var eskaerak = session.Query<Eskaera>()
                .Where(e => e.Egoera)
                .OrderByDescending(e => e.EskaeraZenbakia)
                .Select(e => new EskaeraDto
                {
                    Id = e.Id,
                    EskaeraZenbakia = e.EskaeraZenbakia,
                    Totala = e.Totala,
                    Egoera = e.Egoera,
                    EskaeraPdf = e.EskaeraPdf
                })
                .ToList();

            return Ok(eskaerak);
        }
    }

    /// <summary>
    /// Eskaera berria sortzen du.
    /// </summary>
    /// <param name="dto">Sortu beharreko eskaeraren datuak.</param>
    /// <remarks>
    /// Ruta honek eskaera berri bat sortzen du eta automatikoki
    /// hurrengo eskaera zenbakia kalkulatzen du.
    /// </remarks>
    /// <returns>
    /// Sortutako eskaera edo errore mezua.
    /// </returns>
    [HttpPost]
    public ActionResult<EskaeraDto> Post([FromBody] EskaeraCreateDto dto)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var eskaera = new Eskaera
                {
                    Totala = 0,
                    Egoera = dto.Egoera,
                    EskaeraPdf = dto.EskaeraPdf,
                    Osagaiak = new List<Osagaia>()
                };

                var lastEskaera = session.Query<Eskaera>()
                    .OrderByDescending(e => e.EskaeraZenbakia)
                    .FirstOrDefault();

                eskaera.EskaeraZenbakia = (lastEskaera?.EskaeraZenbakia ?? 0) + 1;

                session.Save(eskaera);
                transaction.Commit();

                var result = new EskaeraDto
                {
                    Id = eskaera.Id,
                    EskaeraZenbakia = eskaera.EskaeraZenbakia,
                    Totala = eskaera.Totala,
                    Egoera = eskaera.Egoera,
                    EskaeraPdf = eskaera.EskaeraPdf
                };

                return CreatedAtAction(nameof(Get), new { id = eskaera.Id }, result);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Eskaera bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko eskaeraren ID-a.</param>
    /// <param name="dto">Eguneratzeko datuak dituen objektua.</param>
    /// <remarks>
    /// Ruta honek existitzen den eskaera baten datuak eguneratzen ditu.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] EskaeraUpdateDto dto)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var existing = session.Get<Eskaera>(id);
                if (existing == null)
                    return NotFound();

                existing.EskaeraZenbakia = dto.EskaeraZenbakia;
                existing.Totala = dto.Totala;
                existing.Egoera = dto.Egoera;
                existing.EskaeraPdf = dto.EskaeraPdf;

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
    /// Eskaera bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko eskaeraren ID-a.</param>
    /// <remarks>
    /// Ruta honek eskaera bat ezabatzen du datu-basean.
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
                var eskaera = session.Get<Eskaera>(id);
                if (eskaera == null)
                    return NotFound();

                session.Delete(eskaera);

                transaction.Commit();
                return NoContent();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"Error: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, $"Errorea: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Eskaera bukatutzat markatzen du.
    /// </summary>
    /// <param name="id">Bukatu beharreko eskaeraren ID-a.</param>
    /// <remarks>
    /// Ruta honek eskaeraren Egoera true bihurtzen du eta
    /// bere osagaien stock-a eguneratzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPatch("{id}/bukatu")]
    public ActionResult MarkAsCompleted(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var eskaera = session.Get<Eskaera>(id);
                if (eskaera == null)
                    return NotFound();

                eskaera.Egoera = true;

                var eskaeraOsagaiak = session.Query<EskaeraOsagaia>()
                    .Where(eo => eo.Eskaera.Id == id)
                    .ToList();

                foreach (var eo in eskaeraOsagaiak)
                {
                    var osagaia = eo.Osagaia;
                    if (osagaia != null)
                    {
                        osagaia.Stock += eo.Kopurua;
                        osagaia.AzkenPrezioa = eo.Prezioa;
                        session.Update(osagaia);
                    }
                }

                session.Update(eskaera);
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
    /// Eskaera baten osagai guztiak eskuratzen ditu.
    /// </summary>
    /// <param name="id">Eskaeraren ID-a.</param>
    /// <remarks>
    /// Ruta honek eskaera jakin bati lotutako osagai guztiak itzultzen ditu.
    /// </remarks>
    /// <returns>
    /// EskaeraOsagaiaDto objektuen zerrenda.
    /// </returns>
    [HttpGet("{id}/osagaiak")]
    public ActionResult<IEnumerable<EskaeraOsagaiaDto>> GetEskaeraOsagaiak(int id)
    {
        using (var session = _sessionFactory.OpenSession())
        {
            var eskaeraOsagaiak = session.Query<EskaeraOsagaia>()
                .Where(eo => eo.Eskaera.Id == id)
                .Select(eo => new EskaeraOsagaiaDto
                {
                    Id = eo.Id,
                    OsagaiaId = eo.Osagaia.Id,
                    OsagaiaIzena = eo.Osagaia.Izena,
                    Kopurua = eo.Kopurua,
                    Prezioa = eo.Prezioa,
                    Totala = eo.Totala
                })
                .ToList();

            return Ok(eskaeraOsagaiak);
        }
    }

    /// <summary>
    /// Osagai bat eskaera bati gehitzen dio.
    /// </summary>
    /// <param name="id">Eskaeraren ID-a.</param>
    /// <param name="dto">Gehitu beharreko osagaiaren datuak.</param>
    /// <remarks>
    /// Ruta honek osagai bat gehitzen dio eskaera bati.
    /// Existitzen bada, kopurua eguneratzen du eta eskaeraren totala berrikalkulatzen du.
    /// </remarks>
    /// <returns>
    /// Sortutako edo eguneratutako EskaeraOsagaiaDto objektua edo errore mezua.
    /// </returns>
    [HttpPost("{id}/osagaiak")]
    public ActionResult<EskaeraOsagaiaDto> AddOsagaiaToEskaera(int id, [FromBody] EskaeraOsagaiaCreateDto dto)
    {
        Console.WriteLine($"=== OSAGAIA GEHITZEN ESKAERARI {id} ===");
        Console.WriteLine($"DTO jaso: OsagaiaId={dto?.OsagaiaId}, Kopurua={dto?.Kopurua}, Prezioa={dto?.Prezioa}");

        if (dto == null)
        {
            Console.WriteLine("ERROR: DTO nulua da");
            return BadRequest("Datuak ezin dira nuluan egon");
        }

        if (dto.OsagaiaId <= 0 || dto.Kopurua <= 0 || dto.Prezioa <= 0)
        {
            Console.WriteLine($"ERROR: Datuak baliogabeak - OsagaiaId:{dto.OsagaiaId}, Kopurua:{dto.Kopurua}, Prezioa:{dto.Prezioa}");
            return BadRequest("Datuak baliogabeak");
        }

        using (var session = _sessionFactory.OpenSession())
        {
            Console.WriteLine("NHibernate saioa irekia");

            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    Console.WriteLine("Transakzioa hasita");

                    var eskaera = session.Get<Eskaera>(id);
                    if (eskaera == null)
                        return NotFound($"{id} ID-ko eskaera ez da aurkitu");

                    var osagaia = session.Get<Osagaia>(dto.OsagaiaId);
                    if (osagaia == null)
                        return NotFound($"{dto.OsagaiaId} ID-ko osagaia ez da aurkitu");

                    var existingRelation = session.Query<EskaeraOsagaia>()
                        .FirstOrDefault(eo => eo.Eskaera.Id == id && eo.Osagaia.Id == dto.OsagaiaId);

                    EskaeraOsagaia savedRelation = null;

                    if (existingRelation != null)
                    {
                        existingRelation.Kopurua += dto.Kopurua;
                        existingRelation.Prezioa = dto.Prezioa;
                        existingRelation.Totala = existingRelation.Kopurua * existingRelation.Prezioa;

                        session.Update(existingRelation);
                        savedRelation = existingRelation;
                    }
                    else
                    {
                        var eskaeraOsagaia = new EskaeraOsagaia
                        {
                            Eskaera = eskaera,
                            Osagaia = osagaia,
                            Kopurua = dto.Kopurua,
                            Prezioa = dto.Prezioa,
                            Totala = dto.Kopurua * dto.Prezioa
                        };

                        session.Save(eskaeraOsagaia);
                        savedRelation = eskaeraOsagaia;
                    }

                    var totalak = session.Query<EskaeraOsagaia>()
                        .Where(eo => eo.Eskaera.Id == id)
                        .Select(eo => eo.Totala)
                        .ToList();

                    var eskaerarenTotala = totalak.Any() ? totalak.Sum() : 0;

                    eskaera.Totala = Math.Round(eskaerarenTotala, 2);
                    session.Update(eskaera);

                    transaction.Commit();

                    var result = new EskaeraOsagaiaDto
                    {
                        Id = savedRelation.Id,
                        OsagaiaId = osagaia.Id,
                        OsagaiaIzena = osagaia.Izena,
                        Kopurua = savedRelation.Kopurua,
                        Prezioa = savedRelation.Prezioa,
                        Totala = savedRelation.Totala
                    };

                    return Created($"api/eskaerak/{id}/osagaiak", result);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return StatusCode(500, $"Errorea: {ex.Message}");
                }
            }
        }
    }

    /// <summary>
    /// Osagai bat eskaera batetik kentzen du.
    /// </summary>
    /// <param name="id">Eskaeraren ID-a.</param>
    /// <param name="osagaiaId">Kendu beharreko osagaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek eskaera-osagaia erlazioa ezabatzen du
    /// eta eskaeraren totala berriro kalkulatzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpDelete("{id}/osagaiak/{osagaiaId}")]
    public ActionResult RemoveOsagaiaFromEskaera(int id, int osagaiaId)
    {
        using (var session = _sessionFactory.OpenSession())
        using (var transaction = session.BeginTransaction())
        {
            try
            {
                var eskaeraOsagaia = session.Query<EskaeraOsagaia>()
                    .FirstOrDefault(eo => eo.Eskaera.Id == id && eo.Osagaia.Id == osagaiaId);

                if (eskaeraOsagaia == null)
                    return NotFound();

                var eskaera = session.Get<Eskaera>(id);

                session.Delete(eskaeraOsagaia);

                var totalak = session.Query<EskaeraOsagaia>()
                    .Where(eo => eo.Eskaera.Id == id)
                    .Select(eo => eo.Totala)
                    .ToList();

                var eskaerarenTotala = totalak.Any() ? totalak.Sum() : 0;

                eskaera.Totala = Math.Round(eskaerarenTotala, 2);
                session.Update(eskaera);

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

public class EskaeraDto
{
    public int Id { get; set; }
    public int EskaeraZenbakia { get; set; }
    public double Totala { get; set; }
    public bool Egoera { get; set; }
    public string EskaeraPdf { get; set; }
}

public class EskaeraDetailDto : EskaeraDto
{
    public List<EskaeraOsagaiaDto> Osagaiak { get; set; } = new List<EskaeraOsagaiaDto>();
}

public class EskaeraCreateDto
{
    public double Totala { get; set; }
    public bool Egoera { get; set; }
    public string EskaeraPdf { get; set; }
}

public class EskaeraUpdateDto
{
    public int EskaeraZenbakia { get; set; }
    public double Totala { get; set; }
    public bool Egoera { get; set; }
    public string EskaeraPdf { get; set; }
}

public class EskaeraOsagaiaDto
{
    public int Id { get; set; }
    public int OsagaiaId { get; set; }
    public string OsagaiaIzena { get; set; }
    public int Kopurua { get; set; }
    public double Prezioa { get; set; }
    public double Totala { get; set; }
}

public class EskaeraOsagaiaCreateDto
{
    public int OsagaiaId { get; set; }
    public int Kopurua { get; set; }
    public double Prezioa { get; set; }
}
}
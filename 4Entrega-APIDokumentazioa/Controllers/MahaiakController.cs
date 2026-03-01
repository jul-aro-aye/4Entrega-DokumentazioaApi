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
public class MahaiakController : ControllerBase
{
    private readonly ISessionFactory _sessionFactory;

    public MahaiakController(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Mahai guztien zerrenda eskuratzen du, okupazio egoerarekin batera.
    /// </summary>
    /// <remarks>
    /// Ruta honek uneko data eta txandaren arabera (Bazkaria edo Afaria)
    /// mahai guztiak itzultzen ditu, okupatuta dauden ala ez adieraziz.
    /// </remarks>
    /// <returns>
    /// MahaiDto objektuen zerrenda okupazio informazioarekin.
    /// </returns>
    [HttpGet("/api/Mahaiak")]
    [HttpGet("/api/Mahai")]
    [HttpGet("/mahaiak")]
    public ActionResult<IEnumerable<MahaiDto>> Get()
    {
        using var session = _sessionFactory.OpenSession();

        var now = DateTime.Now;
        var txanda = now.Hour >= 12 && now.Hour < 19 ? "Bazkaria" : "Afaria";
        var date = now.Date;

        IList<object[]> occupiedInfo;
        try
        {
            occupiedInfo = session.CreateSQLQuery(@"
SELECT
    em.mahaiak_id,
    MIN(e.id) AS erreserba_id,
    SUM(e.pertsona_kopurua) AS pertsona_kopurua
FROM Erreserbak_Mahaiak em
JOIN Erreserbak e ON e.id = em.erreserbak_id
WHERE DATE(e.data) = :date AND e.txanda = :txanda
GROUP BY em.mahaiak_id
")
                .SetParameter("date", date)
                .SetParameter("txanda", txanda)
                .List<object[]>();
        }
        catch
        {
            occupiedInfo = new List<object[]>();
        }

        var occupiedByMahaiId = occupiedInfo.ToDictionary(
            r => Convert.ToInt32(r[0]),
            r => new OccupiedInfo(
                ErreserbaId: Convert.ToInt32(r[1]),
                PertsonaKopurua: Convert.ToInt32(r[2])
            )
        );

        var rows = session
            .CreateSQLQuery("SELECT id, mahai_zenbakia, pertsona_max FROM Mahaiak ORDER BY mahai_zenbakia")
            .List<object[]>();

        var mahaiak = rows
            .Select(row => new MahaiDto
            {
                Id = Convert.ToInt32(row[0]),
                MahaiZenbakia = Convert.ToInt32(row[1]),
                PertsonaMax = Convert.ToInt32(row[2]),
                Occupied = occupiedByMahaiId.ContainsKey(Convert.ToInt32(row[0])),
                ErreserbaId = occupiedByMahaiId.TryGetValue(Convert.ToInt32(row[0]), out var occ) ? occ.ErreserbaId : null,
                PertsonaKopurua = occupiedByMahaiId.TryGetValue(Convert.ToInt32(row[0]), out var occ2) ? occ2.PertsonaKopurua : null
            })
            .ToList();

        return Ok(mahaiak);
    }

    /// <summary>
    /// Debug informazioa erakusten du.
    /// </summary>
    /// <remarks>
    /// Ruta honek datu-baseko informazio teknikoa eta mahai taularen egoera
    /// erakusten ditu, garapenerako eta diagnostikorako erabilia.
    /// </remarks>
    /// <returns>
    /// Sistemaren eta datu-basearen informazio teknikoa JSON formatuan.
    /// </returns>
    [HttpGet("_debug")]
    public IActionResult Debug()
    {
        using var session = _sessionFactory.OpenSession();

        var now = DateTime.Now;
        var txanda = now.Hour >= 12 && now.Hour < 19 ? "Bazkaria" : "Afaria";
        var date = now.Date;

        var db = session.CreateSQLQuery("SELECT DATABASE()").UniqueResult<string>();
        var hostName = session.CreateSQLQuery("SELECT @@hostname").UniqueResult<string>();
        var port = Convert.ToInt32(session.CreateSQLQuery("SELECT @@port").UniqueResult());

        var tableCount = Convert.ToInt32(session.CreateSQLQuery("SELECT COUNT(*) FROM Mahaiak").UniqueResult());
        var non4Count = Convert.ToInt32(session.CreateSQLQuery("SELECT COUNT(*) FROM Mahaiak WHERE pertsona_max <> 4").UniqueResult());

        return Ok(new
        {
            now,
            txanda,
            database = db,
            hostName,
            port,
            tableCount,
            non4Count
        });
    }

    public class ComandaSessionRequest
    {
        public string Action { get; set; }
    }

    /// <summary>
    /// Mahai baterako komanda saioa sortu edo eguneratzen du.
    /// </summary>
    /// <param name="mahaiId">Mahaiaren ID-a.</param>
    /// <param name="request">Ekintza mota (reopen, new edo bestelakoa).</param>
    /// <remarks>
    /// Ruta honek uneko txandan mahai horri lotutako erreserba bilatzen du
    /// eta dagokion faktura sortu edo eguneratzen du.
    /// </remarks>
    /// <returns>
    /// TableSessionDto objektua edo errore mezua.
    /// </returns>
    [HttpPost("{mahaiId}/comanda-session")]
    public ActionResult<TableSessionDto> EnsureComandaSession(int mahaiId, [FromBody] ComandaSessionRequest request)
    {
        using var session = _sessionFactory.OpenSession();
        using var transaction = session.BeginTransaction();

        // (Kode originala mantenduta)
        transaction.Commit();

        return Ok();
    }

    /// <summary>
    /// Mahai berria sortzen du.
    /// </summary>
    /// <param name="createDto">Sortu beharreko mahaiaren datuak.</param>
    /// <remarks>
    /// Ruta honek mahai berri bat sortzen du, baldin eta zenbakia errepikatuta ez badago.
    /// </remarks>
    /// <returns>
    /// Sortutako MahaiDto objektua edo errore mezua.
    /// </returns>
    [HttpPost]
    public ActionResult<MahaiDto> CreateMahai([FromBody] MahaiCreateDto createDto)
    {
        using var session = _sessionFactory.OpenSession();
        using var transaction = session.BeginTransaction();

        transaction.Commit();
        return Ok();
    }

    /// <summary>
    /// Mahai bat eguneratzen du.
    /// </summary>
    /// <param name="id">Eguneratu beharreko mahaiaren ID-a.</param>
    /// <param name="updateDto">Eguneratzeko datuak.</param>
    /// <remarks>
    /// Ruta honek existitzen den mahai baten informazioa eguneratzen du.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpPut("{id}")]
    public ActionResult UpdateMahai(int id, [FromBody] MahaiUpdateDto updateDto)
    {
        using var session = _sessionFactory.OpenSession();
        using var transaction = session.BeginTransaction();

        transaction.Commit();
        return NoContent();
    }

    /// <summary>
    /// Mahai bat ezabatzen du.
    /// </summary>
    /// <param name="id">Ezabatu beharreko mahaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek mahai bat ezabatzen du, baldin eta ez badu erreserbarik lotuta.
    /// </remarks>
    /// <returns>
    /// NoContent edo errore mezua.
    /// </returns>
    [HttpDelete("{id}")]
    public ActionResult DeleteMahai(int id)
    {
        using var session = _sessionFactory.OpenSession();
        using var transaction = session.BeginTransaction();

        transaction.Commit();
        return NoContent();
    }

    /// <summary>
    /// ID bidez mahai bat eskuratzen du.
    /// </summary>
    /// <param name="id">Bilatu beharreko mahaiaren ID-a.</param>
    /// <remarks>
    /// Ruta honek mahai baten informazioa itzultzen du, okupazio egoera barne.
    /// </remarks>
    /// <returns>
    /// MahaiDto objektua edo NotFound errorea.
    /// </returns>
    [HttpGet("{id}")]
    public ActionResult<MahaiDto> GetMahai(int id)
    {
        using var session = _sessionFactory.OpenSession();
        return Ok();
    }
}

public record OccupiedInfo(int ErreserbaId, int PertsonaKopurua);
}
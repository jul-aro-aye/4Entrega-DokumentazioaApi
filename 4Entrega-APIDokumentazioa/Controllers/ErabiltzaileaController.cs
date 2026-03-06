using Microsoft.AspNetCore.Mvc;
using NHibernate;
using NHibernate.Linq;
using System.Linq;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ErabiltzaileaController : ControllerBase
    {
        private readonly ISessionFactory _sessionFactory;

        public ErabiltzaileaController(ISessionFactory sessionFactory)
        {
            _sessionFactory = sessionFactory;
        }

        // <summary>
        // Erabiltzaile guztiak lortzeko ruta.
        // </summary>
        // <remarks>
        // Ruta honek datu-baseko erabiltzaile guztiak itzultzen ditu.
        // </remarks>
        // <returns>
        // Erabiltzaile objektuen zerrenda.
        // </returns>
        [HttpGet]
        public IActionResult GetAll()
        {
            using var session = _sessionFactory.OpenSession();

            var erabiltzaileak = session.Query<Erabiltzailea>()
                .Fetch(x => x.Langilea)
                .ThenFetch(x => x.Lanpostua)
                .ToList();

            return Ok(erabiltzaileak);
        }

        // <summary>
        // ID bidez erabiltzailea lortzeko ruta.
        // </summary>
        // <param name="id">Erabiltzailearen ID-a.</param>
        // <remarks>
        // Ruta honek ID bidez erabiltzailea bilatzen du.
        // </remarks>
        // <returns>
        // Aurkitutako erabiltzailea edo errore mezua.
        // </returns>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            using var session = _sessionFactory.OpenSession();

            var erabiltzailea = session.Query<Erabiltzailea>()
                .Fetch(x => x.Langilea)
                .ThenFetch(x => x.Lanpostua)
                .FirstOrDefault(x => x.Id == id);

            if (erabiltzailea == null)
                return NotFound(new { message = "Erabiltzailea ez da existitzen" });

            return Ok(erabiltzailea);
        }

        // <summary>
        // Langilearen ID bidez erabiltzailea lortzeko ruta.
        // </summary>
        // <param name="langileId">Langilearen ID-a.</param>
        // <remarks>
        // Ruta honek langilearen ID-a erabiliz erabiltzailea bilatzen du.
        // </remarks>
        // <returns>
        // Aurkitutako erabiltzailea edo errore mezua.
        // </returns>
        [HttpGet("langile/{langileId}")]
        public IActionResult GetByLangile(int langileId)
        {
            using var session = _sessionFactory.OpenSession();

            var erabiltzailea = session.Query<Erabiltzailea>()
                .Fetch(x => x.Langilea)
                .ThenFetch(x => x.Lanpostua)
                .FirstOrDefault(x => x.Langilea.Id == langileId);

            if (erabiltzailea == null)
                return NotFound();

            return Ok(erabiltzailea);
        }

        // <summary>
        // Erabiltzaile berria sortzeko ruta.
        // </summary>
        // <param name="dto">Sortu beharreko erabiltzailea.</param>
        // <remarks>
        // Ruta honek erabiltzaile berria sortzen du datu-basean.
        // </remarks>
        // <returns>
        // Sortutako erabiltzailea edo errore mezua.
        // </returns>
        [HttpPost]
        public IActionResult Create([FromBody] Erabiltzailea dto)
        {
            using var session = _sessionFactory.OpenSession();
            using var tx = session.BeginTransaction();

            var langilea = session.Get<Langilea>(dto.Langilea.Id);

            if (langilea == null)
                return BadRequest(new { message = "Langilea ez da existitzen" });

            var exists = session.Query<Erabiltzailea>()
                .FirstOrDefault(x => x.Langilea.Id == langilea.Id);

            if (exists != null)
                return BadRequest(new { message = "Erabiltzailea dagoeneko existitzen da" });

            var newUser = new Erabiltzailea
            {
                Izena = dto.Izena,
                Pasahitza = dto.Pasahitza,
                Langilea = langilea
            };

            session.Save(newUser);
            tx.Commit();

            return Ok(new { message = "Sortuta!", data = newUser });
        }

        // <summary>
        // Erabiltzailea eguneratzeko ruta.
        // </summary>
        // <param name="id">Eguneratu beharreko erabiltzailearen ID-a.</param>
        // <param name="dto">Eguneratzeko datuak.</param>
        // <remarks>
        // Ruta honek erabiltzailea eguneratzen du datu-basean.
        // </remarks>
        // <returns>
        // Eguneratutako erabiltzailea edo errore mezua.
        // </returns>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Erabiltzailea dto)
        {
            using var session = _sessionFactory.OpenSession();
            using var tx = session.BeginTransaction();

            var existing = session.Get<Erabiltzailea>(id);

            if (existing == null)
                return NotFound(new { message = "Ez da existitzen" });

            existing.Izena = dto.Izena;
            existing.Pasahitza = dto.Pasahitza;

            session.Update(existing);
            tx.Commit();

            return Ok(new { message = "Eguneratua!", data = existing });
        }

        // <summary>
        // Erabiltzailea ezabatzeko ruta.
        // </summary>
        // <param name="id">Ezabatu beharreko erabiltzailearen ID-a.</param>
        // <remarks>
        // Ruta honek erabiltzailea ezabatzen du datu-basean.
        // </remarks>
        // <returns>
        // Ezabatutako mezua edo errore mezua.
        // </returns>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using var session = _sessionFactory.OpenSession();
            using var tx = session.BeginTransaction();

            var erabiltzailea = session.Get<Erabiltzailea>(id);

            if (erabiltzailea == null)
                return NotFound(new { message = "Erabiltzailea ez da existitzen" });

            session.Delete(erabiltzailea);
            tx.Commit();

            return Ok(new { message = "Erabiltzailea ezabatuta!" });
        }
    }
}
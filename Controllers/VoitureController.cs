using LocationVoitures.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoitureController : ControllerBase
    {
        public static List<Voiture> Voitures = new List<Voiture> {
            new Voiture { Id= 1, Name="Toyota", Model="Corolla"},
            new Voiture { Id= 2, Name="Honda", Model="Civic"},
            new Voiture { Id= 3, Name="Ford", Model="Mustang"}
        };
        [HttpGet("GetVoitures")] 
        public ActionResult<List<Voiture>> GetVoitures()
        {
            return Ok(Voitures);
        }
        [HttpGet("GetVoitureById/(id)")]
        public ActionResult<Voiture> GetVoitureById(int id)
        {
            var voiture = Voitures.FirstOrDefault(v => v.Id == id);
            if (voiture == null)
            {
                return NotFound();
            }
            return Ok(voiture);
        }
        [HttpPost("AddVoiture")]
        public ActionResult<Voiture> AddVoiture(Voiture voiture)
        {
            if(voiture == null)
            {
                return BadRequest();
            }
            if(string.IsNullOrEmpty(voiture.Name))
            {
                return BadRequest("Name is required");
            }
            voiture.Id=Voitures.Max(v => v.Id) +1;
            Voitures.Add(voiture);
            return Ok(voiture);
        }
        [HttpPut("updateVoiture/(id)")]
        public ActionResult<Voiture> updateVoiture(int id, Voiture updateVoiture)
        {
            var voiture = Voitures.FirstOrDefault(v => v.Id == id);
            if(voiture == null)
            {
                return NotFound();
            }
            voiture.Name = updateVoiture.Name;
            voiture.Model = updateVoiture.Model;
            return Ok(voiture);
        }
        [HttpDelete("DeleteVoiture/(id)")]
        public ActionResult DeleteVoiture(int id)
        {
            var voiture = Voitures.FirstOrDefault(v => v.Id == id);
            if (voiture == null)
            {
                return NotFound();
            }
            Voitures.Remove(voiture);
            return NoContent();
        }

    }
}

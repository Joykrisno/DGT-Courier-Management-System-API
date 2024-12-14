using DGT_Courier_Management_System_API.Models;
using DGT_Courier_Management_System_API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGT_Courier_Management_System_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParcelController : ControllerBase
    {
        private readonly ParcelService _parcelService;

        public ParcelController(ParcelService parcelService)
        {
            _parcelService = parcelService;
        }

        [HttpPost("add")]
        public IActionResult AddParcel(Parcel parcel)
        {
            var result = _parcelService.AddParcel(parcel);
            return Ok(result); 
        }

        [HttpGet("{id}")]
        public IActionResult GetParcel(int id)
        {
            var parcel = _parcelService.GetParcel(id);
            if (parcel != null)
            {
                return Ok(parcel);
            }
            else
            {
                return NotFound("Parcel Not Found");
            }
        }
    }
}

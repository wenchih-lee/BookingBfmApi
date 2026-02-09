using BookingBfmApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static BookingBfmApi.DTOs.BookingModels;

namespace BookingBfmApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly BookingService _bookingService;
        public BookingController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost("book")]
        public async Task<IActionResult> BookFlight()
        {
            var bookingRequest = new BookingRequest
            {
                AirInfos = new List<AirInfo>
                {
                    new AirInfo
                    {
                        DepDate = "2026-03-10",
                        AirLineCode = "CI",
                        FlightNumber = "106",
                        DepartureAirport = "TPE",
                        ArrivalAirport = "NRT",
                        Rbd = "B" // 記得填入 BFM 查到的艙等
                    },
                    new AirInfo
                    {
                        DepDate = "2026-03-15",
                        AirLineCode = "CI",
                        FlightNumber = "109",
                        DepartureAirport = "NRT",
                        ArrivalAirport = "TPE",
                        Rbd = "B" // 記得填入 BFM 查到的艙等
                    }
                },
                CrtInfo = new CrtInfo
                {
                    ReceiveFrom = "API TEST",
                    AgentPhone = "0225000000",
                    AgentName = "Sabre Test",
                    Remarks = new List<string> { "API TEST PNR" }
                },
                PaxInfos = new List<PaxInfo>
                {
                    new PaxInfo
                    {
                        FirstName = "VINCE",
                        LastName = "TEST",
                        Title = 0, // MR
                        PaxType = "ADT",
                        Mobiles = new List<string> { "0912345678" }
                    }
                }
            };

            string accessToken = "44d3ba16-ff13-480b-9197-076c6fec542e";

            try
            {
                string pnr = await _bookingService.CreatePnrAsync(accessToken, bookingRequest);
                return Ok(new { Pnr = pnr, Message = "訂位成功！" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "訂位失敗", Error = ex.Message });
            }
        }
    }
}

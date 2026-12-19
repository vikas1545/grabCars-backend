using AuctionService.Data;
using AuctionService.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionsController(AuctionDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Auction>>> GetAuctions()
        {
            var auctions = await context.Auctions
            .OrderBy(x => x.Item.Make)
            .ThenBy(x => x.Item.Model)
            .ToListAsync();

            return auctions;
        }
    }
}

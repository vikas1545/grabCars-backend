using System.Globalization;
using AuctionService.Data;
using AuctionService.DTOs;
using AuctionService.Entities;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionsController(AuctionDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<AuctionDtos>>> GetAuctions(string? date)
        {
            var query = context.Auctions.AsQueryable();
            if (!string.IsNullOrEmpty(date))
            {
                if (!DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var parseDate))
                {
                    return BadRequest("invalid date");
                }

                query = query.Where(x => x.UpdatedAt > parseDate);
            }


            var auctions = await query
            //.Include(a => a.Item) // this will work with mapper as it is from Items table
            .OrderBy(x => x.Item.Make)
            .ThenBy(x => x.Item.Model)
            //under the hood it will generate a select statement to fetch only the required fields from the database and map them to the DTOs
            .ProjectToType<AuctionDtos>()
            .ToListAsync();

            // return auctions; //this without mapper & DTOs

            //Mapper & DTOs are used to map the entity to DTOs and return the response
            return auctions.Adapt<List<AuctionDtos>>();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuctionDtos>> GetAuctionById(string id)
        {
            var auction = await context.Auctions
                .ProjectToType<AuctionDtos>()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (auction == null)
            {
                return NotFound();
            }

            return auction.Adapt<AuctionDtos>(); // or return auction;
        }

        [HttpPost]
        public async Task<ActionResult<CreateAuctionDto>> CreateAuction(CreateAuctionDto createAuctionDto)
        {
            var auction = createAuctionDto.Adapt<Auction>(); //means ===> CreateAuctionDto -> Auction (entity)
            // TODO: Add current user as seller
            auction.Seller = "TODO: Seller";
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAuctionById), new { id = auction.Id }, auction.Adapt<AuctionDtos>()); //means ===> Auction (entity) -> AuctionDtos
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuction(string id, UpdateAuctionDto updateAuctionDto)
        {
            var auction = await context.Auctions
            .Include(a => a.Item)
            .FirstOrDefaultAsync(a => a.Id == id);

            if (auction == null)
            {
                return NotFound();
            }

            if (auction.CurrentHighBid > 0)
            {
                return BadRequest("Cannot update auction that has bids.");
            }

            // TODO: Check seller is the same as current user
            auction.UpdatedAt = DateTime.UtcNow;
            // Map the updated properties from the DTO to the entity
            updateAuctionDto.Adapt(auction.Item);

            await context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuction(string id)
        {
            var auction = await context.Auctions.FindAsync(id);

            if (auction == null)
            {
                return NotFound();
            }

            if (auction.CurrentHighBid > 0)
            {
                return BadRequest("Cannot delete auction that has bids.");
            }

            // TODO: Check seller is the same as current user

            context.Auctions.Remove(auction);
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}

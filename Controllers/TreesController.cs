using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChristmasTreeLotAPI.Models;
using ChristmasTreeLotAPI.Data;

namespace ChristmasTreeLotAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TreesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public TreesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/trees/

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tree>>> GetTrees()
    {
        return await _context.Trees.OrderBy(t => t.Price).ToListAsync();
    }



    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tree>> GetTree(int id)
    {
        var tree = await _context.Trees.FindAsync(id);

        if (tree == null)
        {
            return NotFound();
        }

        return tree;
    }

    // PUT: api/Trees/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutTree(int id, UpdateTreeDTO dto)
    {
        var tree = await _context.Trees.FindAsync(id);

        if (tree == null)
        {
            return NotFound();
        }

        tree.Species = dto.Species;
        tree.Grower = dto.Grower;
        tree.HeightCm = dto.HeightCm;
        tree.Price = dto.Price;
        tree.IsPotted = dto.IsPotted;
        tree.IsSold = dto.IsSold;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/Trees
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Tree>> PostTree(CreateTreeDTO dto)
    {
        var tree = new Tree
        {
            Species = dto.Species,
            Grower = dto.Grower,
            HeightCm = dto.HeightCm,
            Price = dto.Price,
            IsPotted = dto.IsPotted,
            IsSold = false

        };

        _context.Trees.Add(tree);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTree), new { id = tree.Id }, tree);
    }

    // DELETE: api/Trees/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTree(int id)
    {
        var tree = await _context.Trees.FindAsync(id);
        if (tree == null)
        {
            return NotFound();
        }

        _context.Trees.Remove(tree);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
   
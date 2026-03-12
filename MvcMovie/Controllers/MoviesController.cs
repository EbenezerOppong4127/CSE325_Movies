using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

public class MoviesController : Controller
{
    private readonly MvcMovieContext _context;

    // Constructor — Rider injects the database context automatically
    public MoviesController(MvcMovieContext context)
    {
        _context = context;
    }

    // ── GET /Movies ──────────────────────────────────────────
    // Shows the movie list with optional search filters
    public async Task<IActionResult> Index(string movieGenre, string searchString, int? searchYear)
    {
        // Get all unique genres from database for the dropdown
        var genres = await _context.Movie
            .Select(m => m.Genre)
            .Distinct()
            .ToListAsync();

        // Build dropdown list for genre filter
        var genreList = new SelectList(genres);

        // Start with ALL movies
        var movies = _context.Movie.AsQueryable();

        // Filter by search string (title contains)
        if (!string.IsNullOrEmpty(searchString))
            movies = movies.Where(m => m.Title!.Contains(searchString));

        // Filter by genre
        if (!string.IsNullOrEmpty(movieGenre))
            movies = movies.Where(m => m.Genre == movieGenre);

        // ── YEAR FILTER (assignment requirement) ─────────────
        // Shows movies released in that year OR NEWER
        if (searchYear.HasValue)
            movies = movies.Where(m => m.ReleaseDate.Year >= searchYear.Value);

        // Pass genre list and current filters to the view
        ViewBag.GenreList = genreList;
        ViewBag.SearchYear = searchYear;
        ViewBag.CurrentFilter = searchString;
        ViewBag.CurrentGenre = movieGenre;

        return View(await movies.ToListAsync());
    }

    // ── GET /Movies/Details/5 ────────────────────────────────
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    // ── GET /Movies/Create ───────────────────────────────────
    public IActionResult Create()
    {
        return View();
    }

    // ── POST /Movies/Create ──────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,ReleaseDate,Genre,Price,Rating")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(movie);
    }

    // ── GET /Movies/Edit/5 ───────────────────────────────────
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movie.FindAsync(id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    // ── POST /Movies/Edit/5 ──────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ReleaseDate,Genre,Price,Rating")] Movie movie)
    {
        if (id != movie.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(movie);
    }

    // ── GET /Movies/Delete/5 ─────────────────────────────────
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    // ── POST /Movies/Delete/5 ────────────────────────────────
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movie.FindAsync(id);
        if (movie != null) _context.Movie.Remove(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MovieExists(int id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
}
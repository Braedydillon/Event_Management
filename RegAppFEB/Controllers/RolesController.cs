using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RegAppFEB.Data;
using Registration.Models;

namespace RegAppFEB.Controllers
{
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Roles
        public async Task<IActionResult> Index(string searchString)
        {
            var rolesQuery = _context.Roles.Include(r => r.Event).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                rolesQuery = rolesQuery.Where(r => r.name.Contains(searchString) || r.role.Contains(searchString));
            }

            return View(await rolesQuery.ToListAsync());
        }

        // GET: Roles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var roles = await _context.Roles
                .Include(r => r.Event)
                .FirstOrDefaultAsync(m => m.id == id);
            if (roles == null)
            {
                return NotFound();
            }

            return View(roles);
        }

        // GET: Roles/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewData["Eventid"] = new SelectList(_context.Events, "Eventid", "title");
            return View();
        }

        // POST: Roles/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        // FIX 1: Removed "title" from the Bind list since it belongs to the Event model
        public async Task<IActionResult> Create([Bind("id,name,role,Eventid")] Roles roles)
        {
            // FIX 2: Tell the ModelState to stop looking for the whole Event object
            ModelState.Remove("Event");

            if (ModelState.IsValid)
            {
                _context.Add(roles);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Eventid"] = new SelectList(_context.Events, "Eventid", "title", roles.Eventid);
            return View(roles);
        }

        // GET: Roles/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var roles = await _context.Roles.FindAsync(id);
            if (roles == null)
            {
                return NotFound();
            }
            ViewData["Eventid"] = new SelectList(_context.Events, "Eventid", "title", roles.Eventid);
            return View(roles);
        }

        // POST: Roles/Edit/5
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,name,role,Eventid")] Roles roles)
        {
            if (id != roles.id)
            {
                return NotFound();
            }

            // FIX 3: Apply the same ignore rule to the Edit method!
            ModelState.Remove("Event");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(roles);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RolesExists(roles.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Eventid"] = new SelectList(_context.Events, "Eventid", "title", roles.Eventid);
            return View(roles);
        }

        // GET: Roles/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var roles = await _context.Roles
                .Include(r => r.Event)
                .FirstOrDefaultAsync(m => m.id == id);
            if (roles == null)
            {
                return NotFound();
            }

            return View(roles);
        }
        [Authorize]
        // POST: Roles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var roles = await _context.Roles.FindAsync(id);
            if (roles != null)
            {
                _context.Roles.Remove(roles);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RolesExists(int id)
        {
            return _context.Roles.Any(e => e.id == id);
        }
    }
}
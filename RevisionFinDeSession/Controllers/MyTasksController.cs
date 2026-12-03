using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.Include(t => t.Project).ToListAsync();

            return View(myTasks);
        }

        // GET: Taches/Create
        public IActionResult Create()
        {
            var projects = _context.Projects;

            SelectList selectListItems = new SelectList(projects, "Id", "Name");

            ViewBag.Projects = selectListItems;

            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            var projects = _context.Projects;

            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            SelectList selectListItems = new SelectList(projects, "Id", "Name");

            ViewBag.Projects = selectListItems;

            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult
        public IActionResult Complete(int tacheId)
        {
            MyTask tache = _context.MyTasks.Where(t => t.Id == tacheId).FirstOrDefault();

            if(tache != null)
            {
                DateTime dateActuel = DateTime.Now;
                tache.CompletionDate = dateActuel;
                _context.SaveChanges();

                return Json(dateActuel);
            }

            return RedirectToAction(nameof(Index));
        }

        // TODO: Ajouter une méthode Delete pour supprimer une tâche
        public IActionResult Delete(int tacheId)
        {
            MyTask tache = _context.MyTasks.Where(t => t.Id == tacheId).FirstOrDefault();

            if (tache != null)
            {
                _context.MyTasks.Remove(tache);
                _context.SaveChanges();

                return Ok();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}

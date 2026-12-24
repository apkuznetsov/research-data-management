using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Webapp.Helpers;
using Webapp.Models;
using Webapp.Models.Experiments;
using WebappDb;

namespace Webapp.Controllers
{
    public class ExperimentsController : Controller
    {
        private readonly WebappdbContext db;

        public ExperimentsController(WebappdbContext context)
        {
            db = context;
        }

        // GET: Experiments
        public IActionResult Index()
        {
            var currentUserId = User.GetUserId();

            var userExperimentsNames = db.Experiments.
                Where(e => db.UserExperiments.Any(ue => ue.UserId == currentUserId && ue.ExperimentId == e.ExperimentId)).
                Select(e => new ExperimentNameViewModel { ExperimentId = e.ExperimentId, Name = e.Name }).ToList();

            return View(userExperimentsNames);
        }

        private bool DoesUserHaveAccess(int experimentId)
        {
            var currentUserId = User.GetUserId();
            return db.UserExperiments.Any(ue => ue.UserId == currentUserId && ue.ExperimentId == experimentId);
        }

        // GET: Experiments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ExperimentDetailsViewModel experimentVm = await db.Experiments.Select(m =>
                new ExperimentDetailsViewModel
                {
                    ExperimentId = m.ExperimentId,
                    Name = m.Name,
                    Metadata = m.Metadata,
                    CreatedAt = m.CreatedAt
                }).FirstOrDefaultAsync(m => m.ExperimentId == id);

            if (experimentVm == null || !DoesUserHaveAccess(experimentVm.ExperimentId))
            {
                return NotFound();
            }

            experimentVm.ExperimentSensorId = db.ExperimentSensors.FirstOrDefault(m => m.ExperimentId == experimentVm.ExperimentId)?.SensorId ?? 0;
            experimentVm.ExperimentSensorName = db.Sensors.FirstOrDefault(m => m.SensorId == experimentVm.ExperimentSensorId)?.Name;

            return View(experimentVm);
        }

        // GET: Experiments/Create
        public IActionResult Create()
        {
            ViewData["SensorId"] = new SelectList(
                db.Sensors,
                "SensorId",
                "Name");

            return View();
        }

        // POST: Experiments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Проверить аргументы или открытые методы", Justification = "<Ожидание>")]
        public async Task<IActionResult> Create([Bind("Name,Metadata,SensorId")] ExperimentCreateViewModel experimentVm)
        {
            if (ModelState.IsValid)
            {
                Experiments experiment = new Experiments
                {
                    Name = experimentVm.Name,
                    Metadata = experimentVm.Metadata,
                    CreatedAt = DateTime.UtcNow
                };

                db.Add(experiment);
                await db.SaveChangesAsync();

                ExperimentSensors experimentSensor = new ExperimentSensors
                {
                    ExperimentId = experiment.ExperimentId,
                    SensorId = experimentVm.SensorId
                };

                db.Add(experimentSensor);
                await db.SaveChangesAsync();

                UserExperiments userExperiment = new UserExperiments
                {
                    UserId = User.GetUserId(),
                    ExperimentId = experiment.ExperimentId
                };

                db.Add(userExperiment);
                await db.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["SensorId"] = new SelectList(
                db.Sensors,
                "SensorId",
                "Name",
                experimentVm.SensorId);

            return View(experimentVm);
        }

        // GET: Experiments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            if (!DoesUserHaveAccess(id.Value))
            {
                return NotFound();
            }

            ExperimentEditViewModel experimentVm = await db.Experiments.Select(m =>
            new ExperimentEditViewModel
            {
                ExperimentId = m.ExperimentId,
                Name = m.Name,
                Metadata = m.Metadata
            }).FirstOrDefaultAsync(m => m.ExperimentId == id);

            if (experimentVm == null)
            {
                return NotFound();
            }

            experimentVm.ExperimentSensorId = db.ExperimentSensors.FirstOrDefault(m => m.ExperimentId == experimentVm.ExperimentId)?.SensorId ?? 0;
            experimentVm.ExperimentSensorName = db.Sensors.FirstOrDefault(m => m.SensorId == experimentVm.ExperimentSensorId)?.Name;

            return View(experimentVm);
        }

        // POST: Experiments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Проверить аргументы или открытые методы", Justification = "<Ожидание>")]
        public async Task<IActionResult> Edit(int id, [Bind("ExperimentId,Name,Metadata")] Experiments experiment)
        {
            if (id != experiment.ExperimentId)
            {
                return NotFound();
            }

            if (!DoesUserHaveAccess(experiment.ExperimentId))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    db.Update(experiment);
                    await db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExperimentsExists(experiment.ExperimentId))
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

            return View(experiment);
        }

        // GET: Experiments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            if (!DoesUserHaveAccess(id.Value))
            {
                return NotFound();
            }

            ExperimentDeleteViewModel experimentVm = await db.Experiments.Select(m =>
                new ExperimentDeleteViewModel
                {
                    ExperimentId = m.ExperimentId,
                    Name = m.Name,
                    Metadata = m.Metadata,
                    CreatedAt = m.CreatedAt
                }).FirstOrDefaultAsync(m => m.ExperimentId == id);

            if (experimentVm == null)
            {
                return NotFound();
            }

            experimentVm.ExperimentSensorId = db.ExperimentSensors.FirstOrDefault(m => m.ExperimentId == experimentVm.ExperimentId)?.SensorId ?? 0;
            experimentVm.ExperimentSensorName = db.Sensors.FirstOrDefault(m => m.SensorId == experimentVm.ExperimentSensorId)?.Name;

            return View(experimentVm);
        }

        // POST: Experiments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!DoesUserHaveAccess(id))
            {
                return NotFound();
            }

            var userExperiment = db.UserExperiments.Where(m => m.ExperimentId == id);
            db.UserExperiments.RemoveRange(userExperiment);
            await db.SaveChangesAsync();

            var experimentSensor = db.ExperimentSensors.Where(m => m.ExperimentId == id);
            db.ExperimentSensors.RemoveRange(experimentSensor);
            await db.SaveChangesAsync();

            var experiment = await db.Experiments.FindAsync(id);
            db.Experiments.Remove(experiment);
            await db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool ExperimentsExists(int id)
        {
            return db.Experiments.Any(e => e.ExperimentId == id);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Webapp.Helpers;
using Webapp.Helpers;
using Webapp.Models;
using Webapp.Models.Tests;
using WebappDb;

namespace Webapp.Controllers
{
    public class TestsController : Controller
    {
        private readonly WebappdbContext db;
        private readonly IConfiguration configuration;

        public TestsController(WebappdbContext context, IConfiguration configuration)
        {
            db = context;
            this.configuration = configuration;
        }

        private bool SensorsIntegrationEnabled =>
            bool.TryParse(configuration["SensorsIntegration:Enabled"], out var on) && on;

        private string ResolveSensorTool(string key, string fallback) =>
            configuration[$"SensorsIntegration:{key}"] ?? fallback;

        // GET: Tests
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Experiments");
        }

        // GET: Tests/Experiment/5
        public IActionResult Experiment(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUserId = User.GetUserId();

            if (!db.UserExperiments.Any(ue => ue.UserId == currentUserId && ue.ExperimentId == id))
            {
                return NotFound();
            }

            var userExperimentTestsNames = db.Tests.
                Where(t => t.ExperimentId == id
                && db.UserExperiments.Any(ue => ue.UserId == currentUserId && ue.ExperimentId == t.ExperimentId)).
                Select(t => new TestNameViewModel { TestId = t.TestId, Name = t.Name }).ToList();

            ViewBag.ExperimentName = db.Experiments.FirstOrDefault(e => e.ExperimentId == id)?.Name;
            ViewBag.ExperimentId = id;

            return View(userExperimentTestsNames);
        }

        // GET: Tests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testVm = await db.Tests.
                Select(m =>
                new TestDetailsViewModel
                {
                    TestId = m.TestId,
                    Name = m.Name,
                    Metadata = m.Metadata,
                    StartedTime = m.StartedTime,
                    EndedTime = m.EndedTime,
                    ExperimentId = m.ExperimentId
                }).
                FirstOrDefaultAsync(m => m.TestId == id);

            if (testVm == null)
            {
                return NotFound();
            }

            if (!DoesUserHaveAccess(testVm.ExperimentId))
            {
                return NotFound();
            }

            testVm.ExperimentName = db.Experiments.FirstOrDefault(m => m.ExperimentId == testVm.ExperimentId)?.Name;
            testVm.ExperimentSensorId = db.ExperimentSensors.FirstOrDefault(m => m.ExperimentId == testVm.ExperimentId)?.SensorId ?? 0;
            testVm.ExperimentSensorName = db.Sensors.FirstOrDefault(m => m.SensorId == testVm.ExperimentSensorId)?.Name;

            return View(testVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Download([Bind("TestId,StartedTime,EndedTime,ExperimentSensorId")] TestDownloadViewModel testVm)
        {
            var test = await db.Tests.FirstOrDefaultAsync(t => t.TestId == testVm.TestId);
            if (test == null || !DoesUserHaveAccess(test.ExperimentId))
            {
                return NotFound();
            }

            var sensor = await db.Sensors.FirstOrDefaultAsync(m => m.SensorId == testVm.ExperimentSensorId);
            if (sensor == null)
            {
                return NotFound();
            }

            const string dirPath = "experiments-data";
            string dateTimePattern = "yyyy-MM-dd_HH-mm-ss";
            DateTime endedTime = testVm.EndedTime ?? DateTime.UtcNow;
            string fileName = Path.Combine(
                dirPath,
                $"Test-{testVm.TestId} outputs_from_{testVm.StartedTime.ToString(dateTimePattern)}_to_{endedTime.ToString(dateTimePattern)}.json");

            if (!System.IO.File.Exists(fileName))
            {
                if (!SensorsIntegrationEnabled)
                {
                    return Problem(statusCode: Status503, detail: "SensorOutputParser не настроен — см. README, раздел RDMS.");
                }

                var parserPath = ResolveSensorTool("SensorOutputParserPath", "SensorOutputParser/SensorOutputParser");
                if (!System.IO.File.Exists(parserPath))
                {
                    return Problem(statusCode: Status503, detail: "SensorOutputParser не найден — см. README, раздел RDMS.");
                }

                var parserArgs = CommandBuilder.BuildSensorOutputParserStartCommand(
                    testVm.TestId, testVm.StartedTime, endedTime, sensor.IpAddress, sensor.Port, dirPath);

                StartSensorProcess(parserPath, parserArgs);
            }

            string contentType = "application/json";
            return File(fileName, contentType, Path.GetFileName(fileName));
        }

        // GET: Tests/Create/ExperimentId
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1305:Укажите IFormatProvider", Justification = "<Ожидание>")]
        public IActionResult Create(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            if (!DoesUserHaveAccess(Convert.ToInt32(id)))
            {
                return NotFound();
            }

            var experimentVm = db.Experiments.
                Select(m =>
                new ExperimentNameViewModel
                {
                    ExperimentId = m.ExperimentId,
                    Name = m.Name
                }).
                FirstOrDefault(m => m.ExperimentId == id);

            if (experimentVm == null)
            {
                return NotFound();
            }

            TestCreateViewModel testVm = new TestCreateViewModel
            {
                ExperimentId = experimentVm.ExperimentId,
                ExperimentName = experimentVm.Name,
                ExperimentSensorId = db.ExperimentSensors.FirstOrDefault(m => m.ExperimentId == experimentVm.ExperimentId)?.SensorId ?? 0,
            };
            testVm.ExperimentSensorName = db.Sensors.FirstOrDefault(m => m.SensorId == testVm.ExperimentSensorId)?.Name;

            return View(testVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Metadata,DurationSeconds,ExperimentId,ExperimentName,ExperimentSensorName")] TestCreateViewModel testVm)
        {
            if (!DoesUserHaveAccess(testVm.ExperimentId))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                Tests test = new Tests
                {
                    Name = testVm.Name,
                    Metadata = testVm.Metadata,
                    ExperimentId = testVm.ExperimentId,
                    StartedTime = DateTime.UtcNow
                };
                test.EndedTime = test.StartedTime.AddSeconds(testVm.DurationSeconds);

                db.Add(test);
                await db.SaveChangesAsync();

                var sensorId = db.ExperimentSensors.FirstOrDefault(m => m.ExperimentId == test.ExperimentId)?.SensorId ?? 0;
                var sensor = await db.Sensors.FirstOrDefaultAsync(m => m.SensorId == sensorId);
                if (!SensorsIntegrationEnabled)
                {
                    return Problem(statusCode: Status503, detail: "SensorListener не настроен — см. README, раздел RDMS.");
                }

                var listenerPath = ResolveSensorTool("SensorListenerPath", "SensorListener/SensorListener");
                if (!System.IO.File.Exists(listenerPath))
                {
                    return Problem(statusCode: Status503, detail: "SensorListener не найден — см. README, раздел RDMS.");
                }

                var listenerArgs = CommandBuilder.BuildSensorListenerStartCommand(
                    test.TestId, sensor.IpAddress, sensor.Port, testVm.DurationSeconds);

                StartSensorProcess(listenerPath, listenerArgs);

                testVm.StartedTime = test.StartedTime;
                return View("Measurement", testVm);
            }

            return View(testVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Measurement(TestCreateViewModel testVm)
        {
            return View(testVm);
        }

        // GET: Tests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            TestEditViewModel testVm = await db.Tests.Select(m =>
            new TestEditViewModel
            {
                TestId = m.TestId,
                Name = m.Name,
                Metadata = m.Metadata,
                StartedTime = m.StartedTime,
                EndedTime = m.EndedTime,
                ExperimentId = m.ExperimentId
            }).FirstOrDefaultAsync(m => m.TestId == id);

            if (testVm == null)
            {
                return NotFound();
            }

            if (!DoesUserHaveAccess(testVm.ExperimentId))
            {
                return NotFound();
            }

            testVm.ExperimentName = db.Experiments.FirstOrDefault(m => m.ExperimentId == testVm.ExperimentId)?.Name;
            testVm.ExperimentSensorId = db.ExperimentSensors.FirstOrDefault(m => m.ExperimentId == testVm.ExperimentId)?.SensorId ?? 0;
            testVm.ExperimentSensorName = db.Sensors.FirstOrDefault(m => m.SensorId == testVm.ExperimentSensorId)?.Name;

            return View(testVm);
        }

        // POST: Tests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Проверить аргументы или открытые методы", Justification = "<Ожидание>")]
        public async Task<IActionResult> Edit(int id, [Bind("TestId,Name,Metadata,ExperimentId")] Tests test)
        {
            if (id != test.TestId)
            {
                return NotFound();
            }

            if (!DoesUserHaveAccess(test.ExperimentId))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    db.Update(test);
                    await db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TestsExists(test.TestId))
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

            return View(test);
        }

        // GET: Tests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testVm = await db.Tests.
                Select(m =>
                new TestDeleteViewModel
                {
                    TestId = m.TestId,
                    Name = m.Name,
                    Metadata = m.Metadata,
                    StartedTime = m.StartedTime,
                    EndedTime = m.EndedTime,
                    ExperimentId = m.ExperimentId
                }).
                FirstOrDefaultAsync(m => m.TestId == id);

            if (testVm == null)
            {
                return NotFound();
            }

            if (!DoesUserHaveAccess(testVm.ExperimentId))
            {
                return NotFound();
            }

            testVm.ExperimentName = db.Experiments.FirstOrDefault(m => m.ExperimentId == testVm.ExperimentId)?.Name;
            testVm.ExperimentSensorId = db.ExperimentSensors.FirstOrDefault(m => m.ExperimentId == testVm.ExperimentId)?.SensorId ?? 0;
            testVm.ExperimentSensorName = db.Sensors.FirstOrDefault(m => m.SensorId == testVm.ExperimentSensorId)?.Name;

            return View(testVm);
        }

        // POST: Tests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var test = await db.Tests.FindAsync(id);
            var experimentId = test.ExperimentId;

            db.Tests.Remove(test);
            await db.SaveChangesAsync();

            return RedirectToAction("Experiment", new { id = experimentId });
        }

        private bool TestsExists(int id)
        {
            return db.Tests.Any(t => t.TestId == id);
        }

        private const int Status503 = 503;

        private static void StartSensorProcess(string path, IReadOnlyList<string> arguments)
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = false
            };
            foreach (var a in arguments)
            {
                psi.ArgumentList.Add(a);
            }
            System.Diagnostics.Process.Start(psi);
        }

        private bool DoesUserHaveAccess(int experimentId)
        {
            var currentUserId = User.GetUserId();
            return db.UserExperiments.Any(ue => ue.UserId == currentUserId && ue.ExperimentId == experimentId);
        }
    }
}

using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interfaces;
using AM.ApplicationCore.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Numerics;

namespace AM.UI.WEB.Controllers
{
    public class FlightController : Controller
    {
        private readonly IServiceFlight flightService;
        private readonly IServicePlane planeService;
        public FlightController(IServiceFlight flightService, IServicePlane planeService)
        {
            this.flightService = flightService;
            this.planeService = planeService;

        }
        // GET: FlightController
        public ActionResult Index(DateTime? dateDepart)
        {
            if (dateDepart == null)
            {

                return View(flightService.GetMany().ToList());

            }
            else
            {
                return View(flightService.GetFlightByDate((DateTime)dateDepart));

            }
        }


        // GET: FlightController/Details/5
        public ActionResult Details(int id)
        {
            var flight = flightService.GetById(id);
            if (flight == null)
            {
                return NotFound();
            }
            return View(flight);
        }

        // GET: FlightController/Create
        public ActionResult Create()
        {
            ViewBag.PlaneId = new SelectList(planeService.GetMany().ToList(), "PlaneId", "ManufactureDate");
            return View();
        }

        // POST: FlightController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Flight flight, IFormFile AirlineImage)
        {

            try
            {
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", AirlineImage.FileName);
                    Stream stream = new FileStream(path, FileMode.Create);
                    AirlineImage.CopyTo(stream);
                    flight.Airline = AirlineImage.FileName;
                }
                flightService.Add(flight);
                flightService.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FlightController/Edit/5
        public ActionResult Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flight = flightService.GetById((int)id);

            if (flight == null)
            {
                return NotFound();
            }
            ViewBag.PlaneId = new SelectList(planeService.GetMany().ToList(), "PlaneId", "ManufactureDate", flight.PlaneId);
            return View(flight);
        }

        // POST: FlightController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Flight flight, IFormFile AirlineImage)
        {
            try
            {
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", AirlineImage.FileName);
                    Stream stream = new FileStream(path, FileMode.Create);
                    AirlineImage.CopyTo(stream);
                    flight.Airline = AirlineImage.FileName;
                }
                flightService.Update(flight);
                flightService.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(flight);
            }
        }

        // GET: FlightController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flight = flightService.GetById((int)id);

            if (flight == null)
            {
                return NotFound();
            }

            return View(flight);
        }

        // POST: FlightController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var plane = flightService.GetById(id);
                flightService.Delete(plane);
                flightService.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
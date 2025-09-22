using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AM.UI.WEB.Controllers
{
    public class TicketController : Controller
    {
        private readonly IServiceTicket serviceTicket;
        private readonly IServiceFlight serviceFlight;
        private readonly IServicePassenger servicePassenger;
        public TicketController(IServiceTicket serviceTicket, IServiceFlight serviceFlight, IServicePassenger servicePassenger)
        {
            this.serviceTicket = serviceTicket;
            this.serviceFlight = serviceFlight;
            this.servicePassenger = servicePassenger;

        }
        // GET: TicketController
        public ActionResult Index()
        {
            return View(serviceTicket.GetMany().ToList());
        }

        // GET: TicketController/Details/5
        public ActionResult Details(int? PassengerFk, int? FlightFk)
        {
            if ((PassengerFk == null) | (FlightFk == null))
            {
                return NotFound();
            }

            var ticket = serviceTicket.GetMany().FirstOrDefault(m => m.PassengerFk == PassengerFk && m.FlightFk == FlightFk);

            if (ticket == null)
            {
                return NotFound();
            }
            //ViewBag.PassengerType = new SelectList(Enum.GetNames(typeof(PassengerType)));

            return View(ticket);
        }

        // GET: TicketController/Create
        public ActionResult Create()
        {
            ViewBag.PassengerFk = new SelectList(servicePassenger.GetMany(), "Id", "FullName.FirstName");
            ViewBag.FlightFk = new SelectList(serviceFlight.GetMany(), "FlightId", "Destination");
            return View();
        }

        // POST: TicketController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Ticket ticket)
        {
            try
            {
                serviceTicket.Add(ticket);
                serviceTicket.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TicketController/Edit/5
        public ActionResult Edit(int? PassengerFk, int? FlightFk)
        {
            if ((PassengerFk == null)| (FlightFk == null))
            {
                return NotFound();
            }

            var ticket = serviceTicket.GetMany().FirstOrDefault(m=> m.PassengerFk == PassengerFk && m.FlightFk==FlightFk);

            if (ticket == null)
            {
                return NotFound();
            }
            //ViewBag.PassengerType = new SelectList(Enum.GetNames(typeof(PassengerType)));

            return View(ticket);
        }

        // POST: TicketController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Ticket ticket)
        {
            try
            {
                serviceTicket.Update(ticket);
                serviceTicket.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TicketController/Delete/5
        public ActionResult Delete(int? PassengerFk, int? FlightFk)
        {
            if ((PassengerFk == null)| (FlightFk == null))
            {
                return NotFound();
            }

            var ticket = serviceTicket.GetMany().FirstOrDefault(m => m.PassengerFk == PassengerFk && m.FlightFk == FlightFk);

            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }

        // POST: TicketController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Ticket ticket)
        {
            try

            {
                serviceTicket.Delete(ticket);
                serviceTicket.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

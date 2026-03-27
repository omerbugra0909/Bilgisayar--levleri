using Microsoft.AspNetCore.Mvc;
using Bilgisayarİşlevleri.Models;
using Bilgisayarİşlevleri.Data;
using System.Collections.Generic;
using System.Linq;

namespace Bilgisayarİşlevleri.Controllers
{
    public class BilgisayarController : Controller
    {
        // MVC sayfalar için aynı saklanan veri kaynağını kullan

        // GET: Bilgisayar
        public IActionResult Index()
        {
            return View(Bilgisayarİşlevleri.Data.BilgisayarRepository.GetAll());
        }

        // GET: Bilgisayar/Details/5
        public IActionResult Details(int id)
        {
            var bilgisayar = Bilgisayarİşlevleri.Data.BilgisayarRepository.GetById(id);
            if (bilgisayar == null)
            {
                return NotFound();
            }
            return View(bilgisayar);
        }

        // GET: Bilgisayar/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Bilgisayar/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Bilgisayar bilgisayar)
        {
            if (ModelState.IsValid)
            {
                Bilgisayarİşlevleri.Data.BilgisayarRepository.Add(bilgisayar);
                return RedirectToAction(nameof(Index));
            }
            return View(bilgisayar);
        }

        // GET: Bilgisayar/Edit/5
        public IActionResult Edit(int id)
        {
            var bilgisayar = Bilgisayarİşlevleri.Data.BilgisayarRepository.GetById(id);
            if (bilgisayar == null)
            {
                return NotFound();
            }
            return View(bilgisayar);
        }

        // POST: Bilgisayar/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Bilgisayar bilgisayar)
        {
            if (id != bilgisayar.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                Bilgisayarİşlevleri.Data.BilgisayarRepository.Update(id, bilgisayar);
                return RedirectToAction(nameof(Index));
            }
            return View(bilgisayar);
        }

        // GET: Bilgisayar/Delete/5
        public IActionResult Delete(int id)
        {
            var bilgisayar = Bilgisayarİşlevleri.Data.BilgisayarRepository.GetById(id);
            if (bilgisayar == null)
            {
                return NotFound();
            }
            return View(bilgisayar);
        }

        // POST: Bilgisayar/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            Bilgisayarİşlevleri.Data.BilgisayarRepository.Remove(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
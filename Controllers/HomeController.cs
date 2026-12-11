using Microsoft.AspNetCore.Mvc;
using teste.Models;
using teste.Data;
using Microsoft.EntityFrameworkCore;

namespace teste.Controllers
{
    public class HomeController:Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db=db;
        }

        public async Task<IActionResult> Index(string? termo)
        {
            List<Servico> servicosFiltrados;

            if (!string.IsNullOrWhiteSpace(termo))
            {
                servicosFiltrados=await _db.Servicos.Where(s=>s.Nome.Contains(termo)||s.Descricao.Contains(termo))
                    .ToListAsync();
            }
            else
            {
                servicosFiltrados=await _db.Servicos.ToListAsync();
            }

            Promocao promocao=new Promocao
            {
                Nome="hhh",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Desconto=20
            };

            HomeViewModel dados=new HomeViewModel
            {
                Servicos=servicosFiltrados,
                Promocao=promocao,
                Termo=termo??""
            };

            return View(dados);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Servico servico)
        {
            if (!ModelState.IsValid)
            {
                return View(servico);
            }

            _db.Servicos.Add(servico);

            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Servico? servico=await _db.Servicos.FindAsync(id);

            if (servico==null)
            {
                return NotFound();
            }

            return View(servico);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Servico servico)
        {
            if (id!=servico.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(servico);
            }

            Servico? servicoExistente=await _db.Servicos.FindAsync(id);

            if (servicoExistente==null)
            {
                return NotFound();
            }

            servicoExistente.Nome=servico.Nome;
            servicoExistente.Descricao=servico.Descricao;
            servicoExistente.Preco=servico.Preco;

            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Servico? servico=await _db.Servicos.FindAsync(id);

            if (servico==null)
            {
                return NotFound();
            }

            return View(servico);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            Servico? servico=await _db.Servicos.FindAsync(id);

            if (servico==null)
            {
                return NotFound();
            }

            _db.Servicos.Remove(servico);

            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public IActionResult Sobre()
        {
            return View();
        }

        public IActionResult Servicos()
        {
            return View();
        }

        public IActionResult Registro()
        {
            return View();
        }
    }
}
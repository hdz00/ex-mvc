using Microsoft.AspNetCore.Mvc;
using teste.Models;
using teste.Data;

namespace teste.Controllers
{
    public class HomeController:Controller
    {
        public IActionResult Index(string? termo)
        {
            List<Servico> servicosFiltrados=new List<Servico>();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                foreach (var servico in ServicosData.Servicos)
                {
                    if (servico.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase)||servico.Descricao.Contains(termo, StringComparison.OrdinalIgnoreCase))
                    {
                        servicosFiltrados.Add(servico);
                    }
                }
            }
            else
            {
                servicosFiltrados=ServicosData.Servicos;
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
        public IActionResult Create(Servico servico)
        {
            if (!ModelState.IsValid)
            {
                return View(servico);
            }

            servico.Id=ServicosData.ProximoId++;

            ServicosData.Servicos.Add(servico);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Servico? servico=ServicosData.Servicos.FirstOrDefault(s=>s.Id==id);

            if (servico==null)
            {
                return NotFound();
            }

            return View(servico);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Servico servico)
        {
            if (id!=servico.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(servico);
            }

            Servico? servicoExistente=ServicosData.Servicos.FirstOrDefault(s=>s.Id==id);

            if (servicoExistente==null)
            {
                return NotFound();
            }

            servicoExistente.Nome=servico.Nome;
            servicoExistente.Descricao=servico.Descricao;
            servicoExistente.Preco=servico.Preco;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Servico? servico = ServicosData.Servicos.FirstOrDefault(s=>s.Id==id);

            if (servico==null)
            {
                return NotFound();
            }

            return View(servico);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            Servico? servico=ServicosData.Servicos.FirstOrDefault(s=>s.Id==id);

            if (servico==null)
            {
                return NotFound();
            }

            ServicosData.Servicos.Remove(servico);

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
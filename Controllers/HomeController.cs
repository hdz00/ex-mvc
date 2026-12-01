using Microsoft.AspNetCore.Mvc;
using teste.Models;

namespace teste.Controllers
{
    public class HomeController:Controller
    {
        private static List<Servico> servicos=new List<Servico>
        {
            new Servico
            {
                Id=1,
                Nome="xxx",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=500
            },

            new Servico
            {
                Id=2,
                Nome="yyy",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=200
            },

            new Servico
            {
                Id=3,
                Nome="zzz",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=150
            },

            new Servico
            {
                Id=4,
                Nome="aaa",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=100
            },

            new Servico
            {
                Id=5,
                Nome="bbb",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=50
            }
        };

        private static int proximoId=6;

        public IActionResult Index(string? termo)
        {
            List<Servico> servicosFiltrados=new List<Servico>();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                foreach (var servico in servicos)
                {
                    if (servico.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase)||servico.Descricao.Contains(termo, StringComparison.OrdinalIgnoreCase))
                    {
                        servicosFiltrados.Add(servico);
                    }
                }
            }
            else
            {
                servicosFiltrados=servicos;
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

            servico.Id=proximoId++;

            servicos.Add(servico);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Servico? servico=servicos.FirstOrDefault(s=>s.Id==id);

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

            Servico? servicoExistente=servicos.FirstOrDefault(s=>s.Id==id);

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
            Servico? servico=servicos.FirstOrDefault(s=>s.Id==id);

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
            Servico? servico=servicos.FirstOrDefault(s=>s.Id==id);

            if (servico==null)
            {
                return NotFound();
            }

            servicos.Remove(servico);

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
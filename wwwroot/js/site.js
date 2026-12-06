const Botao=document.getElementById("Botao");

if (Botao)
{
    Botao.addEventListener("click", function()
    {
        document.getElementById("mensagem").textContent = "ola";
    });
}

const form=document.getElementById("form");

if (form)
{
    form.addEventListener("submit", function(event)
    {
        event.preventDefault();

        const nome=document.getElementById("nome").value;

        alert("obrigado "+nome+" voce foi registrado");

        form.reset();
    });
}

const destaque=document.getElementById("destaque");

if (destaque)
{
    const botaoDestaque=document.getElementById("botaoDestaque");
    const nome=document.getElementById("destaqueNome");
    const descricao=document.getElementById("destaqueDescricao");
    const preco=document.getElementById("destaquePreco");
    const idElemento=document.getElementById("destaqueId");
    const ids=destaque.dataset.ids
        .split(",")
        .filter(id=>id!=="")
        .map(Number);


    async function carregarDestaque()
    {
        if (ids.length===0)
        {
            nome.textContent="não existem serviços disponíveis";
            descricao.textContent="";
            preco.textContent="";
            idElemento.textContent="";

            return;
        }

        const indiceAleatorio=Math.floor(Math.random()*ids.length);
        const idAleatorio=ids[indiceAleatorio];

        try
        {
            const resposta=await fetch(`/api/Servicos/${idAleatorio}`);

            if (!resposta.ok)
            {
                throw new Error("Erro ao obter o serviço");
            }

            const servico=await resposta.json();

            nome.textContent=servico.nome;

            descricao.textContent=servico.descricao;

            preco.textContent=servico.preco.toLocaleString("pt-PT", 
            {
                style: "currency",
                currency: "EUR"
            });

            idElemento.textContent=servico.id;
        }
        catch (erro)
        {
            console.error(erro);

            nome.textContent="não foi possível carregar o serviço";

            descricao.textContent="";
            preco.textContent="";
            idElemento.textContent="";
        }
    }

    botaoDestaque.addEventListener("click", carregarDestaque);

    carregarDestaque();
}
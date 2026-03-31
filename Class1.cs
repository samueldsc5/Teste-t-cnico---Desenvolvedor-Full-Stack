using System;

async function buscarPessoas()
{
    const response = await fetch("https://localhost:xxxx/api/pessoas");

    const dados = await response.json();

    console.log(dados);
}
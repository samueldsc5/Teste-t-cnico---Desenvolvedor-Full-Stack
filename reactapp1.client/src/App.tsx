import './App.css';



function App() {
    // cria o botão
    const botao = document.createElement("button");

    // define texto
    botao.innerText = "Clique aqui";

    // ação ao clicar
    botao.addEventListener("click", () => {
        alert("Você clicou!");
    });

    // adiciona na página
    document.body.appendChild(botao);
}

export default App;
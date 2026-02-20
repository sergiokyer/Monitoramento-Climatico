# 🌦️ ClimaTrack - Monitoramento Climático (Curitiba/PR)

Este sistema automatiza o rastreio da temperatura em Curitiba, realizando coletas programadas e gerando um histórico visual para análise de oscilações térmicas. O projeto foca em código limpo, processamento assíncrono e uma interface leve sem dependências de frameworks externos.

## 🚀 Arquitetura e Decisões Técnicas

- **Backend (Minimal API):** Desenvolvido em .NET 9, focado em alta performance e baixo overhead.
- **Worker Service:** Implementação de `IHostedService` que realiza a coleta automática de dados a cada 15 minutos, garantindo a atualização constante do banco.
- **Persistência (EF Core In-Memory):** Utilização de banco de dados em memória para agilidade em ambiente de teste, permitindo consultas e filtros de data.
- **Frontend:** Single Page Application (SPA) desenvolvida com **JavaScript Vanilla** e **CSS3 (Fonte Montserrat)**. A escolha por não utilizar frameworks pesados foi estratégica para atender ao requisito de leveza e customização total do layout.
- **Gráficos:** Integração com Chart.js para visualização temporal das oscilações de temperatura.

## 🛠️ Tecnologias Utilizadas

* ASP.NET Core 9 (Minimal APIs)
* Entity Framework Core In-Memory
* XUnit (Testes Unitários)
* Chart.js & Google Fonts (Montserrat)

## 📦 Como Executar a Aplicação

1.  **Pré-requisitos:** Ter o SDK do .NET 9 instalado.
2.  **Execução:** Na raiz do projeto, execute o comando:
    ```bash
    dotnet run --project src/DashboardClima.Api/DashboardClima.Api.csproj
    ```
3.  **Acesso:** Abra o navegador em `http://localhost:5181` (ou a porta indicada no terminal).

## 🧪 Suíte de Testes

Para garantir a integridade da persistência dos dados e cálculos estatísticos, execute:
```bash
dotnet test
💰 InvestSmart API

Uma API REST desenvolvida em **.NET** para simulação e gerenciamento de investimentos, com foco em boas práticas de arquitetura, organização de código e aplicação de regras de negócio reais.

---

🚀 Sobre o projeto

O **InvestSmart API** foi criado com o objetivo de simular diferentes tipos de investimentos e permitir o gerenciamento completo dessas aplicações.

Mais do que um CRUD simples, a API aplica **lógica de negócio**, calculando automaticamente o rendimento com base no tipo de investimento escolhido.

---

🧠 Funcionalidades

✔ Cadastro de investimentos
✔ Listagem de investimentos
✔ Atualização de dados
✔ Exclusão de registros
✔ Simulação de investimento (sem salvar no banco)
✔ Cálculo automático de juros compostos
✔ Diferentes tipos de investimento com taxas específicas

---

📊 Tipos de investimento

- CDB
- LCI
- Tesouro Direto
- Criptomoedas

Cada tipo possui uma taxa de rendimento diferente, tornando a simulação mais próxima da realidade.

---

🏗️ Tecnologias utilizadas

- C#
- .NET 8
- Entity Framework Core
- SQL Server
- Swagger (OpenAPI)

---

📂 Estrutura do projeto

```bash
InvestSmart.API
├── Controllers
├── Models
├── DTOs
├── Enums
├── Data
└── Program.cs
```

---

🔄 Endpoints principais

| Método | Rota                   | Descrição                    |
| ------ | ---------------------- | ---------------------------- |
| GET    | /Investimentos         | Lista todos os investimentos |
| POST   | /Investimentos         | Cria um novo investimento    |
| PUT    | /Investimentos/{id}    | Atualiza um investimento     |
| DELETE | /Investimentos/{id}    | Remove um investimento       |
| POST   | /Investimentos/simular | Simula um investimento       |

---

🧪 Exemplo de requisição

```json
{
  "nome": "CDB",
  "valorInicial": 1000,
  "tempoMeses": 12,
  "tipo": 1
}
```

---

📈 Regra de negócio

A API calcula automaticamente:

- Valor final do investimento
- Lucro obtido

Utilizando juros compostos com base no tipo escolhido.

---

💡 Diferenciais do projeto

- Separação de responsabilidades (Controller, Model, DTO)
- Uso de Enum para regras de negócio
- Cálculo dinâmico baseado no tipo de investimento
- Endpoint de simulação sem persistência
- Integração com banco de dados relacional

---

🧠 Aprendizados

Durante o desenvolvimento deste projeto, foram praticados:

- Criação de APIs REST
- Integração com banco de dados usando ORM
- Estruturação de projetos backend
- Implementação de regras de negócio reais
- Boas práticas de organização de código

---

🚀 Como executar o projeto

1. Clone o repositório
2. Abra o projeto no VS Code
3. Execute o comando:

```bash
dotnet run
```

4. Após iniciar, acesse no navegador:

```bash
https://localhost:{porta}/swagger
```

👉 A porta será exibida no terminal ao rodar o projeto.

⚠️ Este projeto roda localmente. Para testá-lo, é necessário executá-lo na sua própria máquina.

---

👩‍💻 Sobre mim

Desenvolvido por **Ana Beatriz Victorio**, com foco em desenvolvimento backend e criação de soluções que resolvem problemas reais.

---

📌 Observação

Este projeto faz parte do meu processo de aprendizado e evolução como desenvolvedora, buscando aplicar boas práticas e construir soluções cada vez mais completas.

---

⭐ Se você gostou do projeto, fique à vontade para dar uma estrela!

API de Consulta de CEP - .NET 8 e MySQL
Este projeto é uma API RESTful construída em .NET 8 que consome o serviço ViaCEP para buscar informações de endereçamento. As consultas bem-sucedidas são persistidas em um banco de dados MySQL para histórico e cache.

A aplicação utiliza uma arquitetura em camadas (Domain, Repository, Service, API) e Entity Framework Core para a comunicação com o banco de dados.

✨ Features
Consulta de CEP: Busca dados de endereço completos a partir de um CEP.

Persistência de Dados: Salva cada nova consulta no banco de dados MySQL.

Cache de Banco de Dados: Antes de consultar o ViaCEP, verifica se o CEP já existe no banco, evitando chamadas externas duplicadas.

Validação: Remove formatação (hífens, espaços) e valida se o CEP possui 8 dígitos.

Arquitetura Limpa: Projeto dividido em camadas para separação de responsabilidades.

Containerização: Configuração pronta para rodar o banco de dados MySQL com Docker.

🛠️ Tecnologias Utilizadas
.NET 8 (Web API)

Entity Framework Core 8 (ORM)

Pomelo.EntityFrameworkCore.MySql (Driver MySQL para EF Core)

Docker & Docker Compose

Swashbuckle (Swagger) (Para documentação e teste de API)

🚀 Como Executar
Você precisará do .NET 8 SDK e do Docker Desktop instalados.

1. Clonar o Repositório
Bash

git clone https://github.com/Minks2/consumo-via-cep.git
cd consumo-via-cep
2. Iniciar o Banco de Dados (Docker)
O projeto inclui um arquivo docker-compose.yml que sobe uma instância do MySQL pronta para uso.

Bash

docker-compose up -d
Nota: Isso irá criar um banco de dados chamado dbcep rodando em localhost:3306. As credenciais (definidas no docker-compose.yml e appsettings.json) são:

Usuário: root

Senha: root

3. Aplicar as Migrations (Criar a Tabela)
Com o banco rodando, precisamos que o Entity Framework crie as tabelas. Navegue até o projeto de API (cep-api) e rode o comando de database update.

Bash

# Navegue até a pasta da API
cd cep-api

# Aplica as migrations que já estão no projeto Repository
dotnet ef database update --startup-project ../cep-api/ --project ../Repository/
Aviso: Se você modificar a classe Cep.cs ou AppDbContext.cs, precisará criar uma nova migration. Exclua a pasta Migrations em Repository e rode: dotnet ef migrations add InitialCreate --startup-project ../cep-api/ --project ../Repository/ E depois rode o database update novamente.

4. Rodar a Aplicação
Ainda dentro da pasta cep-api, execute a aplicação:

Bash

dotnet run
A API estará disponível. Abra o Swagger no seu navegador para testar (geralmente http://localhost:5123/swagger ou https://localhost:7123/swagger).

📖 Endpoints da API
1. Consultar e Salvar um CEP
Realiza a consulta no ViaCEP. Se o CEP for válido e não estiver no banco, ele é salvo. Se já estiver no banco, retorna os dados salvos.

Endpoint: POST /api/cep

Body (Request):

JSON

{
    "cep": "01310-100"
}
Response (Success 200 OK): (Nota: cepCode é o nome da propriedade no seu Domínio)

JSON

{
    "id": 1,
    "cepCode": "01310100",
    "logradouro": "Avenida Paulista",
    "complemento": "de 611 a 1009 - lado ímpar",
    "bairro": "Bela Vista",
    "localidade": "São Paulo",
    "uf": "SP",
    "ibge": "3550308",
    "gia": "1004",
    "ddd": "11",
    "siafi": "7107",
    "dataConsulta": "2025-10-29T18:50:00.123Z"
}
Response (Error 404 Not Found): (Caso o CEP seja inválido ou não encontrado)

JSON

{
    "message": "CEP não encontrado."
}
2. Listar todos os CEPs Salvos
Retorna uma lista de todos os CEPs que já foram consultados e salvos no banco de dados.

Endpoint: GET /api/cep

Response (Success 200 OK):

JSON

[
    {
        "id": 1,
        "cepCode": "01310100",
        "logradouro": "Avenida Paulista",
        "complemento": "de 611 a 1009 - lado ímpar",
        "bairro": "Bela Vista",
        "localidade": "São Paulo",
        "uf": "SP",
        "ibge": "3550308",
        "gia": "1004",
        "ddd": "11",
        "siafi": "7107",
        "dataConsulta": "2025-10-29T18:50:00.123Z"
    }
]

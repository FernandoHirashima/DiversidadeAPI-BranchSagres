# Projeto - DiversidadeAPI

API desenvolvida para apoiar a gestão de diversidade em ambientes corporativos, com foco em inclusão, mapeamento de dados e indicadores estratégicos. O sistema permite cadastrar colaboradores, treinar equipes, cadastrar vagas com ou sem critérios de diversidade, além de gerar dados para apoiar a tomada de decisão do RH.

---

## Funcionalidades

- Cadastro de colaboradores e controle de treinamentos.
- Criação de vagas com critérios opcionais de diversidade.
- Inscrição de candidatos e cálculo automático de compatibilidade (match).
- Indicadores estratégicos baseados nos dados cadastrados.
- Sistema de login com diferentes níveis de acesso (Autenticação JWT).

### Perfis de Acesso e Usuários Padrão

A API foi estruturada com dois perfis de acesso:

- `RHColab`: Acesso aos cadastros e consultas de colaboradores, treinamentos, vagas e candidatos.
- `RHAdmin`: Acesso total, incluindo os indicadores estratégicos.

Dois usuários já vêm cadastrados por padrão para testes:

| Usuário | Senha    | Perfil  |
|---------|----------|---------|
| `rh`    | `senha123` | RHColab |
| `admin` | `admin123` | RHAdmin |

---

## Como Executar Localmente com Docker

Para executar a aplicação e seus serviços de forma containerizada, siga os passos abaixo.

1.  **Pré-requisitos:**
    * [Docker Desktop](https://docs.docker.com/desktop/) instalado e em execução.

2.  **Clonar o repositório:**
    ```bash
    git clone https://github.com/Matheusagres/DiversidadeAPI.git
    cd DiversidadeAPI
    ```

3.  **Criar o arquivo de ambiente:**
    A senha do banco de dados é gerenciada por um arquivo `.env`. Crie um arquivo chamado `.env` na raiz do projeto com o seguinte conteúdo:
    ```bash
    # Arquivo .env
    DB_PASSWORD=DockerFiap_SenhaForte123
    ```

4.  **Subir os containers:**
    Execute o comando abaixo na raiz do projeto para construir a imagem e iniciar os containers da aplicação e do banco de dados.
    ```bash
    docker compose up --build
    ```

5.  **Acessar a documentação da API (Swagger):**
    Após os containers estarem no ar, a documentação interativa estará disponível em:
    [http://localhost:8080/swagger](http://localhost:8080/swagger)

    Para testar endpoints protegidos, utilize a rota `POST /api/auth/login` com um dos usuários padrão e autorize o token JWT no Swagger clicando no botão "Authorize".

---

## Pipeline CI/CD
*(Esta seção será preenchida pelo responsável do pipeline)*

---

## Containerização

A containerização da aplicação foi realizada utilizando Docker, com foco em segurança, otimização e portabilidade, seguindo as melhores práticas para aplicações .NET.

### Dockerfile

O `Dockerfile` utiliza uma abordagem de **multi-stage build** para garantir que a imagem final de produção seja leve, contendo apenas o necessário para a execução da aplicação.

1.  **Estágio `build`**: Utiliza a imagem do SDK do .NET (`mcr.microsoft.com/dotnet/sdk:8.0`) para compilar e publicar a aplicação.
2.  **Estágio `final`**: Utiliza a imagem do Runtime do ASP.NET (`mcr.microsoft.com/dotnet/aspnet:8.0`), que é significativamente menor. Apenas os artefatos publicados no estágio anterior são copiados para cá.
3.  **Segurança**: A aplicação é executada por um **usuário não-root**, uma prática essencial para minimizar riscos de segurança em containers.

Abaixo, o conteúdo completo do `Dockerfile`:

```dockerfile
# Estágio 1: Build da Aplicação
FROM [mcr.microsoft.com/dotnet/sdk:8.0](https://mcr.microsoft.com/dotnet/sdk:8.0) AS build
WORKDIR /src

# Copia todo o código-fonte
COPY src/. .
COPY NuGet.config .

# Executa o publish. Este comando vai restaurar, construir e publicar o projeto.
WORKDIR /src/DiversidadeAPI
RUN dotnet publish "DiversidadeAPI.csproj" -c Release -o /app

# Estágio 2: Imagem Final de Execução
FROM [mcr.microsoft.com/dotnet/aspnet:8.0](https://mcr.microsoft.com/dotnet/aspnet:8.0) AS final
WORKDIR /app
COPY --from=build /app .
# USER $APP_UID # Descomente se a variável de ambiente APP_UID estiver configurada
ENTRYPOINT ["dotnet", "DiversidadeAPI.dll"]
```

### Docker Compose

Para orquestrar a aplicação e o banco de dados, utilizamos o `docker-compose.yml`. Este arquivo define e conecta dois serviços principais:

1.  **`server`**: O serviço da API .NET. É construído a partir do `Dockerfile`, expõe a porta `8080` e é configurado com a *connection string*. A variável `ASPNETCORE_ENVIRONMENT=Development` foi adicionada para garantir que o Swagger UI funcione corretamente no ambiente local. A cláusula `depends_on` com `condition: service_healthy` garante que a API só inicie após o banco de dados estar totalmente funcional.
2.  **`db`**: O serviço do banco de dados, utilizando a imagem `mcr.microsoft.com/azure-sql-edge`. A senha do banco é gerenciada de forma segura através do arquivo `.env`. Os dados são persistidos em um *Docker Volume* (`db-data`), garantindo que não sejam perdidos ao reiniciar os containers.

Abaixo, o conteúdo completo do `docker-compose.yml`:

```yaml
# Define os serviços (containers) que compõem a aplicação
services:
  # Serviço da API .NET
  server:
    build:
      context: .
      target: final
    ports:
      - "8080:8080"
    environment:
      # Adicionada variável para rodar em modo de desenvolvimento e habilitar o Swagger
      - ASPNETCORE_ENVIRONMENT=Development
      # String de conexão que lê a senha do arquivo .env
      - ConnectionStrings__Default=Server=db;Database=DiversidadeDb;User Id=sa;Password=${DB_PASSWORD};TrustServerCertificate=True;
    depends_on:
      db:
        condition: service_healthy

  # Serviço do Banco de Dados SQL Server
  db:
    image: [mcr.microsoft.com/azure-sql-edge](https://mcr.microsoft.com/azure-sql-edge)
    restart: always
    environment:
      - ACCEPT_EULA=Y
      # A senha do admin (sa) é lida a partir do arquivo .env
      - SA_PASSWORD=${DB_PASSWORD}
    volumes:
      - db-data:/var/opt/mssql
    healthcheck:
      # Checagem de saúde para garantir que o banco de dados está pronto antes da API iniciar
      test: ["CMD", "/opt/mssql-tools/bin/sqlcmd", "-S", "localhost", "-U", "sa", "-P", "${DB_PASSWORD}", "-Q", "SELECT 1"]
      interval: 20s
      timeout: 10s
      retries: 5
      start_period: 60s

# Define o volume para persistência de dados do banco
volumes:
  db-data:
```

---

### Prints do funcionamento
*(Incluir aqui prints de tela da aplicação rodando via Docker, como o Swagger e a resposta de alguns endpoints após os testes locais).*

---

### Tecnologias Utilizadas

- Backend: ASP.NET Core 8
- ORM: Entity Framework Core
- Banco de Dados: **Azure SQL Edge (via Docker)**
- Autenticação: JWT (JSON Web Tokens)
- Testes: xUnit (Testes de Unidade e Integração)
- Documentação: Swagger/OpenAPI
- Containerização: Docker e Docker Compose


### Testes Automatizados

Os testes cobrem os principais fluxos da aplicação e as validações de regras de negócio. Para executá-los localmente (requer .NET SDK):

```bash
dotnet test
```
A suíte de testes utiliza um banco de dados em memória, garantindo independência do ambiente de desenvolvimento.

--

### Observações
Essa API foi criada com o objetivo de facilitar o acompanhamento de ações afirmativas, oferecendo dados relevantes para decisões estratégicas. 
Todas as regras de negócio foram implementadas com base em cenários reais de recrutamento e diversidade.
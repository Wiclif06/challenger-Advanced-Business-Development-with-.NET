# AlwaysPet API - Advanced Business Development with .NET

## Integrante

Felipe Wiclif Leal da Silva rm563901


## Sobre o projeto

A AlwaysPet API é uma API RESTful desenvolvida em ASP.NET Core para apoiar a continuidade do cuidado veterinário.

A solução permite gerenciar tutores, pets, clínicas e consultas, mantendo dados organizados para acompanhamento preventivo, retornos, histórico clínico e gestão básica da jornada do pet.

O projeto foi estruturado para atender aos requisitos da disciplina **Advanced Business Development with .NET**, contemplando CRUD completo, rotas REST, retornos HTTP adequados, EF Core, integração preparada para Oracle, migrations e documentação Swagger.


## Tecnologias utilizadas

- ASP.NET Core 8
- C#
- Entity Framework Core
- Oracle Entity Framework Core
- Swagger / OpenAPI
- Banco Oracle XE
- Banco InMemory para teste local
- Migrations
- DTOs
- Data Annotations


## Benefícios para o negócio

- Centralização dos dados dos tutores e pets
- Histórico de consultas veterinárias
- Melhor acompanhamento preventivo
- Organização da jornada clínica do pet
- Base pronta para integração com aplicativo mobile e dashboard
- API documentada para testes e evolução futura


## Estrutura do projeto

```txt
AlwaysPet.Api/
│
├── Controllers/
│   ├── ClinicasController.cs
│   ├── ConsultasController.cs
│   ├── PetsController.cs
│   └── TutoresController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── DTOs/
│   ├── ClinicaDtos.cs
│   ├── ConsultaDtos.cs
│   ├── PetDtos.cs
│   └── TutorDtos.cs
│
├── Models/
│   ├── Clinica.cs
│   ├── Consulta.cs
│   ├── Pet.cs
│   └── Tutor.cs
│
├── Migrations/
├── postman/
├── docs/
├── Program.cs
├── appsettings.json
└── AlwaysPet.Api.csproj
```

## Entidades do domínio

### Tutor
Representa o responsável pelo pet.

### Pet
Representa o animal acompanhado pela plataforma.

### Clínica
Representa a clínica veterinária responsável pelos atendimentos.

### Consulta
Representa o histórico clínico e preventivo do pet.


## Endpoints principais

### Tutores

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/tutores` | Lista tutores |
| GET | `/api/tutores/{id}` | Busca tutor por ID |
| GET | `/api/tutores/email/{email}` | Busca tutor por e-mail |
| GET | `/api/tutores/buscar?nome=` | Busca tutor por nome |
| POST | `/api/tutores` | Cadastra tutor |
| PUT | `/api/tutores/{id}` | Atualiza tutor |
| DELETE | `/api/tutores/{id}` | Remove tutor |

### Pets

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/pets` | Lista pets |
| GET | `/api/pets/{id}` | Busca pet por ID |
| GET | `/api/pets/status/{status}` | Busca pet por status |
| POST | `/api/pets` | Cadastra pet |
| PUT | `/api/pets/{id}` | Atualiza pet |
| DELETE | `/api/pets/{id}` | Remove pet |

### Clínicas

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/clinicas` | Lista clínicas |
| GET | `/api/clinicas/{id}` | Busca clínica por ID |
| GET | `/api/clinicas/cidade/{cidade}` | Busca por cidade |
| GET | `/api/clinicas/especialidade/{especialidade}` | Busca por especialidade |
| GET | `/api/clinicas/buscar?termo=` | Busca por termo |
| POST | `/api/clinicas` | Cadastra clínica |
| PUT | `/api/clinicas/{id}` | Atualiza clínica |
| DELETE | `/api/clinicas/{id}` | Remove clínica |

### Consultas

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/consultas` | Lista consultas |
| GET | `/api/consultas/{id}` | Busca consulta por ID |
| GET | `/api/consultas/pet/{petId}` | Busca consultas por pet |
| GET | `/api/consultas/tipo/{tipo}` | Busca consultas por tipo |
| POST | `/api/consultas` | Cadastra consulta |
| PUT | `/api/consultas/{id}` | Atualiza consulta |
| DELETE | `/api/consultas/{id}` | Remove consulta |


## Exemplos de requisição

### Criar tutor

```json
{
  "nome": "Felipe Wiclif Leal da Silva",
  "email": "felipe@alwayspet.com",
  "telefone": "11916726091"
}
```

### Criar clínica

```json
{
  "nome": "AlwaysPet - Clinica",
  "cidade": "São Paulo",
  "especialidade": "Ortopedia",
  "telefone": "11916726091"
}
```

### Criar pet

```json
{
  "tutorId": 1,
  "nome": "Rex",
  "especie": "Cachorro",
  "raca": "Golden Retriever",
  "idade": 5,
  "status": "ATIVO"
}
```

### Criar consulta

```json
{
  "petId": 1,
  "clinicaId": 1,
  "dataConsulta": "2026-05-24T10:30:00",
  "tipo": "CHECKUP",
  "valor": 180.00,
  "observacao": "Consulta preventiva e acompanhamento geral."
}
```

# GIT

```text
https://github.com/Wiclif06/challenger-Advanced-Business-Development-with-.NET.git
```
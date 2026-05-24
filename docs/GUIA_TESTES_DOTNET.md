# Guia rápido de testes - AlwaysPet API

1. Execute `dotnet restore`.
2. Execute `dotnet run`.
3. Abra o Swagger em `http://localhost:5118/swagger`.
4. Teste os endpoints na seguinte ordem:
   - GET `/api/tutores`
   - POST `/api/tutores`
   - GET `/api/clinicas`
   - POST `/api/clinicas`
   - GET `/api/pets`
   - POST `/api/pets`
   - GET `/api/consultas`
   - POST `/api/consultas`
   - PUT em qualquer entidade cadastrada
   - DELETE em qualquer entidade cadastrada

## Pontos importantes para demonstrar

- Swagger carregando.
- Retorno 200 em GET.
- Retorno 201 em POST.
- Retorno 204 em DELETE.
- Retorno 404 quando buscar ID inexistente.
- Retorno 400 quando informar tutor, pet ou clínica inexistente.

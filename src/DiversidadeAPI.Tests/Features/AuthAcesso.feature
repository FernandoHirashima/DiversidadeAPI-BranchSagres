# language: pt
@api @auth
Funcionalidade: Autenticação JWT e controle de acesso por perfil
  Para proteger as rotas da DiversidadeAPI
  Como consumidor da API
  Eu quero autenticar e acessar recursos conforme meu perfil (RHAdmin ou RHColab)

  Contexto:
    Dado que a API está disponível em "http://localhost:5169"
    E que existe o usuário "admin" com senha "admin123" e perfil "RHAdmin"
    E que existe o usuário "rh" com senha "senha123" e perfil "RHColab"

  @happy_path
  Cenário: Login bem-sucedido gera token JWT para RHAdmin
    Quando eu fizer POST em "/api/auth/login" com o JSON:
      """
      { "username": "admin", "password": "admin123" }
      """
    Então a resposta deve ter status 200
    E o JSON de resposta deve conter os campos obrigatórios:
      | token |
      | role  |
    E o campo "role" deve ser exatamente "RHAdmin"
    E o contrato JSON deve atender ao schema:
      """
      {
        "$schema": "https://json-schema.org/draft/2020-12/schema",
        "type": "object",
        "required": ["token", "role"],
        "properties": {
          "token": { "type": "string", "minLength": 20 },
          "role":  { "type": "string", "enum": ["RHAdmin", "RHColab"] },
          "expiresAt": { "type": ["string","null"] }
        },
        "additionalProperties": true
      }
      """

  @sad_path
  Cenário: Login com credenciais inválidas deve ser rejeitado
    Quando eu fizer POST em "/api/auth/login" com o JSON:
      """
      { "username": "admin", "password": "errada" }
      """
    Então a resposta deve ter status 401
    E o JSON de resposta deve conter:
      """
      { "message": "Credenciais inválidas" }
      """

  @authorization
  Cenário: Acesso negado a /api/indicadores para perfil RHColab
    Dado que eu obtenha um token válido fazendo login como "rh" com senha "senha123"
    Quando eu fizer GET em "/api/indicadores" com header "Authorization: Bearer <token_rh>"
    Então a resposta deve ter status 403
    E o JSON de resposta deve conter:
      """
      { "message": "Acesso negado" }
      """
    E quando eu fizer login como "admin" com senha "admin123" e repetir o GET em "/api/indicadores"
    Então a resposta deve ter status 200

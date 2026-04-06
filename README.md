# uvv-devweb-back-aop3

Implementação de processamento assíncrono para a página principal de um e-commerce no Brasil usando:

- **Back-end:** C# (ASP.NET Core Minimal API)
- **Front-end:** JavaScript com `XMLHttpRequest`
- **Formato de troca:** JSON
- **Protocolo:** HTTP
- **Versionamento:** Git

## Estrutura

- `src/InteropEcommerceBR/Program.cs`: API REST simulando múltiplos serviços.
- `src/InteropEcommerceBR/Services/CatalogService.cs`: dados mockados de catálogo, estoque e preços.
- `src/InteropEcommerceBR/wwwroot/index.html`: página principal do e-commerce.
- `src/InteropEcommerceBR/wwwroot/js/main.js`: requisições assíncronas via `XMLHttpRequest`.

## Como executar (modo completo com API + front)

```bash
cd src/InteropEcommerceBR
dotnet run
```

Depois acesse a URL indicada no terminal (geralmente `http://localhost:5000` ou `http://localhost:5xxx`).

> **Importante:** não abra `index.html` com duplo clique (`file://`).
> Nesse modo, o navegador não consegue chamar as rotas `/api/...` corretamente.
> O front-end agora mostra um **preview local** com dados mockados para facilitar visualização, mas a integração real via XHR só funciona com servidor HTTP rodando.

## Endpoints REST

- `GET /api/v1/products/featured`
- `GET /api/v1/inventory/summary`
- `GET /api/v1/pricing/summary`

# Arquitetura — notas iniciais

## Visão geral

Marketplace C2C de artigos em segunda mão. MVP focado em:

- Registo/autenticação de utilizadores
- Publicação de anúncios (artigos) com fotos, categoria, preço, estado
- Pesquisa e filtros
- Mensagens entre comprador e vendedor

## Decisões

| Data | Decisão | Razão |
|------|---------|-------|
| 2026-08-30 | Backend em ASP.NET Core (C#) | Familiaridade da equipa, produtividade elevada para um protótipo |
| 2026-08-30 | PostgreSQL como base de dados | Melhor suporte JSON/full-text search nativo vs. MySQL |

## Próximos passos

- [ ] Modelo de dados inicial (Users, Items, Categories, Messages)
- [ ] Setup do projeto ASP.NET Core
- [ ] Autenticação (Identity + JWT)
- [ ] Endpoints CRUD de anúncios
- [ ] Pesquisa/filtros
- [ ] Mensagens (SignalR)
- [ ] Escolha e setup do frontend

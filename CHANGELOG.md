# Changelog

All notable changes to **Gerador de Loterias CAIXA** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Planned

- Nenhuma melhoria adicional aberta no roadmap 1.x.

## [1.3.0] - 2026-12-09

### Added

- Tema escuro completo na interface WinForms (janela, cards, inputs, resultados e header).
- Botão de alternância de tema no cabeçalho, localizado nos 5 idiomas.
- Persistência do tema escolhido via `settings.json` (`theme: light|dark`).

### Changed

- Versionamento do assembly para **1.3.0**.
- README e changelog atualizados com release notes da 1.3.0.

## [1.2.0] - 2026-12-09

### Added

- Persistência de preferências do usuário entre sessões (`IUserSettingsStore` + `JsonUserSettingsStore`).
- Arquivo local `%LocalAppData%/GeradorMegaSena/settings.json` com idioma, modalidade, picks, quantidade de jogadas, especial e tema.
- Restauração automática das preferências na inicialização da UI.
- Gravação ao trocar idioma/modalidade, ao gerar jogadas e ao fechar a aplicação.
- Testes de round-trip do store JSON.

### Changed

- `MainController` passa a orquestrar load/save de preferências.
- Versionamento do assembly para **1.2.0**.
- README e changelog atualizados com release notes da 1.2.0.

## [1.1.0] - 2026-12-09

### Added

- Modalidade **Super Sete** (7 colunas, 0–9, 1–3 números por coluna) com geração columnar dedicada.
- Modalidade **+Milionária** (6–12 números de 1–50 + 2–6 trevos de 1–6).
- Enum `LotteryPlayMode` (`Standard`, `Columnar`, `WithBonusPool`) no Domain.
- Métodos `GenerateColumnar` e `GenerateWithBonus` em `UniquePlayGenerator`.
- Cobertura de testes para catálogo e geradores das novas modalidades.
- Versionamento explícito no `.csproj` (`Version` / `InformationalVersion`).
- `CHANGELOG.md` e README profissional com badges, release notes e guia de contribuição.

### Changed

- Catálogo de jogos expandido de 7 para 9 modalidades.
- `GeneratePlaysUseCase` orquestra fluxos por modo de jogo (padrão, columnar, bônus).
- Validação combinatória adaptada para potências/colunas e produto matriz×trevos.

### Security

- Mantidos o limite de segurança de 100.000 jogadas e o short-circuit combinatório antes da geração.

## [1.0.0] - 2026-10-08

### Added

- Aplicação WinForms .NET 8 com arquitetura em camadas (Domain / Application / Infrastructure / Presentation).
- Modalidades iniciais: Mega-Sena, Lotofácil, Quina, Lotomania, Dupla Sena, Timemania e Dia de Sorte.
- Localização em 5 idiomas (pt, en, fr, es, de).
- Exportação de jogadas em TXT e CSV.
- Suite de testes unitários de domínio, caso de uso e infraestrutura.
- Publicação self-contained win-x64.

[Unreleased]: https://github.com/fernandojs8/GeradorMegaSena/compare/v1.3.0...HEAD
[1.3.0]: https://github.com/fernandojs8/GeradorMegaSena/compare/v1.2.0...v1.3.0
[1.2.0]: https://github.com/fernandojs8/GeradorMegaSena/compare/v1.1.0...v1.2.0
[1.1.0]: https://github.com/fernandojs8/GeradorMegaSena/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/fernandojs8/GeradorMegaSena/releases/tag/v1.0.0

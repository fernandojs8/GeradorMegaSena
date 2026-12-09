# Gerador de Loterias CAIXA

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Version](https://img.shields.io/badge/version-1.3.0-0E8C5D)](./CHANGELOG.md)
[![License](https://img.shields.io/badge/license-see%20LICENSE-informational)](./LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows-0078D4?logo=windows&logoColor=white)](https://www.microsoft.com/windows)

Aplicação desktop em **.NET 8 (WinForms)** para gerar jogadas únicas de várias loterias da CAIXA, com arquitetura em camadas e código orientado a Clean Code.

> **Release atual:** [v1.3.0](./CHANGELOG.md#130---2026-12-09) — Tema escuro.  
> Histórico completo: [`CHANGELOG.md`](./CHANGELOG.md)

---

## Sumário

- [Objetivo](#objetivo)
- [Modalidades suportadas](#modalidades-suportadas)
- [Release notes](#release-notes)
- [Arquitetura](#arquitetura)
- [Como executar](#como-executar)
- [Testes](#testes)
- [Exportação e publicação](#exportação-e-publicação)
- [Roadmap](#roadmap)
- [Licença e aviso](#licença-e-aviso)

## Objetivo

Permitir que o usuário:

- Escolha a modalidade da loteria.
- Escolha o idioma da interface (English, Português, Français, Español, Alemão).
- Informe a quantidade de números por jogada (respeitando as regras da modalidade).
- Informe a quantidade de jogadas.
- Quando a modalidade exigir, escolha o Time do Coração, o Mês da Sorte ou a quantidade de Trevos (ou deixe aleatório / mínimo).
- Gere jogadas únicas, ordenadas e formatadas.
- Exporte o resultado em TXT ou CSV.

## Modalidades suportadas

| Modalidade | Faixa / regra | Picks |
|---|---|---|
| Mega-Sena | 1–60 | 6–20 |
| Lotofácil | 1–25 | 15–20 |
| Quina | 1–80 | 5–15 |
| Lotomania | 1–100 | 50 (fixo) |
| Dupla Sena | 1–50 | 6–15 |
| Timemania | 1–80 + Time do Coração | 10 (fixo) |
| Dia de Sorte | 1–31 + Mês da Sorte | 7–15 |
| **Super Sete** *(novo em 1.1.0)* | 7 colunas, 0–9 | 1–3 por coluna |
| **+Milionária** *(novo em 1.1.0)* | 1–50 + trevos 1–6 | 6–12 números + 2–6 trevos |

## Release notes

### v1.3.0 — Tema escuro (2026-12-09)

**Tipo:** Minor

- Alternância **tema claro / tema escuro** no cabeçalho.
- Cores aplicadas a janela, cards, campos e painel de resultados.
- Preferência de tema persistida entre sessões.

### v1.2.0 — Persistência de configurações (2026-12-09)

**Tipo:** Minor

- Salva idioma, modalidade, quantidade de números/jogadas, especial e tema em `%LocalAppData%/GeradorMegaSena/settings.json`.
- Restaura preferências automaticamente na abertura.
- Persiste ao trocar opções, gerar jogadas e fechar a janela.

### v1.1.0 — Super Sete e +Milionária (2026-12-09)

**Tipo:** Minor

- Novas modalidades **Super Sete** e **+Milionária**.
- Modos de geração `Columnar` e `WithBonusPool`.
- README/CHANGELOG profissionais e SemVer no `.csproj`.

### Upgrade

```bash
git pull
dotnet test Gerador.Mega.Sena.sln
dotnet run --project Gerador.Mega.Sena/Gerador.Mega.Sena.csproj
```

Detalhes: [`CHANGELOG.md`](./CHANGELOG.md).

## Arquitetura

Separação de responsabilidades inspirada em Clean Architecture, com fluxo MVC na apresentação.

### Camadas

- **Domain** — entidades e regras puras (`LotteryGame`, `LotteryPlayMode`, gerador e matemática combinatória).
- **Application** — casos de uso e contratos (`GeneratePlaysUseCase`, catálogo, localização).
- **Infrastructure** — catálogo de jogos e localização em memória.
- **Presentation** — `MainForm` + `MainController` (MVC).

### Padrões

- MVC (apresentação)
- Use Case (Application)
- Catalog / Localization via interfaces
- Composition Root em `Program`

### Estrutura

```text
Gerador.Mega.Sena/
  Application/
  Domain/
    Entities/          # LotteryGame, LotteryPlayMode
    Services/          # CombinationMath, UniquePlayGenerator
  Infrastructure/
    Catalog/
    Localization/
  Presentation/
    Controllers/
    Views/
  Program.cs
Gerador.Mega.Sena.Tests/
CHANGELOG.md
README.md
```

## Como executar

### Pré-requisitos

- .NET SDK 8.0 ou superior
- Windows (WinForms)

### Rodar

```bash
dotnet run --project Gerador.Mega.Sena/Gerador.Mega.Sena.csproj
```

### Build

```bash
dotnet build Gerador.Mega.Sena/Gerador.Mega.Sena.csproj
```

### Testes

```bash
dotnet test Gerador.Mega.Sena.sln
```

## Testes

A suite cobre domínio matemático, unicidade de jogadas, caso de uso, localização e catálogo — incluindo Super Sete e +Milionária.

## Exportação e publicação

- **Exportar** na UI: TXT (legível) ou CSV (`Jogo,NumerosJogada,Numeros`).
- Publicação self-contained:

```bash
dotnet publish Gerador.Mega.Sena/Gerador.Mega.Sena.csproj \
  /p:PublishProfile=win-x64-self-contained
```

Saída: `Gerador.Mega.Sena/publish/win-x64/`.

## Roadmap

| Versão | Status | Escopo |
|---|---|---|
| **1.1.0** | Publicado | Super Sete + +Milionária |
| **1.2.0** | Publicado | Persistir configurações do usuário entre sessões |
| **1.3.0** | Em release | Tema escuro na interface |

## Licença e aviso

Este projeto está sob a licença descrita em [`LICENSE`](./LICENSE).

Projeto com finalidade **educacional e de entretenimento**. Não substitui canais oficiais da CAIXA.

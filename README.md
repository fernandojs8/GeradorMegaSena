# Gerador de Loterias CAIXA

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Version](https://img.shields.io/badge/version-1.1.0-0E8C5D)](./CHANGELOG.md)
[![License](https://img.shields.io/badge/license-see%20LICENSE-informational)](./LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows-0078D4?logo=windows&logoColor=white)](https://www.microsoft.com/windows)

Aplicação desktop em **.NET 8 (WinForms)** para gerar jogadas únicas de várias loterias da CAIXA, com arquitetura em camadas e código orientado a Clean Code.

> **Release atual:** [v1.1.0](./CHANGELOG.md#110---2026-12-09) — Super Sete e +Milionária.  
> Histórico completo: [`CHANGELOG.md`](./CHANGELOG.md)

---

## Sumário

- [Objetivo](#objetivo)
- [Modalidades suportadas](#modalidades-suportadas)
- [Release notes (v1.1.0)](#release-notes-v110)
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

## Release notes (v1.1.0)

**Data:** 2026-12-09 · **Tipo:** Minor ( SemVer )

### Destaques

- Duas novas modalidades oficiais da CAIXA: **Super Sete** e **+Milionária**.
- Domínio estendido com modos de geração `Columnar` e `WithBonusPool`.
- Validação combinatória específica para colunas e para o produto números × trevos.
- Documentação e versionamento alinhados a práticas de release profissionais.

### Breaking changes

- Nenhum para usuários finais da UI.
- Catálogo passa a expor 9 jogos (testes que assumiam 7 jogos precisam atualizar a expectativa).

### Upgrade

1. Atualize a branch / baixe a tag `v1.1.0`.
2. `dotnet restore` e `dotnet build Gerador.Mega.Sena.sln`.
3. `dotnet test Gerador.Mega.Sena.sln`.
4. Execute: `dotnet run --project Gerador.Mega.Sena/Gerador.Mega.Sena.csproj`.

Detalhes técnicos: [`CHANGELOG.md`](./CHANGELOG.md).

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
| **1.1.0** | Em release | Super Sete + +Milionária |
| **1.2.0** | Planejado | Persistir configurações do usuário entre sessões |
| **1.3.0** | Planejado | Tema escuro na interface |

## Licença e aviso

Este projeto está sob a licença descrita em [`LICENSE`](./LICENSE).

Projeto com finalidade **educacional e de entretenimento**. Não substitui canais oficiais da CAIXA.

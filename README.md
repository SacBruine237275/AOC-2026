# 🎄 Advent of Code 2026 — C# / .NET 10

## Sommaire / Table of contents

- [🇫🇷 Français](#-français)
  - [Le projet](#le-projet)
  - [Prérequis](#prérequis)
  - [Structure du dépôt](#structure-du-dépôt)
  - [Lancer une solution](#lancer-une-solution)
  - [Avancement](#avancement)
- [🇬🇧 English](#-english)
  - [About](#about)
  - [Requirements](#requirements)
  - [Repository layout](#repository-layout)
  - [Running a solution](#running-a-solution)
  - [Progress](#progress)

---

## 🇫🇷 Français

### Le projet

Ce dépôt contient mes solutions pour l'[Advent of Code 2026](https://adventofcode.com/2026).

Un puzzle de programmation par jour en décembre, chacun en deux parties.

Toutes les solutions sont écrites en **C#** avec **.NET 10**.

> ✍️ Toutes les lignes de code sont écrites à la main, sans aucune IA. Seul ce README a été rédigé avec l'aide d'une IA.

### Prérequis

- [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- (optionnel) Visual Studio 2026, Rider ou VS Code

### Structure du dépôt

Chaque partie de chaque jour est un projet console indépendant, rangé dans `src/` et référencé dans la solution `adventofcode2026.slnx` (ex. `day1-part1`, `day1-part2`, `day2-part1`…).

Les fichiers `input.txt` ne sont pas commités : chacun doit mettre le sien.

```
adventofcode2026/
├── adventofcode2026.slnx
└── src/
    └── dayX-partY/
        ├── dayX-partY.csproj
        ├── Program.cs
        └── resources/
            └── input.txt
```

### Lancer une solution

Depuis le dossier du projet (le programme lit `./resources/input.txt`) :

```bash
cd src/day1-part1
dotnet run
```

Pour tout compiler d'un coup :

```bash
dotnet build adventofcode2026.slnx
```

### Avancement

| Jour | Partie 1 | Partie 2 |
|:----:|:--------:|:--------:|
| 1    | ⭐       | ⭐       |
| 2    | ⭐       | ⭐      |
| 3    | ⭐       | ⭐      |

---

## 🇬🇧 English

### About

This repository contains my solutions for [Advent of Code 2026](https://adventofcode.com/2026).

One programming puzzle per day in December, each in two parts.

All solutions are written in **C#** with **.NET 10**.

> ✍️ Every line of code is written by hand, without any AI. Only this README was written with the help of an AI.

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- (optional) Visual Studio 2026, Rider or VS Code

### Repository layout

Each part of each day is a standalone console project inside `src/`, referenced by the `adventofcode2026.slnx` solution (e.g. `day1-part1`, `day1-part2`, `day2-part1`…).

`input.txt` files are not committed: bring your own.

```
adventofcode2026/
├── adventofcode2026.slnx
└── src/
    └── dayX-partY/
        ├── dayX-partY.csproj
        ├── Program.cs
        └── resources/
            └── input.txt
```

### Running a solution

From the project folder (the program reads `./resources/input.txt`):

```bash
cd src/day1-part1
dotnet run
```

To build everything at once:

```bash
dotnet build adventofcode2026.slnx
```

### Progress

| Day | Part 1 | Part 2 |
|:---:|:------:|:------:|
| 1   | ⭐     | ⭐     |
| 2    | ⭐       | ⭐      |
| 3    | ⭐       | ⭐      |

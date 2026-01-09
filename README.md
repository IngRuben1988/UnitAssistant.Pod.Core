# UnitAssistant.Pod.Core

Core del asistente Pod, diseñado para ser modular, extensible y reutilizable
en aplicaciones .NET (MAUI, ASP.NET, Blazor, etc.).

## Features
- Arquitectura basada en Skills
- Independiente de UI
- Preparado para IA
- Multiplataforma

## Basic usage
```csharp
var pod = new PodEngine();
var response = await pod.HandleAsync(new PodRequest("Hola"));

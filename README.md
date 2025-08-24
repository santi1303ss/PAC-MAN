# 🎮 Capstone - Pac-Man Game

Este proyecto es un clon de Pac-Man desarrollado en C# usando Avalonia UI y NET 9 0 La estructura real del repositorio puede diferir del diseño idealizado por lo que aqui se documenta la estructura actual y se dan notas sobre la arquitectura propuesta

## 📁 Estructura Actual del Proyecto

```
Capstone/
├── core/           # Lógica de negocio (backend)
│   ├── entities/
│   ├── events/
│   └── services/
├── view/           # Interfaz de usuario (frontend)
│   ├── viewmodels/
│   └── controls/
├── assets/         # Recursos gráficos y sonidos
├── App.axaml
├── App.axaml.cs
├── MainWindow.axaml
├── MainWindow.axaml.cs
├── Program.cs
└── README.md
```
**Nota**
> Tener encuenta que el back y front se distribuyen de la siguiente manera:
> - **core/**: Backend del juego (entidades, eventos, servicios)
> - **view/**: Frontend (vistas, viewmodels, controles visuales)
```

## ⚡ Arquitectura Propuesta Ideal

```mermaid
graph TD
    A[Core]:::core --> A1[Logica de negocio y dominio]
    B[Infrastructure]:::infra --> B1[Persistencia y servicios externos]
    C[Presentation]:::pres --> C1[UI y logica de presentacion Avalonia]
    src((src)) --> A
    src((src)) --> B
    src((src)) --> C

    classDef core fill:#f9f,stroke:#333,stroke-width:2;
    classDef infra fill:#bbf,stroke:#333,stroke-width:2;
    classDef pres fill:#bfb,stroke:#333,stroke-width:2;
```

Esto facilita el mantenimiento escalabilidad y pruebas

## 🚀 Tecnologias y Frameworks

- NET 9 0 Framework principal
- Avalonia UI Interfaz de usuario multiplataforma
- MVVM Pattern Patron de presentacion
- JSON persistencia de datos (futuro)

## 🎮 Funcionalidades del Juego

- Pantalla de inicio
- Iniciar nueva partida
- Scoreboard
- Controles del juego

### Funciones Extras Opcionales
- Multiples niveles
- Modo jugador como fantasma
- PacMan controlado por IA

## 🎯 Ejecucion

Para ejecutar el proyecto

```powershell
dotnet run
```

> Si en el futuro se implementa la estructura por capas el comando podria cambiar a
> ```powershell
> cd src
> dotnet run
> ```



# Práctica 3.2 — Grafos: Representación, BFS y DFS

Aplicación de consola en C# (.NET 8) que modela las conexiones entre sectores de Santo Domingo como un grafo no dirigido.

- **Parte 1:** lista de adyacencia, matriz de adyacencia y grado de cada sector.
- **Parte 2:** BFS (Queue), DFS recursivo y DFS con Stack desde Zona Colonial.
- **Parte 3:** ruta con menos tramos entre dos sectores (BFS + diccionario padre).
- **Bonus:** detección de ciclos con DFS.

## Cómo ejecutar

**Visual Studio 2022:** abrir `Practica32Grafos.csproj` y presionar F5.

**VS Code (local):** instalar el [.NET 8 SDK](https://dotnet.microsoft.com/download) y la extensión *C# Dev Kit*. Luego, en la terminal:

```bash
dotnet run
```

**GitHub Codespaces:** botón *Code → Codespaces → Create codespace on main*. El contenedor ya trae .NET 8; en la terminal ejecutar `dotnet run`.

## Salida esperada (resumen)

```
BFS (Queue):    Zona Colonial -> Gazcue -> Villa Francisca -> Naco -> Mirador Sur -> Villa Mella -> Piantini -> Los Alcarrizos
DFS recursivo:  Zona Colonial -> Gazcue -> Naco -> Piantini -> Mirador Sur -> Los Alcarrizos -> Villa Mella -> Villa Francisca
DFS con Stack:  Zona Colonial -> Gazcue -> Naco -> Piantini -> Mirador Sur -> Los Alcarrizos -> Villa Mella -> Villa Francisca

Zona Colonial -> Los Alcarrizos: Zona Colonial -> Gazcue -> Mirador Sur -> Los Alcarrizos  (3 tramos)
Villa Mella -> Piantini: Villa Mella -> Naco -> Piantini  (2 tramos)
Zona Colonial -> Bávaro: no hay ruta (sector inexistente o desconectado).

El grafo SÍ tiene ciclos. Ejemplo: Gazcue -> Naco -> Piantini -> Mirador Sur -> Gazcue
```

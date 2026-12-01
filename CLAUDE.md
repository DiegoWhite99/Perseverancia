# PERSEVERACIA

## Descripción del proyecto

Simulador en 3D inspirado en el rover **Perseverance** de la NASA, que explora Marte.

**Objetivo:** investigar qué puede hacer este tipo de vehículo explorador y hasta dónde llegan sus capacidades (movilidad, sensores, toma de muestras, autonomía, etc.) dentro de un entorno 3D simulado.

## Instrucciones para Claude

- Responder en español.
- Registrar en este archivo **todos** los cambios que se hagan en el proyecto.
- Cada vez que se agregue, modifique o elimine una función o característica, actualizar la sección **Funciones**.
- Cada cambio relevante debe registrarse en el **Registro de cambios**, con la fecha (AAAA-MM-DD) y una descripción breve.
- Las entradas nuevas del registro van arriba (la más reciente primero).
- Mantener actualizadas las secciones **Tecnologías**, **Estructura del proyecto** y **Dirección visual** cuando cambien.
- Todo color del proyecto sale de `Assets/Scripts/Palette.cs`; no usar constantes `Color.` sueltas.
- Con el Editor abierto, modificar escenas y assets a través de él (`unity command ...`), no editando los `.unity` / `.asset` a mano.
- Al construir funciones de jugabilidad, sensación, audio, menús o servicios en línea, cargar la skill `craft-game-floors`; si no está instalada, preguntar al usuario si ejecutar `unity skill install claude-code` (nunca ejecutarlo sin su sí).

## Tecnologías

- **Motor:** Unity **6000.6.11f1**, plantilla 3D con **URP** 17.6 (Universal Render Pipeline), HDR activo.
- **Lenguaje:** C#.
- **Plataforma objetivo:** Linux de escritorio.
- **Paquetes destacados:** Cinemachine 3.1.8 (cámaras), Unity Pipeline 1.0.1 (control del Editor desde la CLI).
- **Herramientas:** Unity CLI 1.1.0 (`unity`, en `~/.local/bin`), licencia Unity Personal. Editor en `~/Unity/Hub/Editor/6000.6.11f1/`.
- **Control de versiones:** Git local (repo en `PERSEVERACIA/`), `.gitignore` de Unity dentro de `PerseveranceSim/`.
- **Nube de Unity:** sin enlazar (la cuenta no tiene organización configurada). Sin servicios en línea por ahora.

## Estructura del proyecto

```text
PERSEVERACIA/
├── CLAUDE.md                       # Documentación y registro del proyecto
└── PerseveranceSim/                # Proyecto de Unity
    ├── Assets/
    │   ├── Scenes/Marte.unity      # Escena principal
    │   ├── Materials/              # Regolito, Roca, CieloMarte
    │   ├── Settings/               # MarteVolumeProfile (post-proceso) y assets de URP
    │   └── Scripts/Palette.cs      # Paleta de colores única
    ├── Packages/
    └── ProjectSettings/
```

## Dirección visual

- **Estilo:** terreno marciano realista-estilizado: regolito ocre polvoriento, cielo caramelo, sol duro y bajo con sombras largas.
- **Paleta:** regolito `#B5653A` · roca `#6E3A26` · cielo `#D9A877` · rover primario `#E6E2DA` · rover secundario `#4A4D52` · sombra `#3A2A30` · acento (sensores/UI) `#38B6E0`.
- **Ambiente:** sol pálido a ~40° (`#FFE6CC`, intensidad 1.2), luz ambiente en gradiente cálido, niebla de polvo `#C9956A`.
- **Post-proceso:** Tonemapping ACES, Bloom 0.3 @ 1.1, Viñeta 0.25, Saturación +5, Contraste +8, Balance de blancos +8.

## Funciones

| Función                     | Descripción                                                                 | Estado     |
|-----------------------------|-----------------------------------------------------------------------------|------------|
| Escena de Marte             | Terreno provisional, 40 rocas, cielo, niebla de polvo y luz solar           | Terminada  |
| Línea base visual           | Post-proceso global, sombras a 150 m, paleta única en `Palette.cs`          | Terminada  |
| Rover Perseverance          | Modelo del rover con 6 ruedas, mástil y brazo robótico                      | Planeada   |
| Control de movimiento       | Conducir el rover con teclado sobre el terreno                              | Planeada   |
| Cámara de seguimiento       | Cámara Cinemachine que sigue al rover                                       | Planeada   |
| Terreno realista            | Relieve con cráteres, dunas y pendientes                                    | Planeada   |

Estados posibles: `Planeada` · `En progreso` · `Terminada` · `Eliminada`

## Registro de cambios

### 2026-11-30

- Se creó la escena `Marte.unity`: terreno provisional de regolito, 40 rocas, cielo marciano, niebla de polvo, sol con sombras suaves y volumen global de post-proceso.
- Se definió la dirección visual (paleta y ambiente) y se creó `Assets/Scripts/Palette.cs`.
- Se inicializó el repositorio Git local con `.gitignore` de Unity.
- Se instaló Unity Editor 6000.6.11f1 y se creó el proyecto `PerseveranceSim` (plantilla URP 3D, con Cinemachine y Pipeline).
- Se instaló Unity CLI 1.1.0, se inició sesión y se activó la licencia Unity Personal.
- Se eligió Unity (3D, URP) como motor del simulador.
- Se definió el proyecto: simulador 3D basado en el rover Perseverance de la NASA, con fines de investigación sobre sus capacidades.
- Se creó `CLAUDE.md` para documentar el proyecto, sus funciones y el historial de cambios.

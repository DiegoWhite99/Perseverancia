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
- **Física:** gravedad de Marte **3.71 m/s²** (Project Settings > Physics). Rover de 1025 kg con 6 `WheelCollider`.
- **Entrada:** Input System (nuevo).
- **Nube de Unity:** sin enlazar (la cuenta no tiene organización configurada). Sin servicios en línea por ahora.

## Estructura del proyecto

```text
PERSEVERACIA/
├── CLAUDE.md                       # Documentación y registro del proyecto
└── PerseveranceSim/                # Proyecto de Unity
    ├── Assets/
    │   ├── Scenes/Marte.unity      # Escena principal
    │   ├── Materials/              # Regolito, Roca, CieloMarte, RoverPrimario, RoverSecundario, Acento
    │   ├── Prefabs/Perseverance.prefab  # Rover (modelo + física + controlador)
    │   ├── Settings/               # MarteVolumeProfile (post-proceso) y assets de URP
    │   └── Scripts/
    │       ├── Palette.cs          # Paleta de colores única
    │       └── RoverController.cs  # Conducción del rover (6 ruedas, dirección en 4)
    ├── Packages/
    └── ProjectSettings/
```

## Dirección visual

- **Estilo:** terreno marciano realista-estilizado: regolito ocre polvoriento, cielo caramelo, sol duro y bajo con sombras largas.
- **Paleta:** regolito `#B5653A` · roca `#6E3A26` · cielo `#D9A877` · rover primario `#E6E2DA` · rover secundario `#4A4D52` · sombra `#3A2A30` · acento (sensores/UI) `#38B6E0`.
- **Ambiente:** sol pálido a ~40° (`#FFE6CC`, intensidad 1.2), luz ambiente en gradiente cálido, niebla de polvo `#C9956A`.
- **Post-proceso:** Tonemapping ACES, Bloom 0.3 @ 1.1, Viñeta 0.25, Saturación +5, Contraste +8, Balance de blancos +8.

## Funciones

| Función | Descripción | Estado |
|---|---|---|
| Escena de Marte | Terreno provisional, 40 rocas, cielo, niebla de polvo y luz solar | Terminada |
| Línea base visual | Post-proceso global, sombras a 150 m, paleta única en `Palette.cs` | Terminada |
| Rover Perseverance | Modelo de primitivas: chasis, RTG, mástil con Mastcam-Z/SuperCam, antenas, brazo con torreta, rocker-bogie visual, 6 ruedas | Terminada |
| Control de movimiento | W/S o flechas: avanzar/retroceder · A/D: girar · Espacio: freno · Shift: alterna velocidad real (0.042 m/s) / simulador (1.5 m/s) | Terminada |
| Física marciana | Gravedad 3.71 m/s², masa 1025 kg, suspensión por rueda, control de velocidad anti-patinaje | Terminada |
| Cámara de seguimiento | Cinemachine 3 (Orbital Follow + Rotation Composer), 7 m detrás del rover, FOV 55 | Terminada |
| Terreno realista | Relieve con cráteres, dunas y pendientes | Planeada |
| Suspensión rocker-bogie real | Articulaciones físicas del rocker-bogie (hoy es solo visual) | Planeada |
| Telemetría (HUD) | Velocidad, inclinación, distancia recorrida, modo de velocidad | Planeada |
| Giro en el sitio | Rotar sobre su eje con las 4 ruedas de esquina orientadas | Planeada |

Estados posibles: `Planeada` · `En progreso` · `Terminada` · `Eliminada`

## Registro de cambios

### 2026-11-30

- Se corrigió el control de velocidad: las ruedas patinaban y se embalaban con la gravedad baja (llegaba a 3.8 m/s). Ahora usa control proporcional sobre la velocidad del chasis, corta torque a ruedas que patinan sin bloquearlas, y torque por rueda bajó a 200 N·m. Verificado: mantiene 1.5 m/s, gira, retrocede y frena.
- Se creó el rover Perseverance (`Assets/Prefabs/Perseverance.prefab`) con `RoverController.cs`: 6 ruedas con tracción, dirección en las 4 de las esquinas (delanteras y traseras en sentidos opuestos), freno y modo de velocidad real.
- Se configuró la gravedad de Marte (3.71 m/s²).
- Se añadió la cámara de seguimiento con Cinemachine.
- Se creó la escena `Marte.unity`: terreno provisional de regolito, 40 rocas, cielo marciano, niebla de polvo, sol con sombras suaves y volumen global de post-proceso.
- Se definió la dirección visual (paleta y ambiente) y se creó `Assets/Scripts/Palette.cs`.
- Se inicializó el repositorio Git local con `.gitignore` de Unity.
- Se instaló Unity Editor 6000.6.11f1 y se creó el proyecto `PerseveranceSim` (plantilla URP 3D, con Cinemachine y Pipeline).
- Se instaló Unity CLI 1.1.0, se inició sesión y se activó la licencia Unity Personal.
- Se eligió Unity (3D, URP) como motor del simulador.
- Se definió el proyecto: simulador 3D basado en el rover Perseverance de la NASA, con fines de investigación sobre sus capacidades.
- Se creó `CLAUDE.md` para documentar el proyecto, sus funciones y el historial de cambios.

# 2D Desert Platformer — Proyecto Lenguajes (Unity 6)

Materia: Lenguajes de Programación (Ingeniería en Ciencias de la Computación — UEES) | Periodo: 2026-2 | Estado: Completado

Videojuego de plataformas 2D desarrollado en **Unity 6 (`6000.6.9f1`, URP 2D)** y **C#**, diseñado bajo principios de **Programación Orientada a Objetos (POO)** y arquitectura modular basada en componentes (`MonoBehaviour`), eventos desacoplados (`Action<int, int>`) y herramientas personalizadas del editor (`UnityEditor`).

> **Portafolio principal:** [https://becerrallan.github.io](https://becerrallan.github.io)

---

## Capturas / Demo

![Vista previa — 2D Desert Platformer](docs/screenshots/main.png)

---

## Funcionalidad

- [x] Configuración inicial del proyecto Unity 6 con pipeline URP 2D y escena principal `SampleScene.unity` ([Commit `6e31ebe`](https://github.com/becerrallan/ProyectoLenguajes/commit/6e31ebe4c7b19decf0e483ace5bab57537daab))
- [x] Controlador de personaje 2D (`PlayerMovement`) con movimiento horizontal, *coyote time*, salto variable (corte de impulso al soltar tecla), detección de suelo con `Physics2D.OverlapCircle`, animaciones y audio ([Commit `6a6ac77`](https://github.com/becerrallan/ProyectoLenguajes/commit/6a6ac770eede3e20be1df98de0d9a7b2871376ad))
- [x] Construcción de escenarios con Tilemaps, colisiones de obstáculos (`PlayerCollision`) y utilidades de armado de nivel en `Assets/Editor/` ([Commit `5a94523`](https://github.com/becerrallan/ProyectoLenguajes/commit/5a94523ecc6e7cb8977005fe661ae008ec9423dd))
- [x] Sistema modular de vida (`PlayerHealth`), modificadores reutilizables de daño/curación (`HealthModifier`), invulnerabilidad temporal con parpadeo y HUD dinámico de 4 corazones (`HeartsHUD`) suscrito por evento ([Commit `6bbef84`](https://github.com/becerrallan/ProyectoLenguajes/commit/6bbef84700d4bab1ad1ec04001389511d4056d09))
- [x] Ciclo completo de juego con `GameManager` (Singleton), coleccionables con puntuación (`Collectible`), bandera de meta (`GoalFlag`), paneles de victoria/derrota y scripts de automatización del editor ([Commit `b86227d`](https://github.com/becerrallan/ProyectoLenguajes/commit/b86227de11620757c7f968fadcd9d1b854282db6))

### Arquitectura de Scripts Principales (`Assets/Scripts/`)

| Script | Responsabilidad |
|---|---|
| `PlayerMovement.cs` | Movimiento horizontal en `FixedUpdate`, salto con *coyote time* (`0.12s`), salto variable y parámetros del `Animator` (`isRunning`, `isJumping`). |
| `PlayerHealth.cs` | Gestión de corazones, daño/curación, invulnerabilidad con corrutina (`DamageFlash`), *respawn* y notificación mediante evento `OnHealthChanged`. |
| `HealthModifier.cs` | Prefab parametrizable que aplica curación (`+1`) o daño (`-1`) al contacto con el jugador (`OnTriggerEnter2D` / `OnTriggerStay2D`). |
| `HeartsHUD.cs` | Interfaz reactiva que renderiza los 4 corazones llenos/vacíos escuchando `PlayerHealth.OnHealthChanged`. |
| `Collectible.cs` | Ítems recolectables que suman puntos a `GameManager.Instance` y reproducen efecto de sonido. |
| `PlayerCollision.cs` | Detección de choques con objetos etiquetados como `Obstacle` para disparar `GameOver()`. |
| `GoalFlag.cs` | Zona de meta que detiene la música de fondo (`MusicManager`), reproduce el audio de victoria y activa `WinGame()`. |
| `GameManager.cs` | Control global de estado (puntaje en TextMeshPro, paneles `winPanel` / `gameOverPanel` y reinicio de escena). |

---

## Tecnologías

`C#` | `Unity 6 (6000.6.9f1)` | `URP 2D` | `Tilemaps & Physics2D` | `TextMeshPro`

---

## Ejecución

### Requisitos previos
- **Unity Hub** instalado.
- **Unity Editor `6000.6.9f1`** (o versión compatible de Unity 6 con soporte URP 2D).

### Pasos para ejecutar localmente
```bash
# 1. Clonar el repositorio
git clone https://github.com/becerrallan/ProyectoLenguajes.git
cd ProyectoLenguajes
```

1. Abrir **Unity Hub**, hacer clic en **Add → Add project from disk** y seleccionar la carpeta `ProyectoLenguajes`.
2. Esperar a que Unity importe los paquetes y compile los scripts de `Assets/Scripts/` y `Assets/Editor/`.
3. Abrir la escena `Assets/Scenes/SampleScene.unity`.
4. Presionar **Play (▶)** para jugar:
   - **Moverse:** `A / D` o flechas `← / →`
   - **Saltar:** `Espacio` *(mantener presionado para salto alto, soltar rápido para salto corto)*

---

## Métricas de Progreso

| Indicador | Valor |
|---|---|
| Commits totales | 7 |
| Issues/PRs fusionados | 0 / 1 (PR pendiente en `docs/actualiza-captura-juego`) |
| Cobertura de pruebas | Verificación funcional manual en Unity Editor (Play Mode + Gizmos de depuración) |
| Última actualización | 2026-12-17 |

---

## Reflexión y Aprendizajes

- **Habilidades desarrolladas:** Programación orientada a objetos en C# aplicada a videojuegos 2D, desacoplamiento de UI mediante eventos (`event Action`), manejo de físicas 2D (`Rigidbody2D`, *triggers*, *colliders*), corrutinas (`IEnumerator`) y automatización de flujo de trabajo con scripts en `Assets/Editor/`.
- **Qué funcionó bien:** Separar la lógica de salud (`PlayerHealth`) de la vista (`HeartsHUD`) mediante eventos y diseñar `HealthModifier` como un componente único reutilizable tanto para peligros como para ítems curativos, además de añadir *coyote time* para mejorar la respuesta del salto.
- **Qué se podría mejorar:** Incorporar pruebas automatizadas con Unity Test Framework (EditMode y PlayMode), agregar múltiples niveles encadenados con persistencia del puntaje máximo (`PlayerPrefs`) y un menú de pausa.
- **Conceptos clave aplicados de la materia:** Encapsulamiento, herencia (`MonoBehaviour`), composición de componentes, programación dirigida por eventos, tipado estático en C# y reutilización de código mediante prefabs configurables.

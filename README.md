# Juna's World

Juego de plataformas 2D desarrollado en Unity y C# para el proyecto de Lenguajes de Programación. La aventura empieza en un recorrido de saltos y termina en un laberinto bajo el agua. El objetivo es superar ambos mundos antes de perder todas las vidas.

## Cómo jugar

Elige **Jugar** para empezar desde el primer mundo o **Seleccionar mundos** para entrar directamente a un nivel. Si quieres completar la aventura en orden, pulsa **Siguiente mundo** al llegar a la primera bandera.

| Escena | Objetivo |
| --- | --- |
| [Menú principal](Assets/Scenes/MenuPrincipal.unity) | Iniciar o continuar una partida, elegir un mundo, consultar los créditos o salir. |
| [Mundo Nath](Assets/Scenes/Mundo%20Nath.unity) | Llegar a la bandera saltando entre plataformas. Evita los pinchos y observa cuándo los erizos cambian de color para anticipar su movimiento. |
| [Mundo Juan](Assets/Scenes/Mundo%20Juan.unity) | Nadar por el laberinto, esquivar a las criaturas marinas y recoger al menos **60 monedas en este mundo** para cruzar la meta. |
| [Escena final](Assets/Scenes/EscenaFinal.unity) | Consultar el puntaje, las monedas y el tiempo de juego antes de volver al menú. |

### Controles

| Tecla | Acción |
| --- | --- |
| A / D o ← / → | Moverse a la izquierda o a la derecha |
| Espacio | Saltar en tierra. Bajo el agua, pulsar repetidamente para subir |
| Esc | Abrir o cerrar el menú de pausa |

### Guardar y continuar

Para dejar la partida y retomarla después, pulsa **Esc → Volver al menú**. El juego guarda al pausar y al cerrar una partida activa. **Continuar** se habilita cuando hay un guardado válido.

El archivo local `partida-plum.json` se almacena en `Application.persistentDataPath`. Guarda el mundo, la posición, las vidas, el puntaje, las monedas y los objetos recogidos. El tiempo acumulado queda fuera del archivo.

## Distribución del trabajo

| Integrante | Nivel individual | Responsabilidades compartidas |
| --- | --- | --- |
| Nathaly Ycaza | Mundo Nath. Plataformas, obstáculos y erizos con patrones de salto y patrulla. | Menú principal, HUD de vidas y monedas, controles del jugador y guardado en JSON. |
| Juan Araujo | Mundo Juan. Laberinto acuático, natación, criaturas y guardián. | Estado global persistente, evento de puntaje, interfaz de daño y resumen de la partida. |

En el historial de Git, los commits de `NathalyYcaza` y `Plum` corresponden a **Nathaly Ycaza**. Los de `Juan04A` corresponden a **Juan Araujo**.

### Registro de integración

El **13 de diciembre de 2026** se integraron los dos niveles. La distribución del trabajo compartido quedó registrada en estos commits.

| Commit | Aporte |
| --- | --- |
| `aac9aa6` | Juan integró el nivel acuático y la interfaz `IDanable`. |
| `ad320bf` | Nathaly actualizó el menú y Mundo Nath e incorporó `GuardadoNivel`. |
| `58d0d98` | Juan separó el estado persistente de `GameManager` de los menús de `ControlNivel` y conectó el evento de puntaje con el HUD. |
| `0e55ef1` | Juan añadió la escena final y el regreso al menú. |

## Organización del código

- [Scripts de Nath](Assets/Scripts/Nath). La clase base `ErizoDesierto` alterna entre descanso, aviso y movimiento mediante una corrutina. Cada subclase define su propio desplazamiento.
- [Scripts de Juan](Assets/Scripts/Juan). Las criaturas heredan de `CriaturaMarina`. El guardián usa una máquina de estados y `MetaNivel` comprueba las monedas recogidas.
- [Código común](Assets/Scripts/Comun). `GameManager` conserva el puntaje, las monedas y el tiempo entre escenas. `EscenaFinal` consulta esos datos para mostrar el resumen.
- [Menús, jugador y guardado](Assets/Scripts). `ControlNivel` gestiona la pausa y los cambios de escena. `GameHud` escucha el evento de puntaje y `GuardadoNivel` guarda y recupera la partida.

## Ejecutar el proyecto

**Desde el ejecutable de Windows**, extrae el ZIP completo y abre el archivo `.exe` junto a la carpeta de datos y las bibliotecas incluidas. No necesitas instalar Unity.

**Desde el código fuente**

1. Clona el repositorio con Git LFS instalado. Si faltan recursos, ejecuta `git lfs pull` en la raíz del proyecto.
2. En Unity Hub, abre la carpeta que contiene `Assets`, `Packages` y `ProjectSettings` con Unity **6000.6.9f1**.
3. Espera a que Unity termine de importar los recursos y abre `Assets/Scenes/MenuPrincipal.unity`.
4. Pulsa **Play** y selecciona **Jugar**.

# CS 1.6 para Game Boy Advance

**[Descargar CS16-GBA.gba · 32 MiB](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/CS16-GBA.gba)** · [Mapas](#mapas) · [Controles](#controles) · [Cable Link](#cable-link)

Adaptación no oficial de Counter-Strike 1.6 para Game Boy Advance. Juega rondas de desactivación de bomba en ocho mapas clásicos, con equipos de uno, dos o tres jugadores por bando. Puedes jugar en solitario con bots o probar el modo local para dos consolas.

<p align="center">
  <img src="img/intro.gif" width="46%" alt="Animación de papielguapo · vibe coding :) y pantalla de inicio de CS 1.6">
  <img src="img/dust2.png" width="46%" alt="Salida terrorista de Dust 2 con AK-47">
</p>

La animación de **papielguapo · vibe coding :)** aparece antes del [menú principal](img/inicio.png). Pulsa cualquier botón para saltarla.

## Primera partida

1. Abre [la ROM](CS16-GBA.gba) en mGBA. Entra en **Nueva partida** con A.
2. En la fila **Mapa**, usa izquierda y derecha para elegir el escenario. Select muestra el plano de los objetivos. B vuelve a los ajustes.
3. Elige el tamaño de los equipos, la dificultad de los bots, el dinero inicial y los tiempos de ronda y de la C4. Pulsa A para crear la partida.
4. Escoge equipo. T empieza con AK-47 y Glock 18. CT empieza con M4A1 y USP.
5. En la tienda, cambia de categoría con izquierda y derecha. Selecciona con arriba y abajo, compra con A y entra con Start.

| Nueva partida | Equipo | Tienda |
|:---:|:---:|:---:|
| ![Selección de mapa y ajustes de la ronda](img/partida.png) | ![Elección de equipo](img/equipo.png) | ![Menú de compra CT](img/tienda.png) |

**Objetivo de la ronda.** Si eres T, mantén Select sin moverte en A o B durante 3 segundos para plantar. Si eres CT, mantén Select junto a la bomba durante 10 segundos para desactivarla. Con el kit, tardas 5 segundos. El radar indica la dirección del objetivo.

## Mapas

Todas las capturas proceden de la ROM en mGBA.

| Dust 2 · `de_dust2` | Inferno · `de_inferno` |
|:---:|:---:|
| ![Dust 2](img/dust2.png) | ![Inferno](img/inferno.png) |
| **Aztec · `de_aztec`** | **Nuke · `de_nuke`** |
| ![Aztec](img/aztec.png) | ![Nuke](img/nuke.png) |
| **Train · `de_train`** | **Dust · `de_dust`** |
| ![Train](img/train.png) | ![Dust](img/dust.png) |
| **Cobblestone · `de_cbble`** | **Vertigo · `de_vertigo`** |
| ![Cobblestone](img/cbble.png) | ![Vertigo](img/vertigo.png) |

## Controles

| Botón en partida | Acción |
|---|---|
| ↑ / ↓ | Avanzar o retroceder |
| ← / → | Girar |
| A | Saltar |
| Mantener B | Agacharse y caminar más despacio |
| R | Disparar o usar el arma |
| Mantener R y soltar | Preparar y lanzar una granada |
| L + ↑ / ↓ | Apuntar hacia arriba o hacia abajo |
| L + ← / → | Desplazarse de lado |
| Toque en L | Centrar la vista o activar y quitar el zoom de un rifle con óptica |
| Toque en Select | Cambiar de arma |
| Mantener Select | Recargar o interactuar con la C4 en el objetivo |
| Start | Pausar y ver el plano |

En la pausa individual, A abre la configuración de la mira y Select alterna entre A y B antes de plantar. Start reanuda la partida. B sale al menú.

| Armería | Opciones de mira |
|:---:|:---:|
| ![Vista de la AK-47 en la armería](img/armeria.png) | ![Ajustes de forma, color y tamaño de la mira](img/mira.png) |

La armería permite probar las animaciones de las 24 armas de fuego, el cuchillo, el escudo con USP, las granadas y la C4. La tienda respeta las restricciones de cada equipo. Puedes llevar una granada HE, dos flash y una de humo. Las granadas rebotan, la HE causa daño por proximidad, la flash deslumbra y el humo tapa la visión de jugadores y bots.

## Cable Link

**Modo experimental para dos jugadores.** Usa dos GBA, un cable Link para GBA y la misma versión de la ROM en ambas consolas.

1. Conecta el cable y elige **Cable Link / 2P** en ambos menús.
2. J1 juega como T, elige el mapa y los ajustes y pulsa A para conectar. J2 juega como CT y espera la configuración de J1.
3. Para un duelo, elige **1 contra 1**. En **2 contra 2** y **3 contra 3**, los bots completan los equipos.
4. Cada jugador compra su equipo y pulsa Start. La ronda comienza cuando ambos están listos.

Start pausa la partida para los dos. En la pausa, Start reanuda y B sale. Si la conexión falla, vuelve al menú en las dos consolas y comprueba el cable y la versión de la ROM.

## Pruebas y límites

- En mGBA se comprobaron las dos salidas y las acciones de plantar y desactivar en A y B de los ocho mapas. También se probaron las compras, el uso de las armas y la recarga.
- Para probar Link se usaron dos instancias de mGBA con un transporte de datos simulado. Se comprobaron movimiento, compras, daño, C4 y pausa. Falta verificar la sincronización con dos consolas físicas y un cable real.
- La escena 3D se calcula a 120 × 80 y se amplía a 240 × 160. Las armas y la interfaz usan la resolución completa. El contador verde mide los fotogramas presentados por el juego. En cuatro recorridos y giros de Dust 2, la media fue de **10,1 FPS** en mGBA. El rendimiento varía según la vista y el mapa.
- La geometría parte de los mapas originales. Las puertas quedan abiertas, los bots siguen rutas adaptadas y hay diferencias en las colisiones, las escaleras, las animaciones y las mecánicas de las armas. Esta edición se centra en el modo de desactivación de bomba, sin servidores de Internet.

<details>
<summary>Verificar la descarga</summary>

Archivo `CS16-GBA.gba` de 33 554 432 bytes. Huella SHA-256

```text
59866ceac5660e73aed027e5fcb996795eefa1a9ee98c44d811e462d1ff8f216
```

</details>

Proyecto de aficionados sin afiliación oficial con Valve ni Nintendo. Counter-Strike, sus mapas, modelos, texturas y sonidos pertenecen a sus respectivos titulares.

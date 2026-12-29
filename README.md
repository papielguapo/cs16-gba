# CS 1.6 para Game Boy Advance

**[Descargar CS16-GBA.gba · 32 MiB](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/CS16-GBA.gba)** · **[▶ Ver partida · 1:21](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/video/CS16-GBA-Dust2.mp4)** · [Mapas](#mapas) · [Controles](#controles) · [Cable Link](#cable-link) · [Rendimiento](#rendimiento)

Adaptación no oficial de Counter-Strike 1.6 para Game Boy Advance. Juega rondas de desactivación de bomba en ocho mapas clásicos, con equipos de uno, dos o tres jugadores por bando. Puedes jugar en solitario con bots o probar el modo local para dos consolas.

<p align="center">
  <img src="img/intro.gif" width="46%" alt="Animación de papielguapo · vibe coding :) y pantalla de inicio de CS 1.6">
  <a href="https://raw.githubusercontent.com/papielguapo/cs16-gba/main/video/CS16-GBA-Dust2.mp4"><img src="img/dust2.png" width="46%" alt="Ver la partida en Dust 2 con la AK-47"></a>
</p>

**[▶ Ver la demostración en Dust 2](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/video/CS16-GBA-Dust2.mp4)** · MP4 con sonido · 13 MB

| Tiempo | Escena |
|---|---|
| 0:00 | Intro, ajustes de mira, selección de equipo y compras |
| 0:27 | Dos bajas con la AK-47, retroceso a cámara lenta y recarga |
| 0:38 | Granada HE, flash y humo |
| 1:03 | Plantado en A y desactivación con kit desde el lado CT |

Grabado en mGBA. Para mostrar ambas perspectivas, se prepararon las posiciones de los bots y el acceso a la zona A. **Aviso de destello blanco en 0:50** por la granada flash.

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

## Rendimiento

Los ocho mapas ganaron fluidez en mGBA. La media en movimiento pasó de **13,26 a 15,18 FPS (+14,5 %)**. En las pruebas de combate pasó de **14,09 a 16,10 FPS**. Ningún mapa alcanzó los 30 FPS de media en movimiento.

| Mapa | Movimiento anterior | Movimiento actual | Caminar | Girar | Combate |
|---|---:|---:|---:|---:|---:|
| Dust 2 | 11,95 | **13,65** | 13,27 | 13,94 | 15,13 |
| Inferno | 12,23 | **14,22** | 15,26 | 13,44 | 14,63 |
| Aztec | 13,08 | **14,22** | 15,26 | 13,44 | 14,98 |
| Nuke | 15,36 | **18,49** | 13,27 | 22,40 | 19,31 |
| Train | 12,80 | **14,79** | 12,61 | 16,43 | 17,32 |
| Dust | 13,65 | **15,36** | 12,61 | 17,42 | 15,78 |
| Cobblestone | 11,66 | **13,37** | 11,95 | 14,43 | 15,38 |
| Vertigo | 15,36 | **17,35** | 15,26 | 18,91 | 16,23 |
| **Media** | **13,26** | **15,18** | **13,69** | **16,30** | **16,10** |

Las cifras están en FPS. Las tres últimas columnas corresponden a la ROM actual. El rendimiento cambia según la zona, la cámara y lo que ocurre en la partida. Falta medirlo en una GBA física.

**Movimiento.** Se comparó la versión [`1ae7f47`](https://github.com/papielguapo/cs16-gba/commit/1ae7f4725249f9b1668c91193ff31fa3f042932c) con esta ROM en mGBA `0.11-199-0756cfb`. En cada mapa se caminó durante 90 refrescos y se giró durante 120, desde las mismas salidas en ambas versiones. Las medias ponderan el tiempo de cada prueba.

**Combate.** Se jugaron 16 secuencias por versión con bots, una por equipo y mapa. En cada secuencia se combinaron giros, desplazamientos, saltos, agachadas, disparos y una recarga durante 600 refrescos, unos 10 segundos. Esta medición es independiente de la de movimiento.

**Contador.** El número verde indica los fotogramas que presenta el juego. Para las pruebas también se contaron los cambios de imagen y de cámara. Se usó el valor más bajo de los tres en cada recorrido para evitar contar imágenes repetidas.

**Gráficos.** El motor descarta antes las superficies fuera de campo. Amplía directamente en memoria de vídeo las zonas sin elementos superpuestos y compone aparte los bloques de 16 × 2 píxeles que contienen armas, personajes o interfaz. La escena 3D mantiene sus 120 × 80 píxeles ampliados a 240 × 160. Las manos, las armas y la interfaz siguen a resolución completa.

En 224 vistas con la cámara, los bots, el reloj y el contador de FPS en las mismas condiciones, tanto la imagen como la profundidad coincidieron con la versión anterior. Otras 3.402 comparaciones de armas y animaciones dieron la misma imagen con ambos métodos de composición.

## Pruebas y límites

- En mGBA se comprobaron las dos salidas y las acciones de plantar y desactivar en A y B de los ocho mapas. También se probaron las compras, el uso de las armas y la recarga.
- Para probar Link se usaron dos instancias de mGBA con un transporte de datos simulado. Se comprobaron movimiento, compras, daño, C4 y pausa. Falta verificar la sincronización con dos consolas físicas y un cable real.
- La geometría parte de los mapas originales. Las puertas quedan abiertas, los bots siguen rutas adaptadas y hay diferencias en las colisiones, las escaleras, las animaciones y las mecánicas de las armas. Esta edición se centra en el modo de desactivación de bomba, sin servidores de Internet.

<details>
<summary>Verificar la descarga</summary>

Archivo `CS16-GBA.gba` de 33 554 432 bytes. Huella SHA-256

```text
a1216a6db974ee962a4cae4265a0dbea1d9f6730460d7b001d3b7e5b615f155c
```

</details>

Proyecto de aficionados sin afiliación oficial con Valve ni Nintendo. Counter-Strike, sus mapas, modelos, texturas y sonidos pertenecen a sus respectivos titulares.

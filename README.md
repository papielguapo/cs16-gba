# CS 1.6 para Game Boy Advance

**[Descargar CS16-GBA.gba · 32 MiB](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/CS16-GBA.gba)** · **[▶ Ver partida · 1:21](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/video/CS16-GBA-Dust2.mp4)** · [Modos](#modos-de-juego) · [Mapas](#mapas) · [Controles](#controles) · [Cable Link](#cable-link) · [Rendimiento](#rendimiento)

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

Vídeo de la versión anterior grabado en mGBA. Para mostrar ambas perspectivas, se prepararon las posiciones de los bots y el acceso a la zona A. **Aviso de destello blanco en 0:50** por la granada flash.

La animación de **papielguapo · vibe coding :)** aparece antes del [menú principal](img/inicio.png). Pulsa cualquier botón para saltarla.

## Primera partida

1. Abre [la ROM](CS16-GBA.gba) en mGBA. Entra en **Nueva partida** con A.
2. En la fila **Mapa**, usa izquierda y derecha para elegir el escenario. Select muestra el plano de los objetivos. B vuelve a los ajustes.
3. Elige el modo, el tamaño de los equipos, la dificultad de los bots, el dinero inicial y los tiempos de ronda y de la C4. Pulsa A para crear la partida.
4. Escoge equipo. T empieza con AK-47 y Glock 18. CT empieza con M4A1 y USP.
5. En la tienda, cambia de categoría con izquierda y derecha. Selecciona con arriba y abajo, compra con A y entra con Start.

| Nueva partida | Equipo | Tienda |
|:---:|:---:|:---:|
| ![Selección de mapa y ajustes de la ronda](img/partida.png) | ![Elección de equipo](img/equipo.png) | ![Menú de compra CT](img/tienda.png) |

**Objetivo en clásico.** Si eres T, mantén Select sin moverte en A o B durante 3 segundos para plantar. Si eres CT, mantén Select junto a la bomba durante 10 segundos para desactivarla. Con el kit, tardas 5 segundos. El radar indica la dirección del objetivo.

## Modos de juego

En **Nueva partida**, pulsa ↑ desde «Mapa» para ir a la fila **Modo**. Cambia la opción con ← y →. Las modalidades individuales funcionan en los ocho mapas.

| Modo | Objetivo |
|---|---|
| Clásico | Gana 8 o 16 rondas con tu equipo. Planta o desactiva la C4. |
| Deathmatch | Consigue 20 bajas. Si se agota el tiempo, necesitas más bajas que muertes. Reapareces con protección breve. |
| Gun Game | Cada baja te da otra arma. Completa los diez niveles, desde la Glock hasta el cuchillo. Al agotarse el tiempo también se compara tu balance de bajas y muertes. |
| Supervivencia | Elimina cada oleada antes de que se agote el tiempo. Recuperas algo de vida, blindaje y munición entre oleadas. Una muerte termina la partida. |
| Entrenamiento | Practica con uno, dos o tres blancos que reaparecen. El resumen muestra las bajas y el porcentaje de aciertos. Las bajas de práctica no desbloquean acabados. |
| Cable Link | Dos consolas con la misma versión. Partida clásica a 8 victorias con bots opcionales. |

| Entrenamiento | Gun Game | Supervivencia |
|:---:|:---:|:---:|
| ![Blancos en A](img/practica.png) | ![Ascenso a la USP](img/nivel.png) | ![Primera oleada](img/oleada.png) |

## Perfil y equipo

Pulsa **R en el menú principal** para ajustar por separado la sensibilidad horizontal y vertical, la ayuda de puntería individual y el acabado. A guarda y B cancela.

El perfil guarda bajas, muertes, mejor racha, récord de bajas por mapa y medallas por tiro a la cabeza, plantado, desactivación y racha de tres. Los rangos avanzan a las 3, 12, 30 y 75 bajas. A las 3, 12 y 30 se desbloquean los acabados Ámbar, Glaciar y Rubí. Conserva el archivo de guardado de 32 KiB junto a la ROM. Al actualizar, inicia la ROM desde el arranque y evita cargar estados de otra versión.

| Perfil | Órdenes | Marcador |
|:---:|:---:|:---:|
| ![Rango y medallas](img/perfil.png) | ![Orden de seguir](img/ordenes.png) | ![Marcador por jugador](img/marcador.png) |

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
| Mantener L sin cruceta | Asistencia vertical si está habilitada |
| L + R simultáneos sin cruceta | Poner o quitar el silenciador de M4A1 o USP |
| Toque en L | Centrar la vista o activar y quitar el zoom de un rifle con óptica |
| L + Select | Volver al arma anterior fuera de Gun Game |
| Toque en Select | Cambiar de arma |
| Mantener Select | Recargar o interactuar con la C4 en el objetivo |
| Start | Pausar y ver el plano |

En la pausa individual, **L** abre el marcador y **← / →** alternan entre órdenes de seguir, cubrir la posición, atacar A o B y actuar libremente. Si mueres en clásico y quedan aliados, **R** cambia de compañero en la cámara de espectador. En pausa, A abre la configuración de la mira y Select alterna entre A y B antes de plantar. Start reanuda la partida. B sale al menú.

| Armería | Opciones de mira |
|:---:|:---:|
| ![Vista de la AK-47 en la armería](img/armeria.png) | ![Ajustes de forma, color y tamaño de la mira](img/mira.png) |

La armería permite probar las animaciones de las 24 armas de fuego, el cuchillo, el escudo con USP, las granadas y la C4. La tienda respeta las restricciones de cada equipo. Puedes llevar una granada HE, dos flash y una de humo. Las granadas rebotan, la HE causa daño por proximidad, la flash deslumbra y el humo tapa la visión de jugadores y bots.

## Ayuda de mira

1. En el menú principal pulsa **R** para entrar en **Perfil y ajustes**.
2. Pulsa **↓ dos veces**. En **Ayuda de mira L**, elige **Sí** con → y guarda con **A**.
3. En partida, alinea la mira horizontalmente con un enemigo y mantén **L** sin tocar la cruceta unos **0,3 segundos**. Cuando aparezca **FIJADO**, la mira ajustará la altura hacia el torso. Mantén L y pulsa **R** para disparar.

La ayuda empieza desactivada y solo funciona en solitario. **AYUDA** indica que busca un enemigo visible. El humo bloquea la detección. Para corregir la altura a mano usa **L + ↑ / ↓**. Suelta L y vuelve a mantenerlo para recuperar la asistencia.

| Activación | Antes de mantener L | Con asistencia vertical |
|---|---|---|
| ![Ayuda de mira activada](img/ayuda.png) | ![Mira por encima del objetivo](img/antes.png) | ![Mira ajustada al torso](img/asistida.png) |

## Silenciadores

Con la **M4A1** o la **USP** equipada, pulsa **L y R a la vez** sin tocar la cruceta. Espera a que termine la animación. Repite el gesto para quitar el silenciador. Cada arma conserva su ajuste al cambiar de arma. El silenciador reduce el ruido y elimina el fogonazo.

Si ya estás usando la asistencia, suelta L antes de pulsar ambos botones juntos. Con L mantenido y la ayuda activa, R dispara.

![M4A1 y USP sin silenciador, con silenciador, en disparo y en recarga](img/silenciadores.png)

Arriba se ve la M4A1 y abajo la USP. De izquierda a derecha se muestran el arma sin silenciador, con silenciador, al disparar y al recargar.

## Visor y combate

**AWP y Scout.** Un toque en L activa el zoom 2× con la cruceta negra del visor. Otro toque recupera la mira personalizada. Mantén L y pulsa ↑ o ↓ para apuntar en vertical. Para probarlos, elige $16 000 de dinero inicial y compra el fusil en la tienda.

| Scout | AWP |
|:---:|:---:|
| ![Cruceta del Scout](img/scout.png) | ![Cruceta del AWP](img/awp.png) |

Las ráfagas desplazan el punto de impacto según el arma. Suelta el gatillo para recuperar precisión. Agacharte reduce el retroceso y la dispersión. Correr o saltar aumenta la dispersión. Los impactos en la cabeza duplican el daño y los de las piernas lo reducen. Se muestran casquillos, marcas temporales en las paredes, avisos de baja y la dirección de los disparos recibidos. Las marcas desaparecen al mover la cámara.

Los bots reaccionan al ruido cercano de pasos y disparos, intentan flanquear y buscar cobertura y cambian de destino al activarse la C4. En solitario, los rivales también lanzan granadas. Los pasos usan cuatro sonidos según el material cercano al suelo. El comportamiento de los bots y la detección de superficies son aproximados.

## Cable Link

**Modo experimental para dos jugadores.** Usa dos GBA, un cable Link para GBA y la misma versión de la ROM en ambas consolas.

1. Conecta el cable y elige **Cable Link / 2P** en ambos menús.
2. J1 juega como T, elige el mapa y los ajustes y pulsa A para conectar. J2 juega como CT y espera la configuración de J1.
3. Para un duelo, elige **1 contra 1**. En **2 contra 2** y **3 contra 3**, los bots completan los equipos.
4. Cada jugador compra su equipo y pulsa Start. La ronda comienza cuando ambos están listos.

Start pausa la partida para los dos. En la pausa, Start reanuda y B sale. Si la conexión falla, vuelve al menú en las dos consolas y comprueba el cable y la versión de la ROM.

## Rendimiento

La media de movimiento pasó de **15,18 a 15,43 FPS** y la de combate de **16,10 a 16,43 FPS** en mGBA. La ROM todavía no alcanza los 30 FPS en movimiento. El rendimiento varía según la zona, el ángulo y la actividad de la partida.

| Mapa | Movimiento anterior | Movimiento actual | Caminar | Girar | Combate |
|---|---:|---:|---:|---:|---:|
| Dust 2 | 13,65 | 13,94 | 13,27 | 14,43 | 15,43 |
| Inferno | 14,22 | 14,22 | 15,26 | 13,44 | 14,93 |
| Aztec | 14,22 | 14,51 | 15,26 | 13,94 | 15,48 |
| Nuke | 18,49 | 19,06 | 13,94 | 22,90 | 19,61 |
| Train | 14,79 | 14,79 | 12,61 | 16,43 | 17,77 |
| Dust | 15,36 | 15,36 | 12,61 | 17,42 | 16,08 |
| Cobblestone | 13,37 | 13,65 | 11,95 | 14,93 | 15,63 |
| Vertigo | 17,35 | 17,92 | 15,26 | 19,91 | 16,52 |
| **Media** | **15,18** | **15,43** | **13,77** | **16,67** | **16,43** |

**Método.** Se comparó la ROM de [la versión anterior](https://github.com/papielguapo/cs16-gba/commit/34e4320097592cc07253c7e05819759b94df3cb3) con esta versión en mGBA 0.11-199-0756cfb. Cada mapa se probó durante 90 refrescos caminando y 120 girando. Las tres últimas columnas corresponden a la ROM actual. Las medias ponderan el tiempo. El contador verde mide fotogramas presentados. El ensayo toma el menor recuento entre fotogramas presentados, cambios de imagen y cambios de cámara.

**Combate.** Se midieron por separado 16 secuencias de 600 refrescos con bots, una por equipo y mapa, combinando desplazamientos, giros, disparos, saltos, agachadas y recarga.

**Calidad.** Se mantiene la escena 3D de 120 × 80 ampliada a 240 × 160 con armas e interfaz a resolución completa. En 224 vistas controladas coincidieron la imagen y la profundidad con la ROM anterior. Se comprobó el zoom de ambos rifles en los ocho mapas. Las pruebas no incluyen una GBA física.

## Pruebas y límites

- En mGBA se comprobaron las dos salidas y las acciones de plantar y desactivar en A y B de los ocho mapas. También se probaron las compras, el uso de las armas y la recarga.
- Para probar Link se usaron dos instancias de mGBA con un transporte de datos simulado. Se comprobaron movimiento, compras, daño, C4 y pausa. Falta verificar la sincronización con dos consolas físicas y un cable real.
- La geometría parte de los mapas originales. Las puertas quedan abiertas, los bots siguen rutas adaptadas y hay diferencias en las colisiones, las escaleras, las animaciones y las mecánicas de las armas. El multijugador es local y experimental.

<details>
<summary>Verificar la descarga</summary>

Archivo `CS16-GBA.gba` de 33 554 432 bytes. Huella SHA-256

```text
4bbb9123aa4da04cfe6917c2837d036de94277d6720183d5bb227a09f746f5fd
```

</details>

Proyecto de aficionados sin afiliación oficial con Valve ni Nintendo. Counter-Strike, sus mapas, modelos, texturas y sonidos pertenecen a sus respectivos titulares.

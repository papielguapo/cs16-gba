# CS 1.6 para Game Boy Advance

**[Descargar ROM bilingüe ES / EN](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/CS16-GBA-EN-ES.gba)** · [English](README.md)

Pulsa **L en el menú principal** para cambiar de idioma. La elección se guarda al instante. Las voces y los gráficos originales se conservan. Para Skin Studio o Arcos P5 utiliza la ROM original. Las herramientas actuales no aceptan la versión bilingüe.

**[Descargar la ROM original · 32 MiB](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/CS16-GBA.gba)** · **[Ver el vídeo en YouTube](https://youtu.be/SCmvJp9FAH4)** · [Guía de Link4](Guia-Link4.md)

Juega en Dust II con bots, rescata a los cuatro rehenes de Assault o monta un 2 contra 2 con amigos. **Link4** reúne nueve mapas en una ROM para Game Boy Advance. El multijugador por cable admite de dos a cuatro consolas y sigue en pruebas. Hemos comprobado la sincronización en emulación y falta probarla en consolas físicas.

<p align="center">
  <a href="https://youtu.be/SCmvJp9FAH4"><img src="img/link4/portada.png" width="46%" alt="Ver en YouTube la adaptación de Counter-Strike 1.6 a Game Boy Advance"></a>
  <a href="https://youtu.be/SCmvJp9FAH4?t=94"><img src="img/link4/dust2.png" width="46%" alt="Abrir la demostración del 2 contra 2 en Dust II"></a>
</p>

[Primera partida](#primera-partida) · [Controles](#controles) · [Armería](#armería) · [Mapas](#mapas) · [Modos](#modos-de-juego) · [Cable Link](#cable-link) · [Rendimiento](#rendimiento)

## CS Arcos P5 y Skin Studio

**[Descargar ambos programas para Windows x64](https://github.com/papielguapo/cs16-gba/releases/download/arcos-p5-v1.0.0/Arcos-P5-Skin-Studio-win64.zip)** · [Descargas individuales y guía](https://github.com/papielguapo/cs16-gba/releases/tag/arcos-p5-v1.0.0)

Abre `Arcos-P5.exe` para crear una copia de Link4 con **cs_arcos** en lugar de Assault. Elige rehenes clásicos o cuatro personajes adultos personalizados en ropa interior. Sube hasta la quinta planta y mantén Select junto a cada grupo para iniciar el rescate. Para Link, todos debéis usar la misma copia. Se probó con dos y cuatro instancias emuladas.

El ZIP incluye dos herramientas independientes. Usa la ROM base con cada programa. Skin Studio y Arcos P5 no admiten aplicar un parche sobre el otro.

## Skin Studio para Windows

**[Descargar el editor .exe](https://github.com/papielguapo/cs16-gba/releases/download/skin-studio-v1.0.0/CS16-Skin-Studio.exe)** · [Pack con la ROM y el editor](https://github.com/papielguapo/cs16-gba/releases/download/skin-studio-v1.0.0/CS16-Skin-Studio-win64.zip) · [Guía y código del editor](skin-studio/)

Abre la ROM original de Link4. Arrastra un `v_*.mdl` de CS 1.6 o un ZIP y elige su destino. Puedes añadir varias skins a una misma arma. Pulsa **Calcular** para comprobar si caben y **Compilar ROM** para crear una copia. En esa copia entra en **Armería**, elige el arma y pulsa **Select** para ir cambiando de skin. El juego recuerda tu elección.

<a href="skin-studio/"><img src="img/link4/studio.png" width="840" alt="Vista previa del Butterfly en Skin Studio, con controles de posición y secuencia"></a>

| Cuchillo clásico | Butterfly Vanilla | Butterfly Fade importado |
|:---:|:---:|:---:|
| ![Clásico](img/link4/skin-classic.png) | ![Vanilla](img/link4/skin-vanilla.png) | ![Fade](img/link4/skin-fade.png) |

El límite es de 15 variantes importadas por arma, según el espacio disponible. Los personajes se eligen en Windows, uno por bando. **Ampliar espacio** es opcional y reduce las poses distintas de recarga y desenfunde de las armas de serie. Las capturas muestran una prueba con los modelos de alton1k y crazyPigeon. Las descargas públicas no incluyen sus paquetes de skins.

## Primera partida

1. Abre `CS16-GBA.gba` en mGBA. Pulsa un botón para saltar la [intro de papielguapo](img/intro.gif) y elige **Nueva partida** con **A**.
2. En **Mapa**, usa **← / →** para cambiar de escenario. **Select** muestra el plano y **B** vuelve a los ajustes. Pulsa **↑** desde **Mapa** para ir directamente a **Modo**.
3. Para empezar, prueba **Dust II** en **Clásico / 8** con equipos de **3 contra 3**. Pulsa **A** y elige bando. Los terroristas (T) empiezan con AK-47 y Glock 18. Los antiterroristas (CT) llevan M4A1 y USP.
4. En la tienda, cambia de categoría con **← / →**, elige con **↑ / ↓** y compra con **A**. Pulsa **Start** para entrar en la ronda.

| Ajustes | Equipo | Tienda |
|:---:|:---:|:---:|
| ![Selección de mapa y número de jugadores](img/link4/partida.png) | ![Elección de equipo terrorista](img/link4/equipo.png) | ![Precio y disponibilidad de los fusiles](img/link4/tienda.png) |

**Si actualizas el juego**, guarda una copia de tu archivo de batería `.sav`. Para recuperar el perfil, la copia debe tener el mismo nombre que la ROM, por ejemplo `CS16-GBA.sav`. Arranca desde el inicio. Evita cargar estados rápidos de otras versiones.

## Controles

| Botón en partida | Acción |
|---|---|
| ↑ / ↓ y ← / → | Avanzar o retroceder y girar |
| Mantener L + ↑ / ↓ | Subir o bajar la mira |
| Mantener L + ← / → | Desplazarse de lado |
| Toque en L | Centrar la vista o cambiar el aumento del visor |
| Mantener L sin dirección | Usar la [ayuda de mira](#ayuda-de-mira) si está activa |
| A / mantener B | Saltar / agacharse. Se pueden combinar |
| R | Disparar. Con una granada, mantener para preparar y soltar para lanzar |
| L y R a la vez sin dirección | Poner o quitar el silenciador de M4A1 y USP. Con Glock 18 y FAMAS, alternar la ráfaga de tres |
| Toque en Select / L + Select | Cambiar de arma / volver a la anterior |
| Mantener Select | Recargar o interactuar con la C4 o los rehenes |
| Start | Pausar, consultar el plano o reanudar. En pausa, L muestra el marcador |
| R / L al observar | Cambiar de compañero / alternar entre primera persona y cámara de seguimiento |

### Recoger un arma

Cuando veas **SEL > AK-47**, suelta el gatillo, espera a que acabe la animación y pulsa **Select + →**. Recoges el arma con las balas del cargador y las de reserva. Si llevabas otra en esa ranura, se queda en el suelo. Funciona también en Link. [Mira cómo J4 cambia su M4A1 por una AK-47 en el vídeo](https://youtu.be/SCmvJp9FAH4?t=103).

En **Perfil → Recoger armas**, elige **Manual** para decidir cada vez, **Hueco** para llenar ranuras vacías o **Mejor** para aceptar también armas de mayor precio. Gun Game y el campo de tiro mantienen su equipamiento propio.

### Atajos con Select

Pulsa primero **Select**. Sin soltarlo, toca el segundo botón entre 0,1 y 0,25 segundos después. La recogida con **→** también admite la pulsación simultánea cuando aparece el aviso.

| Segundo botón | Acción |
|---|---|
| R | Sacar el cuchillo o volver al arma |
| A | Soltar el arma principal o la pistola en reposo, solo en partida local |
| B | Dejar la C4 para que otro terrorista la recoja al acercarse |
| → / ← | Recoger el arma indicada / examinar el arma actual |
| ↑ / ↓ | Alternar el paso silencioso / girar 180° |

### Ayuda de mira

Pulsa **R** en el menú principal. En **Ayuda de mira L**, elige **Suave**, **Media** o **Alta** y guarda con **A**. Alinea la mira horizontalmente con el enemigo y mantén **L** sin tocar la cruceta unos 0,3 segundos. Cuando aparezca **FIJADO**, la mira ajustará la altura. Mantén L y pulsa R para disparar. El humo bloquea la detección. La asistencia está desactivada en Link.

En partida local, pulsa **Start** y luego **A** para cambiar forma, color, tamaño, grosor, separación y contorno de la mira. En la pausa, **← / →** cambia las órdenes a los bots. Puedes pedirles que te sigan, cubran una posición o vayan al objetivo.

| Mira | Perfil | Órdenes |
|:---:|:---:|:---:|
| ![Mira circular blanca](img/link4/mira.png) | ![Ajustes de sensibilidad, asistencia y recogida](img/link4/perfil.png) | ![Plano de Dust II con la orden Seguidme](img/link4/ordenes.png) |

## Armería

Prueba las 24 armas de fuego, el cuchillo, las tres granadas, la C4 y el escudo con USP. En **Armería**, usa **↑ / ↓** para cambiar de categoría y **← / →** para elegir arma. **R** prueba el ataque y **L** reproduce la recarga o el equipamiento. Sobre el cuchillo, **Select** alterna entre **Clásico** y **Butterfly Vanilla**.

| Clásico | Butterfly Vanilla | Inspección |
|:---:|:---:|:---:|
| ![Cuchillo clásico](img/link4/clasico.png) | ![Selección de Butterfly en la armería](img/link4/vanilla.png) | ![Butterfly durante la inspección](img/link4/butterfly.png) |

Pulsa **R** en el menú principal para cambiar de acabado. Ámbar, Glaciar y Rubí se desbloquean a las 3, 12 y 30 bajas. Pulsa **R** de nuevo para consultar el historial de armas y los retos.

### Visores y silenciadores

- **AUG y SG 552** alternan entre vista normal y 2× con un toque en **L**. El arma permanece visible.
- **AWP, Scout, G3SG1 y SG 550** pasan de vista normal a 2×, luego a 4× y después vuelven a la vista normal. La retícula negra del visor sustituye a la mira personalizada.
- **M4A1 y USP** conservan por separado el ajuste del silenciador. Para cambiarlo, suelta primero L si estás usando la asistencia y pulsa **L + R** a la vez, sin tocar la cruceta.

| AUG a 2× | AWP a 4× | M4A1 con silenciador |
|:---:|:---:|:---:|
| ![AUG con el arma visible](img/link4/aug.png) | ![Cruceta negra del AWP](img/link4/awp.png) | ![M4A1 silenciada](img/link4/m4.png) |

Las granadas rebotan. La HE daña a quienes estén cerca, la flash deslumbra y [el humo](img/link4/smoke.png) bloquea la visión de jugadores y bots. Puedes llevar una HE, dos flash y una de humo.

## Mapas

| Dust II · `de_dust2` | Inferno · `de_inferno` | Aztec · `de_aztec` |
|:---:|:---:|:---:|
| ![Dust II](img/link4/dust2.png) | ![Inferno](img/link4/inferno.png) | ![Aztec](img/link4/aztec.png) |
| **Nuke · `de_nuke`** | **Train · `de_train`** | **Dust · `de_dust`** |
| ![Nuke](img/link4/nuke.png) | ![Train](img/link4/train.png) | ![Dust](img/link4/dust.png) |
| **Italy · `cs_italy`** | **Vertigo · `de_vertigo`** | **Assault · `cs_assault`** |
| ![Una gallina en Italy](img/link4/italy.png) | ![Vertigo](img/link4/vertigo.png) | ![Almacén de Assault](img/link4/assault.png) |

**Bomba.** En los siete mapas `de_`, si llevas la C4, quédate quieto en A o B y mantén **Select** durante 3 segundos. Como CT, mantén **Select** junto a la bomba durante 10 segundos para desactivarla. Con kit bastan 5 segundos.

**Rescate.** En Italy y Assault, los CT mantienen **Select** cerca de los [cuatro rehenes](img/link4/rescate.png) y cubren su salida hasta la zona de rescate. El plano indica los rehenes con **H** y la zona de rescate con **R**. En Cable Link, estos dos mapas se juegan por eliminación.

## Modos de juego

| Modo local | Objetivo |
|---|---|
| Clásico | Ganar 8 o 16 rondas con tu equipo |
| Deathmatch | Llegar a 20 bajas o acabar con más bajas que muertes |
| Gun Game | Conseguir una baja con cada una de las diez armas, de la Glock al cuchillo |
| Supervivencia | Resistir oleadas con reabastecimiento y un líder reforzado cada tres oleadas |
| Precisión | Acertar al menos 15 de 20 disparos en 60 segundos |
| Velocidad | Lograr 10 bajas con armas de fuego en 30 segundos |
| Competitivo | Ganar 9 rondas. Se cambia de bando tras la octava y un empate a 8 se resuelve en la ronda 17 |
| Torneo | Ganar dos rondas por mapa en cuartos, semifinal y final contra Halcón, Cobra y Titán |
| Entrenamiento | Practicar con blancos sin afectar al historial de armas |

## Cable Link

**Para un 2 contra 2 sin bots** hacen falta cuatro GBA, una copia de la misma versión en cada consola y tres cables Game Link de GBA con el sistema oficial. Conecta los cables con las consolas apagadas. La [guía de Link4](Guia-Link4.md) enlaza al esquema de conexión y las combinaciones con bots.

1. Abrid **Cable Link / 2P** en cada consola. Aunque la entrada del menú dice «2P», la sala admite **2, 3 o 4 jugadores**.
2. Elegid el mismo número de consolas con **← / →**, indicad la preferencia de equipo con **↑ / ↓** y pulsad **A**.
3. J1 elige mapa, tamaño de equipo, dinero y duración de ronda. En **2 contra 2** con cuatro personas en **Auto**, J1 y J3 serán T, J2 y J4 serán CT.
4. Revisad los equipos y pulsad **A**. Cada jugador compra y pulsa **Start**. La ronda arranca cuando todos estén listos.

**Start** pausa a todos. En pausa, **B** termina la sesión para todos. Si se corta el enlace, volved al menú y cread la sala de nuevo.

![Sala de cuatro, reparto de equipos, baja, recogida de una AK-47 y marcador en mGBA](Link4-GBA.png)

## Vídeo

**[I Put Counter-Strike 1.6 on Game Boy Advance](https://youtu.be/SCmvJp9FAH4)** · Narración y subtítulos en inglés. Los menús del juego están en español.

| Tiempo | Escena |
|---|---|
| [0:00](https://youtu.be/SCmvJp9FAH4?t=0) | La ROM de 32 MiB y la intro |
| [0:12](https://youtu.be/SCmvJp9FAH4?t=12) | Personalización de la mira, puntería y movimiento |
| [0:22](https://youtu.be/SCmvJp9FAH4?t=22) | Compra, órdenes a los bots y reto de 20 disparos |
| [0:34](https://youtu.be/SCmvJp9FAH4?t=34) | Butterfly, retroceso de la AK y silenciador de la M4A1 |
| [0:52](https://youtu.be/SCmvJp9FAH4?t=52) | Zoom del AWP, HE, flash y humo. **Destello blanco cerca de 1:04** |
| [1:12](https://youtu.be/SCmvJp9FAH4?t=72) | Los nueve mapas, las gallinas de Italy y el rescate en Assault |
| [1:34](https://youtu.be/SCmvJp9FAH4?t=94) | Cuatro jugadores, 2 contra 2 y recogida de armas |
| [1:50](https://youtu.be/SCmvJp9FAH4?t=110) | Plantado y desactivación en B |

Vídeo y capturas de mGBA. Algunas escenas usan posiciones e inventarios preparados para la demostración. En el 2 contra 2 se simula el enlace entre cuatro instancias del emulador. La voz en inglés y la música original se generaron con Sound.

[Vídeo anterior en Dust II · MP4 con sonido](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/video/CS16-GBA-Dust2.mp4) · Versión anterior de la ROM. Contiene un destello blanco en 0:50.

## Rendimiento

| Prueba en mGBA | Media de los nueve mapas |
|---|---:|
| Movimiento en solitario | 15,58 FPS |
| Combate en solitario | 15,85 FPS |
| Giro con cuatro jugadores simulados | 13,38 FPS |

**El objetivo de 30 FPS sostenidos sigue pendiente.** El contador puede subir con la cámara quieta. La [guía de rendimiento por mapa](Guia-Link4.md#rendimiento-en-los-nueve-mapas) explica los recorridos y las mediciones.

En 630 vistas de referencia se conservaron el color y la profundidad del escenario respecto a Competitivo. En una comparación de la interfaz de Train cambiaron un punto del radar y un aviso de radio. Las 16 pruebas del enlace simulado dieron 38.094 comparaciones de posiciones sin discrepancias. La simulación omite el tiempo que un cable físico tarda en transmitir los datos.

<details>
<summary>Verificar la descarga original</summary>

Archivo `CS16-GBA.gba` de 33 554 432 bytes. La huella SHA-256 corresponde a la ROM sin personalizar.

```text
dc20d61934476b99237678f3330c5e3f8fded4e7dac221bb1a139d6d6b1ebb37
```

</details>

Proyecto de aficionados de papielguapo sin afiliación oficial con Valve ni Nintendo. Counter-Strike, sus mapas, modelos, texturas y sonidos pertenecen a sus respectivos titulares.

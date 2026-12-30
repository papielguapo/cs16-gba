# CS16 GBA · Cable Link para cuatro

Una ROM de 32 MiB para Game Boy Advance. Incluye los nueve mapas, el juego local de Competitivo y una sala para dos, tres o cuatro consolas. Usa la misma versión en todas las consolas y arranca desde el inicio. Para conservar tu perfil, duplica tu guardado de batería y llama a la copia **CS16-GBA.sav**. Evita cargar estados de otra versión.

## Cómo recoger un arma

1. Acércate al arma caída antes de que termine la ronda. El aviso **SEL > AK-47**, por ejemplo, indica qué arma puedes coger.
2. Deja de disparar y espera a que termine la animación. Pulsa **Select + →**. También puedes pulsar primero Select y tocar derecha enseguida sin soltar Select.
3. El arma ocupa la ranura de su tipo. Conserva las balas del cargador y las de reserva. Si llevabas otra arma distinta en esa ranura, se queda en el suelo.

En Link, puede recogerla cualquiera de los dos equipos. Si el personaje cae con un cuchillo o una granada en la mano, deja su arma principal o, si no tiene una, la pistola. Si dos personas intentan recoger la misma arma en el mismo intercambio de datos, tiene prioridad el número de jugador más bajo. La C4 se recoge por proximidad y solo por los terroristas.

En el menú principal pulsa **R → Recoger armas**. Usa **Manual** para decidir cada vez, **Hueco** para recoger solo si la ranura está libre o **Mejor** para aceptar también armas de mayor precio. Guarda con A.

![Sala, equipos, baja y recogida de la AK-47](Link4-GBA.png)

## Cómo montar un 2 contra 2

1. Con las consolas apagadas, conecta las cuatro GBA mediante los cables Game Link de GBA. Con el sistema oficial hacen falta tres cables para cuatro jugadores. Cada consola debe llevar su propia copia de la ROM. [Esquema de conexiones de Nintendo](https://csassets.nintendo.com/noaext/image/private/t_KA_PDF/agblink#page=1).
2. Abrid **Cable Link** en cada consola. Elegid **4** con izquierda o derecha. Todos debéis indicar la misma cantidad. Arriba y abajo eligen la preferencia de equipo. Pulsad **A**.
3. **J1** elige el mapa, el dinero inicial y la duración de la ronda. Deja **Jugadores** en **2 contra 2** y pulsa A. Con todos en Auto, J1 y J3 son terroristas, J2 y J4 son CT. Las preferencias se equilibran si hay demasiadas personas en un bando.
4. Revisad la pantalla **Equipos**. Pulsad A para pasar a la compra. Cada persona compra por separado y pulsa **Start** cuando esté lista. La ronda comienza cuando todos hayan confirmado.

| GBA conectadas | 1 contra 1 | 2 contra 2 | 3 contra 3 |
|---|---|---|---|
| 2 | Sin bots | 2 bots | 4 bots |
| 3 | — | 1 bot | 3 bots |
| 4 | — | Sin bots | 2 bots, uno por equipo |

En los siete mapas de bomba, el primer terrorista empieza con la C4. Puede dejarla con **Select y luego B**. Si cae, otro terrorista puede recogerla. En A o B, quédate quieto y mantén Select para plantar. Los CT mantienen Select junto a la bomba para desactivarla. En **Italy** y **Assault** se juega por eliminación en Link. El rescate de rehenes se mantiene en partida local.

- **Start** pausa a todos. En pausa, **L** alterna entre plano y marcador. **Start** reanuda y **B** da por terminada la sesión para todos.
- Al morir, **R** cambia de compañero y **L** alterna la cámara. Al terminar la ronda, pulsad Start para pasar a la siguiente compra.
- La asistencia de mira y la opción de soltar un arma manualmente con Select y A solo están disponibles en local. La recogida de armas caídas funciona también en Link.
- Si se corta el enlace, volved al menú y cread la sala de nuevo. Comprobad que todos usáis esta ROM y que la cantidad de consolas es la misma.

El modo Cable Link se ha probado mediante emulación con intercambio de datos simulado. Falta validar la comunicación en cuatro consolas físicas.

## Partida local

En **Nueva partida**, pulsa arriba para saltar a **Modo** y cambia con izquierda o derecha. Elige el mapa, el número de jugadores y la dificultad. Pulsa A para elegir equipo, compra con A y entra con Start. En los mapas de bomba, los terroristas plantan en A o B y los CT desactivan. Italy y Assault tienen rehenes.

| Modo | Objetivo |
|---|---|
| Clásico | Ganar 8 o 16 rondas, según la opción |
| Deathmatch | Llegar a 20 bajas con reaparición inmediata o acabar con más bajas que muertes |
| Gun Game | Avanzar por diez armas |
| Supervivencia | Aguantar oleadas con reabastecimiento, granadas y un líder reforzado cada tres oleadas |
| Precisión | Acertar al menos 15 de 20 disparos en 60 segundos |
| Velocidad | Conseguir 10 bajas con armas de fuego en 30 segundos |
| Competitivo | Ganar 9 rondas. Tras la octava, el equipo cambia de bando y conserva su puntuación. Si empatan a 8, decide la ronda 17 |
| Torneo | Ganar dos rondas por mapa. Cuartos, semifinal y final contra Halcón, Cobra y Titán. Start avanza al siguiente cruce. Una derrota en el cruce elimina al equipo |
| Entrenamiento | Practicar con blancos sin afectar al historial de armas |

Los tres mapas del torneo empiezan en el elegido y siguen el orden del selector. El torneo es local contra bots y se juega en una sesión. Los rivales usan nombres de equipo y dificultad progresiva hasta el máximo disponible.

## Controles generales

| Pulsación | Acción |
|---|---|
| Cruceta | Avanzar, retroceder o girar |
| Mantener L + cruceta | Arriba y abajo ajustan la altura de la mira. Izquierda y derecha mueven al jugador de lado |
| L breve y sin cruceta | AUG y SG 552 alternan entre vista normal y 2× con el arma visible. AWP, Scout, G3SG1 y SG 550 alternan entre vista normal, 2× y 4× con retícula negra |
| Mantener L sin dirección | Asistencia vertical si está activa y hay un objetivo visible, fuera de Link |
| R | Disparar. Mantener para fuego continuo con las automáticas y los dos francotiradores semiautomáticos |
| Mantener y soltar R con granada | Preparar y lanzar |
| L y R juntos sin dirección | M4A1 y USP alternan silenciador. Glock y FAMAS alternan ráfaga de tres |
| A / B | Saltar / mantener para agacharse. Se pueden combinar |
| Select breve | Pasar por las armas y granadas |
| L + Select | Volver al arma anterior |
| Mantener Select | Recargar. En el objetivo, quedarse quieto para plantar, desactivar o liberar rehenes |
| Start | Pausa y plano. L abre el marcador. En partida local, A permite cambiar la mira |
| Izquierda y derecha en pausa | Elegir una orden en partida local. Start reanuda el juego |
| R / L al observar | Cambiar de compañero / alternar cámara en primera persona y cámara de seguimiento |

### Atajos con Select

Pulsa primero Select. Tras una décima de segundo, sin soltarlo, toca el segundo botón antes de que transcurra un cuarto de segundo. Para recargar mientras giras, mantén antes la dirección y luego pulsa Select. Para recoger un arma cuando aparece el aviso también puedes pulsar Select y derecha a la vez. Las páginas 6 y 7 de Controles recuerdan los atajos.

| Segundo botón | Acción |
|---|---|
| R | Sacar el cuchillo o volver al arma |
| A | Soltar la pistola o el arma principal en reposo, solo en partida local |
| B | Dejar la C4 en el suelo si la llevas |
| → | Recoger el arma indicada en pantalla |
| ← | Examinar el arma. R, L o A interrumpen la animación |
| ↑ | Alternar paso silencioso |
| ↓ | Girar 180° |

En la armería, pulsa Select sobre el cuchillo para elegir clásico o Butterfly Vanilla.

## Perfil y equipo

En el menú principal pulsa **R** para entrar en el perfil. En **Recoger armas** elige **Manual**, **Hueco** para llenar ranuras vacías o **Mejor** para aceptar también armas de mayor precio. El precio es el criterio de sustitución. Confirma con A. Puedes cambiar la ayuda de mira, las sensibilidades y el acabado en la misma pantalla. R abre el historial y los retos.

Los terroristas recogen la C4 acercándose. Al dejarla hay un breve margen para alejarse. Si muere quien la lleva, queda donde cayó. Los aliados pueden recuperarla y plantar. El radar y el aviso dorado orientan al equipo. La recogida de armas de los caídos y el relevo de la C4 se sincronizan en Link. Gun Game y el campo de tiro mantienen su equipamiento propio.

Los compañeros pueden seguirte, mantener una posición, ir a A o B y cubrir al que planta o desactiva. En los mapas de rescate puedes enviarlos a los rehenes o a la zona de rescate. Los bots se reparten tareas de asalto, flanqueo y emboscada. Los avisos en pantalla complementan las voces existentes.

Cada mapa tiene un efecto ambiental breve propio, sintetizado para la ROM. Los pasos de los bots cercanos y los disparos rivales usan canales izquierdo, central o derecho. Se aprecia mejor en estéreo. La animación de caída usa siete poses por bando a partir de los modelos del juego. En modos con reaparición se conserva el último cuerpo de cada bot hasta la siguiente baja de ese bot o un cambio de ronda. El resumen muestra puntos de vida quitados y recibidos en la ronda.

## Rendimiento en los nueve mapas

En mGBA, la media local de movimiento pasó de **15,548 a 15,580 FPS**. En combate pasó de **15,706 a 15,850 FPS**. El giro con cuatro jugadores simulados dio **13,38 FPS** de media. El objetivo de 30 FPS sostenidos sigue pendiente.

| Mapa | Movimiento anterior | Movimiento actual | Caminar | Girar | Combate | Giro 4 J simulado |
|---|---:|---:|---:|---:|---:|---:|
| de_dust2 | 13,94 | 14,22 | 13,94 | 14,43 | 15,38 | 12,69 |
| de_inferno | 14,79 | 14,79 | 15,93 | 13,94 | 15,13 | 11,70 |
| de_aztec | 15,07 | 15,07 | 15,93 | 14,43 | 15,03 | 12,44 |
| de_nuke | 19,34 | 19,34 | 13,94 | 23,39 | 19,71 | 17,17 |
| de_train | 15,36 | 15,36 | 13,27 | 16,92 | 18,07 | 15,18 |
| de_dust | 16,50 | 16,50 | 13,94 | 18,42 | 16,28 | 13,19 |
| cs_italy | 12,80 | 13,08 | 10,62 | 14,93 | 13,84 | 11,45 |
| de_vertigo | 18,49 | 18,49 | 15,93 | 20,41 | 16,67 | 13,69 |
| cs_assault | 13,65 | 13,37 | 12,61 | 13,94 | 12,54 | 12,94 |

Se cuentan imágenes nuevas con cambio de cámara en recorridos de 90 refrescos caminando y 120 girando. El combate suma dos secuencias de 600 refrescos por mapa con movimiento, disparos, saltos y recargas. La última columna usa cuatro núcleos de mGBA girando durante 240 refrescos, con intercambio de paquetes simulado y sin medir el tiempo de transmisión de un cable físico. Los FPS de una captura mientras el jugador está quieto pueden ser más altos.

La optimización conserva la resolución y los recursos gráficos. El motor reutiliza cálculos de visibilidad y reduce trabajo en el dibujo de texturas. En el 2 contra 2 sin bots, el paquete habitual por consola bajó de 11 a 9 palabras de 16 bits. Las granadas y la recogida de armas usan intercambios adicionales cuando hacen falta.

## Qué se comprobó

El color del escenario y la profundidad coincidieron con Competitivo en 630 vistas. Se probaron 36 vistas de referencia, 252 poses con bots y 342 ángulos de giro. De las 252 vistas que también se compararon con la interfaz, 251 coincidieron por completo. En una imagen de Train cambiaron un punto del radar y el aviso de radio.

Las 16 pruebas de Link sumaron 38.094 comparaciones de posiciones entre consolas sin discrepancias. Se probaron los nueve mapas con cuatro jugadores. En Dust 2 también se comprobaron dos y tres jugadores, equipos con bots, pausa, compra, humo, disparos, baja, cambio de arma, C4, marcador y espectador. Para aislar casos concretos, algunas pruebas colocan a los jugadores en posiciones conocidas o preparan el inventario antes de accionar los controles.

La prueba de juego usa una compilación de ensayo con los paquetes intercambiados por el simulador. Por separado se ejecutó el código ARM del puerto serie con registros y temporizador simulados para dos, tres y cuatro jugadores, incluyendo reintentos, cancelación y pérdida de conexión. La ROM entregada usa el puerto serie de GBA.

SHA-256 de CS16-GBA.gba

dc20d61934476b99237678f3330c5e3f8fded4e7dac221bb1a139d6d6b1ebb37

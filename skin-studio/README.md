# CS16 Skin Studio

[Descargar el programa para Windows x64](https://github.com/papielguapo/cs16-gba/releases/download/skin-studio-v1.0.0/CS16-Skin-Studio.exe) · [Descargar el ZIP con Link4](https://github.com/papielguapo/cs16-gba/releases/download/skin-studio-v1.0.0/CS16-Skin-Studio-win64.zip) · [Volver al juego](../README.md)

Skin Studio convierte modelos GoldSrc de Counter-Strike 1.6 en fotogramas para Game Boy Advance. Funciona localmente con .NET Framework 4.8, sin instalador, conexión ni cuenta. La aplicación no lleva firma digital.

![Vista previa de la animación de inspección](../img/link4/studio.png)

## Crear tu primera ROM

1. Extrae el ZIP de la versión y abre `CS16-Skin-Studio.exe`. Si tienes el programa suelto, pulsa **Abrir ROM** y elige la [ROM original de Link4](https://raw.githubusercontent.com/papielguapo/cs16-gba/main/CS16-GBA.gba). La aplicación comprueba su SHA-256.
2. Pulsa **Importar skins** o arrastra un archivo MDL o ZIP de CS 1.6 a la ventana. Si el paquete es RAR o 7z, descomprímelo primero. Para una AK, por ejemplo, busca `models/v_ak47.mdl`. Usa archivos de procedencia conocida y con permiso para usarlos.
3. Comprueba **Destino en el juego**. La app reconoce los nombres habituales. Puedes corregir el destino o asignar un nombre de hasta 15 caracteres para mostrar en la GBA.
4. Selecciona la acción debajo de la vista previa y pulsa ▶. Prueba **Ataque**, **Recarga**, **Equipar** e **Inspección**. Si el autor usó nombres especiales, elige a la derecha la secuencia del MDL que corresponde a esa acción. Puedes comparar el resultado con el arma original.
5. Ajusta la escala y la posición. Usa **Invertir izquierda y derecha** para un arma zurda. Para ajustar el fogonazo, haz clic en la boca del cañón dejando 16 píxeles de margen. El clic derecho restaura la posición automática. Hazlo después de cambiar el encuadre.
6. Importa más modelos y marca **Usar al iniciar** en tu favorito por cada arma. La estrella identifica al elegido. **Calcular** prepara y verifica los fotogramas en memoria. Si el conjunto cabe, pulsa **Compilar ROM** y elige un nombre nuevo. Se crea una copia independiente de 32 MiB. La ROM de partida y el guardado original quedan intactos.

**Guarda tu trabajo con Guardar pack.** El archivo `.cspack` conserva los modelos y sus ajustes, sin guardar rutas de tu PC. Puedes abrirlo después, incorporar otros modelos y volver a compilar desde la ROM original. El editor solo admite la ROM base como entrada. Para cambiar un proyecto guardado, usa **Abrir pack** y guárdalo con otro nombre.

## Cambiar de skin dentro del juego

En la ROM compilada, entra en **Armería** y busca el arma con la cruceta. Pulsa **Select** para alternar variantes. La selección queda guardada en la memoria de batería de esa ROM. Cambiar de pack inicia una selección nueva. Para probar una instalación limpia, arranca la ROM desde el principio sin cargar estados de otra versión.

| Clásico | Butterfly Vanilla | Fade importado |
|:---:|:---:|:---:|
| ![Clásico](../img/link4/skin-classic.png) | ![Vanilla](../img/link4/skin-vanilla.png) | ![Fade](../img/link4/skin-fade.png) |

- **Armas.** Hasta 15 variantes adicionales por destino, según el espacio que ocupe cada modelo. El cuchillo conserva el clásico y el Butterfly Vanilla de Link4. La compra, el daño y los tiempos del arma siguen siendo los de la ROM. En partida, Select breve sigue cambiando de arma.
- **Personajes.** Se compila el modelo con estrella de cada equipo, uno para T y otro para CT. Los demás permanecen en la colección para otras compilaciones. El selector de la armería se aplica a armas y objetos. El editor genera 8 ángulos, poses de movimiento y salto y una caída de 7 fotogramas adaptada al espacio y la paleta del juego.
- **Inspección.** Pulsa primero Select y después izquierda en partida. Si falta una animación de inspección se usa el desenfunde. Las manos forman parte del modelo importado. Las partes del antebrazo que se puedan identificar reciben el tratamiento de manga del CT.
- **Silenciadores.** M4A1 y USP mantienen su mecánica. Con una skin importada, la imagen del cañón depende del modelo. El juego evita superponer el tubo de serie que podría quedar flotando.
- **Cable Link.** Usa la misma ROM compilada en todas las consolas. El selector se ha probado en mGBA. La comunicación con skins en consolas físicas queda por comprobar.

## Capacidad y calidad

| Opción | Espacio para variantes de armas | Efecto |
|---|---:|---|
| Normal | 497.320 bytes | Conserva las poses de serie. Es la opción inicial. |
| Ampliar espacio | 5.017.520 bytes | Reutiliza una de cada dos poses intermedias en recargas y desenfundes de serie de nueve fotogramas o más. Mantiene resolución y duración. |

El programa reutiliza parte del espacio de las copias rápidas de poses de reposo y las restaura en la medida en que caben. Algunas poses pueden tardar más en dibujarse. El tamaño final sigue siendo de 32 MiB en ambos modos. El tamaño del ZIP de origen no indica cuánto ocupará su contenido en la ROM.

El muestreo **Ligero** o **Equilibrado** guarda menos poses de las animaciones nuevas. **Completo** aprovecha el número de fotogramas que el juego admite para cada acción. Si el resultado no cabe, reduce el muestreo de modelos grandes, activa la ampliación o quita variantes.

## Formatos y límites

- Se admite GoldSrc Studio `IDST` versión 10, con texturas incrustadas o su archivo `T.mdl` en la misma carpeta. El lector carga el primer grupo de cuerpo y la familia de texturas predeterminada. Se necesita que las secuencias elegidas estén en el archivo principal.
- Los archivos de primera persona son `v_*.mdl`. Los de jugador suelen llamarse `leet.mdl`, `urban.mdl`, `sas.mdl` u otros nombres de equipo. El importador omite las vistas externas `w_` y `p_`, los scripts, sonidos e instaladores. No hay soporte para modelos de Source, CS2 ni texturas sueltas de otros motores.
- Los ZIP se leen en memoria. Límites de 128 MiB por ZIP, 4.096 entradas, 16 MiB por MDL y 96 MiB de modelos en la colección. Se admiten hasta 64 elementos de colección. Modelos con proporciones, huesos o secuencias no estándar pueden necesitar ajustes o resultar incompatibles.
- Se emplearon los modelos Butterfly Vanilla de alton1k y Butterfly Fade de crazyPigeon para las pruebas. Los paquetes externos y los proyectos personales no se distribuyen en la descarga pública. Un pack creado por ti **contiene los modelos importados**.

## Compilación del editor

En Windows x64 con .NET Framework 4.8, ejecuta desde esta carpeta en PowerShell lo siguiente.

```powershell
.\build.ps1
```

El script usa el compilador de C# del sistema. Integra la interfaz de WPF, la escena de prueba, las mallas estáticas de los fusiles para los personajes y el parche del motor. El ejecutable no descarga dependencias.

`Link4.engine` contiene las diferencias de código ARM y las direcciones de las tablas que usa el empaquetador. `arm.patch` documenta los cambios sobre la compilación local de Link4. `engine.py` regenera el recurso con una ROM original y una compilación del motor modificado que incluya su mapa de enlazado. La recompilación del editor usa el recurso incluido. El repositorio no incluye el proyecto completo de compilación del juego.

La ROM original debe tener esta huella SHA-256.

```text
dc20d61934476b99237678f3330c5e3f8fded4e7dac221bb1a139d6d6b1ebb37
```

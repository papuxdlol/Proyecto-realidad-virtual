# Documento Técnico y de Contexto — Proyecto de Realidad Virtual (*Sustos / Vigilancia de Anomalías Alternas VR*)

> **Propósito de este documento:** Brindar a todo el equipo (especialmente a quien realiza la exposición en Canva y la defensa frente al evaluador) una visión **clara, completa y comprensible** de qué es la experiencia, cómo se juega, por qué se diseñó así y cuál es la arquitectura técnica exacta que la hace funcionar en **Meta Quest 2** sobre **Unity 6 (`6000.6.3f1`)**.  
> Cumple íntegramente con el apartado **B. Documento de Reporte Técnico** de la Rúbrica Oficial (descripción lógica de los 27 scripts sin copiar código, listado de assets/multimedia y los **dos diagramas obligatorios**).

---

## Parte I — Contexto General para la Presentación (Enfoque No Técnico / Narrativo)

### 1. ¿Qué es el proyecto y cuál es su temática?
Es una **experiencia interactiva de terror psicológico y vigilancia nocturna en Realidad Virtual**, diseñada de forma nativa para gafas autónomas **Meta Quest 2** (también operable en simulador PC para pruebas).

La temática está inspirada en el subgénero moderno del **Terror Analógico (*Analog Horror*) y el fenómeno de las "Cosas Alternas"**: entidades y distorsiones espaciales que suplantan objetos cotidianos, alteran la arquitectura de una casa aparentemente normal y manifiestan versiones deformadas o imponentes de seres humanos (*Alternos*) cuando nadie está mirando.

El usuario no lleva armas ni combate: su única defensa es su **capacidad de observación, memoria espacial y una Tablet de Reportes Cognitivos** para detectar y contener cada alteración antes de que la casa colapse.

### 2. Objetivo Principal, Público Objetivo y Propuesta de Valor
* **Objetivo del jugador:** Sobrevivir a un turno de vigilancia desde las **11:55 PM hasta las 06:00 AM** dentro de una residencia de dos pisos, explorando las 8 habitaciones, identificando con precisión qué tipo de anomalía ocurrió y reportando la habitación exacta en la Tablet antes de acumular **5 anomalías activas simultáneas** o **4 reportes fallidos**.
* **A quién va dirigido:** Entusiastas del terror psicológico y *Analog Horror*, jugadores de Realidad Virtual (*standalone* en Meta Quest 2) interesados en experiencias de observación y tensión atmosférica, así como evaluadores académicos de ingeniería y diseño interactivo.
* **Propuesta de valor (¿Por qué en Realidad Virtual y no en pantalla normal?):**
  1. **Presencia física 1:1:** El jugador abre manualmente puertas jalándolas con su mano virtual, acciona interruptores de luz pegados a cada pared, revisa dentro de refrigeradores/microondas/cajones y baja al garaje cuando ocurre un apagón eléctrico para levantar la pastilla de fusibles.
  2. **Escala real de entidades:** Encontrar una entidad acechando detrás de una ventana, agachada junto a una mesa o mirándote únicamente en el reflejo de un espejo del baño genera un impacto visceral imposible en un monitor plano.
  3. **Interfaz diegética física:** La Tablet no es un menú flotante artificial; inicia descansando sobre la mesita de la sala junto a unas revistas, se puede tomar con la mano, colgar en una funda en el pecho izquierdo o invocar frente a la vista con el botón `Y` del mando izquierdo.
  4. **Inmersión multisensorial (Audio 3D + Háptica):** Cada paso sobre madera, chirrido de puerta, timbre de teléfono análogo, susurro lejano y latido cardíaco responde a la posición y orientación real de la cabeza del jugador, acompañado por vibraciones táctiles diferenciadas en cada mando.

### 3. Recorrido de una Partida Completa (De 11:55 PM a 06:00 AM)
1. **Menú Principal (`MenuPrincipal`):** El jugador inicia en un vestíbulo oscuro interactivo estilo terminal de vigilancia. Además de **Jugar**, **Opciones** (volumen y modo de giro confortable) y **Créditos**, cuenta con una **Enciclopedia / Compendio de Anomalías** interactiva (con vista previa visual en vivo y protocolo de supervivencia para cada categoría).
2. **Tiempo de Gracia — 11:55 PM a 12:00 AM (5 minutos):** Al entrar a la casa (`cuidad`), el jugador aparece en la Sala con la Tablet sobre la mesita de centro. Durante estos 5 minutos no aparece ninguna anomalía letal: sirve para recorrer la casa, memorizar cuadros, muebles, relojes y aprender qué pertenece a cada cuarto (con la opción en Tablet de iniciar el turno antes si ya se siente listo).
3. **Turno Nocturno — 12:00 AM a 06:00 AM (15 minutos reales, 2.5 min por hora):** Cada cierto intervalo (alrededor de 38 segundos), el sistema genera una anomalía coherente en alguna de las habitaciones lejanas a la mirada del jugador. Para corregirla, el usuario debe seleccionar en la Tablet **Habitación Exacta + Categoría** y presionar *Enviar reporte*; tras un breve procesamiento con retroalimentación sonora y un micro-corte eléctrico realista, la casa vuelve a la normalidad.
4. **La Hora Muerta — 03:00 AM:** A mitad de la madrugada se activa un evento climático de tensión: sonido infernal ambiental, caída de voltaje general con iluminación ámbar parpadeante, tic-tac rítmico y apagón eléctrico que obliga al jugador a bajar al **Garaje** a restablecer la caja de fusibles mientras las entidades siguen activas.
5. **Dos Desenlaces Posibles:**
   * **Victoria (06:00 AM):** Secuencia progresiva donde el reloj digital avanza a las `06:00 AM` con campanadas y audio de cierre de turno, mostrando estadísticas cognitivas (anomalías corregidas, errores, tiempo medio de reacción y sector crítico) con botones interactivos VR.
   * **Derrota (*Game Over*):** Ocurre al acumular 5 anomalías activas, 4 reportes erróneos, acercarse demasiado a una entidad letal o cruzar una puerta abismal desconocida. Dispara un **Screamer 3D cercano** (usando la última entidad humanoide manifestada, o *The Preacher* por defecto si murió por fallos tempranos) seguido de la **Death Screen estilo VHS** con alarma, monitor cardíaco en *Flatline* y texto errático sobre fondo negro-carmesí.

### 4. Mapa de la Casa (8 Habitaciones) y Placas de Navegación
Todas las recámaras principales y el baño superior están identificados mediante **placas físicas de madera y latón montadas al ras de sus puertas** para orientar al jugador sin ensuciar las paredes:

| Piso | Habitación (ID Tablet) | Elementos y puntos clave de observación |
|---|---|---|
| **Planta Baja** | **Sala** (`LivingRoom`) | Punto de inicio, mesita con la Tablet y revistas, sofás en L, cuadros de pared, relojes, TV principal (`TV_03`), ventanas frontales y puerta de entrada. |
| **Planta Baja** | **Cocina** (`Kitchen`) | Cubierta en L real sin muros invisibles, refrigerador y congelador interactivos, microondas con luz interior, estufa, utensilios y mesa de comedor. |
| **Planta Baja** | **Lavandería** (`Laundry`) | Lavadoras con puertas/tapas móviles, gabinetes, puerta restaurada (`Door_007`) y acceso al patio/garaje. |
| **Planta Baja** | **Garaje** (`Garage`) | **Caja de Fusibles VR** (controla la energía de toda la casa), mesa y cajón de herramientas, podadora, latas y puerta exterior. |
| **Planta Alta** | **Recámara 1** (`Bedroom1`) | Placa *RECÁMARA 1* en puerta, cama, cómoda con cajón deslizable, TV (`TV_03.001`), reloj despertador LED vivo y teléfono análogo. |
| **Planta Alta** | **Recámara 2** (`Bedroom2`) | Placa *RECÁMARA 2* en puerta, cuadros, cama, TV (`TV_04`), cómodas y ventanas exteriores. |
| **Planta Alta** | **Recámara 3** (`Bedroom3`) | Placa *RECÁMARA 3* en puerta, escritorio/silla, muebles y puntos de aparición de entidades. |
| **Ambos Pisos** | **Baños** (`Bathroom`) | Baño de planta baja y baños de planta alta con **espejos funcionales en tiempo real** (exclusivos para el fenómeno *Tulpa*), botiquines, cajones y regadera. |

### 5. Las 10 Categorías de Anomalías (*Taxonomía de Alternos*)
1. **Cuadros / Pintura (`Imagery`):** Obras colgadas que deforman su ilustración o se invierten 180° boca abajo.
2. **Desplazamiento (`Displacement`):** Muebles, sillas o props arrastrados con rastro de polvo, objetos flotando o cajones abiertos solos.
3. **Objeto Duplicado (`Mimic`):** Copias geométricas idénticas de sillas, libros o artículos que aparecen junto al original.
4. **Defectuoso (`Flawed`):** Alternos humanos con anatomía/rostro perturbado (observando desde ventanas, sentados en sofás o en cuartos); si se les reporta correctamente reaccionan levantándose antes de ser purgados.
5. **Forma Completa (`PureForm`):** Sombra humanoide alta de ojos blancos luminosos; al acercarse satura los sensores de la Tablet y distorsiona la visión del visor con interferencia VHS cromática. Es letal a muy corta distancia.
6. **Monje (`Preacher`):** Entidad silenciosa con túnica oculta en rincones o detrás de puertas entreabiertas, acompañada de murmullos que aumentan al acercarse. Letal al contacto cercano.
7. **Fallo Eléctrico (`Electrical`):** Luces de techo parpadeando, relojes digitales marcando `66:66`, teléfonos análogos sonando solos con estática, TVs/radios encendiéndose en estática o un **apagón general** en la Caja de Fusibles.
8. **Tulpa (`Tulpa`):** Presencia psicológica **invisible al ojo directo** que solo existe dentro del reflejo de los espejos de los baños mediante una capa de renderizado aislada.
9. **Cadáver (`Corpse`):** Aparición de cuerpos sin vida en camas, sillas o tina de baño.
10. **Desconocido (`Unknown`):** Puertas abismales imposibles que aparecen donde había pared lisa y se abren hacia el vacío oscuro, puertas reales abriéndose solas, o ventanas exteriores que filtran una falsa luz de día en plena madrugada.

### 6. Ergonomía y Confort en Meta Quest 2 (Prevención de Náusea)
* **Giro por Grados (*Snap Turn* 45°)** activado por defecto (y opción de giro continuo suave calibrado a `65–72°/s` desde Pausa/Opciones) acompañado de **viñeta periférica de confort (*Tunneling Vignette*)**.
* **Locomoción moderada (`2.0 m/s`)** con ajuste automático del `CharacterController` (`slopeLimit = 62°`, `stepOffset = 0.42m`) para subir las escaleras sin tropiezos ni saltos de cámara.
* **Resolución nítida en Quest 2 (`1.15x` eye buffer) + Post-Proceso URP en un solo pase**, manteniendo la fluidez estable de 72 Hz que evita fatiga ocular y cinetosis.

---

## Parte II — Reporte Técnico Detallado (Rúbrica Oficial — 40 Puntos)

### 7. Arquitectura General de Realidad Virtual (Diagrama Obligatorio)

La arquitectura se organiza en **cinco capas desacopladas** que permiten ejecutar el mismo proyecto tanto en un **Meta Quest 2** autónomo (OpenXR Android con renderizado móvil URP) como en el simulador de escritorio Unity:

```mermaid
flowchart TD
    subgraph CAPA_HW["1. Capa de Hardware y Runtime XR"]
        HMD["Visor Meta Quest 2 (Head Tracking 6DoF)"]
        CTRL["Mandos Touch Izquierdo y Derecho (Buttons / Triggers / Sticks / Háptica)"]
        OPENXR["OpenXR + Unity XR Interaction Toolkit 2.5.2 (EventSystem + XRUIInputModule)"]
        HMD --> OPENXR
        CTRL --> OPENXR
    end

    subgraph CAPA_RIG["2. Rig VR, Locomoción y Detección de Entorno"]
        LOOK["CiudadCameraLook.cs (Confort anti-náusea, Snap Turn 45°, eyeScale 1.15x, detección real vs Simulador)"]
        INTER["InteractorUniversalVR.cs (Rayo XR + cono 10.5° + línea de visión sin cruzar muros/pisos)"]
        DOORS["PuertaAutoCierre.cs (Agarre físico con filtro anti-temblor y auto-cierre)"]
        OPENXR --> LOOK
        OPENXR --> INTER
        OPENXR --> DOORS
    end

    subgraph CAPA_CORE["3. Motor Central del Juego (Anomalías y Estado del Turno)"]
        TABLET["TabletSistemaVR.cs (Reloj 11:55 PM - 06:00 AM, generador progresivo, UI WorldSpace, ergonomía torso/mesita)"]
        ANOM["ObjetoAnomalia.cs + Bloque1AnomaliasInteractivasVR.cs (10 tipos de anomalía, 8 cuartos, relojes 66:66, teléfonos, cuadros)"]
        TENSION["TensionYAmbienteVR.cs (Hora Muerta 3 AM, latido crítico, glitch VHS PureForm, sospecha por mirada, Game Over cercano)"]
        FINAL["FinalTurnoVR.cs (Screamer 3D en Layer 28, Death Screen VHS + Flatline, Victoria 6 AM, doble láser interactivo VR)"]
        TABLET <--> ANOM
        TABLET --> TENSION
        ANOM --> TENSION
        TENSION --> FINAL
        TABLET --> FINAL
    end

    subgraph CAPA_ENT["4. Entorno Interactivo, Entidades y Renderizado"]
        FUSE["CajafusiblesVR.cs & InterruptorLuz.cs (Red eléctrica global, 14 switches 1:1, micro-cortes)"]
        ELEC["InteractivoMuebleYElectronicoVR.cs (TVs con VideoPlayer->RenderTexture, cajones huecos, electrodomésticos)"]
        ENTITY["AnimadorEntidadTerror.cs + EspejoTulpaVR.cs + PuertaAbismalUnknownVR.cs (Layer 29 Espejo, Rigging, Puerta Abismal)"]
        LIMIT["VentanasYLimitesVR.cs (URP PostProceso Android/PC, PBR Smoothness, colliders L sin pared invisible, placas en puertas)"]
    end

    subgraph CAPA_AUDIO["5. Audio Espacial 3D y Configuraciones Persistentes"]
        AUDIO["SonidoPisadas.cs (recorte sin silencio) + AmbienteExterior3D.cs + ZonaSilencioAmbiente.cs + RoomTone Analógico + AudioVolumeSettings.cs"]
    end

    INTER --> FUSE
    INTER --> ELEC
    FUSE --> ELEC
    ANOM --> ENTITY
    LIMIT --> ANOM
    CAPA_CORE --> CAPA_AUDIO
    CAPA_ENT --> CAPA_AUDIO
```

---

### 8. Sistema de Renderizado Háptico (Diagrama Obligatorio)

El proyecto integra retroalimentación táctil diferenciada (**renderizado háptico procedural mediante impulsos `SendHapticImpulse`**) discriminando qué mano ejecuta la acción (`XRNode.LeftHand` vs `XRNode.RightHand`), la intensidad física esperada del objeto y el estado psicológico del turno:

```mermaid
flowchart LR
    EVENT["Evento de Interacción o Amenaza en Meta Quest 2"] --> BRANCH{"Tipo de Estímulo"}

    BRANCH -->|"Switch de Luz / Electrodoméstico / TV / Cajón"| DEV1["Dispositivo activo (manoObjetivoEsIzquierda o interactor)"]
    DEV1 --> H1["Impulso Mecánico Ligero<br/>Amplitud: 0.45 | Duración: 0.10 s"]

    BRANCH -->|"Jalar o Soltar Puerta con la Mano VR"| DEV2["Mano que agarra la puerta (XRBaseInputInteractor)"]
    DEV2 --> H2["Feedback Granular por Ángulo<br/>Crujido cada 14°: Amp 0.20, Dur 0.04 s<br/>Tope/Alternar puerta: Amp 0.55, Dur 0.14 s"]

    BRANCH -->|"Subir/Bajar Caja de Fusibles (Garaje)"| DEV3["Mano ejecutora"]
    DEV3 --> H3["Golpe Eléctrico Pesado<br/>Amplitud: 0.75 - 0.80 | Duración: 0.20 - 0.22 s"]

    BRANCH -->|"UI Tablet (Click botones / Invocar Y / Glitch)"| DEV4["Control Derecho o Ambos Mandos"]
    DEV4 --> H4["Click UI: Amp 0.25, 0.05 s<br/>Invocar/Guardar (Y): Ambos 0.22, 0.05 s<br/>Interferencia Glitch: Amp 0.18, 0.08 s"]

    BRANCH -->|"Tensión Crítica (3+ anomalías activas)"| DEV5["Pulso Cardíaco Dual (Mano Izq + Mano Der)"]
    DEV5 --> H5["Doble Latido Rítmico (Lub-Dub)<br/>Amplitud: 0.16 - 0.34 | Duración: 0.05 s"]

    BRANCH -->|"Screamer / Derrota Inminente"| DEV6["Ambos Mandos Simultáneos"]
    DEV6 --> H6["Sacudida Crítica<br/>Amplitud: 0.90 | Duración: 0.28 s"]

    H1 --> API["UnityEngine.XR.InputDevice.SendHapticImpulse(0, amp, dur)"]
    H2 --> API
    H3 --> API
    H4 --> API
    H5 --> API
    H6 --> API
```

---

### 9. Descripción Lógica de Todos los Scripts (Sin Copiar Código)

La base de código consta de **27 archivos C#**: **23 scripts de ejecución (`Assets/Scripts`)** y **4 herramientas de automatización/importación en Editor (`Assets/Editor`)**. A continuación se describe la lógica y conexión de cada uno:

#### A. Núcleo del Juego, UI VR y Flujo de Turno (`Assets/Scripts`)
1. **`TabletSistemaVR.cs`**: Es el cerebro de la partida. Gestiona la transición de Tiempo de Gracia (5 min) al Turno Nocturno (15 min), construye de forma procedural la interfaz `WorldSpace` en la Tablet (soporta orientación vertical u horizontal, selección de 8 cuartos y 10 categorías), regula la probabilidad de nuevas anomalías evitando repetir habitación o categoría consecutivamente, dispara el evento de las `03:00 AM` y verifica si el jugador gana a las `06:00 AM` o pierde por acumulación de fallos/anomalías. También controla la ergonomía física de la Tablet: inicia apoyada en la mesita de la sala, se puede apoyar de vuelta al soltarla cerca, cuenta con funda en el pecho izquierdo (`-0.28m`) y se invoca frente a la vista con el botón `Y` / tecla `T`.
2. **`ObjetoAnomalia.cs`**: Representa cada elemento susceptible de alterarse en la casa y almacena sus posibles `VarianteAnomalia`. Al activarse guarda el estado original (posición, rotación, material o cuarto), ejecuta el cambio correspondiente (rastros de polvo en *Displacement*, clonación en *Mimic*, inversión/distorsión en *Imagery*, luz de día en ventanas para *Unknown*, activación de modelos 3D animados en entidades o apagones en *Electrical*), expone su posición visual activa para reportes y restaura todo a su estado original cuando se valida un reporte.
3. **`FinalTurnoVR.cs`**: Controla las secuencias terminales de Victoria y Derrota. En Derrota aísla al 100% la cámara, sitúa el modelo 3D de la entidad causante frente al jugador dentro de una capa dedicada (`CapaScreamer = 28`) con animación y screamer, y transiciona a una Death Screen estilo cinta VHS analógica con texto errático, resplandor carmesí y alarma con *Flatline*. En Victoria reproduce la secuencia horaria hasta las `06:00 AM` con estadísticas cognitivas de la noche. Incluye un sistema propio de doble rayo láser para los mandos Meta Quest 2 y navegación con joystick/gatillo para garantizar el funcionamiento de los botones en ambas pantallas.
4. **`HorrorMainMenu.cs`**: Construye y administra la escena `MenuPrincipal` en VR. Genera el panel oscuro estilo monitor de seguridad analógico con reloj decorativo, botones de acceso al juego, opciones (volumen y modo de giro anti-náusea), créditos y un **Compendio interactivo de Anomalías** tipo enciclopedia con ficha técnica, evidencias y vista previa animada para cada una de las 10 categorías. Incorpora recentrado automático frente al visor al iniciar en Quest 2 y configuración de rayos UI.
5. **`VRPauseMenu.cs`**: Gestiona el menú de pausa en juego (invocable con botón `B`/`A` de menú, botón de la Tablet o teclado). Pausa `Time.timeScale`, aplica efecto de desenfoque en escritorio o velo oscuro confortable en Quest 2, posiciona el canvas frente a la mirada del jugador y ofrece controles para continuar, volver al inicio, ajustar volumen, alternar el modo de giro VR (Grados vs. Continuo) o salir.
6. **`AnomalyTabletMenu.cs`**: Script legado de interfaz simplificada de Tablet incluido en versiones tempranas del prefab; es detectado y reemplazado automáticamente al arranque por `TabletSistemaVR` para mantener retrocompatibilidad de escena sin romper referencias.
7. **`AudioVolumeSettings.cs`**: Utilidad estática persistente que lee el volumen maestro desde `PlayerPrefs` antes de cargar la primera escena, actualiza `AudioListener.volume` desde cualquier menú y guarda los cambios al cerrar la aplicación.

#### B. Interacción Física VR, Locomoción y Arquitectura de Entorno (`Assets/Scripts`)
8. **`CiudadCameraLook.cs`**: Administra la cámara y locomoción VR según el entorno detectado. Detecta si hay un Meta Quest 2 real conectado (desactivando el simulador de escritorio para evitar bloqueos de cámara), eleva la escala de resolución ocular a `1.15x` en Quest 2, calibra el `CharacterController` (`slopeLimit = 62°`, `stepOffset = 0.42m`) para subir escaleras sin atascos, configura *Snap Turn* de 45° + viñeta anti-náusea y normaliza los interactores XR (`selectActionTrigger = StateChange`, `allowHoveredActivate = true` y colisión de rayos con triggers). En PC/Simulador gestiona el giro suave por stick derecho o mouse.
9. **`InteractorUniversalVR.cs`**: Sistema centralizado de puntería y detección de objetos. Arranca los sistemas de noche oscura, vallas exteriores, colliders de muebles y puertas al cargar la escena. En cada cuadro verifica que el jugador no esté apuntando a la Tablet ni en menús, evalúa todos los candidatos cercanos (switches, fusibles, puertas, muebles y TVs) mediante cono angular (`< 10.5°`) e impacto directo de rayo, bloqueando siempre objetivos detrás de paredes reales o en distinto piso mediante doble raycast de línea de visión. Dispara la acción e impulsa la vibración háptica correspondiente.
10. **`PuertaAutoCierre.cs`**: Convierte las puertas estáticas del modelo FBX en puertas físicas articuladas sobre su bisagra real sin usar ejes negativos heredados. Permite dos modos: apertura/cierre por pulso rápido o **agarre y jalón directo con la mano en Quest 2** (con filtro de suavizado para evitar vibraciones por temblor de la mano e ignorando temporalmente la colisión con el `CharacterController` para que la hoja nunca empuje ni saque al jugador del cuarto). Incluye vibración granular cada `14°`, auto-cierre temporizado de 5.5 s y modos especiales para anomalías (*Unknown* que se abre sola o azotes por tardanza).
11. **`InterruptorLuz.cs`**: Controla los 14 interruptores físicos de pared conectados 1 a 1 con su foco arquitectónico `Spot` de techo y bulbo emisivo 3D. Determina automáticamente la normal hacia el interior del cuarto (para que el jugador jamás pueda encender ni ver indicaciones de un switch a través de la pared trasera), gestiona estados de energía global, parpadeo anómalo en cuartos con fallo eléctrico, caída de voltaje ámbar a las `03:00 AM` y las corrutinas de **micro-corte eléctrico y obturador negro de cámara** al aparecer o resolverse una anomalía frente al jugador.
12. **`CajafusiblesVR.cs`**: Controla la palanca de energía general en el Garaje. Coordina su palanca visual y LED verde/rojo con la anomalía de apagón total: cuando salta un apagón apaga instantáneamente todas las luces de la casa, televisores y radios (`InterruptorLuz.EnergiaGeneralCasaActiva = false`); al ser accionada por el jugador con su golpe háptico pesado (`0.80`), restablece la corriente o permite cortar la luz manualmente como estrategia.
13. **`InteractivoMuebleYElectronicoVR.cs`**: Unifica 4 tipos de props interactivos detectados por nombre dentro de `House.fbx`: cajones deslizables de baños/cómodas/herramientas (generando cajas huecas de 5 paneles en coordenadas limpias para evitar deformaciones), puertas abatibles de electrodomésticos/gabinetes (refrigerador, congelador, microondas con luz interna, lavadora y gabinetes), radios con bucle de estática y **televisores (`TV_03`, `TV_03.001`, `TV_04`)** equipados con material clonado emisivo compatible con Android, cambio asíncrono de canales MP4 sobre `RenderTexture`, nieve procedural de respaldo y atenuación de audio entre pisos.
14. **`VentanasYLimitesVR.cs`**: Módulo de preparación visual y física del mapa. Configura la iluminación nocturna (`AmbientMode.Trilight`), habilita el volumen de **Post-Procesado URP de terror** (*Tonemapping Neutral*, contraste, saturación fría y viñeta) compatible con Quest 2, calibra la rugosidad (`_Smoothness`) de los materiales PBR para eliminar reflejos plásticos de proyecto escolar, vuelve transparentes los vidrios exteriores, cierra el jardín delantero con vallas y colliders invisibles, descompone muebles en L (cocina y sillones) en celdas reales sin generar paredes invisibles en los pasillos y coloca las placas identificadoras únicamente sobre las puertas principales.

#### C. Entidades, Tensión Psicológica y Audio Espacial (`Assets/Scripts`)
15. **`Bloque1AnomaliasInteractivasVR.cs`**: Orquestador de eventos ambientales interactivos: convierte las pinturas/cuadros de pared en anomalías *Imagery* ajustadas al ras del muro, instala pantallas LED digitales vivas sobre los relojes despertadores (`Alarm_clock*`) sincronizadas con el reloj real de la Tablet (cambiando a `66:66` rojo parpadeante durante fallos eléctricos), habilita teléfonos análogos que suenan con estática de forma aleatoria o anómala y coordina la aparición de la Puerta Abismal.
16. **`AnimadorEntidadTerror.cs`**: Controla la vida escénica de los modelos 3D (*Flawed, PureForm, Preacher, Tulpa, Corpse*). Conecta los `Animator` de Mixamo con clips personalizados, alterna estados de reposo/acecho, aplica espasmos procedurales de cuello/cabeza, ejecuta seguimiento ocular gradual mediante *Animation Rigging* (`Rig` + objetivo hacia la cámara del jugador), retrae a `PureForm` tras las esquinas cuando el jugador lo observa mucho rato y dispara animaciones de reacción física (como levantarse de golpe de la silla en *Flawed Sentado*) cuando el jugador reporta correctamente una anomalía.
17. **`EspejoTulpaVR.cs`**: Implementa los espejos reales de los baños sin afectar los FPS del Quest 2. Utiliza una cámara de reflejo orto-reflejada exclusiva hacia la **`CapaSoloEspejo = 29`**, ocultando dicha capa de la cámara principal del jugador (`Camera.main`). De este modo, el modelo 3D de **Tulpa** solamente puede verse reflejado dentro de los espejos al acercarse (`< 5.8m`), activándose la cámara únicamente cuando el jugador está cerca del baño.
18. **`PuertaAbismalUnknownVR.cs`**: Controla la anomalía especial *Unknown* de puerta imposible sobre muro liso: construye una hoja articulada frente a un pasillo negro abismal; cuando el jugador dirige su vista hacia ella a menos de `6.8m`, empieza a abrirse lentamente con sonido de rechinido; si el usuario cruza el umbral oscuro dispara el Screamer y la derrota inmediata.
19. **`TensionYAmbienteVR.cs`**: Gestiona toda la capa psicológica y auditiva reactiva en segundo plano. Emite el **room-tone analógico continuo** de la casa, activa el latido cardíaco + vibración háptica dual al existir 3 o más anomalías activas, lanza susurros aleatorios poco frecuentes, detecta si el jugador mira fijamente de cerca a una entidad (`4s`) para que reaccione cerrando puertas o apagando luces, dispara el estado crítico letal cuando el usuario invade la distancia íntima (`< 1.36m`) de una entidad humanoide o `PureForm`, renderiza la interferencia VHS en pantalla completa al acercarse a `PureForm`, provoca portazos tras permanecer `> 18s` en cuartos anómalos y ejecuta falsos positivos inocuos de paranoia ambiental (viento o golpes lejanos).
20. **`SonidoPisadas.cs`** *(clase `SonidoPisadasVR`)*: Mide la distancia horizontal caminada por el jugador cada `0.62 m` para reproducir pasos sobre madera. Procesa en memoria los clips de audio cargados detectando el pico real de ataque y recortando los primeros milisegundos de silencio para extraer pasos individuales nítidos de `0.24 s` con desvanecimiento suave y mezcla espacial baja (`0.15`) centrada bajo los pies.
21. **`AmbienteExterior3D.cs`**: Controla las fuentes de audio ambiental exterior en bucle con atenuación espacial logarítmica para dar profundidad al vecindario nocturno fuera de la casa.
22. **`ZonaSilencioAmbiente.cs`**: Volumen *Trigger* de arquitectura interior que atenúa o silencia progresivamente el sonido del viento/calle exterior cuando los colliders del jugador entran al interior de la vivienda.
23. **`SonidoAleatorioCiudad.cs`**: Emisor estocástico de baja probabilidad por segundo (`0.005`) que filtra audios heredados y dispara breves estímulos sonoros aleatorios en la escena exterior.

#### D. Herramientas de Editor e Importación (`Assets/Editor`)
24. **`RepararPuertasVR.cs`**: Herramienta maestra automática (`[InitializeOnLoad]` + menú `Herramientas VR/6...`). Ejecuta una pasada íntegra de preparación sobre la escena `cuidad.unity`: restaura transforms originales de switches y puerta de lavandería, configura H.264 Android en los `.mp4` de TV, asigna todos los clips finales de audio/video, vincula animaciones Mixamo/custom y *Animator Controllers*, genera e inserta los 5 modelos 3D de entidades + `EspejoTulpaVR`, construye las barreras exteriores, serializa el perfil de post-proceso URP en disco (`HorrorPostProcessProfile.asset`) y coloca la Tablet inicial sobre la mesita de la sala.
25. **`AutomatizadorCasaVR.cs`**: Herramienta de Editor utilizada durante la fase de armado del nivel para etiquetar automáticamente decenas de props por prefijo dentro de `House.fbx`, asignarles el cuarto más cercano según anclas espaciales y generar sus variantes iniciales de desplazamiento/mimic/fallo eléctrico.
26. **`AnomalyTabletInstaller.cs`**: Instalador automatizado de menú que instancia el modelo 3D del iPad (`Tablet de anomalías`), configura su collider, `XRGrabInteractable`, funda `XRSocketInteractor` en el `XR Origin` y vincula `TrackedDeviceGraphicRaycaster`.
27. **`GlbScriptedImporter.cs`**: Importador personalizado de Unity (`[ScriptedImporter(1, "glb")]`) que lee archivos binarios **glTF 2.0 / `.glb`**, convierte coordenadas diestras glTF a zurdas Unity (`flipX`, `flipV` e inversión de triángulos), normaliza la altura a `1.75 m` con pivote exacto en la planta de los pies y genera materiales URP mate compatibles con el proyecto para los modelos generados de las entidades.

---

### 10. Inventario Completo de Assets y Multimedia Empleados

*(Únicamente se incluyen los assets reales y definitivos integrados en la experiencia; se excluyen pruebas descartadas).*

#### 10.1 Modelos 3D (`Assets/Model` y paquetes)
* **Arquitectura e Interiores:** `House.fbx` (vivienda completa de 2 pisos con muebles, cuadros, luminarias, puertas, interruptores, electrodomésticos y exteriores) y `House_Colliders.fbx` (mallas de colisión estructurales de muros, escaleras y pisos).
* **Dispositivo Principal:** `Assets/Model/Props/ipad/source/Ipad.fbx.fbx` (modelo 3D de la Tablet del jugador).
* **Entidades de Terror 3D Propias (`Assets/Model/Props/Generados/`):**
  * `Flawed_01_Single_White_Female.fbx` .. `Flawed_06_Abandoned_House.fbx` (variantes modeladas de entidades *Flawed*).
  * `Preacher_Monk.glb` / `Preacher_Rostro_Susto.glb` (modelo 3D y rostro cercano para Screamer de *The Preacher*).
  * `PureForm_Sombra_Alta.fbx` / derivados `.glb` (entidad *Forma Completa* alta y esbelta con ojos emisivos blancos).
  * `Tulpa_Rigged.fbx` (entidad esquelética reflejada exclusivamente en espejos).
* **Cuerpos (*Corpse*):** Paquete `Assets/DeadBody LITE/` (`Bdy` + texturas de variantes para cama, cuerpo y bañera) + `Assets/Model/Props/horror-ghost-character/` + utilería `camping_cooking_pots_fbx` y `objects-interiorvillage`.
* **Geometría Procedural VR Generada en Código:** Espejos con marco metálico (`EspejoTulpaVR`), cajas de cajones huecas de 5 paneles (`InteractivoMuebleYElectronicoVR`), placas de puertas en nogal/latón y valla exterior (`VentanasYLimitesVR`), Puerta Abismal y marco (`PuertaAbismalUnknownVR`), y displays LED `TMPro` en relojes (`Bloque1AnomaliasInteractivasVR`).

#### 10.2 Animaciones y Sistemas de Movimiento (`Assets/Animations/`)
* **Clips Humanoides FBX (Mixamo / Referencia):** `Breathing Idle.fbx`, `Mutant Breathing Idle.fbx`, `Looking Around.fbx`, `Agony.fbx`, `Sitting Disbelief.fbx`, `Sitting Dodges.fbx`, `Sitting Rubbing Arm.fbx`, `Sit To Stand.fbx`.
* **Clips Animados Personalizados (`Assets/Animations/Custom/`):** `Custom_Flawed_TwitchStare`, `Custom_PureForm_StalkerSnap`, `Custom_PureForm_PeekCorner`, `Custom_Sitting_EerieIdle`, `Custom_Tulpa_MirrorReach`.
* **Animator Controllers (`Assets/Animations/Controllers/`):** 6 controladores dedicados (`AC_Flawed_Pie`, `AC_Flawed_Sentado`, `AC_Flawed_Ventana`, `AC_Preacher`, `AC_PureForm`, `AC_Tulpa`) combinados con *Unity Animation Rigging* (`MultiAimConstraint` para seguimiento ocular hacia la cámara).

#### 10.3 Texturas, Fuentes y Perfiles Gráficos
* **Texturas del entorno y props (`Assets/Textures/`):** Texturas PBR de mobiliario, plantas, comida, libros, revistas, teléfonos, refrigerador, estantes, árboles y basura (~120 archivos `.png`), además de mapas PBR propios de `Flawed`, `PureForm`, `Preacher` y `Tulpa` en `Assets/Model/Props/Generados/`.
* **Texturas de `DeadBody LITE` (`Assets/DeadBody LITE/Textures/`):** Sets `Body/S1..S6`, `Bed/S2..S5` y `BathTub`.
* **Texturas Generadas en Runtime:** Textura de ruido estático / nieve analógica animada para TV (`InteractivoMuebleYElectronicoVR`), polvo de arrastre para *Displacement* (`ObjetoAnomalia`), scanlines VHS y retrato crimson (`FinalTurnoVR`).
* **Tipografías y Materiales:** `VT323-Regular` / `LegacyRuntime` + `TextMeshPro` para displays digitales y terminal de menús; `HorrorPostProcessProfile.asset` (Tonemapping, ColorAdjustments, Vignette URP).

#### 10.4 Audio y Efectos Sonoros Seleccionados (`Assets/Model/sonido/`)
| Categoría | Archivo de Audio | Uso dentro de la Experiencia |
|---|---|---|
| **Interfaz y Menú** | `skyscraper_seven-click-buttons-ui-menu-sounds-effects-button-6-203600.mp3` / `click-menu-button.mp3` | Navegación y pulsación de botones en Menú Principal |
| **Tablet (Reportes & Sensor)** | `sfx_tablet_procesando.wav`, `sfx_tablet_acierto.wav`, `sfx_tablet_fallo.wav`, `23newsound/glitchstarting.mp3` | Envío de reporte, confirmación/purga, penalización por error e interferencia ante entidades |
| **Locomoción** | `dragon-studio-footsteps-on-wood-397989.mp3`, `sumaga123-shoe-steps-447693.mp3`, `soumages-walking-on-wood-363349.mp3` | Pasos dinámicos cada 0.62m recortados al ataque real sobre madera |
| **Puertas e Interruptores** | `dragon-studio-opening-door-450444.mp3`, `dragon-studio-close-door-382723.mp3`, `freesound_community-squeaky-bathroom-door-102756.mp3`, `23newsound/168860__orginaljun__light-switch-01.mp3` | Apertura/cierre manual, chirrido de puerta abismal/anómala y clic mecánico en los 14 switches |
| **Electrodomésticos y Casa** | `freesound_community-drawer-41055.mp3`, `freesound_community-fridge-hum-and-door-68902.mp3`, `freesound_community-microwave-door-open-90798.mp3`, `freesound_community-door-washing-machine-94161.mp3`, `freesound_community-opening-closing-cabinet-door-101970.mp3`, `freesound_community-fuse-box-klick-106954.mp3` | Cajones, refrigerador/congelador, microondas, lavadora, gabinetes y palanca de caja de fusibles |
| **Anomalías e Inmersión** | `23newsound/Telefono.mp3`, `23newsound/tic-tac-emilly.mp3`, `yourugor-tv-static-noise-291374.mp3`, `freesound_community-wind-ambience-14720.mp3` | Timbres análogos telefónicos, tic-tac de relojes/3 AM, estática de TV/Radio y viento exterior |
| **Tensión, Hora Muerta y Entidades** | `23newsound/heartbeat-fx.mp3`, `23newsound/whispering-voices-background.mp3`, `homarov-hell-sounds-12417.mp3`, `sfx_preacher_original.wav` | Latido cardíaco al haber 3+ anomalías, susurros aleatorios bajos, evento de las 03:00 AM y murmullo espacializado 3D de *The Preacher* |
| **Fin de Turno (Muerte / Victoria)** | `sfx_screamer_anomalia.wav`, `sfx_deathscreen_vhs_alarm.wav`, `sfx_deathscreen_flatline.wav`, `sfx_victoria_6am.wav` | Screamer de entidad, alarma VHS + electrocardiograma *Flatline* y secuencia de triunfo `06:00 AM` |

#### 10.5 Clips de Video para Televisores (`Assets/Model/media/*.mp4`)
* **Canales Interactivos de TV (transcodificados H.264 para Android Quest 2):**
  1. `are these fries [_CuzqZ9k87c].mp4`
  2. `DOOR STUCK! DOOR STUCK! [VqB1uoDTdKM].mp4`
  3. `dr coconut [LebLdF0sE3U].mp4`
  4. `El grito de los elotes [Ma7px2SbQbY].mp4`
  5. `future gen. consels wii2 ps4 xbox720？ [rzLIUgnKY40].mp4`
  6. `It's me, It's Verity - Horror Skunx (song) [tVlKLpxyCBY].mp4`
  7. `Momo - se ve trabado [SgEkm9kc91o].mp4`
  8. `The 2011 Jupiter incident [aLAiMc8TSUI].mp4` *(priorizado también como transmisión perturbadora cuando una anomalía eléctrica enciende sola una TV)*
  9. `the ting goes jenny sparks remix [pjhyVVKs39A].mp4`
  10. `TV Static Sound Effect - Bzz [zSpg77VNQ8A].mp4` *(canal/respaldo de estática)*

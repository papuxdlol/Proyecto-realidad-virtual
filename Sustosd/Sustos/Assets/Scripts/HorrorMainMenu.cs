using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.UI;
using CommonUsages = UnityEngine.XR.CommonUsages;
using InputDevice = UnityEngine.XR.InputDevice;

public sealed class HorrorMainMenu : MonoBehaviour
{
    private const string GameplaySceneName = "cuidad";
    private static readonly string[] MenuLabels = { "Jugar", "Opciones", "Anomalías", "Créditos", "Salir" };
    private static readonly MenuSection[] MenuSections =
    {
        MenuSection.None,
        MenuSection.Settings,
        MenuSection.Anomalies,
        MenuSection.Credits,
        MenuSection.None
    };
    private static readonly string[] ClockNumbers = { "XII", "III", "VI", "IX" };

    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip menuClick;

    private enum MenuSection
    {
        None,
        Settings,
        Anomalies,
        Credits
    }

    private struct FichaAnomaliaCompendio
    {
        public string codigo;
        public string nombre;
        public string subtituloTablet;
        public string nivelPeligro;
        public Color colorPeligro;
        public string descripcion;
        public string evidencias;
        public string protocolo;
        public int tipoVisual;
    }

    private static readonly FichaAnomaliaCompendio[] FichasAnomalias = new FichaAnomaliaCompendio[]
    {
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-01",
            nombre = "CUADROS / PINTURA",
            subtituloTablet = "Categoría Tablet: CUADROS / PINTURA",
            nivelPeligro = "AMENAZA: BAJA",
            colorPeligro = new Color(0.35f, 0.78f, 0.92f, 1f),
            descripcion = "Obras pictóricas y marcos colgados en las paredes sufren alteraciones físicas o visuales súbitas cuando no los observas.",
            evidencias = "• El lienzo se distorsiona con figuras oscuras o rostros deformados.\n• El cuadro aparece girado 180° boca abajo sobre la pared.\n• Permanece silencioso; requiere inspección visual directa.",
            protocolo = "Memoriza los cuadros en Tiempo de Gracia. Selecciona cuarto exacto + CUADROS / PINTURA.",
            tipoVisual = 0
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-02",
            nombre = "DESPLAZAMIENTO",
            subtituloTablet = "Categoría Tablet: DESPLAZAMIENTO",
            nivelPeligro = "AMENAZA: BAJA",
            colorPeligro = new Color(0.42f, 0.86f, 0.62f, 1f),
            descripcion = "Objetos cotidianos (sillas, libros, cajas, vajilla) son arrastrados fuera de su posición original o flotan levemente en el aire.",
            evidencias = "• Mancha oscura de arrastre o polvo en el piso debajo del objeto.\n• Cajones de cómodas o lavabos abiertos por sí solos.\n• Algunos objetos levitan rotando despacio.",
            protocolo = "Busca rastros de polvo en el suelo o muebles movidos. Reporta como DESPLAZAMIENTO.",
            tipoVisual = 1
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-03",
            nombre = "OBJETO DUPLICADO (MIMIC)",
            subtituloTablet = "Categoría Tablet: OBJETO DUPLICADO",
            nivelPeligro = "AMENAZA: MEDIA",
            colorPeligro = new Color(0.95f, 0.80f, 0.30f, 1f),
            descripcion = "La casa replica exactamente un objeto doméstico junto a su original, creando un clon geométrico imposible.",
            evidencias = "• Dos sillas, lámparas, platos o relojes idénticos lado a lado.\n• El duplicado suele aparecer con una ligera rotación respecto al par real.\n• No produce sonido ni rastro de polvo.",
            protocolo = "Recorre las superficies recordando pares únicos. Reporta el cuarto como OBJETO DUPLICADO.",
            tipoVisual = 2
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-04",
            nombre = "FALLO ELÉCTRICO",
            subtituloTablet = "Categoría Tablet: FALLO ELÉCTRICO",
            nivelPeligro = "AMENAZA: MEDIA",
            colorPeligro = new Color(0.96f, 0.66f, 0.24f, 1f),
            descripcion = "Sobrecarga electromagnética en la red doméstica. Afecta luminarias, televisores, relojes digitales y caja de fusibles.",
            evidencias = "• Foco parpadeando rápido o corte total de luz desde la caja de fusibles (Garaje).\n• TV o radio encendidas solas con estática; relojes marcando '66:66'.\n• En apagón general debes subir primero la palanca del Garaje.",
            protocolo = "Si es apagón general, repara fusibles en el Garaje. Si es un cuarto o aparato, repórtalo en Tablet.",
            tipoVisual = 3
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-05",
            nombre = "DESCONOCIDO (UNKNOWN)",
            subtituloTablet = "Categoría Tablet: DESCONOCIDO",
            nivelPeligro = "AMENAZA: ALTA",
            colorPeligro = new Color(0.92f, 0.44f, 0.26f, 1f),
            descripcion = "Alteraciones espaciales e imposibles que rompen la lógica arquitectónica y temporal de la casa.",
            evidencias = "• Puertas que se abren solas con un rechinido agudo inexplicable.\n• Ventana nocturna mostrando luz del día y sol brillante exterior.\n• Puerta negra abismal que no existía en ese muro.",
            protocolo = "Verifica ventanas, puertas abiertas solas o puertas nuevas. Reporta como DESCONOCIDO.",
            tipoVisual = 4
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-06",
            nombre = "CADÁVER (CORPSE)",
            subtituloTablet = "Categoría Tablet: CADÁVER",
            nivelPeligro = "AMENAZA: MEDIA",
            colorPeligro = new Color(0.84f, 0.34f, 0.34f, 1f),
            descripcion = "Aparición de restos humanos en ubicaciones inesperadas de la vivienda, acompañado en ocasiones de espasmos leves.",
            evidencias = "• Cuerpo tendido sobre cama o suelo, suspendido de una soga o dentro de la bañera.\n• Causa interferencia leve al acercar la Tablet.\n• Permanece inmóvil salvo tics esporádicos.",
            protocolo = "Identifica en qué cuarto o baño se encuentra y envía el reporte como CADÁVER.",
            tipoVisual = 5
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-07",
            nombre = "TULPA",
            subtituloTablet = "Categoría Tablet: TULPA",
            nivelPeligro = "AMENAZA: ALTA",
            colorPeligro = new Color(0.88f, 0.28f, 0.44f, 1f),
            descripcion = "Entidad manifestada únicamente a través de superficies reflejantes. No existe físicamente en el espacio del baño.",
            evidencias = "• Aparece solamente dentro de los espejos de los BAÑOS.\n• Su reflejo sigue tus ojos y extiende la mano hacia el cristal.\n• Al reportarla, se lanza hacia el vidrio con destello carmesí.",
            protocolo = "Revisa siempre los espejos del Baño 1 y Baño 2 (Piso 2) y el de abajo. Reporta BAÑOS + TULPA.",
            tipoVisual = 6
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-08",
            nombre = "MONJE (THE PREACHER)",
            subtituloTablet = "Categoría Tablet: MONJE",
            nivelPeligro = "AMENAZA: LETAL (CONTACTO)",
            colorPeligro = new Color(0.95f, 0.16f, 0.22f, 1f),
            descripcion = "Figura encapuchada escondida tras puertas entreabiertas de clósets. Emite rezos y susurros que se intensifican al acercarte.",
            evidencias = "• Puerta de clóset entreabierta silenciosamente en Sala, Recámara 1 o Recámara 3.\n• Murmullos direccionales en 3D cerca del armario afectado.\n• ACERCARTE DEMASIADO (< 1.3 m) DESENCADENA GAME OVER INMEDIATO.",
            protocolo = "Escucha los susurros sin abrir de más el clóset ni acercarte. Reporta de inmediato como MONJE.",
            tipoVisual = 7
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-09",
            nombre = "DEFECTUOSO (FLAWED)",
            subtituloTablet = "Categoría Tablet: DEFECTUOSO",
            nivelPeligro = "AMENAZA: LETAL (CONTACTO)",
            colorPeligro = new Color(0.95f, 0.14f, 0.18f, 1f),
            descripcion = "Humanoide con anatomía perturbada (sin rostro, cuello roto, traje sentado o espiando tras ventanas exteriores).",
            evidencias = "• Te sigue con la mirada o gira lentamente el torso.\n• El de traje sentado se levanta justo tras ser reportado; el de ventana golpea el cristal.\n• ACERCARTE A LAS VARIANTES INTERIORES ES MORTAL.",
            protocolo = "Mantén distancia segura (especialmente en cuartos estrechos) y reporta cuarto + DEFECTUOSO.",
            tipoVisual = 8
        },
        new FichaAnomaliaCompendio
        {
            codigo = "EXP-10",
            nombre = "FORMA COMPLETA (PURE FORM)",
            subtituloTablet = "Categoría Tablet: FORMA COMPLETA",
            nivelPeligro = "AMENAZA: CRÍTICA",
            colorPeligro = new Color(1.0f, 0.08f, 0.28f, 1f),
            descripcion = "Sombra humanoide abismal de ojos blancos brillantes. Al observarla o acercarte distorsiona tu visor completo y la Tablet.",
            evidencias = "• Se planta frente al cuarto o se asoma tras refrigeradores, estanterías y roperos.\n• Provoca interferencia VHS/RGB en toda tu visión sincronizada con la Tablet.\n• CONTACTO DIRECTO MORTAL; al reportarla da un paso agresivo antes del apagón.",
            protocolo = "Si la pantalla empieza a glitchearse, retrocede, ubica el cuarto y reporta FORMA COMPLETA.",
            tipoVisual = 9
        }
    };

    private Texture2D backgroundTexture;
    private Texture2D lineTexture;
    private Texture2D hoverTexture;
    private Texture2D buttonTexture;
    private Texture2D modalTexture;
    private Texture2D overlayTexture;

    [SerializeField] private Font menuFont;
    private bool ownsMenuFont;
    private GUIStyle titleStyle;
    private GUIStyle centeredTitleStyle;
    private GUIStyle subtitleStyle;
    private GUIStyle headerStyle;
    private GUIStyle buttonStyle;
    private GUIStyle exitButtonStyle;
    private GUIStyle markerStyle;
    private GUIStyle footerStyle;
    private GUIStyle clockLabelStyle;
    private GUIStyle clockDigitalStyle;
    private GUIStyle panelTitleStyle;
    private GUIStyle panelTextStyle;
    private GUIStyle smallLabelStyle;
    private GUIStyle badgeStyle;

    private MenuSection openSection;
    private int stylesScreenHeight = -1;
    private int stylesScreenWidth = -1;
    private float menuOpenedAt;
    private float sectionOpenedAt;

    // Compendio Phasmophobia (estado compartido Desktop + VR)
    private int indiceAnomaliaActual = 0;
    private float tiempoCambioAnomalia = -10f;
    private float direccionTransicion = 1f;
    private float ultimoFrameMultimedia = -1f;
    private Texture2D cctvPreviewTex;
    private Color[] cctvBuffer;
    private const int CctvW = 200;
    private const int CctvH = 128;

    // Audio muestra de anomalías (procedural)
    private AudioSource sampleAudioSource;
    private readonly AudioClip[] sampleClips = new AudioClip[10];

    // VR Menu Canvas
    private Canvas vrMenuCanvas;
    private Text vrStatusText;
    private Text vrClockDigitalTime;
    private RectTransform vrHourHand;
    private RectTransform vrMinuteHand;
    private RectTransform vrSecondHand;
    private Vector2 vrClockCenter;
    private GameObject vrMainContent;
    private GameObject vrSectionSimple;
    private CanvasGroup vrSimpleGroup;
    private Text vrSimpleTitle;
    private Text vrSimpleMessage;
    private Slider vrVolumeSlider;
    private Text vrTurnModeBtnText;

    // VR Compendio Phasmophobia
    private GameObject vrCompendioRoot;
    private CanvasGroup vrCompendioGroup;
    private RectTransform vrCompendioCardRect;
    private CanvasGroup vrCompendioPageGroup;
    private RectTransform vrCompendioPageRect;
    private Text vrCompCodigo;
    private Text vrCompNombre;
    private Text vrCompBadgeTxt;
    private Image vrCompBadgeBg;
    private Text vrCompSubtitulo;
    private Text vrCompDescripcion;
    private Text vrCompEvidencias;
    private Text vrCompProtocolo;
    private Text vrCompContador;
    private Text vrCompRecLabel;
    private RawImage vrCompPreviewImage;
    private readonly Image[] vrTabBgs = new Image[10];
    private readonly Text[] vrTabTxts = new Text[10];

    private bool reportedMissingXrCamera;
    private string lastVrClockDigitalTime;
    private AudioSource menuAudioSource;
    private Sprite backgroundSprite;

    // Navegación con stick en VR dentro del Compendio
    private InputDevice leftHandVr;
    private InputDevice rightHandVr;
    private float cooldownNavStickVr = 0f;
    private Camera xrCameraRef;
    private float horaCreacionMenuVr = -1f;
    private bool menuVrRecentradoTrasArranque = false;

    private void Awake()
    {
        menuOpenedAt = Time.unscaledTime;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        menuAudioSource = GetComponent<AudioSource>();
        if (menuAudioSource == null)
            menuAudioSource = gameObject.AddComponent<AudioSource>();

        menuAudioSource.playOnAwake = false;
        menuAudioSource.spatialBlend = 0f;
        menuAudioSource.loop = true;

        if (menuMusic != null)
        {
            menuAudioSource.clip = menuMusic;
            menuAudioSource.Play();
        }

        sampleAudioSource = gameObject.AddComponent<AudioSource>();
        sampleAudioSource.playOnAwake = false;
        sampleAudioSource.spatialBlend = 0f;
        sampleAudioSource.loop = false;
        sampleAudioSource.volume = 0.65f;

        if (menuMusic == null || menuClick == null)
            Debug.LogError("Asigna la música y el sonido de clic en HorrorMainMenu.", this);
    }

    private void Start()
    {
        ConfigurarRayosMenuVR();
        TryCreateVrMenu();
    }

    private void ConfigurarRayosMenuVR()
    {
        CiudadCameraLook.NormalizarInteractoresYCalloutsQuest2();
        foreach (XRRayInteractor ray in FindObjectsByType<XRRayInteractor>(FindObjectsInactive.Include))
        {
            if (ray == null) continue;
            ray.enableUIInteraction = true;
            ray.blockUIOnInteractableSelection = false;
            ray.allowHoveredActivate = true;
        }
    }

    private void Update()
    {
        if (vrMenuCanvas == null && XRSettings.isDeviceActive)
            TryCreateVrMenu();

        if (vrMenuCanvas != null && XRSettings.isDeviceActive)
            RecentrarMenuVrSiEsNecesario();

        if (vrClockDigitalTime != null)
            UpdateVrClock();

        if (openSection == MenuSection.Anomalies)
        {
            ActualizarPreviewMultimediaAnimado();
            ActualizarAnimacionesCompendioVR();
            ProcesarNavegacionCompendioEntrada();
        }
        else if (vrSimpleGroup != null && vrSectionSimple != null && vrSectionSimple.activeSelf)
        {
            float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Time.unscaledTime - sectionOpenedAt) / 0.22f));
            vrSimpleGroup.alpha = p;
        }
    }

    private void RecentrarMenuVrSiEsNecesario()
    {
        if (xrCameraRef == null)
            xrCameraRef = vrMenuCanvas.worldCamera != null ? vrMenuCanvas.worldCamera : (Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>());
        if (xrCameraRef == null) return;

        Vector3 camFwd = xrCameraRef.transform.forward;
        camFwd.y = 0f;
        if (camFwd.sqrMagnitude < 0.001f) return;
        camFwd.Normalize();

        Vector3 metaPos = xrCameraRef.transform.position + camFwd * 1.95f;
        metaPos.y = xrCameraRef.transform.position.y - 0.04f;
        Quaternion metaRot = Quaternion.LookRotation(camFwd, Vector3.up);

        if (!menuVrRecentradoTrasArranque && Time.unscaledTime - horaCreacionMenuVr >= 0.28f)
        {
            menuVrRecentradoTrasArranque = true;
            vrMenuCanvas.transform.SetPositionAndRotation(metaPos, metaRot);
            return;
        }

        Vector3 haciaMenu = vrMenuCanvas.transform.position - xrCameraRef.transform.position;
        haciaMenu.y = 0f;
        if (haciaMenu.sqrMagnitude < 0.01f || Vector3.Angle(camFwd, haciaMenu.normalized) > 62f)
        {
            vrMenuCanvas.transform.position = Vector3.Lerp(vrMenuCanvas.transform.position, metaPos, Time.unscaledDeltaTime * 5.5f);
            vrMenuCanvas.transform.rotation = Quaternion.Slerp(vrMenuCanvas.transform.rotation, metaRot, Time.unscaledDeltaTime * 5.5f);
        }
    }

    private void ProcesarNavegacionCompendioEntrada()
    {
        if (Time.unscaledTime >= cooldownNavStickVr)
        {
            float ejeX = 0f;
            if (!leftHandVr.isValid) leftHandVr = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            if (!rightHandVr.isValid) rightHandVr = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

            if (leftHandVr.isValid && leftHandVr.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 stickL) && Mathf.Abs(stickL.x) > 0.62f)
                ejeX = stickL.x;
            else if (rightHandVr.isValid && rightHandVr.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 stickR) && Mathf.Abs(stickR.x) > 0.62f)
                ejeX = stickR.x;

            if (Mathf.Abs(ejeX) > 0.62f)
            {
                cooldownNavStickVr = Time.unscaledTime + 0.28f;
                CambiarFichaAnomalia(ejeX > 0f ? 1 : -1);
            }
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
                CambiarFichaAnomalia(1);
            else if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)
                CambiarFichaAnomalia(-1);
            else if (Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseActiveSection();
        }
    }

    private void ActualizarAnimacionesCompendioVR()
    {
        if (vrCompendioRoot == null || !vrCompendioRoot.activeSelf) return;

        float tOpen = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Time.unscaledTime - sectionOpenedAt) / 0.24f));
        if (vrCompendioGroup != null)
            vrCompendioGroup.alpha = tOpen;
        if (vrCompendioCardRect != null)
        {
            float esc = Mathf.Lerp(0.93f, 1.0f, tOpen);
            vrCompendioCardRect.localScale = Vector3.one * esc;
        }

        float tPage = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Time.unscaledTime - tiempoCambioAnomalia) / 0.20f));
        if (vrCompendioPageGroup != null)
            vrCompendioPageGroup.alpha = tPage;
        if (vrCompendioPageRect != null)
            vrCompendioPageRect.anchoredPosition = new Vector2((1f - tPage) * 28f * direccionTransicion, 0f);

        if (vrCompRecLabel != null)
        {
            bool recOn = Mathf.FloorToInt(Time.unscaledTime * 2.2f) % 2 == 0;
            vrCompRecLabel.text = recOn
                ? $"CAM-0{(indiceAnomaliaActual % 9) + 1} // ● REC   {DateTime.Now:HH:mm:ss}"
                : $"CAM-0{(indiceAnomaliaActual % 9) + 1} //   REC   {DateTime.Now:HH:mm:ss}";
        }
    }

    private void SeleccionarFichaAnomalia(int nuevoIndice, bool reproducirClick = true)
    {
        int total = FichasAnomalias.Length;
        int target = ((nuevoIndice % total) + total) % total;
        if (target == indiceAnomaliaActual && Time.unscaledTime - tiempoCambioAnomalia < 0.1f) return;

        direccionTransicion = target >= indiceAnomaliaActual ? 1f : -1f;
        indiceAnomaliaActual = target;
        tiempoCambioAnomalia = Time.unscaledTime;
        ultimoFrameMultimedia = -1f;

        if (reproducirClick)
        {
            PlayMenuClick();
            EnviarHapticSuaveVR(0.18f, 0.04f);
        }

        RefrescarUIAnomaliaVR();
        ActualizarPreviewMultimediaAnimado(forzar: true);
    }

    private void CambiarFichaAnomalia(int delta)
    {
        int next = indiceAnomaliaActual + delta;
        direccionTransicion = delta >= 0 ? 1f : -1f;
        int total = FichasAnomalias.Length;
        indiceAnomaliaActual = ((next % total) + total) % total;
        tiempoCambioAnomalia = Time.unscaledTime;
        ultimoFrameMultimedia = -1f;
        PlayMenuClick();
        EnviarHapticSuaveVR(0.18f, 0.04f);
        RefrescarUIAnomaliaVR();
        ActualizarPreviewMultimediaAnimado(forzar: true);
    }

    private void ReproducirMuestraAudioAnomalia()
    {
        if (sampleAudioSource == null) return;
        int idx = Mathf.Clamp(indiceAnomaliaActual, 0, 9);
        if (sampleClips[idx] == null)
            sampleClips[idx] = CrearAudioMuestraAnomalia(idx);

        sampleAudioSource.Stop();
        sampleAudioSource.clip = sampleClips[idx];
        sampleAudioSource.Play();
        EnviarHapticSuaveVR(0.28f, 0.08f);
    }

    private void EnviarHapticSuaveVR(float amp, float dur)
    {
        if (!rightHandVr.isValid) rightHandVr = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (rightHandVr.isValid) rightHandVr.SendHapticImpulse(0u, amp, dur);
    }

    private void OnGUI()
    {
        if (XRSettings.isDeviceActive) return;

        EnsureDesktopResources();
        EnsureStyles();
        float scale = Mathf.Clamp(Mathf.Min(Screen.width / 1440f, Screen.height / 900f), 0.65f, 1.1f);
        bool horizontalLayout = Screen.width >= 760 && Screen.height >= 500;

        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backgroundTexture);

        if (horizontalLayout) DrawDesktopLayout(scale);
        else DrawCompactLayout(scale);

        if (openSection != MenuSection.None)
            DrawSectionPanel(scale);

        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape && openSection != MenuSection.None)
        {
            CloseActiveSection();
            Event.current.Use();
        }
    }

    private void TryCreateVrMenu()
    {
        if (!XRSettings.isDeviceActive) return;

        Camera xrCamera = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        if (xrCamera == null)
        {
            if (!reportedMissingXrCamera)
            {
                Debug.LogError("No se encontró la cámara del XR Origin para mostrar el menú VR.", this);
                reportedMissingXrCamera = true;
            }
            return;
        }

        ConfigurarRayosMenuVR();
        EnsureUiEventSystem();
        EnsureDesktopResources();

        xrCamera.clearFlags = CameraClearFlags.SolidColor;
        xrCamera.backgroundColor = Color.black;

        Vector3 menuForward = xrCamera.transform.forward;
        menuForward.y = 0f;
        menuForward = menuForward.sqrMagnitude > 0.001f ? menuForward.normalized : Vector3.forward;

        GameObject canvasObject = new GameObject("Menu VR", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(TrackedDeviceGraphicRaycaster));
        canvasObject.transform.SetPositionAndRotation(
            xrCamera.transform.position + menuForward * 1.95f,
            Quaternion.LookRotation(menuForward, Vector3.up));
        canvasObject.transform.localScale = Vector3.one * 0.00145f;

        RectTransform canvasRect = (RectTransform)canvasObject.transform;
        canvasRect.sizeDelta = new Vector2(1320f, 840f);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = xrCamera;
        canvas.sortingOrder = 100;
        vrMenuCanvas = canvas;
        xrCameraRef = xrCamera;
        horaCreacionMenuVr = Time.unscaledTime;
        menuVrRecentradoTrasArranque = false;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;
        scaler.referencePixelsPerUnit = 100f;

        backgroundSprite = Sprite.Create(
            backgroundTexture,
            new Rect(0f, 0f, backgroundTexture.width, backgroundTexture.height),
            new Vector2(0.5f, 0.5f));
        Image panel = CreateVrImage("Panel", canvasRect, canvasRect.sizeDelta, Vector2.zero, Color.white);
        panel.sprite = backgroundSprite;
        panel.preserveAspect = false;
        panel.raycastTarget = false;

        vrMainContent = new GameObject("Contenido principal", typeof(RectTransform));
        vrMainContent.transform.SetParent(canvasRect, false);
        RectTransform mainRect = (RectTransform)vrMainContent.transform;
        mainRect.anchorMin = Vector2.zero;
        mainRect.anchorMax = Vector2.one;
        mainRect.offsetMin = Vector2.zero;
        mainRect.offsetMax = Vector2.zero;

        CreateVrText("Title", mainRect, "ANOMALY HOUSE", new Vector2(-330f, 305f), new Vector2(600f, 74f), 50, TextAnchor.MiddleCenter, FontStyle.Bold);
        CreateVrImage("Acento superior", mainRect, new Vector2(300f, 2f), new Vector2(-330f, 258f), new Color(0.64f, 0.15f, 0.18f, 0.9f)).raycastTarget = false;
        CreateVrText("Subtitle", mainRect, "Una casa. Una señal que no debería existir.", new Vector2(-330f, 220f), new Vector2(600f, 38f), 20, TextAnchor.MiddleCenter, FontStyle.Normal);

        float[] buttonPositions = { 125f, 30f, -65f, -160f, -255f };
        for (int i = 0; i < MenuLabels.Length; i++)
        {
            int menuIndex = i;
            CreateVrButton(MenuLabels[i], mainRect, new Vector2(-330f, buttonPositions[i]), () =>
            {
                ActivateMenuItem(menuIndex, MenuSections[menuIndex]);
            }, false, 560f);
        }

        vrStatusText = CreateVrText(
            "Status",
            mainRect,
            "Apunta con un mando y presiona el gatillo para elegir.",
            new Vector2(-330f, -355f),
            new Vector2(620f, 30f),
            16,
            TextAnchor.MiddleCenter,
            FontStyle.Normal);
        vrStatusText.color = new Color(0.73f, 0.73f, 0.75f);

        CreateVrClock(mainRect, new Vector2(340f, 0f), 165f);
        CreateVrSectionSimplePanel(canvasRect, canvasRect.sizeDelta);
        CreateVrCompendioAnomaliasPanel(canvasRect, canvasRect.sizeDelta);
    }

    private void EnsureUiEventSystem()
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem VR", typeof(EventSystem), typeof(XRUIInputModule));
            eventSystem = eventSystemObject.GetComponent<EventSystem>();
        }

        XRUIInputModule inputModule = eventSystem.GetComponent<XRUIInputModule>();
        if (inputModule == null)
        {
            foreach (BaseInputModule existingModule in eventSystem.GetComponents<BaseInputModule>())
                existingModule.enabled = false;
            inputModule = eventSystem.gameObject.AddComponent<XRUIInputModule>();
        }

        inputModule.enableXRInput = true;
        inputModule.enableMouseInput = true;
        inputModule.enableTouchInput = true;
        inputModule.enableBuiltinActionsAsFallback = true;
    }

    private void CreateVrSectionSimplePanel(Transform parent, Vector2 canvasSize)
    {
        vrSectionSimple = new GameObject("Panel de sección", typeof(RectTransform), typeof(CanvasGroup));
        vrSectionSimple.transform.SetParent(parent, false);
        vrSimpleGroup = vrSectionSimple.GetComponent<CanvasGroup>();
        RectTransform sectionRect = (RectTransform)vrSectionSimple.transform;
        sectionRect.anchorMin = Vector2.zero;
        sectionRect.anchorMax = Vector2.one;
        sectionRect.offsetMin = Vector2.zero;
        sectionRect.offsetMax = Vector2.zero;

        CreateVrImage("Oscurecimiento", sectionRect, canvasSize, Vector2.zero, new Color(0f, 0f, 0f, 0.76f)).raycastTarget = false;
        CreateVrImage("Tarjeta de sección", sectionRect, new Vector2(780f, 440f), Vector2.zero, new Color(0.018f, 0.020f, 0.026f, 0.98f)).raycastTarget = false;
        CreateVrImage("Línea de sección", sectionRect, new Vector2(710f, 2f), new Vector2(0f, 165f), new Color(0.64f, 0.15f, 0.18f, 0.9f)).raycastTarget = false;

        vrSimpleTitle = CreateVrText("Título de sección", sectionRect, string.Empty, new Vector2(0f, 128f), new Vector2(680f, 54f), 36, TextAnchor.MiddleCenter, FontStyle.Bold);
        vrSimpleMessage = CreateVrText("Texto de sección", sectionRect, string.Empty, new Vector2(0f, 48f), new Vector2(680f, 92f), 22, TextAnchor.MiddleCenter, FontStyle.Normal);
        vrVolumeSlider = CreateVrVolumeSlider(sectionRect);

        Button btnGiro = CreateVrButtonObj("GIRO_VR", sectionRect, new Vector2(0f, -68f), new Vector2(560f, 56f), () =>
        {
            CiudadCameraLook.AlternarModoGiroConfortVR();
            if (vrTurnModeBtnText != null)
                vrTurnModeBtnText.text = ObtenerEtiquetaGiroVR();
        }, new Color(0.12f, 0.18f, 0.16f, 0.96f), 22);
        vrTurnModeBtnText = btnGiro.GetComponentInChildren<Text>();
        if (vrTurnModeBtnText != null)
            vrTurnModeBtnText.text = ObtenerEtiquetaGiroVR();

        CreateVrButton("VOLVER", sectionRect, new Vector2(0f, -158f), CloseActiveSection, true);
        vrVolumeSlider.gameObject.SetActive(false);
        vrTurnModeBtnText?.transform.parent.gameObject.SetActive(false);
        vrSectionSimple.SetActive(false);
    }

    private static string ObtenerEtiquetaGiroVR()
    {
        return CiudadCameraLook.GiroSnapAntiNauseaActivo
            ? "GIRO QUEST 2: POR GRADOS 45° (ANTI-NÁUSEA)"
            : "GIRO QUEST 2: CONTINUO SUAVE (72°/S)";
    }

    private void CreateVrCompendioAnomaliasPanel(Transform parent, Vector2 canvasSize)
    {
        vrCompendioRoot = new GameObject("Compendio_Anomalias_VR", typeof(RectTransform), typeof(CanvasGroup));
        vrCompendioRoot.transform.SetParent(parent, false);
        vrCompendioGroup = vrCompendioRoot.GetComponent<CanvasGroup>();
        RectTransform rootRt = (RectTransform)vrCompendioRoot.transform;
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;

        CreateVrImage("Fondo_Oscuro_Compendio", rootRt, canvasSize, Vector2.zero, new Color(0f, 0f, 0f, 0.84f)).raycastTarget = false;

        GameObject card = new GameObject("Diario_Tarjeta", typeof(RectTransform));
        card.transform.SetParent(rootRt, false);
        vrCompendioCardRect = (RectTransform)card.transform;
        vrCompendioCardRect.sizeDelta = new Vector2(1240f, 770f);
        vrCompendioCardRect.anchoredPosition = Vector2.zero;

        CreateVrImage("Marco_Papel_Oscuro", vrCompendioCardRect, new Vector2(1240f, 770f), Vector2.zero, new Color(0.028f, 0.032f, 0.040f, 0.99f)).raycastTarget = false;
        CreateVrImage("Borde_Superior_Rojo", vrCompendioCardRect, new Vector2(1200f, 3f), new Vector2(0f, 368f), new Color(0.72f, 0.16f, 0.20f, 0.95f)).raycastTarget = false;

        CreateVrText("Header_Diario", vrCompendioCardRect, "ARCHIVO DE INVESTIGACIÓN  ·  MANUAL DE ANOMALÍAS", new Vector2(-130f, 336f), new Vector2(900f, 44f), 27, TextAnchor.MiddleLeft, FontStyle.Bold);
        vrCompContador = CreateVrText("Contador_Diario", vrCompendioCardRect, "REGISTRO 01 / 10", new Vector2(465f, 336f), new Vector2(230f, 40f), 21, TextAnchor.MiddleRight, FontStyle.Bold);
        vrCompContador.color = new Color(0.78f, 0.80f, 0.84f, 1f);

        // Columna izquierda: 10 pestañas estilo diario de Phasmophobia
        CreateVrImage("Columna_Indice_Bg", vrCompendioCardRect, new Vector2(310f, 610f), new Vector2(-440f, -6f), new Color(0.018f, 0.020f, 0.026f, 0.96f)).raycastTarget = false;
        for (int i = 0; i < FichasAnomalias.Length; i++)
        {
            int idxCopia = i;
            float y = 266f - i * 58f;
            Button tabBtn = CreateVrButtonObj("Tab_" + i, vrCompendioCardRect, new Vector2(-440f, y), new Vector2(292f, 50f), () => SeleccionarFichaAnomalia(idxCopia), new Color(0.08f, 0.09f, 0.12f, 0.95f), 17);
            vrTabBgs[i] = tabBtn.GetComponent<Image>();
            vrTabTxts[i] = tabBtn.GetComponentInChildren<Text>();
            if (vrTabTxts[i] != null)
            {
                vrTabTxts[i].alignment = TextAnchor.MiddleLeft;
                vrTabTxts[i].text = $" {i + 1:00}. {FichasAnomalias[i].nombre}";
            }
        }

        // Página derecha animada
        GameObject pageObj = new GameObject("Pagina_Ficha_VR", typeof(RectTransform), typeof(CanvasGroup));
        pageObj.transform.SetParent(vrCompendioCardRect, false);
        vrCompendioPageRect = (RectTransform)pageObj.transform;
        vrCompendioPageRect.sizeDelta = new Vector2(880f, 610f);
        vrCompendioPageRect.anchoredPosition = Vector2.zero;
        vrCompendioPageGroup = pageObj.GetComponent<CanvasGroup>();

        CreateVrImage("Fondo_Ficha", vrCompendioPageRect, new Vector2(870f, 610f), new Vector2(165f, -6f), new Color(0.036f, 0.042f, 0.052f, 0.96f)).raycastTarget = false;

        vrCompCodigo = CreateVrText("Codigo_Ficha", vrCompendioPageRect, "EXP-01", new Vector2(-175f, 268f), new Vector2(160f, 36f), 20, TextAnchor.MiddleLeft, FontStyle.Bold);
        vrCompCodigo.color = new Color(0.68f, 0.72f, 0.78f, 1f);

        vrCompNombre = CreateVrText("Nombre_Ficha", vrCompendioPageRect, string.Empty, new Vector2(95f, 238f), new Vector2(680f, 48f), 32, TextAnchor.MiddleLeft, FontStyle.Bold);
        vrCompSubtitulo = CreateVrText("Subtitulo_Ficha", vrCompendioPageRect, string.Empty, new Vector2(105f, 200f), new Vector2(700f, 30f), 17, TextAnchor.MiddleLeft, FontStyle.Normal);
        vrCompSubtitulo.color = new Color(0.62f, 0.84f, 0.96f, 1f);

        vrCompBadgeBg = CreateVrImage("Badge_Peligro", vrCompendioPageRect, new Vector2(265f, 36f), new Vector2(445f, 266f), new Color(0.45f, 0.14f, 0.16f, 0.95f));
        vrCompBadgeBg.raycastTarget = false;
        vrCompBadgeTxt = CreateVrText("Badge_Txt", vrCompBadgeBg.transform, string.Empty, Vector2.zero, new Vector2(255f, 34f), 15, TextAnchor.MiddleCenter, FontStyle.Bold);

        // Visor multimedia animado estilo cámara CCTV (lado derecho medio)
        CreateVrImage("CCTV_Marco", vrCompendioPageRect, new Vector2(364f, 252f), new Vector2(398f, 52f), new Color(0.01f, 0.01f, 0.015f, 1f)).raycastTarget = false;
        GameObject rawObj = new GameObject("CCTV_Preview_Raw", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        rawObj.transform.SetParent(vrCompendioPageRect, false);
        RectTransform rtRaw = (RectTransform)rawObj.transform;
        rtRaw.anchoredPosition = new Vector2(398f, 58f);
        rtRaw.sizeDelta = new Vector2(348f, 220f);
        vrCompPreviewImage = rawObj.GetComponent<RawImage>();
        vrCompPreviewImage.raycastTarget = false;

        vrCompRecLabel = CreateVrText("CCTV_Rec", vrCompendioPageRect, "CAM-01 // ● REC", new Vector2(398f, -66f), new Vector2(348f, 26f), 15, TextAnchor.MiddleCenter, FontStyle.Bold);
        vrCompRecLabel.color = new Color(0.95f, 0.36f, 0.36f, 1f);

        // Botón Muestra de Audio bajo la cámara CCTV
        CreateVrButtonObj("Btn_MuestraAudio", vrCompendioPageRect, new Vector2(398f, -124f), new Vector2(348f, 52f), ReproducirMuestraAudioAnomalia, new Color(0.18f, 0.16f, 0.24f, 0.98f), 19)
            .GetComponentInChildren<Text>().text = "▶ REPRODUCIR MUESTRA DE AUDIO";

        // Textos de descripción, evidencias y protocolo (lado izquierdo de ficha)
        CreateVrText("Lbl_Desc", vrCompendioPageRect, "DESCRIPCIÓN DE CAMPO", new Vector2(-42f, 152f), new Vector2(420f, 26f), 16, TextAnchor.MiddleLeft, FontStyle.Bold).color = new Color(0.85f, 0.50f, 0.52f, 1f);
        vrCompDescripcion = CreateVrText("Txt_Desc", vrCompendioPageRect, string.Empty, new Vector2(-42f, 94f), new Vector2(420f, 92f), 18, TextAnchor.UpperLeft, FontStyle.Normal);

        CreateVrText("Lbl_Evid", vrCompendioPageRect, "SEÑALES DE IDENTIFICACIÓN", new Vector2(-42f, 18f), new Vector2(420f, 26f), 16, TextAnchor.MiddleLeft, FontStyle.Bold).color = new Color(0.85f, 0.50f, 0.52f, 1f);
        vrCompEvidencias = CreateVrText("Txt_Evid", vrCompendioPageRect, string.Empty, new Vector2(-42f, -62f), new Vector2(420f, 134f), 17, TextAnchor.UpperLeft, FontStyle.Normal);

        CreateVrImage("Protocolo_Bg", vrCompendioPageRect, new Vector2(820f, 76f), new Vector2(165f, -236f), new Color(0.08f, 0.13f, 0.11f, 0.95f)).raycastTarget = false;
        vrCompProtocolo = CreateVrText("Txt_Proto", vrCompendioPageRect, string.Empty, new Vector2(165f, -236f), new Vector2(790f, 68f), 18, TextAnchor.MiddleLeft, FontStyle.Bold);
        vrCompProtocolo.color = new Color(0.65f, 0.94f, 0.74f, 1f);

        // Barra inferior de navegación (Anterior / Volver / Siguiente)
        CreateVrButtonObj("Btn_Anterior", vrCompendioCardRect, new Vector2(-240f, -342f), new Vector2(240f, 52f), () => CambiarFichaAnomalia(-1), new Color(0.12f, 0.14f, 0.18f, 0.98f), 21)
            .GetComponentInChildren<Text>().text = "◀ ANTERIOR";
        CreateVrButtonObj("Btn_CerrarCompendio", vrCompendioCardRect, new Vector2(40f, -342f), new Vector2(260f, 52f), CloseActiveSection, new Color(0.50f, 0.13f, 0.16f, 0.98f), 22)
            .GetComponentInChildren<Text>().text = "CERRAR ARCHIVO";
        CreateVrButtonObj("Btn_Siguiente", vrCompendioCardRect, new Vector2(320f, -342f), new Vector2(240f, 52f), () => CambiarFichaAnomalia(1), new Color(0.12f, 0.14f, 0.18f, 0.98f), 21)
            .GetComponentInChildren<Text>().text = "SIGUIENTE ▶";

        vrCompendioRoot.SetActive(false);
        RefrescarUIAnomaliaVR();
    }

    private void RefrescarUIAnomaliaVR()
    {
        if (vrCompNombre == null) return;
        FichaAnomaliaCompendio f = FichasAnomalias[indiceAnomaliaActual];

        vrCompCodigo.text = f.codigo;
        vrCompNombre.text = f.nombre;
        vrCompSubtitulo.text = f.subtituloTablet;
        vrCompBadgeTxt.text = f.nivelPeligro;
        if (vrCompBadgeBg != null)
            vrCompBadgeBg.color = new Color(f.colorPeligro.r * 0.42f, f.colorPeligro.g * 0.42f, f.colorPeligro.b * 0.42f, 0.95f);
        vrCompDescripcion.text = f.descripcion;
        vrCompEvidencias.text = f.evidencias;
        vrCompProtocolo.text = "PROTOCOLO: " + f.protocolo;
        vrCompContador.text = $"REGISTRO {indiceAnomaliaActual + 1:00} / {FichasAnomalias.Length:00}";

        for (int i = 0; i < vrTabBgs.Length; i++)
        {
            if (vrTabBgs[i] == null) continue;
            bool activo = (i == indiceAnomaliaActual);
            vrTabBgs[i].color = activo ? new Color(0.55f, 0.15f, 0.18f, 0.95f) : new Color(0.08f, 0.09f, 0.12f, 0.92f);
            if (vrTabTxts[i] != null)
                vrTabTxts[i].color = activo ? Color.white : new Color(0.76f, 0.78f, 0.82f, 1f);
        }
    }

    // =========================================================================
    // RENDERIZADO MULTIMEDIA ANIMADO EN VIVO (24 FPS CCTV) PARA CADA ANOMALÍA
    // =========================================================================
    private void ActualizarPreviewMultimediaAnimado(bool forzar = false)
    {
        if (!forzar && Time.unscaledTime - ultimoFrameMultimedia < 0.042f)
            return;
        ultimoFrameMultimedia = Time.unscaledTime;

        if (cctvPreviewTex == null)
        {
            cctvPreviewTex = new Texture2D(CctvW, CctvH, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            cctvBuffer = new Color[CctvW * CctvH];
        }

        float t = Time.unscaledTime;
        float dtCambio = t - tiempoCambioAnomalia;
        bool enStaticBurst = dtCambio < 0.16f;

        Color colFondoBase = new Color(0.03f, 0.04f, 0.05f, 1f);
        for (int i = 0; i < cctvBuffer.Length; i++)
            cctvBuffer[i] = colFondoBase;

        if (enStaticBurst)
        {
            for (int y = 0; y < CctvH; y++)
            {
                float b = UnityEngine.Random.value;
                for (int x = 0; x < CctvW; x++)
                {
                    float g = Mathf.Clamp01(b * 0.5f + UnityEngine.Random.value * 0.5f);
                    cctvBuffer[y * CctvW + x] = new Color(g, g, g * 1.05f, 1f);
                }
            }
        }
        else
        {
            DibujarEscenaAnomaliaCCTV(indiceAnomaliaActual, t);

            // Scanlines CRT y ruido analógico suave + punto rojo REC
            for (int y = 0; y < CctvH; y++)
            {
                bool scan = (y & 1) == 0;
                for (int x = 0; x < CctvW; x++)
                {
                    Color c = cctvBuffer[y * CctvW + x];
                    if (scan)
                    {
                        c.r *= 0.84f;
                        c.g *= 0.86f;
                        c.b *= 0.88f;
                    }
                    // Leve viñeta CCTV
                    float nx = (x / (float)CctvW) * 2f - 1f;
                    float ny = (y / (float)CctvH) * 2f - 1f;
                    float vig = Mathf.Clamp01(1.12f - (nx * nx * 0.25f + ny * ny * 0.28f));
                    c.r *= vig;
                    c.g *= vig;
                    c.b *= vig;
                    c.a = 1f;
                    cctvBuffer[y * CctvW + x] = c;
                }
            }

            if (Mathf.FloorToInt(t * 2.2f) % 2 == 0)
                DibujarDisco(16, CctvH - 16, 5, new Color(0.96f, 0.14f, 0.16f, 1f));
        }

        cctvPreviewTex.SetPixels(cctvBuffer);
        cctvPreviewTex.Apply(false);

        if (vrCompPreviewImage != null && vrCompPreviewImage.texture != cctvPreviewTex)
            vrCompPreviewImage.texture = cctvPreviewTex;
    }

    private void DibujarEscenaAnomaliaCCTV(int idx, float t)
    {
        float ciclo = Mathf.Repeat(t * 0.45f, 1f);
        // Suelo y pared arquitectónica base
        DibujarRect(0, 0, CctvW, 28, new Color(0.08f, 0.07f, 0.06f, 1f));
        DibujarRect(0, 28, CctvW, 2, new Color(0.14f, 0.13f, 0.12f, 1f));

        switch (idx)
        {
            case 0: // Cuadros / Pintura (marco invertido / rostro corrupto)
            {
                bool anomalo = ciclo > 0.35f;
                int x0 = 66, y0 = 42, w = 68, h = 58;
                DibujarRect(x0 - 4, y0 - 4, w + 8, h + 8, new Color(0.28f, 0.18f, 0.12f, 1f));
                DibujarRect(x0, y0, w, h, anomalo ? new Color(0.18f, 0.04f, 0.05f, 1f) : new Color(0.16f, 0.22f, 0.28f, 1f));
                if (!anomalo)
                {
                    DibujarRect(x0 + 10, y0 + 8, 48, 20, new Color(0.22f, 0.34f, 0.24f, 1f));
                    DibujarDisco(x0 + 44, y0 + 42, 7, new Color(0.82f, 0.78f, 0.62f, 1f));
                }
                else
                {
                    int jitter = Mathf.RoundToInt(Mathf.Sin(t * 28f) * 2f);
                    DibujarDisco(x0 + 34 + jitter, y0 + 28, 16, new Color(0.05f, 0.02f, 0.02f, 1f));
                    DibujarDisco(x0 + 28 + jitter, y0 + 23, 3, new Color(0.95f, 0.16f, 0.18f, 1f));
                    DibujarDisco(x0 + 40 + jitter, y0 + 23, 3, new Color(0.95f, 0.16f, 0.18f, 1f));
                }
                break;
            }
            case 1: // Desplazamiento + rastro de polvo
            {
                float slide = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ciclo - 0.15f) / 0.6f));
                int cx = Mathf.RoundToInt(Mathf.Lerp(54f, 134f, slide));
                // Rastro en piso
                if (slide > 0.1f)
                    DibujarRect(48, 18, cx - 44, 5, new Color(0.18f, 0.15f, 0.12f, 1f));
                // Silla desplazándose
                DibujarRect(cx - 12, 24, 5, 22, new Color(0.45f, 0.30f, 0.18f, 1f));
                DibujarRect(cx + 8, 24, 5, 22, new Color(0.45f, 0.30f, 0.18f, 1f));
                DibujarRect(cx - 14, 46, 30, 6, new Color(0.55f, 0.38f, 0.22f, 1f));
                DibujarRect(cx - 14, 52, 6, 34, new Color(0.50f, 0.34f, 0.20f, 1f));
                break;
            }
            case 2: // Mimic (objeto duplicado)
            {
                // Mesa
                DibujarRect(38, 24, 124, 8, new Color(0.32f, 0.22f, 0.14f, 1f));
                DibujarRect(44, 10, 8, 14, new Color(0.24f, 0.16f, 0.10f, 1f));
                DibujarRect(148, 10, 8, 14, new Color(0.24f, 0.16f, 0.10f, 1f));
                // Lámpara original
                DibujarRect(68, 32, 8, 24, new Color(0.62f, 0.64f, 0.68f, 1f));
                DibujarRect(58, 56, 28, 16, new Color(0.75f, 0.68f, 0.48f, 1f));
                // Clon apareciendo parpadeante al lado
                if (ciclo > 0.25f)
                {
                    float a = Mathf.Clamp01((ciclo - 0.25f) * 4f);
                    Color cBase = Color.Lerp(new Color(0.03f, 0.04f, 0.05f, 1f), new Color(0.75f, 0.68f, 0.48f, 1f), a);
                    DibujarRect(122, 32, 8, 24, new Color(0.62f, 0.64f, 0.68f, 1f));
                    DibujarRect(112, 56, 28, 16, cBase);
                }
                break;
            }
            case 3: // Fallo Eléctrico (foco parpadeando + TV estática)
            {
                bool focoOn = Mathf.Sin(t * 24f) > 0.1f && Mathf.Cos(t * 9f) > -0.4f;
                DibujarRect(98, 96, 4, 30, new Color(0.3f, 0.3f, 0.35f, 1f));
                if (focoOn) DibujarDisco(100, 90, 26, new Color(0.22f, 0.20f, 0.14f, 1f));
                DibujarDisco(100, 90, 7, focoOn ? new Color(1f, 0.92f, 0.65f, 1f) : new Color(0.25f, 0.24f, 0.20f, 1f));
                // TV con estática y franja roja
                DibujarRect(54, 30, 92, 46, new Color(0.10f, 0.11f, 0.14f, 1f));
                for (int y = 34; y < 72; y++)
                {
                    bool franja = (y >= 49 && y <= 54);
                    for (int x = 58; x < 142; x++)
                    {
                        float r = UnityEngine.Random.value;
                        cctvBuffer[y * CctvW + x] = franja
                            ? new Color(0.88f, 0.16f, 0.18f, 1f)
                            : new Color(r * 0.7f, r * 0.78f, r * 0.85f, 1f);
                    }
                }
                break;
            }
            case 4: // Desconocido (puerta al abismo o luz solar)
            {
                float open = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(t * 0.55f, 1f));
                DibujarRect(68, 28, 64, 86, new Color(0.01f, 0.01f, 0.02f, 1f)); // vacío negro abismal
                int hojaW = Mathf.RoundToInt(Mathf.Lerp(60f, 16f, open));
                DibujarRect(70, 30, hojaW, 82, new Color(0.30f, 0.22f, 0.16f, 1f));
                // Un par de ojos distantes dentro del abismo
                if (open > 0.45f)
                {
                    DibujarDisco(106, 82, 2, new Color(0.95f, 0.95f, 1f, 1f));
                    DibujarDisco(114, 82, 2, new Color(0.95f, 0.95f, 1f, 1f));
                }
                break;
            }
            case 5: // Cadáver
            {
                // Cama
                DibujarRect(34, 24, 132, 18, new Color(0.24f, 0.20f, 0.22f, 1f));
                DibujarRect(36, 42, 128, 10, new Color(0.36f, 0.18f, 0.18f, 1f));
                // Silueta tendida + espasmo esporádico
                int tic = (Mathf.Sin(t * 17f) > 0.92f) ? 2 : 0;
                DibujarDisco(56, 56 + tic, 9, new Color(0.42f, 0.38f, 0.36f, 1f));
                DibujarRect(66, 48 + tic, 68, 12, new Color(0.28f, 0.26f, 0.30f, 1f));
                break;
            }
            case 6: // Tulpa (Espejo de baño)
            {
                // Marco espejo
                DibujarRect(52, 34, 96, 76, new Color(0.20f, 0.22f, 0.26f, 1f));
                DibujarRect(57, 39, 86, 66, new Color(0.08f, 0.12f, 0.14f, 1f));
                float zoom = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(t * 0.40f, 1f));
                int radioHead = Mathf.RoundToInt(Mathf.Lerp(9f, 19f, zoom));
                int cy = Mathf.RoundToInt(Mathf.Lerp(74f, 68f, zoom));
                Color tono = zoom > 0.72f && Mathf.Sin(t * 30f) > 0f ? new Color(0.86f, 0.22f, 0.26f, 1f) : new Color(0.68f, 0.68f, 0.74f, 1f);
                DibujarDisco(100, cy, radioHead, tono);
                DibujarRect(100 - radioHead, 39, radioHead * 2, cy - 39, new Color(0.18f, 0.18f, 0.22f, 1f));
                DibujarDisco(100 - radioHead / 3, cy + 2, 2, Color.black);
                DibujarDisco(100 + radioHead / 3, cy + 2, 2, Color.black);
                break;
            }
            case 7: // The Preacher (puerta de clóset entreabierta + ondas de susurro)
            {
                DibujarRect(62, 28, 76, 86, new Color(0.01f, 0.01f, 0.01f, 1f));
                // Puerta entreabierta dejando rendija
                DibujarRect(62, 28, 44, 86, new Color(0.24f, 0.18f, 0.14f, 1f));
                // Rostro pálido en la rendija
                int asomo = Mathf.RoundToInt(Mathf.Sin(t * 2.2f) * 2f);
                DibujarDisco(118 + asomo, 82, 10, new Color(0.66f, 0.66f, 0.70f, 1f));
                DibujarDisco(115 + asomo, 84, 2, Color.black);
                DibujarDisco(121 + asomo, 84, 2, Color.black);
                // Ondas de sonido de susurros
                for (int r = 1; r <= 3; r++)
                {
                    int rad = Mathf.RoundToInt(Mathf.Repeat(t * 24f + r * 12f, 38f)) + 8;
                    DibujarCirculoAnillo(124, 82, rad, new Color(0.85f, 0.22f, 0.26f, 1f));
                }
                break;
            }
            case 8: // Flawed (humanoide sin rostro levantándose o tras ventana)
            {
                float stand = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((ciclo - 0.30f) / 0.35f));
                // Sillón
                DibujarRect(64, 26, 72, 24, new Color(0.26f, 0.16f, 0.16f, 1f));
                int cabezaY = Mathf.RoundToInt(Mathf.Lerp(64f, 94f, stand));
                int espasmoX = (stand > 0.8f && Mathf.Sin(t * 25f) > 0.3f) ? 3 : 0;
                DibujarRect(90 + espasmoX, 34, 20, cabezaY - 40, new Color(0.14f, 0.15f, 0.20f, 1f));
                DibujarDisco(100 + espasmoX, cabezaY, 10, new Color(0.64f, 0.60f, 0.58f, 1f));
                DibujarDisco(97 + espasmoX, cabezaY + 1, 2, Color.black);
                DibujarDisco(103 + espasmoX, cabezaY + 1, 2, Color.black);
                break;
            }
            case 9: // Pure Form (sombra negra + ojos blancos + glitch de pantalla)
            {
                DibujarRect(86, 28, 28, 68, Color.black);
                DibujarDisco(100, 100, 12, Color.black);
                DibujarDisco(96, 101, 2, Color.white);
                DibujarDisco(104, 101, 2, Color.white);
                // Barras horizontales de glitch rojo/cian en todo el visor
                if (Mathf.Sin(t * 19f) > -0.2f)
                {
                    for (int b = 0; b < 4; b++)
                    {
                        int by = UnityEngine.Random.Range(10, CctvH - 14);
                        int bh = UnityEngine.Random.Range(3, 8);
                        Color cg = (b % 2 == 0) ? new Color(0.95f, 0.14f, 0.22f, 1f) : new Color(0.16f, 0.90f, 0.96f, 1f);
                        DibujarRect(UnityEngine.Random.Range(0, 60), by, UnityEngine.Random.Range(70, 150), bh, cg);
                    }
                }
                break;
            }
        }
    }

    private void DibujarRect(int rx, int ry, int rw, int rh, Color col)
    {
        int xMin = Mathf.Max(0, rx);
        int yMin = Mathf.Max(0, ry);
        int xMax = Mathf.Min(CctvW, rx + rw);
        int yMax = Mathf.Min(CctvH, ry + rh);
        for (int y = yMin; y < yMax; y++)
            for (int x = xMin; x < xMax; x++)
                cctvBuffer[y * CctvW + x] = col;
    }

    private void DibujarDisco(int cx, int cy, int r, Color col)
    {
        int r2 = r * r;
        int xMin = Mathf.Max(0, cx - r);
        int xMax = Mathf.Min(CctvW - 1, cx + r);
        int yMin = Mathf.Max(0, cy - r);
        int yMax = Mathf.Min(CctvH - 1, cy + r);
        for (int y = yMin; y <= yMax; y++)
        {
            int dy = y - cy;
            for (int x = xMin; x <= xMax; x++)
            {
                int dx = x - cx;
                if (dx * dx + dy * dy <= r2)
                    cctvBuffer[y * CctvW + x] = col;
            }
        }
    }

    private void DibujarCirculoAnillo(int cx, int cy, int r, Color col)
    {
        int rOuter = (r + 1) * (r + 1);
        int rInner = Mathf.Max(0, r - 1) * Mathf.Max(0, r - 1);
        int xMin = Mathf.Max(0, cx - r - 1);
        int xMax = Mathf.Min(CctvW - 1, cx + r + 1);
        int yMin = Mathf.Max(0, cy - r - 1);
        int yMax = Mathf.Min(CctvH - 1, cy + r + 1);
        for (int y = yMin; y <= yMax; y++)
        {
            int dy = y - cy;
            for (int x = xMin; x <= xMax; x++)
            {
                int dx = x - cx;
                int d2 = dx * dx + dy * dy;
                if (d2 >= rInner && d2 <= rOuter)
                    cctvBuffer[y * CctvW + x] = col;
            }
        }
    }

    private static AudioClip CrearAudioMuestraAnomalia(int idx)
    {
        int sr = 22050;
        float dur = 1.15f;
        int n = Mathf.RoundToInt(sr * dur);
        float[] d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / sr;
            float env = Mathf.Sin((t / dur) * Mathf.PI);
            float val = 0f;
            if (idx == 3 || idx == 9) // Electrical / PureForm glitch
            {
                float buzz = Mathf.Sin(2f * Mathf.PI * (idx == 9 ? 160f : 60f) * t) * 0.4f;
                float nse = (UnityEngine.Random.value * 2f - 1f) * 0.35f;
                val = buzz + nse;
            }
            else if (idx == 7 || idx == 6) // Preacher / Tulpa susurro
            {
                float mod = Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * 3.1f * t));
                val = ((UnityEngine.Random.value * 2f - 1f) * 0.35f + Mathf.Sin(2f * Mathf.PI * 118f * t) * 0.25f) * mod;
            }
            else if (idx == 4) // Rechinido puerta abismal
            {
                float f = Mathf.Lerp(210f, 340f, t / dur) + Mathf.Sin(t * 28f) * 18f;
                val = Mathf.Sin(2f * Mathf.PI * f * t) * 0.45f;
            }
            else // Golpe seco / crujido inquietante
            {
                float hit = Mathf.Exp(-t * 6.5f) * Mathf.Sin(2f * Mathf.PI * (95f - 35f * t) * t);
                val = hit * 0.75f + (UnityEngine.Random.value * 2f - 1f) * 0.08f;
            }
            d[i] = Mathf.Clamp(val * env * 0.75f, -0.95f, 0.95f);
        }
        AudioClip c = AudioClip.Create("SampleAnomalia_" + idx, n, 1, sr, false);
        c.SetData(d, 0);
        return c;
    }

    private void CreateVrClock(Transform parent, Vector2 center, float radius)
    {
        vrClockCenter = center;
        CreateVrText("Etiqueta del reloj", parent, "HORA DEL DISPOSITIVO", center + new Vector2(0f, radius + 58f), new Vector2(380f, 34f), 20, TextAnchor.MiddleCenter, FontStyle.Bold)
            .color = new Color(0.73f, 0.73f, 0.75f);

        for (int i = 0; i < 12; i++)
        {
            float angle = Mathf.PI * 2f * i / 12f;
            Vector2 direction = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            Image marker = CreateVrImage(
                "Marca del reloj " + i,
                parent,
                new Vector2(i % 3 == 0 ? 5f : 3f, i % 3 == 0 ? 18f : 10f),
                center + direction * radius * 0.9f,
                new Color(0.78f, 0.79f, 0.82f, 0.8f));
            marker.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -i * 30f);
            marker.raycastTarget = false;
        }

        for (int i = 0; i < ClockNumbers.Length; i++)
        {
            float angle = Mathf.PI * 2f * i / ClockNumbers.Length;
            Vector2 numberPosition = center + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius * 0.69f;
            CreateVrText(
                "Número del reloj " + ClockNumbers[i],
                parent,
                ClockNumbers[i],
                numberPosition,
                new Vector2(72f, 42f),
                26,
                TextAnchor.MiddleCenter,
                FontStyle.Normal);
        }

        vrHourHand = CreateVrClockHand(parent, "Manecilla de horas", center, radius * 0.42f, 7f, new Color(0.89f, 0.89f, 0.91f));
        vrMinuteHand = CreateVrClockHand(parent, "Manecilla de minutos", center, radius * 0.63f, 5f, new Color(0.89f, 0.89f, 0.91f));
        vrSecondHand = CreateVrClockHand(parent, "Manecilla de segundos", center, radius * 0.76f, 2f, new Color(0.78f, 0.27f, 0.3f));
        Image centerPoint = CreateVrImage("Centro del reloj", parent, new Vector2(12f, 12f), center, new Color(0.78f, 0.27f, 0.3f));
        centerPoint.raycastTarget = false;

        vrClockDigitalTime = CreateVrText(
            "Hora digital",
            parent,
            string.Empty,
            center + new Vector2(0f, -radius - 48f),
            new Vector2(300f, 42f),
            28,
            TextAnchor.MiddleCenter,
            FontStyle.Normal);
        vrClockDigitalTime.color = new Color(0.78f, 0.79f, 0.82f);
        UpdateVrClock();
    }

    private RectTransform CreateVrClockHand(Transform parent, string objectName, Vector2 center, float length, float thickness, Color color)
    {
        Image hand = CreateVrImage(objectName, parent, new Vector2(thickness, length), center, color);
        hand.raycastTarget = false;
        return hand.rectTransform;
    }

    private void UpdateVrClock()
    {
        DateTime localTime = DateTime.Now;
        float seconds = localTime.Second + localTime.Millisecond / 1000f;
        float minutes = localTime.Minute + seconds / 60f;
        float hours = localTime.Hour % 12 + minutes / 60f;

        SetVrClockHand(vrHourHand, vrClockCenter, hours, 12f);
        SetVrClockHand(vrMinuteHand, vrClockCenter, minutes, 60f);
        SetVrClockHand(vrSecondHand, vrClockCenter, seconds, 60f);

        string digitalTime = localTime.ToString("HH:mm:ss");
        if (digitalTime != lastVrClockDigitalTime)
        {
            vrClockDigitalTime.text = digitalTime;
            lastVrClockDigitalTime = digitalTime;
        }
    }

    private static void SetVrClockHand(RectTransform hand, Vector2 center, float timeUnits, float cycleLength)
    {
        float angle = Mathf.PI * 2f * timeUnits / cycleLength;
        float handLength = hand.sizeDelta.y;
        hand.anchoredPosition = new Vector2(
            center.x + Mathf.Sin(angle) * handLength * 0.5f,
            center.y + Mathf.Cos(angle) * handLength * 0.5f);
        hand.localRotation = Quaternion.Euler(0f, 0f, -angle * Mathf.Rad2Deg);
    }

    private Slider CreateVrVolumeSlider(Transform parent)
    {
        Image track = CreateVrImage("Barra de volumen", parent, new Vector2(520f, 24f), new Vector2(0f, 4f), new Color(0.18f, 0.19f, 0.21f, 1f));
        RectTransform fillRect = new GameObject("Relleno de volumen", typeof(RectTransform)).GetComponent<RectTransform>();
        fillRect.SetParent(track.transform, false);
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        Image fill = fillRect.gameObject.AddComponent<Image>();
        fill.color = new Color(0.64f, 0.15f, 0.18f, 1f);
        fill.raycastTarget = false;

        Image handle = CreateVrImage("Control de volumen", track.transform, new Vector2(32f, 40f), Vector2.zero, new Color(0.9f, 0.9f, 0.91f, 1f));
        RectTransform handleRect = handle.rectTransform;
        handleRect.anchorMin = new Vector2(0f, 0f);
        handleRect.anchorMax = new Vector2(0f, 1f);

        Slider slider = track.gameObject.AddComponent<Slider>();
        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handle;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = AudioVolumeSettings.CurrentVolume;
        slider.navigation = new Navigation { mode = Navigation.Mode.None };
        slider.onValueChanged.AddListener(AudioVolumeSettings.SetVolume);
        return slider;
    }

    private void CloseActiveSection()
    {
        openSection = MenuSection.None;
        if (vrSectionSimple != null) vrSectionSimple.SetActive(false);
        if (vrCompendioRoot != null) vrCompendioRoot.SetActive(false);
        if (vrMainContent != null) vrMainContent.SetActive(true);
        if (vrStatusText != null) vrStatusText.text = "Apunta con un mando y presiona el gatillo para elegir.";
        menuOpenedAt = Time.unscaledTime;
    }

    private Image CreateVrImage(string objectName, Transform parent, Vector2 size, Vector2 position, Color color)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)imageObject.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private Text CreateVrText(string objectName, Transform parent, string content, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, FontStyle style)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = (RectTransform)textObject.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();
        text.text = content;
        text.font = GetMenuFont(fontSize);
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = new Color(0.89f, 0.89f, 0.91f);
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private Button CreateVrButtonObj(string label, Transform parent, Vector2 position, Vector2 buttonSize, UnityEngine.Events.UnityAction onClick, Color bgColor, int fontSize)
    {
        Image image = CreateVrImage("Button " + label, parent, buttonSize, position, bgColor);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.18f, 0.86f, 0.88f, 1f);
        colors.pressedColor = new Color(0.75f, 0.98f, 0.80f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.fadeDuration = 0.05f;
        button.colors = colors;
        button.onClick.AddListener(() =>
        {
            PlayMenuClick();
            onClick();
        });

        CreateVrText(
            "Label " + label,
            image.transform,
            label,
            Vector2.zero,
            new Vector2(buttonSize.x - 16f, buttonSize.y - 6f),
            fontSize,
            TextAnchor.MiddleCenter,
            FontStyle.Bold);
        return button;
    }

    private void CreateVrButton(string label, Transform parent, Vector2 position, UnityEngine.Events.UnityAction onClick, bool centered = false, float buttonWidth = 700f)
    {
        Vector2 buttonSize = new Vector2(buttonWidth, 78f);
        Image image = CreateVrImage("Button " + label, parent, buttonSize, position, Color.clear);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock colors = button.colors;
        colors.normalColor = Color.clear;
        colors.highlightedColor = new Color(0.64f, 0.15f, 0.18f, 0.3f);
        colors.pressedColor = new Color(0.82f, 0.28f, 0.3f, 0.42f);
        colors.selectedColor = colors.highlightedColor;
        colors.fadeDuration = 0.05f;
        button.colors = colors;
        button.onClick.AddListener(() =>
        {
            PlayMenuClick();
            onClick();
        });

        CreateVrText(
            "Label " + label,
            image.transform,
            label.ToUpperInvariant(),
            centered ? Vector2.zero : new Vector2(28f, 0f),
            new Vector2(centered ? buttonWidth - 20f : buttonWidth - 60f, 72f),
            32,
            centered ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft,
            FontStyle.Bold);
    }

    private void DrawDesktopLayout(float scale)
    {
        float left = Mathf.Max(70f * scale, Screen.width * 0.075f);
        float titleTop = Mathf.Max(38f * scale, Screen.height * 0.065f);

        DrawClock(new Vector2(Screen.width * 0.78f, Screen.height * 0.39f), Mathf.Min(202f * scale, Screen.height * 0.33f));
        DrawBrand(new Rect(left, titleTop, Screen.width * 0.72f, 76f * scale), scale);
        GUI.Label(new Rect(left + 32f * scale, titleTop + 72f * scale, 475f * scale, 52f * scale),
            "Una casa. Una señal que no debería existir.", subtitleStyle);
        DrawMenuItems(new Vector2(left + 42f * scale, Screen.height * 0.47f), 48f * scale, 7f * scale, scale);
        DrawDisclaimer(scale);
    }

    private void DrawCompactLayout(float scale)
    {
        float left = 28f * scale;
        float titleTop = 18f * scale;

        DrawClock(new Vector2(Screen.width * 0.77f, Screen.height * 0.45f), Mathf.Min(100f * scale, Screen.width * 0.24f));
        DrawBrand(new Rect(left, titleTop, Screen.width - left * 2f, 42f * scale), scale, true);
        GUI.Label(new Rect(left + 8f * scale, titleTop + 43f * scale, Screen.width - left * 2f, 27f * scale),
            "Una casa. Una señal desconocida.", headerStyle);
        DrawMenuItems(new Vector2(left + 8f * scale, Screen.height * 0.405f), 38f * scale, 3f * scale, scale, true);
        DrawDisclaimer(scale);
    }

    private void DrawBrand(Rect bounds, float scale, bool centered = false)
    {
        float progress = GetIntroProgress();
        Color previousColor = GUI.color;
        GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b, previousColor.a * progress);
        float offset = (1f - progress) * 10f * scale;
        GUI.Label(new Rect(bounds.x, bounds.y + offset, bounds.width, bounds.height), "ANOMALY HOUSE", centered ? centeredTitleStyle : titleStyle);
        GUI.color = previousColor;

        if (!centered)
        {
            GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b, previousColor.a * progress * 0.62f);
            GUI.DrawTexture(new Rect(bounds.x, bounds.y + bounds.height + 5f * scale, 174f * scale, 1f * scale), lineTexture);
        }

        GUI.color = previousColor;
    }

    private void DrawMenuItems(Vector2 origin, float height, float spacing, float scale, bool compact = false)
    {
        Color previousColor = GUI.color;

        for (int i = 0; i < MenuLabels.Length; i++)
        {
            float delay = i * 0.09f;
            float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Time.unscaledTime - menuOpenedAt - delay) / 0.3f));
            Rect rect = new Rect(origin.x, origin.y + i * (height + spacing) + (1f - progress) * 8f * scale, compact ? Screen.width * 0.55f : 400f * scale, height);
            GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b, previousColor.a * progress);
            bool hovered = openSection == MenuSection.None && rect.Contains(Event.current.mousePosition);
            GUIStyle style = i == MenuLabels.Length - 1 ? exitButtonStyle : buttonStyle;

            if (hovered)
            {
                GUI.DrawTexture(rect, hoverTexture);
                GUI.Label(new Rect(rect.x, rect.y, 24f * scale, rect.height), ">", markerStyle);
            }

            bool clicked = openSection == MenuSection.None && GUI.Button(rect, MenuLabels[i], style);
            if (clicked)
            {
                PlayMenuClick();
                ActivateMenuItem(i, MenuSections[i]);
            }
        }

        GUI.color = previousColor;
    }

    private void ActivateMenuItem(int index, MenuSection section)
    {
        if (index == 0)
        {
            SceneManager.LoadScene(GameplaySceneName);
        }
        else if (index == 4)
        {
            Application.Quit();
        }
        else
        {
            openSection = section;
            sectionOpenedAt = Time.unscaledTime;

            if (section == MenuSection.Anomalies)
            {
                tiempoCambioAnomalia = Time.unscaledTime;
                ultimoFrameMultimedia = -1f;
                ActualizarPreviewMultimediaAnimado(forzar: true);
            }

            if (vrStatusText != null)
            {
                switch (section)
                {
                    case MenuSection.Settings:
                        vrStatusText.text = "Ajusta el volumen y confort VR.";
                        break;
                    case MenuSection.Anomalies:
                        vrStatusText.text = "Manual clasificado de campo.";
                        break;
                    case MenuSection.Credits:
                        vrStatusText.text = "ANOMALY HOUSE - Una experiencia de terror.";
                        break;
                }
            }

            if (vrMainContent != null)
                vrMainContent.SetActive(false);

            if (section == MenuSection.Anomalies && vrCompendioRoot != null)
            {
                if (vrSectionSimple != null) vrSectionSimple.SetActive(false);
                vrCompendioRoot.SetActive(true);
                RefrescarUIAnomaliaVR();
            }
            else if (vrSectionSimple != null)
            {
                if (vrCompendioRoot != null) vrCompendioRoot.SetActive(false);
                vrSectionSimple.SetActive(true);

                bool esSettings = section == MenuSection.Settings;
                if (vrVolumeSlider != null)
                {
                    vrVolumeSlider.value = AudioVolumeSettings.CurrentVolume;
                    vrVolumeSlider.gameObject.SetActive(esSettings);
                }
                if (vrTurnModeBtnText != null)
                {
                    vrTurnModeBtnText.text = ObtenerEtiquetaGiroVR();
                    vrTurnModeBtnText.transform.parent.gameObject.SetActive(esSettings);
                }

                if (esSettings)
                {
                    vrSimpleTitle.text = "OPCIONES";
                    vrSimpleMessage.text = "VOLUMEN GENERAL Y CONFORT VR";
                }
                else
                {
                    vrSimpleTitle.text = "CRÉDITOS";
                    vrSimpleMessage.text = "ANOMALY HOUSE VR\nExperiencia de vigilancia y terror psicológico.";
                }
            }
        }
    }

    private void DrawClock(Vector2 center, float radius)
    {
        Color previousColor = GUI.color;
        float fade = GetIntroProgress() * 0.42f;
        DateTime localTime = DateTime.Now;
        float seconds = localTime.Second + localTime.Millisecond / 1000f;
        float minutes = localTime.Minute + seconds / 60f;
        float hours = localTime.Hour % 12 + minutes / 60f;
        GUI.color = new Color(0.78f, 0.79f, 0.82f, fade);

        const int segments = 48;
        for (int i = 0; i < segments; i++)
        {
            float angleA = Mathf.PI * 2f * i / segments;
            float angleB = Mathf.PI * 2f * (i + 1) / segments;
            Vector2 a = center + new Vector2(Mathf.Cos(angleA), Mathf.Sin(angleA)) * radius;
            Vector2 b = center + new Vector2(Mathf.Cos(angleB), Mathf.Sin(angleB)) * radius;
            DrawLine(a, b, Mathf.Max(1f, radius * 0.008f));
        }

        for (int i = 0; i < 12; i++)
        {
            float angle = Mathf.PI * 2f * i / 12f - Mathf.PI * 0.5f;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            DrawLine(center + direction * radius * 0.86f, center + direction * radius * 0.96f, Mathf.Max(1f, radius * 0.018f));
        }

        GUI.color = new Color(0.86f, 0.86f, 0.88f, fade);
        for (int i = 0; i < ClockNumbers.Length; i++)
        {
            float angle = Mathf.PI * 2f * i / ClockNumbers.Length - Mathf.PI * 0.5f;
            Vector2 numberPosition = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius * 0.72f;
            GUI.Label(
                new Rect(numberPosition.x - radius * 0.16f, numberPosition.y - radius * 0.07f, radius * 0.32f, radius * 0.14f),
                ClockNumbers[i],
                clockLabelStyle);
        }

        GUI.color = new Color(0.89f, 0.89f, 0.91f, fade);
        DrawLine(center, GetClockHandEndpoint(center, radius * 0.46f, hours, 12f), Mathf.Max(2f, radius * 0.027f));
        DrawLine(center, GetClockHandEndpoint(center, radius * 0.69f, minutes, 60f), Mathf.Max(1f, radius * 0.017f));
        GUI.color = new Color(0.78f, 0.27f, 0.3f, fade * 0.9f);
        DrawLine(center, GetClockHandEndpoint(center, radius * 0.81f, seconds, 60f), Mathf.Max(1f, radius * 0.009f));
        GUI.DrawTexture(new Rect(center.x - 2f, center.y - 2f, 4f, 4f), lineTexture);

        GUI.color = new Color(0.86f, 0.86f, 0.88f, fade);
        float digitalWidth = radius * 1.5f;
        GUI.Label(
            new Rect(center.x - digitalWidth * 0.5f, center.y + radius * 1.08f, digitalWidth, radius * 0.2f),
            localTime.ToString("HH:mm:ss"),
            clockDigitalStyle);
        GUI.color = previousColor;
    }

    private static Vector2 GetClockHandEndpoint(Vector2 center, float handLength, float timeUnits, float cycleLength)
    {
        float angle = Mathf.PI * 2f * timeUnits / cycleLength;
        return center + new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle)) * handLength;
    }

    private void DrawLine(Vector2 start, Vector2 end, float thickness)
    {
        Vector2 direction = end - start;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Matrix4x4 previousMatrix = GUI.matrix;
        GUIUtility.RotateAroundPivot(angle, start);
        GUI.DrawTexture(new Rect(start.x, start.y - thickness * 0.5f, direction.magnitude, thickness), lineTexture);
        GUI.matrix = previousMatrix;
    }

    private void DrawDisclaimer(float scale)
    {
        Color previousColor = GUI.color;
        GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b, previousColor.a * 0.62f);
        float width = Mathf.Min(440f * scale, Screen.width - 32f * scale);
        float x = Mathf.Max(20f * scale, Screen.width - width - 36f * scale);
        float y = Screen.height - 49f * scale;
        GUI.Label(new Rect(x, y, width, 18f * scale), "AVISO: EL REGISTRO PUEDE NO SER FIABLE.", footerStyle);
        GUI.Label(new Rect(x, y + 18f * scale, width, 18f * scale), "ALGUNAS PRESENCIAS NO APARECEN EN CÁMARA.", footerStyle);
        GUI.color = previousColor;
    }

    private void DrawSectionPanel(float scale)
    {
        Color previousColor = GUI.color;
        float tOpen = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Time.unscaledTime - sectionOpenedAt) / 0.24f));
        GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b, tOpen);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), overlayTexture);

        if (openSection == MenuSection.Anomalies)
        {
            DrawCompendioDesktopPanel(scale, tOpen);
            GUI.color = previousColor;
            return;
        }

        float width = Mathf.Min(560f * scale, Screen.width - 36f * scale);
        float height = (openSection == MenuSection.Settings ? 310f : 216f) * scale;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f + (1f - tOpen) * 18f * scale, width, height);
        GUI.DrawTexture(panel, modalTexture);
        GUI.DrawTexture(new Rect(panel.x, panel.y, panel.width, 2f * scale), lineTexture);

        if (openSection == MenuSection.Settings)
        {
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 22f * scale, panel.width - 44f * scale, 38f * scale), "OPCIONES", panelTitleStyle);
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 72f * scale, panel.width - 44f * scale, 26f * scale), "VOLUMEN GENERAL", panelTextStyle);
            Rect sliderRect = new Rect(panel.x + 34f * scale, panel.y + 106f * scale, panel.width - 68f * scale, 20f * scale);
            float volume = GUI.HorizontalSlider(sliderRect, AudioVolumeSettings.CurrentVolume, 0f, 1f);
            if (Mathf.Abs(volume - AudioVolumeSettings.CurrentVolume) > 0.001f)
                AudioVolumeSettings.SetVolume(volume);
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 132f * scale, panel.width - 44f * scale, 24f * scale),
                Mathf.RoundToInt(AudioVolumeSettings.CurrentVolume * 100f) + "%", panelTextStyle);

            if (GUI.Button(new Rect(panel.x + 22f * scale, panel.y + 174f * scale, panel.width - 44f * scale, 38f * scale), ObtenerEtiquetaGiroVR(), buttonStyle))
            {
                PlayMenuClick();
                CiudadCameraLook.AlternarModoGiroConfortVR();
            }
        }
        else
        {
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 24f * scale, panel.width - 44f * scale, 38f * scale), "CRÉDITOS", panelTitleStyle);
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 76f * scale, panel.width - 44f * scale, 72f * scale),
                "ANOMALY HOUSE VR\nExperiencia de vigilancia y terror psicológico en Realidad Virtual.", panelTextStyle);
        }

        float backWidth = 160f * scale;
        if (GUI.Button(new Rect(panel.x + 22f * scale, panel.y + panel.height - 54f * scale, backWidth, 34f * scale), "VOLVER", buttonStyle))
        {
            PlayMenuClick();
            CloseActiveSection();
        }

        GUI.color = previousColor;
    }

    private void DrawCompendioDesktopPanel(float scale, float tOpen)
    {
        float width = Mathf.Min(1040f * scale, Screen.width - 48f * scale);
        float height = Mathf.Min(650f * scale, Screen.height - 48f * scale);
        float animOffsetY = (1f - tOpen) * 20f * scale;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f + animOffsetY, width, height);

        GUI.DrawTexture(panel, modalTexture);
        Color prev = GUI.color;
        GUI.color = new Color(0.75f, 0.16f, 0.20f, tOpen);
        GUI.DrawTexture(new Rect(panel.x, panel.y, panel.width, 3f * scale), lineTexture);
        GUI.color = prev;

        GUI.Label(new Rect(panel.x + 24f * scale, panel.y + 14f * scale, panel.width * 0.72f, 36f * scale),
            "ARCHIVO DE ANOMALÍAS  //  MANUAL DE CAMPO", panelTitleStyle);
        GUI.Label(new Rect(panel.x + panel.width - 190f * scale, panel.y + 18f * scale, 166f * scale, 28f * scale),
            $"REGISTRO {indiceAnomaliaActual + 1:00} / {FichasAnomalias.Length:00}", badgeStyle);

        float tabW = Mathf.Clamp(235f * scale, 175f, 260f);
        float tabTop = panel.y + 62f * scale;
        float tabH = (panel.height - 130f * scale) / FichasAnomalias.Length;

        for (int i = 0; i < FichasAnomalias.Length; i++)
        {
            Rect rTab = new Rect(panel.x + 18f * scale, tabTop + i * tabH, tabW, tabH - 4f * scale);
            bool sel = (i == indiceAnomaliaActual);
            Color cOld = GUI.color;
            GUI.color = sel ? new Color(0.55f, 0.14f, 0.18f, 0.92f * tOpen) : new Color(0.14f, 0.16f, 0.20f, 0.70f * tOpen);
            GUI.DrawTexture(rTab, lineTexture);
            GUI.color = sel ? new Color(1f, 1f, 1f, tOpen) : new Color(0.78f, 0.80f, 0.84f, tOpen);
            if (GUI.Button(rTab, $" {i + 1:00}. {FichasAnomalias[i].nombre}", smallLabelStyle))
            {
                SeleccionarFichaAnomalia(i);
            }
            GUI.color = cOld;
        }

        // Contenido animado de la ficha activa
        float tPage = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Time.unscaledTime - tiempoCambioAnomalia) / 0.20f));
        float slideX = (1f - tPage) * 20f * direccionTransicion * scale;
        float rightX = panel.x + tabW + 36f * scale + slideX;
        float rightW = panel.xMax - rightX - 24f * scale;

        GUI.color = new Color(prev.r, prev.g, prev.b, tOpen * tPage);
        FichaAnomaliaCompendio f = FichasAnomalias[indiceAnomaliaActual];

        GUI.Label(new Rect(rightX, panel.y + 62f * scale, rightW - 210f * scale, 36f * scale),
            $"{f.codigo}  ·  {f.nombre}", panelTitleStyle);
        GUI.Label(new Rect(rightX, panel.y + 98f * scale, rightW - 210f * scale, 22f * scale),
            f.subtituloTablet, smallLabelStyle);

        Rect rBadge = new Rect(panel.xMax - 220f * scale, panel.y + 66f * scale, 196f * scale, 28f * scale);
        GUI.color = new Color(f.colorPeligro.r * 0.45f, f.colorPeligro.g * 0.45f, f.colorPeligro.b * 0.45f, 0.95f * tOpen * tPage);
        GUI.DrawTexture(rBadge, lineTexture);
        GUI.color = new Color(1f, 1f, 1f, tOpen * tPage);
        GUI.Label(rBadge, f.nivelPeligro, badgeStyle);

        // Visor multimedia CCTV a la derecha
        float camW = Mathf.Min(300f * scale, rightW * 0.44f);
        float camH = camW * (CctvH / (float)CctvW);
        float camX = panel.xMax - camW - 24f * scale;
        float camY = panel.y + 132f * scale;
        if (cctvPreviewTex != null)
            GUI.DrawTexture(new Rect(camX, camY, camW, camH), cctvPreviewTex);

        GUI.Label(new Rect(camX, camY + camH + 4f * scale, camW, 20f * scale),
            $"CAM-0{(indiceAnomaliaActual % 9) + 1} // ● REC   {DateTime.Now:HH:mm:ss}", smallLabelStyle);

        if (GUI.Button(new Rect(camX, camY + camH + 28f * scale, camW, 32f * scale), "▶ REPRODUCIR MUESTRA DE AUDIO", smallLabelStyle))
        {
            PlayMenuClick();
            ReproducirMuestraAudioAnomalia();
        }

        // Descripción, señales y protocolo a la izquierda del monitor CCTV
        float txtW = Mathf.Max(200f, camX - rightX - 18f * scale);
        GUI.Label(new Rect(rightX, panel.y + 132f * scale, txtW, 22f * scale), "DESCRIPCIÓN DE CAMPO:", badgeStyle);
        GUI.Label(new Rect(rightX, panel.y + 154f * scale, txtW, 78f * scale), f.descripcion, panelTextStyle);

        GUI.Label(new Rect(rightX, panel.y + 238f * scale, txtW, 22f * scale), "SEÑALES DE IDENTIFICACIÓN:", badgeStyle);
        GUI.Label(new Rect(rightX, panel.y + 260f * scale, txtW, 130f * scale), f.evidencias, panelTextStyle);

        GUI.Label(new Rect(rightX, panel.y + panel.height - 134f * scale, rightW, 64f * scale),
            "PROTOCOLO: " + f.protocolo, panelTextStyle);

        GUI.color = new Color(prev.r, prev.g, prev.b, tOpen);
        float btnY = panel.y + panel.height - 52f * scale;
        if (GUI.Button(new Rect(panel.x + 24f * scale, btnY, 150f * scale, 34f * scale), "VOLVER", buttonStyle))
        {
            PlayMenuClick();
            CloseActiveSection();
        }
        if (GUI.Button(new Rect(rightX, btnY, 160f * scale, 34f * scale), "< ANTERIOR", buttonStyle))
        {
            CambiarFichaAnomalia(-1);
        }
        if (GUI.Button(new Rect(rightX + 185f * scale, btnY, 175f * scale, 34f * scale), "SIGUIENTE >", buttonStyle))
        {
            CambiarFichaAnomalia(1);
        }

        GUI.color = prev;
    }

    private float GetIntroProgress()
    {
        return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Time.unscaledTime - menuOpenedAt) / 0.48f));
    }

    private void PlayMenuClick()
    {
        if (menuClick != null && menuAudioSource != null)
            menuAudioSource.PlayOneShot(menuClick);
    }

    private void EnsureStyles()
    {
        if (titleStyle != null && stylesScreenHeight == Screen.height && stylesScreenWidth == Screen.width)
            return;

        stylesScreenHeight = Screen.height;
        stylesScreenWidth = Screen.width;
        float scale = Mathf.Clamp(Mathf.Min(Screen.width / 1440f, Screen.height / 900f), 0.65f, 1.1f);
        GetMenuFont(Mathf.RoundToInt(28f * scale));

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleLeft,
            font = menuFont,
            fontSize = Mathf.RoundToInt(49f * scale),
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.92f, 0.92f, 0.92f) }
        };
        centeredTitleStyle = new GUIStyle(titleStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.RoundToInt(32f * scale)
        };
        subtitleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleLeft,
            font = menuFont,
            fontSize = Mathf.RoundToInt(16f * scale),
            normal = { textColor = new Color(0.81f, 0.81f, 0.81f) }
        };
        headerStyle = new GUIStyle(subtitleStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.RoundToInt(11f * scale),
            normal = { textColor = new Color(0.65f, 0.65f, 0.67f) }
        };
        buttonStyle = CreateButtonStyle(buttonTexture, new Color(0.89f, 0.89f, 0.89f), Mathf.RoundToInt(24f * scale));
        exitButtonStyle = CreateButtonStyle(buttonTexture, new Color(0.79f, 0.29f, 0.31f), Mathf.RoundToInt(24f * scale));
        markerStyle = new GUIStyle(buttonStyle)
        {
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = new Color(0.73f, 0.14f, 0.18f) },
            hover = { textColor = new Color(0.73f, 0.14f, 0.18f) }
        };
        footerStyle = new GUIStyle(subtitleStyle)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = Mathf.RoundToInt(10f * scale),
            normal = { textColor = new Color(0.65f, 0.65f, 0.67f) }
        };
        clockLabelStyle = new GUIStyle(subtitleStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.RoundToInt(13f * scale),
            normal = { textColor = Color.white }
        };
        clockDigitalStyle = new GUIStyle(clockLabelStyle)
        {
            fontSize = Mathf.RoundToInt(16f * scale),
            normal = { textColor = new Color(0.78f, 0.79f, 0.82f) }
        };
        panelTitleStyle = new GUIStyle(titleStyle)
        {
            fontSize = Mathf.RoundToInt(23f * scale),
            normal = { textColor = new Color(0.92f, 0.92f, 0.92f) }
        };
        panelTextStyle = new GUIStyle(subtitleStyle)
        {
            fontSize = Mathf.RoundToInt(13f * scale),
            wordWrap = true,
            normal = { textColor = new Color(0.76f, 0.77f, 0.80f) }
        };
        smallLabelStyle = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleLeft,
            font = menuFont,
            fontSize = Mathf.RoundToInt(12f * scale),
            fontStyle = FontStyle.Bold,
            normal = { background = buttonTexture, textColor = new Color(0.86f, 0.87f, 0.90f) },
            hover = { background = hoverTexture, textColor = Color.white },
            active = { background = hoverTexture, textColor = Color.white }
        };
        badgeStyle = new GUIStyle(subtitleStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.RoundToInt(12f * scale),
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.95f, 0.82f, 0.82f) }
        };
    }

    private Font GetMenuFont(int fontSize)
    {
        if (menuFont == null)
        {
            menuFont = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New", "Arial" }, fontSize);
            ownsMenuFont = true;
        }
        return menuFont;
    }

    private void EnsureDesktopResources()
    {
        if (backgroundTexture != null) return;

        backgroundTexture = CreateBackgroundTexture();
        lineTexture = CreateTexture(Color.white);
        hoverTexture = CreateTexture(new Color(0.75f, 0.76f, 0.79f, 0.08f));
        buttonTexture = CreateTexture(new Color(0f, 0f, 0f, 0f));
        modalTexture = CreateTexture(new Color(0.014f, 0.016f, 0.020f, 0.98f));
        overlayTexture = CreateTexture(new Color(0f, 0f, 0f, 0.90f));
    }

    private GUIStyle CreateButtonStyle(Texture2D background, Color textColor, int fontSize)
    {
        GUIStyle style = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleLeft,
            font = menuFont,
            fontSize = fontSize,
            fontStyle = FontStyle.Normal,
            border = new RectOffset(0, 0, 0, 0),
            padding = new RectOffset(Mathf.RoundToInt(22f * Mathf.Clamp(Mathf.Min(Screen.width / 1440f, Screen.height / 900f), 0.65f, 1.1f)), 4, 0, 0),
            normal = { background = background, textColor = textColor },
            hover = { background = background, textColor = textColor },
            active = { background = background, textColor = textColor },
            focused = { background = background, textColor = textColor }
        };
        return style;
    }

    private static Texture2D CreateTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Point
        };
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    private static Texture2D CreateBackgroundTexture()
    {
        const int width = 256;
        const int height = 144;
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        Color[] pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float u = (float)x / (width - 1);
                float v = (float)y / (height - 1);
                float horizonGlow = Mathf.Exp(-Mathf.Pow((v - 0.27f) * 9f, 2f));
                Color sky = Color.Lerp(new Color(0.012f, 0.016f, 0.022f), new Color(0.11f, 0.085f, 0.08f), horizonGlow * 0.5f);
                float skyline = 0.12f
                    + Mathf.Abs(Mathf.Sin(x * 0.071f + 0.8f)) * 0.09f
                    + Mathf.Abs(Mathf.Sin(x * 0.027f + 2.2f)) * 0.12f;

                if (v < skyline)
                {
                    sky = new Color(0.018f, 0.021f, 0.026f);
                    int windowX = x % 19;
                    int windowY = y % 17;
                    if (windowX > 5 && windowX < 8 && windowY > 7 && windowY < 10 && (x * 7 + y * 13) % 11 < 3)
                        sky = new Color(0.16f, 0.105f, 0.065f);
                }

                float vignette = Mathf.Clamp01(1f - Mathf.Abs(u - 0.5f) * 0.75f - Mathf.Abs(v - 0.5f) * 0.48f);
                pixels[y * width + x] = Color.Lerp(new Color(0.006f, 0.008f, 0.012f), sky, vignette);
            }
        }

        pixels = BlurPixels(pixels, width, height, 4);
        texture.SetPixels(pixels);
        texture.Apply();
        return texture;
    }

    private static Color[] BlurPixels(Color[] source, int width, int height, int radius)
    {
        Color[] horizontal = new Color[source.Length];
        Color[] blurred = new Color[source.Length];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color sum = Color.clear;
                int samples = 0;
                for (int offset = -radius; offset <= radius; offset++)
                {
                    int sampleX = Mathf.Clamp(x + offset, 0, width - 1);
                    sum += source[y * width + sampleX];
                    samples++;
                }
                horizontal[y * width + x] = sum / samples;
            }
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color sum = Color.clear;
                int samples = 0;
                for (int offset = -radius; offset <= radius; offset++)
                {
                    int sampleY = Mathf.Clamp(y + offset, 0, height - 1);
                    sum += horizontal[sampleY * width + x];
                    samples++;
                }
                blurred[y * width + x] = sum / samples;
            }
        }

        return blurred;
    }

    private void OnDestroy()
    {
        if (backgroundSprite != null) Destroy(backgroundSprite);
        DestroyTexture(backgroundTexture);
        DestroyTexture(lineTexture);
        DestroyTexture(hoverTexture);
        DestroyTexture(buttonTexture);
        DestroyTexture(modalTexture);
        DestroyTexture(overlayTexture);
        DestroyTexture(cctvPreviewTex);
        for (int i = 0; i < sampleClips.Length; i++)
        {
            if (sampleClips[i] != null) Destroy(sampleClips[i]);
        }
        if (ownsMenuFont && menuFont != null) Destroy(menuFont);
    }

    private static void DestroyTexture(Texture2D texture)
    {
        if (texture != null) Destroy(texture);
    }
}

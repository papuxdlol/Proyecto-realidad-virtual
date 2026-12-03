using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public enum TipoInteractivoCasa
{
    CajonDeslizable = 0,
    PuertaElectrodomesticoOGabinete = 1,
    TelevisorConGifOVideo = 2,
    RadioSonido = 3
}

[DefaultExecutionOrder(-85)]
[RequireComponent(typeof(XRSimpleInteractable))]
public class InteractivoMuebleYElectronicoVR : MonoBehaviour
{
    [Header("Configuración del Objeto Interactivo")]
    public TipoInteractivoCasa tipoInteractivo = TipoInteractivoCasa.CajonDeslizable;
    public string etiquetaHUD = "Cajón";
    public bool estaActivoOAbierto = false;

    [Header("Si es Cajón Deslizable")]
    public Vector3 direccionDeslizamientoMundial = Vector3.forward;
    public float distanciaAperturaCajon = 0.26f;
    public float velocidadCajon = 1.4f;
    public Transform piezaMovilCajon;
    public AudioClip clipCajonReal;

    [Header("Si es Puerta de Refrigerador / Microondas / Gabinete")]
    public float anguloAperturaPuerta = -85f;
    public float velocidadGiroPuerta = 180f;
    public Vector3 ejeGiroLocalOMundial = Vector3.up;
    public bool usarPivoteBorde = false;
    public AudioClip clipRefrigerador;
    public AudioClip clipMicroondas;
    public AudioClip clipLavadora;
    public AudioClip clipGabinete;
    public AudioClip clipEstaticaTV;

    [Header("Si es Televisor (Soporta GIF por Frames o VideoClip MP4)")]
    [Tooltip("Arrastra aquí los cuadros (sprites/texturas) de tu GIF si quieres mostrar un GIF personalizado")]
    public Texture2D[] framesGifPersonalizado;
    public float fpsGif = 8f;
    [Tooltip("O arrastra aquí un VideoClip (.mp4 / .webm) para reproducirlo en la pantalla de la TV")]
    public VideoClip videoClipPersonalizado;
    [Tooltip("Lista de canales MP4 cargados para cambiar al encender manualmente")]
    public VideoClip[] clipsCanalesTV;
    [Tooltip("Clip perturbador reservado para cuando la TV se enciende por anomalía eléctrica")]
    public VideoClip clipAnomaliaTV;

    private Vector3 posCerradaMundial;
    private Quaternion rotCerradaMundial;
    private Vector3 puntoBisagraMundial;
    private float progresoActual = 0f;
    private float ultimoTiempoInteraccion = -10f;
    private int ultimoFrameInteraccion = -1;

    private BoxCollider hitboxPositivo;
    private XRSimpleInteractable interactable;
    private AudioSource audioSource;
    private AudioSource audioEstaticaLoop;
    private AudioSource audioVideoTV;
    private Coroutine rutinaRecorteAudio;
    private Light luzInteriorOPantalla;

    // Pantalla TV (submesh Emissor nativo, sin quad flotante)
    private MeshRenderer rendererPantallaTV;
    private Material materialPantallaTV;
    private Material materialPantallaApagada;
    private Vector3 direccionFrenteTV = Vector3.forward;
    private int indiceSubmeshPantalla = 1;
    private RenderTexture rtVideoTV;
    private VideoPlayer videoPlayerTV;
    private int indiceCanalActual = -1;
    private int pasosCanalEnSesion = 0;
    private bool encendidaPorAnomalia = false;
    private bool esperandoFrameVideo = false;
    private float temporizadorGif = 0f;
    private int frameGifActual = 0;
    private bool audioTvPausadoPorMenu = false;

    public Collider HitboxInteractivo => hitboxPositivo;

    private static Texture2D[] framesGifProcedural;
    private static Material matCajonMaderaFrente;
    private static Material matCajonMaderaInterior;
    private static Material matCajonHerramientasFrente;
    private static Material matCajonHerramientasInterior;
    private static Material matManijaOscura;
    private static AudioClip clipCajon;
    private static AudioClip clipElectrodomestico;
    private static AudioClip clipBotonTV;
    private static AudioClip cacheFridge;
    private static AudioClip cacheMicro;
    private static AudioClip cacheWash;
    private static AudioClip cacheCabinet;
    private static AudioClip cacheTvStatic;
    private static readonly List<InteractivoMuebleYElectronicoVR> instanciasActivas = new List<InteractivoMuebleYElectronicoVR>();

    public static void NotificarCambioEnergiaGeneral(bool hayEnergia)
    {
        for (int i = instanciasActivas.Count - 1; i >= 0; i--)
        {
            InteractivoMuebleYElectronicoVR inst = instanciasActivas[i];
            if (inst == null)
            {
                instanciasActivas.RemoveAt(i);
                continue;
            }
            inst.AplicarEstadoEnergiaGeneral(hayEnergia);
        }
    }

    public void AplicarEstadoEnergiaGeneral(bool hayEnergia)
    {
        if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo)
        {
            if (!hayEnergia)
            {
                estaActivoOAbierto = false;
                ActualizarMaterialPantallaTV(false);
                if (luzInteriorOPantalla != null) luzInteriorOPantalla.enabled = false;
                if (videoPlayerTV != null && videoPlayerTV.isPlaying) videoPlayerTV.Pause();
                if (audioVideoTV != null && audioVideoTV.isPlaying) audioVideoTV.Stop();
                if (audioEstaticaLoop != null && audioEstaticaLoop.isPlaying) audioEstaticaLoop.Stop();
            }
        }
        else if (tipoInteractivo == TipoInteractivoCasa.RadioSonido)
        {
            if (!hayEnergia)
            {
                estaActivoOAbierto = false;
                if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
                if (audioEstaticaLoop != null && audioEstaticaLoop.isPlaying) audioEstaticaLoop.Stop();
            }
        }
        else if (tipoInteractivo == TipoInteractivoCasa.PuertaElectrodomesticoOGabinete)
        {
            if (luzInteriorOPantalla != null)
                luzInteriorOPantalla.enabled = estaActivoOAbierto && hayEnergia;
        }
    }

    public void ForzarEstadoPorAnomalia(bool abrirOEncender)
    {
        bool hayEnergia = InterruptorLuz.EnergiaGeneralCasaActiva;
        if (!hayEnergia && abrirOEncender && (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo || tipoInteractivo == TipoInteractivoCasa.RadioSonido))
            return;

        estaActivoOAbierto = abrirOEncender;

        if (tipoInteractivo == TipoInteractivoCasa.CajonDeslizable)
        {
            if (abrirOEncender && piezaMovilCajon != null && !piezaMovilCajon.gameObject.activeSelf)
                piezaMovilCajon.gameObject.SetActive(true);
            AudioClip c = clipCajonReal != null ? clipCajonReal : clipCajon;
            if (abrirOEncender && audioSource != null && c != null)
                audioSource.PlayOneShot(c, 0.70f);
        }
        else if (tipoInteractivo == TipoInteractivoCasa.PuertaElectrodomesticoOGabinete)
        {
            if (abrirOEncender)
                ReproducirSonidoPuertaElectrodomesticoOGabinete(true);
            if (luzInteriorOPantalla != null)
                luzInteriorOPantalla.enabled = estaActivoOAbierto && hayEnergia;
        }
        else if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo)
        {
            encendidaPorAnomalia = estaActivoOAbierto && hayEnergia;
            pasosCanalEnSesion = 0;
            bool encenderPantalla = encendidaPorAnomalia;
            ActualizarMaterialPantallaTV(encenderPantalla);
            if (luzInteriorOPantalla != null)
                luzInteriorOPantalla.enabled = encenderPantalla;

            VideoClip clipParaAnomalia = clipAnomaliaTV != null
                ? clipAnomaliaTV
                : (videoClipPersonalizado != null ? videoClipPersonalizado
                   : (clipsCanalesTV != null && clipsCanalesTV.Length > 0 ? clipsCanalesTV[0] : null));

            if (encenderPantalla)
            {
                IniciarCanalVideoTV(clipParaAnomalia, esAnomalia: true);
            }
            else
            {
                esperandoFrameVideo = false;
                if (videoPlayerTV != null) videoPlayerTV.Stop();
                if (audioVideoTV != null && audioVideoTV.isPlaying) audioVideoTV.Stop();
                if (audioEstaticaLoop != null && audioEstaticaLoop.isPlaying) audioEstaticaLoop.Stop();
            }
        }
        else if (tipoInteractivo == TipoInteractivoCasa.RadioSonido)
        {
            if (!estaActivoOAbierto)
            {
                if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
                if (audioEstaticaLoop != null && audioEstaticaLoop.isPlaying) audioEstaticaLoop.Stop();
            }
        }
    }

    public string ObtenerEtiquetaHUD()
    {
        bool hayLuz = InterruptorLuz.EnergiaGeneralCasaActiva;
        if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo)
        {
            if (!hayLuz) return $"{etiquetaHUD} (Sin energía)";
            if (!estaActivoOAbierto) return $"Encender {etiquetaHUD}";
            if (encendidaPorAnomalia || pasosCanalEnSesion >= 3) return $"Apagar {etiquetaHUD}";
            return $"Cambiar Canal ({etiquetaHUD})";
        }
        if (tipoInteractivo == TipoInteractivoCasa.RadioSonido)
        {
            if (!hayLuz) return "Radio (Sin energía)";
            return estaActivoOAbierto ? "Apagar Radio" : "Encender Radio";
        }
        return estaActivoOAbierto ? $"Cerrar {etiquetaHUD}" : $"Abrir {etiquetaHUD}";
    }

    public Vector3 ObtenerPosicionMundial()
    {
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo)
        {
            Vector3 c = mr != null ? mr.bounds.center : (hitboxPositivo != null ? hitboxPositivo.bounds.center : transform.position);
            return c + direccionFrenteTV * 0.08f;
        }
        if (hitboxPositivo != null) return hitboxPositivo.bounds.center;
        return mr != null ? mr.bounds.center : transform.position;
    }

    public Vector3 ObtenerPuntoMasCercano(Vector3 origen)
    {
        if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo)
        {
            MeshRenderer mrTV = GetComponent<MeshRenderer>();
            if (mrTV != null)
            {
                Bounds bt = mrTV.bounds;
                Vector3 cp = bt.ClosestPoint(origen);
                cp.y = Mathf.Clamp(cp.y, bt.center.y - 0.10f, bt.max.y - 0.08f);
                return cp + direccionFrenteTV * 0.08f;
            }
            return ObtenerPosicionMundial();
        }
        if (hitboxPositivo != null && hitboxPositivo.enabled)
            return hitboxPositivo.bounds.ClosestPoint(origen);
        MeshRenderer mr = GetComponent<MeshRenderer>();
        return mr != null ? mr.bounds.ClosestPoint(origen) : transform.position;
    }

    void Awake()
    {
        if (PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(transform))
        {
            Destroy(this);
            return;
        }

        AutoConfigurarSegunNombre();
        ConstruirHitboxPositivo();
        AsegurarAudio();
    }

    public void AutoConfigurarSegunNombre()
    {
        string n = gameObject.name.ToLowerInvariant();
        MeshRenderer mr = GetComponent<MeshRenderer>();
        Bounds b = mr != null ? mr.bounds : new Bounds(transform.position, Vector3.one * 0.4f);

        if (n.StartsWith("tv_0"))
        {
            tipoInteractivo = TipoInteractivoCasa.TelevisorConGifOVideo;
            etiquetaHUD = "Televisor";
            PrepararPantallaTelevisor(b);
            return;
        }

        if (n.StartsWith("radio_0"))
        {
            tipoInteractivo = TipoInteractivoCasa.RadioSonido;
            etiquetaHUD = "Radio";
            return;
        }

        if (n.StartsWith("washbasin_drawer"))
        {
            tipoInteractivo = TipoInteractivoCasa.CajonDeslizable;
            etiquetaHUD = "Cajón de Baño";
            piezaMovilCajon = transform;
            distanciaAperturaCajon = 0.25f;

            // Determinar hacia dónde abre según el lavabo padre
            string pName = transform.parent != null ? transform.parent.name.ToLowerInvariant() : "";
            if (pName == "washbasin_03")
                direccionDeslizamientoMundial = Vector3.left;  // En Lavandería mira hacia -X
            else if (pName == "washbasin_03.001")
                direccionDeslizamientoMundial = Vector3.right; // En Baño 1 Arriba mira hacia +X
            else
                direccionDeslizamientoMundial = Vector3.back;  // En Baño 2 Arriba (Washbasin_07) mira hacia -Z

            posCerradaMundial = piezaMovilCajon.position;
            rotCerradaMundial = piezaMovilCajon.rotation;
            return;
        }

        if (n.StartsWith("chest_drawers") || n.StartsWith("tool_cabinet"))
        {
            tipoInteractivo = TipoInteractivoCasa.CajonDeslizable;
            etiquetaHUD = n.StartsWith("tool_cabinet") ? "Cajón de Herramientas" : "Cajón de Cómoda";
            distanciaAperturaCajon = 0.26f;

            direccionDeslizamientoMundial = CalcularDireccionFrontalMueble(b);
            if (!Application.isPlaying)
            {
                Transform antiguoHijo = transform.Find("Cajon_Superior_Interactivo_VR");
                if (antiguoHijo != null) DestroyImmediate(antiguoHijo.gameObject);
                return;
            }
            piezaMovilCajon = CrearOActualizarCajonVisualEnComoda(b, n.StartsWith("tool_cabinet"), direccionDeslizamientoMundial);
            posCerradaMundial = piezaMovilCajon.position;
            rotCerradaMundial = piezaMovilCajon.rotation;
            if (piezaMovilCajon != null)
                piezaMovilCajon.gameObject.SetActive(estaActivoOAbierto);
            return;
        }

        // Puertas de electrodomésticos y gabinetes
        tipoInteractivo = TipoInteractivoCasa.PuertaElectrodomesticoOGabinete;
        posCerradaMundial = transform.position;
        rotCerradaMundial = transform.rotation;
        puntoBisagraMundial = new Vector3(transform.position.x, b.center.y, transform.position.z);

        if (n.StartsWith("refrigerator_door"))
        {
            etiquetaHUD = n.Contains("_01") ? "Congelador" : "Refrigerador";
            anguloAperturaPuerta = 88f; // Abre hacia afuera (hacia la cocina), nunca hacia adentro del refrigerador
            CrearLuzInteriorElectrodomestico(new Color(0.82f, 0.94f, 1f), 1.3f, 1.8f, new Vector3(-0.25f, 0f, 0.35f));
        }
        else if (n.StartsWith("microwave_door"))
        {
            etiquetaHUD = "Microondas";
            anguloAperturaPuerta = 82f; // Invertido a +82° para que abra hacia afuera (hacia el jugador) y nunca hacia adentro del microondas
            CrearLuzInteriorElectrodomestico(new Color(1f, 0.85f, 0.45f), 1.1f, 1.1f, new Vector3(-0.15f, 0f, 0.15f));
        }
        else if (n.StartsWith("washing_machine_d"))
        {
            etiquetaHUD = "Lavadora";
            if (n.Contains("_02"))
            {
                // Lavadora 2: tapa superior que se levanta hacia arriba sobre su bisagra trasera
                puntoBisagraMundial = new Vector3(b.max.x, b.center.y, b.center.z);
                ejeGiroLocalOMundial = Vector3.forward;
                anguloAperturaPuerta = -72f;
            }
            else
            {
                anguloAperturaPuerta = 85f;
            }
        }
        else if (n.StartsWith("shower_door"))
        {
            etiquetaHUD = "Puerta de Regadera";
            puntoBisagraMundial = new Vector3(b.center.x, b.center.y, b.max.z);
            anguloAperturaPuerta = 82f;
        }
        else if (n.StartsWith("bathroom_cabinet_door"))
        {
            etiquetaHUD = "Gabinete de Baño";
            // Bathroom_cabinet (abajo) y Bathroom_cabinet.001 (arriba) tienen escalas opuestas; abrir siempre hacia afuera de la pared
            bool esArriba = b.center.y > 3.15f;
            bool esPuerta01 = n.Contains("_01");
            anguloAperturaPuerta = (esArriba == esPuerta01) ? 85f : -85f;
        }
        else if (n.StartsWith("washbasin_door"))
        {
            etiquetaHUD = "Puerta de Lavabo";
            bool esArriba = b.center.y > 3.15f;
            bool esPuerta03 = n.Contains("03");
            anguloAperturaPuerta = (esArriba == esPuerta03) ? 85f : -85f;
        }
    }

    private Vector3 CalcularDireccionFrontalMueble(Bounds b)
    {
        // Las cómodas/TVs están pegadas a una pared; deslizar/apuntar alejándose de la pared más cercana (ignorando colliders de muebles)
        Vector3[] dirs = { Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
        Vector3 mejorDirHaciaCuarto = Vector3.forward;
        float menorDistPared = float.MaxValue;

        foreach (Vector3 d in dirs)
        {
            RaycastHit[] hits = Physics.RaycastAll(b.center, d, 1.4f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider c = hits[i].collider;
                if (c == null || c.isTrigger) continue;
                Transform ht = c.transform;
                if (ht == transform || ht.IsChildOf(transform)) continue;
                if (ht.name.StartsWith("Collider_Mueble") || ht.name.StartsWith("Collider_L_") ||
                    (ht.parent != null && ht.parent.name == "Contenedor_Colliders_Muebles_VR"))
                    continue;

                if (hits[i].distance < menorDistPared)
                {
                    menorDistPared = hits[i].distance;
                    mejorDirHaciaCuarto = -d;
                }
            }
        }

        return mejorDirHaciaCuarto;
    }

    private static void AsegurarMaterialesCajon()
    {
        if (matCajonMaderaFrente != null) return;
        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        matCajonMaderaFrente = new Material(sh) { name = "Mat_Cajon_Madera_Frente", color = new Color(0.43f, 0.28f, 0.17f, 1f) };
        matCajonMaderaFrente.SetColor("_BaseColor", new Color(0.43f, 0.28f, 0.17f, 1f));
        if (matCajonMaderaFrente.HasProperty("_Smoothness")) matCajonMaderaFrente.SetFloat("_Smoothness", 0.25f);

        matCajonMaderaInterior = new Material(sh) { name = "Mat_Cajon_Madera_Interior", color = new Color(0.54f, 0.39f, 0.26f, 1f) };
        matCajonMaderaInterior.SetColor("_BaseColor", new Color(0.54f, 0.39f, 0.26f, 1f));
        if (matCajonMaderaInterior.HasProperty("_Smoothness")) matCajonMaderaInterior.SetFloat("_Smoothness", 0.20f);

        matCajonHerramientasFrente = new Material(sh) { name = "Mat_Cajon_Metal_Frente", color = new Color(0.20f, 0.22f, 0.24f, 1f) };
        matCajonHerramientasFrente.SetColor("_BaseColor", new Color(0.20f, 0.22f, 0.24f, 1f));

        matCajonHerramientasInterior = new Material(sh) { name = "Mat_Cajon_Metal_Interior", color = new Color(0.14f, 0.15f, 0.17f, 1f) };
        matCajonHerramientasInterior.SetColor("_BaseColor", new Color(0.14f, 0.15f, 0.17f, 1f));

        matManijaOscura = new Material(sh) { name = "Mat_Cajon_Manija", color = new Color(0.12f, 0.12f, 0.14f, 1f) };
        matManijaOscura.SetColor("_BaseColor", new Color(0.12f, 0.12f, 0.14f, 1f));
    }

    private static GameObject CrearPiezaCajonSinCollider(Transform padre, string nombre, Vector3 localPos, Vector3 localScale, Material mat)
    {
        GameObject pieza = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pieza.name = nombre;
        Collider c = pieza.GetComponent<Collider>();
        if (c != null)
        {
            if (Application.isPlaying) Destroy(c);
            else DestroyImmediate(c);
        }
        pieza.transform.SetParent(padre, false);
        pieza.transform.localPosition = localPos;
        pieza.transform.localRotation = Quaternion.identity;
        pieza.transform.localScale = localScale;
        MeshRenderer mr = pieza.GetComponent<MeshRenderer>();
        if (mr != null && mat != null)
            mr.sharedMaterial = mat;
        return pieza;
    }

    private Transform CrearOActualizarCajonVisualEnComoda(Bounds b, bool esHerramientas, Vector3 dirApertura)
    {
        Transform antiguoHijo = transform.Find("Cajon_Superior_Interactivo_VR");
        if (antiguoHijo != null)
        {
            if (Application.isPlaying) Destroy(antiguoHijo.gameObject);
            else DestroyImmediate(antiguoHijo.gameObject);
        }

        GameObject contenedorRaiz = GameObject.Find("Contenedor_Cajones_Procedurales_VR");
        if (contenedorRaiz == null)
            contenedorRaiz = new GameObject("Contenedor_Cajones_Procedurales_VR");
        contenedorRaiz.transform.position = Vector3.zero;
        contenedorRaiz.transform.rotation = Quaternion.identity;
        contenedorRaiz.transform.localScale = Vector3.one;

        string nombreNodo = $"Cajon_{gameObject.name.Trim()}_{Mathf.RoundToInt(b.center.x * 100f)}_{Mathf.RoundToInt(b.center.y * 100f)}_{Mathf.RoundToInt(b.center.z * 100f)}";
        Transform existente = contenedorRaiz.transform.Find(nombreNodo);
        if (existente != null)
        {
            if (Application.isPlaying) Destroy(existente.gameObject);
            else DestroyImmediate(existente.gameObject);
        }

        AsegurarMaterialesCajon();
        Material matFrente = esHerramientas ? matCajonHerramientasFrente : matCajonMaderaFrente;
        Material matInt = esHerramientas ? matCajonHerramientasInterior : matCajonMaderaInterior;

        GameObject contenedor = new GameObject(nombreNodo);
        contenedor.transform.SetParent(contenedorRaiz.transform, false);

        Vector3 posCajon = new Vector3(
            b.center.x,
            b.min.y + b.size.y * 0.72f,
            b.center.z
        ) + dirApertura * 0.004f;

        contenedor.transform.position = posCajon;
        contenedor.transform.rotation = Quaternion.LookRotation(dirApertura, Vector3.up);
        contenedor.transform.localScale = Vector3.one;

        bool orientadoEnX = Mathf.Abs(dirApertura.x) > 0.5f;
        float ancho = (orientadoEnX ? b.size.z : b.size.x) * 0.80f;
        float prof = Mathf.Clamp((orientadoEnX ? b.size.x : b.size.z) * 0.74f, 0.24f, 0.44f);
        float alto = Mathf.Clamp(b.size.y * 0.19f, 0.12f, 0.18f);
        float grosor = 0.014f;

        // Caja hueca de 5 paneles abierta por arriba (jamás un bloque sólido deformado)
        CrearPiezaCajonSinCollider(contenedor.transform, "Fondo_Cajon",
            new Vector3(0f, -alto * 0.5f + grosor * 0.5f, 0f),
            new Vector3(ancho, grosor, prof), matInt);

        CrearPiezaCajonSinCollider(contenedor.transform, "Pared_Izq",
            new Vector3(-ancho * 0.5f + grosor * 0.5f, 0f, 0f),
            new Vector3(grosor, alto, prof), matInt);

        CrearPiezaCajonSinCollider(contenedor.transform, "Pared_Der",
            new Vector3(ancho * 0.5f - grosor * 0.5f, 0f, 0f),
            new Vector3(grosor, alto, prof), matInt);

        CrearPiezaCajonSinCollider(contenedor.transform, "Pared_Atras",
            new Vector3(0f, 0f, -prof * 0.5f + grosor * 0.5f),
            new Vector3(ancho - grosor * 2f, alto, grosor), matInt);

        CrearPiezaCajonSinCollider(contenedor.transform, "Frente_Cajon",
            new Vector3(0f, 0f, prof * 0.5f - grosor * 0.5f),
            new Vector3(ancho, alto + 0.012f, grosor), matFrente);

        CrearPiezaCajonSinCollider(contenedor.transform, "Manija_Cajon",
            new Vector3(0f, 0f, prof * 0.5f + 0.012f),
            new Vector3(Mathf.Min(0.14f, ancho * 0.24f), 0.022f, 0.026f), matManijaOscura);

        return contenedor.transform;
    }

    private void CrearLuzInteriorElectrodomestico(Color colorLuz, float intensidad, float rango, Vector3 offsetMundial)
    {
        Transform luzT = transform.Find("Luz_Interior_VR");
        GameObject luzObj;
        if (luzT == null)
        {
            luzObj = new GameObject("Luz_Interior_VR");
            luzObj.transform.SetParent(transform, true);
            luzInteriorOPantalla = luzObj.AddComponent<Light>();
        }
        else
        {
            luzObj = luzT.gameObject;
            luzInteriorOPantalla = luzT.GetComponent<Light>();
        }

        if (luzInteriorOPantalla != null)
        {
            MeshRenderer mr = GetComponent<MeshRenderer>();
            Vector3 c = mr != null ? mr.bounds.center : transform.position;
            luzObj.transform.position = c + offsetMundial;
            luzInteriorOPantalla.type = LightType.Point;
            luzInteriorOPantalla.color = colorLuz;
            luzInteriorOPantalla.intensity = intensidad;
            luzInteriorOPantalla.range = rango;
            luzInteriorOPantalla.shadows = LightShadows.None;
            luzInteriorOPantalla.enabled = false;
        }
    }

    private void PrepararPantallaTelevisor(Bounds b)
    {
        // Eliminar cualquier Quad flotante antiguo que salía lejos de la pantalla
        Transform antiguoQuad = transform.Find("Pantalla_Interactiva_TV");
        if (antiguoQuad != null)
        {
            if (Application.isPlaying) Destroy(antiguoQuad.gameObject);
            else DestroyImmediate(antiguoQuad.gameObject);
        }

        direccionFrenteTV = CalcularDireccionFrontalTV(b);
        if (!Application.isPlaying)
            return;

        rendererPantallaTV = GetComponent<MeshRenderer>();
        indiceSubmeshPantalla = 1;
        Material matRef = null;
        if (rendererPantallaTV != null && rendererPantallaTV.sharedMaterials != null)
        {
            Material[] mats = rendererPantallaTV.sharedMaterials;
            bool hallado = false;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] != null)
                {
                    if (matRef == null) matRef = mats[i];
                    string mn = mats[i].name.ToLowerInvariant();
                    if (mn.Contains("emissor") || mn.Contains("mat_pantalla_tv"))
                    {
                        indiceSubmeshPantalla = i;
                        hallado = true;
                        break;
                    }
                }
            }
            if (!hallado && mats.Length <= 1)
                indiceSubmeshPantalla = 0;
        }

        try
        {
            Shader shLitFallback = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            materialPantallaApagada = matRef != null ? new Material(matRef) : new Material(shLitFallback);
            materialPantallaApagada.name = "Mat_Pantalla_TV_Apagada";
            materialPantallaApagada.mainTexture = null;
            if (materialPantallaApagada.HasProperty("_BaseMap")) materialPantallaApagada.SetTexture("_BaseMap", null);
            if (materialPantallaApagada.HasProperty("_EmissionMap")) materialPantallaApagada.SetTexture("_EmissionMap", null);
            materialPantallaApagada.color = new Color(0.03f, 0.035f, 0.045f, 1f);
            if (materialPantallaApagada.HasProperty("_BaseColor"))
                materialPantallaApagada.SetColor("_BaseColor", new Color(0.03f, 0.035f, 0.045f, 1f));
            if (materialPantallaApagada.HasProperty("_EmissionColor"))
                materialPantallaApagada.SetColor("_EmissionColor", Color.black);
            materialPantallaApagada.DisableKeyword("_EMISSION");
            if (materialPantallaApagada.HasProperty("_Smoothness"))
                materialPantallaApagada.SetFloat("_Smoothness", 0.15f);

            // Clonar el material URP serializado del televisor evita que el shader se pierda en builds Android Quest 2
            materialPantallaTV = matRef != null ? new Material(matRef) : new Material(shLitFallback);
            materialPantallaTV.name = "Mat_Pantalla_TV_GifVideo";
            materialPantallaTV.color = Color.white;
            if (materialPantallaTV.HasProperty("_BaseColor"))
                materialPantallaTV.SetColor("_BaseColor", Color.white);
            if (materialPantallaTV.HasProperty("_Smoothness"))
                materialPantallaTV.SetFloat("_Smoothness", 0.10f);
            if (materialPantallaTV.HasProperty("_Metallic"))
                materialPantallaTV.SetFloat("_Metallic", 0f);
            materialPantallaTV.EnableKeyword("_EMISSION");
            materialPantallaTV.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            if (materialPantallaTV.HasProperty("_EmissionColor"))
                materialPantallaTV.SetColor("_EmissionColor", Color.white);

            AsegurarFramesGifProcedurales();
            Texture2D texInicial = (framesGifPersonalizado != null && framesGifPersonalizado.Length > 0 && framesGifPersonalizado[0] != null)
                ? framesGifPersonalizado[0]
                : framesGifProcedural[0];

            AsignarTexturaPantallaTV(texInicial);
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[TV] No se pudo inicializar el material de pantalla ({gameObject.name}): {ex.Message}");
        }

        direccionFrenteTV = CalcularDireccionFrontalTV(b);
        CrearLuzInteriorElectrodomestico(new Color(0.55f, 0.78f, 1f), 0.18f, 1.75f, direccionFrenteTV * 0.36f);

#if UNITY_EDITOR
        if ((clipsCanalesTV == null || clipsCanalesTV.Length == 0) && System.IO.Directory.Exists("Assets/Model/media"))
        {
            string[] rutasMp4 = System.IO.Directory.GetFiles("Assets/Model/media", "*.mp4", System.IO.SearchOption.TopDirectoryOnly);
            System.Array.Sort(rutasMp4, System.StringComparer.OrdinalIgnoreCase);
            List<VideoClip> listaAuto = new List<VideoClip>();
            foreach (string rutaRaw in rutasMp4)
            {
                string rutaAsset = rutaRaw.Replace('\\', '/');
                string nLow = System.IO.Path.GetFileNameWithoutExtension(rutaAsset).ToLowerInvariant();
                if (nLow.Contains("jew or goy")) continue;
                VideoClip vc = UnityEditor.AssetDatabase.LoadAssetAtPath<VideoClip>(rutaAsset);
                if (vc == null) continue;
                if ((nLow.Contains("jupiter") || nLow.Contains("static") || nLow.Contains("estatica")) && clipAnomaliaTV == null)
                    clipAnomaliaTV = vc;
                listaAuto.Add(vc);
            }
            if (listaAuto.Count > 0)
            {
                clipsCanalesTV = listaAuto.ToArray();
                if (clipAnomaliaTV == null) clipAnomaliaTV = listaAuto[listaAuto.Count - 1];
            }
        }
#endif

        bool tieneVideoClips = videoClipPersonalizado != null ||
                               clipAnomaliaTV != null ||
                               (clipsCanalesTV != null && clipsCanalesTV.Length > 0);
        if (tieneVideoClips)
            AsegurarReproductorVideoTV();

        ActualizarMaterialPantallaTV(estaActivoOAbierto && InterruptorLuz.EnergiaGeneralCasaActiva);
    }

    private void AsignarTexturaPantallaTV(Texture tex)
    {
        if (materialPantallaTV == null || tex == null) return;
        // El submesh Emissor de TV_03/TV_04 ocupa v = [0.214 .. 0.786]; reescalar V para encuadrar el 100% del video
        Vector2 esc = new Vector2(1f, 1.748f);
        Vector2 off = new Vector2(0f, -0.374f);
        materialPantallaTV.mainTexture = tex;
        materialPantallaTV.mainTextureScale = esc;
        materialPantallaTV.mainTextureOffset = off;
        if (materialPantallaTV.HasProperty("_BaseMap"))
        {
            materialPantallaTV.SetTexture("_BaseMap", tex);
            materialPantallaTV.SetTextureScale("_BaseMap", esc);
            materialPantallaTV.SetTextureOffset("_BaseMap", off);
        }
        if (materialPantallaTV.HasProperty("_EmissionMap"))
        {
            materialPantallaTV.SetTexture("_EmissionMap", tex);
            materialPantallaTV.SetTextureScale("_EmissionMap", esc);
            materialPantallaTV.SetTextureOffset("_EmissionMap", off);
        }
    }

    private void AsegurarReproductorVideoTV()
    {
        if (rtVideoTV == null)
        {
            rtVideoTV = new RenderTexture(512, 288, 0, RenderTextureFormat.ARGB32)
            {
                name = "RT_TV_" + gameObject.name
            };
            rtVideoTV.Create();
        }

        if (audioVideoTV == null)
        {
            Transform oldVidAud = transform.Find("Emisor_Audio_Video_TV");
            GameObject objVidAud = oldVidAud != null ? oldVidAud.gameObject : new GameObject("Emisor_Audio_Video_TV");
            objVidAud.transform.SetParent(transform, false);
            audioVideoTV = objVidAud.GetComponent<AudioSource>();
            if (audioVideoTV == null)
                audioVideoTV = objVidAud.AddComponent<AudioSource>();
            audioVideoTV.playOnAwake = false;
            audioVideoTV.spatialBlend = 1f;
            audioVideoTV.rolloffMode = AudioRolloffMode.Linear;
            audioVideoTV.minDistance = 0.45f;
            audioVideoTV.maxDistance = 4.6f;
            audioVideoTV.volume = 0.34f;
        }

        if (videoPlayerTV == null)
        {
            videoPlayerTV = GetComponent<VideoPlayer>();
            if (videoPlayerTV == null)
                videoPlayerTV = gameObject.AddComponent<VideoPlayer>();
        }

        videoPlayerTV.playOnAwake = false;
        videoPlayerTV.isLooping = true;
        videoPlayerTV.waitForFirstFrame = false;
        videoPlayerTV.skipOnDrop = true;
        videoPlayerTV.renderMode = VideoRenderMode.RenderTexture;
        videoPlayerTV.targetTexture = rtVideoTV;
        videoPlayerTV.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayerTV.EnableAudioTrack(0, true);
        videoPlayerTV.SetTargetAudioSource(0, audioVideoTV);
        videoPlayerTV.prepareCompleted -= AlPrepararVideoTV;
        videoPlayerTV.prepareCompleted += AlPrepararVideoTV;
        videoPlayerTV.errorReceived -= AlErrorVideoTV;
        videoPlayerTV.errorReceived += AlErrorVideoTV;

        if (videoPlayerTV.clip == null)
        {
            VideoClip clipInicial = (clipsCanalesTV != null && clipsCanalesTV.Length > 0 && clipsCanalesTV[0] != null)
                ? clipsCanalesTV[0]
                : (videoClipPersonalizado != null ? videoClipPersonalizado : clipAnomaliaTV);
            if (clipInicial != null)
                videoPlayerTV.clip = clipInicial;
        }
    }

    private void AlPrepararVideoTV(VideoPlayer vp)
    {
        if (vp == null) return;
        if (!estaActivoOAbierto || !InterruptorLuz.EnergiaGeneralCasaActiva)
        {
            esperandoFrameVideo = false;
            vp.Stop();
            return;
        }
        esperandoFrameVideo = false;
        AsignarTexturaPantallaTV(rtVideoTV);
        if (audioEstaticaLoop != null && audioEstaticaLoop.isPlaying)
            audioEstaticaLoop.Stop();
        vp.Play();
    }

    private void AlErrorVideoTV(VideoPlayer vp, string mensaje)
    {
        Debug.LogWarning($"[TV] Error al decodificar video ({gameObject.name}): {mensaje}");
        esperandoFrameVideo = false;
        if (estaActivoOAbierto && InterruptorLuz.EnergiaGeneralCasaActiva && audioEstaticaLoop != null && clipEstaticaTV != null)
        {
            audioEstaticaLoop.clip = clipEstaticaTV;
            audioEstaticaLoop.volume = 0.22f;
            audioEstaticaLoop.Play();
        }
    }

    private void IniciarCanalVideoTV(VideoClip clipElegido, bool esAnomalia)
    {
        AsegurarFramesGifProcedurales();
        Texture2D texSnow = framesGifProcedural[frameGifActual % framesGifProcedural.Length];
        AsignarTexturaPantallaTV(texSnow);

        if (audioVideoTV != null && audioVideoTV.isPlaying)
            audioVideoTV.Stop();

        if (clipElegido != null)
        {
            AsegurarReproductorVideoTV();
            if (videoPlayerTV != null)
            {
                esperandoFrameVideo = true;
                videoPlayerTV.Stop();
                videoPlayerTV.clip = clipElegido;
                videoPlayerTV.Prepare();
            }
            if (audioEstaticaLoop != null && clipEstaticaTV != null)
            {
                audioEstaticaLoop.clip = clipEstaticaTV;
                audioEstaticaLoop.volume = esAnomalia ? 0.14f : 0.16f;
                audioEstaticaLoop.Play();
            }
        }
        else
        {
            esperandoFrameVideo = false;
            if (videoPlayerTV != null)
                videoPlayerTV.Stop();
            if (audioEstaticaLoop != null && clipEstaticaTV != null)
            {
                audioEstaticaLoop.clip = clipEstaticaTV;
                audioEstaticaLoop.volume = 0.24f;
                audioEstaticaLoop.Play();
            }
        }
    }

    private void ActualizarMaterialPantallaTV(bool encendida)
    {
        if (rendererPantallaTV == null)
            rendererPantallaTV = GetComponent<MeshRenderer>();
        if (rendererPantallaTV == null) return;

        Material[] mats = rendererPantallaTV.sharedMaterials;
        if (mats == null || mats.Length == 0) return;

        int idx = Mathf.Clamp(indiceSubmeshPantalla, 0, mats.Length - 1);
        Material matObjetivo = encendida ? materialPantallaTV : materialPantallaApagada;
        if (matObjetivo != null && mats[idx] != matObjetivo)
        {
            mats[idx] = matObjetivo;
            rendererPantallaTV.sharedMaterials = mats;
        }
    }

    private void OnDestroy()
    {
        if (rtVideoTV != null)
        {
            rtVideoTV.Release();
            Destroy(rtVideoTV);
            rtVideoTV = null;
        }
        if (tipoInteractivo == TipoInteractivoCasa.CajonDeslizable &&
            piezaMovilCajon != null &&
            piezaMovilCajon.parent != null &&
            piezaMovilCajon.parent.name == "Contenedor_Cajones_Procedurales_VR")
        {
            Destroy(piezaMovilCajon.gameObject);
        }
    }

    private Vector3 CalcularDireccionFrontalTV(Bounds b)
    {
        Vector3 ejeDelgado = (b.size.x <= b.size.z) ? Vector3.right : Vector3.forward;
        string cuarto = ObjetoAnomalia.NormalizarCuartoPorPosicion(b.center, "", gameObject.name);
        Vector3 haciaCentro = ObjetoAnomalia.ObtenerCentroDeHabitacion(cuarto) - b.center;
        haciaCentro.y = 0f;
        if (haciaCentro.sqrMagnitude > 0.001f)
            return Vector3.Dot(haciaCentro, ejeDelgado) >= 0f ? ejeDelgado : -ejeDelgado;
        return CalcularDireccionFrontalMueble(b);
    }

    public void ConstruirHitboxPositivo()
    {
        BoxCollider bcDirecto = GetComponent<BoxCollider>();
        if (bcDirecto != null)
            bcDirecto.enabled = false;

        Transform hijoAntiguo = transform.Find("Hitbox_VR_Positivo");
        if (hijoAntiguo != null)
        {
            if (Application.isPlaying) Destroy(hijoAntiguo.gameObject);
            else DestroyImmediate(hijoAntiguo.gameObject);
        }

        MeshRenderer mr = GetComponent<MeshRenderer>();
        Bounds b = mr != null ? mr.bounds : new Bounds(transform.position, Vector3.one * 0.35f);

        GameObject contenedor = GameObject.Find("Contenedor_Hitboxes_Interactivos_VR");
        if (contenedor == null)
            contenedor = new GameObject("Contenedor_Hitboxes_Interactivos_VR");
        contenedor.transform.position = Vector3.zero;
        contenedor.transform.rotation = Quaternion.identity;
        contenedor.transform.localScale = Vector3.one;

        string nombreHitbox = $"Hitbox_Interactivo_{gameObject.name.Trim()}_{Mathf.RoundToInt(b.center.x * 100f)}_{Mathf.RoundToInt(b.center.y * 100f)}_{Mathf.RoundToInt(b.center.z * 100f)}";
        Transform hitboxT = contenedor.transform.Find(nombreHitbox);
        if (hitboxT == null)
        {
            GameObject objHitbox = new GameObject(nombreHitbox);
            objHitbox.layer = 0;
            hitboxT = objHitbox.transform;
            hitboxT.SetParent(contenedor.transform, false);
        }

        bool esElectronicoFijo = (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo ||
                                  tipoInteractivo == TipoInteractivoCasa.RadioSonido);

        Vector3 centroHitbox = b.center;
        if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo)
            centroHitbox += direccionFrenteTV * 0.05f;

        hitboxT.position = centroHitbox;
        hitboxT.rotation = Quaternion.identity;
        hitboxT.localScale = Vector3.one;

        hitboxPositivo = hitboxT.GetComponent<BoxCollider>();
        if (hitboxPositivo == null)
            hitboxPositivo = hitboxT.gameObject.AddComponent<BoxCollider>();

        // TVs y Radio usan collider sólido (no trigger) para que el rayo XR se ponga azul garantizado
        hitboxPositivo.isTrigger = !esElectronicoFijo;
        hitboxPositivo.center = Vector3.zero;
        float minDim = esElectronicoFijo ? 0.28f : 0.24f;
        hitboxPositivo.size = new Vector3(
            Mathf.Max(b.size.x, minDim),
            Mathf.Max(b.size.y, minDim),
            Mathf.Max(b.size.z, minDim)
        );
        hitboxPositivo.enabled = true;

        interactable = GetComponent<XRSimpleInteractable>();
        if (interactable == null)
            interactable = gameObject.AddComponent<XRSimpleInteractable>();

        interactable.colliders.Clear();
        interactable.colliders.Add(hitboxPositivo);
        interactable.activated.RemoveListener(OnActivate);
        interactable.activated.AddListener(OnActivate);
        interactable.selectEntered.RemoveListener(OnSelectEntered);
        interactable.selectEntered.AddListener(OnSelectEntered);

        RegistrarInteractableEnManager();
    }

    private void RegistrarInteractableEnManager()
    {
        if (!Application.isPlaying || interactable == null || !interactable.isActiveAndEnabled) return;
        XRInteractionManager mgr = interactable.interactionManager != null
            ? interactable.interactionManager
            : FindAnyObjectByType<XRInteractionManager>();
        if (mgr != null)
        {
            mgr.UnregisterInteractable(interactable as IXRInteractable);
            mgr.RegisterInteractable(interactable as IXRInteractable);
        }
    }

    private void AsegurarAudio()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 0.6f;
        audioSource.maxDistance = 8f;

#if UNITY_EDITOR
        if (cacheFridge == null)
            cacheFridge = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Model/sonido/freesound_community-fridge-hum-and-door-68902.mp3");
        if (cacheMicro == null)
            cacheMicro = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Model/sonido/freesound_community-microwave-door-open-90798.mp3");
        if (cacheWash == null)
            cacheWash = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Model/sonido/freesound_community-door-washing-machine-94161.mp3");
        if (cacheCabinet == null)
            cacheCabinet = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Model/sonido/freesound_community-opening-closing-cabinet-door-101970.mp3");
        if (cacheTvStatic == null)
            cacheTvStatic = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Model/sonido/yourugor-tv-static-noise-291374.mp3");
#endif
        if (clipRefrigerador == null) clipRefrigerador = cacheFridge;
        if (clipMicroondas == null) clipMicroondas = cacheMicro;
        if (clipLavadora == null) clipLavadora = cacheWash;
        if (clipGabinete == null) clipGabinete = cacheCabinet;
        if (clipEstaticaTV == null) clipEstaticaTV = cacheTvStatic;

        if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo || tipoInteractivo == TipoInteractivoCasa.RadioSonido)
        {
            if (audioEstaticaLoop == null)
            {
                GameObject objEst = new GameObject("Emisor_Estatica_TV_VR");
                objEst.transform.SetParent(transform, false);
                audioEstaticaLoop = objEst.AddComponent<AudioSource>();
                audioEstaticaLoop.playOnAwake = false;
                audioEstaticaLoop.spatialBlend = 1f;
                audioEstaticaLoop.rolloffMode = AudioRolloffMode.Linear;
                audioEstaticaLoop.minDistance = 0.6f;
                audioEstaticaLoop.maxDistance = 6.5f;
                audioEstaticaLoop.loop = true;
                audioEstaticaLoop.volume = 0.22f;
            }
            if (clipEstaticaTV != null)
                audioEstaticaLoop.clip = clipEstaticaTV;
        }

        if (clipCajon == null)
        {
#if UNITY_EDITOR
            clipCajon = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Model/sonido/23newsound/freesound_community-drawer-41055.mp3");
#endif
            if (clipCajon == null && clipCajonReal != null)
                clipCajon = clipCajonReal;
            if (clipCajon == null)
                clipCajon = CrearSonidoProcedural("DrawerSlide", 130f, 95f, 0.18f, 0.35f);
        }
        if (clipElectrodomestico == null)
            clipElectrodomestico = CrearSonidoProcedural("ApplianceLatch", 320f, 180f, 0.12f, 0.4f);
        if (clipBotonTV == null)
            clipBotonTV = CrearSonidoProcedural("TVSwitch", 640f, 880f, 0.08f, 0.35f);
    }

    void Start()
    {
        if (hitboxPositivo != null && interactable != null)
            RegistrarInteractableEnManager();
    }

    void OnEnable()
    {
        if (!instanciasActivas.Contains(this))
            instanciasActivas.Add(this);

        if (interactable == null)
            interactable = GetComponent<XRSimpleInteractable>();
        if (interactable != null)
        {
            interactable.activated.RemoveListener(OnActivate);
            interactable.activated.AddListener(OnActivate);
            interactable.selectEntered.RemoveListener(OnSelectEntered);
            interactable.selectEntered.AddListener(OnSelectEntered);
        }
    }

    void OnDisable()
    {
        instanciasActivas.Remove(this);

        if (interactable != null)
        {
            interactable.activated.RemoveListener(OnActivate);
            interactable.selectEntered.RemoveListener(OnSelectEntered);
        }
    }

    private void OnActivate(ActivateEventArgs args) => ProcesarEventoXR(args.interactorObject);
    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (interactable != null && interactable.interactionManager != null && args.interactorObject is IXRSelectInteractor selInteractor)
            interactable.interactionManager.SelectExit(selInteractor, interactable);
        ProcesarEventoXR(args.interactorObject);
    }

    private void ProcesarEventoXR(IXRInteractor interactor)
    {
        float rangoMax = (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo ||
                          tipoInteractivo == TipoInteractivoCasa.RadioSonido) ? 2.65f : 2.15f;
        if (!InteractorUniversalVR.EstaDentroDeRangoYLineaDeVision(ObtenerPosicionMundial(), rangoMax, transform))
            return;
        if (interactor is XRBaseInputInteractor inputInteractor)
            inputInteractor.SendHapticImpulse(0.45f, 0.10f);
        AlternarEstado();
    }

    public void AlternarEstado()
    {
        float cooldownActual = (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo ||
                                tipoInteractivo == TipoInteractivoCasa.RadioSonido) ? 0.20f : 0.38f;
        if (ultimoFrameInteraccion == Time.frameCount) return;
        if (Time.unscaledTime - ultimoTiempoInteraccion < cooldownActual) return;
        ultimoFrameInteraccion = Time.frameCount;
        ultimoTiempoInteraccion = Time.unscaledTime;

        bool hayEnergia = InterruptorLuz.EnergiaGeneralCasaActiva;

        // Si es TV o Radio y NO hay energía en la casa, no puede encender (solo suena clic apagado)
        if (!hayEnergia && (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo || tipoInteractivo == TipoInteractivoCasa.RadioSonido))
        {
            estaActivoOAbierto = false;
            encendidaPorAnomalia = false;
            pasosCanalEnSesion = 0;
            if (audioSource != null && clipBotonTV != null)
            {
                audioSource.pitch = 0.65f;
                audioSource.PlayOneShot(clipBotonTV, 0.55f);
                audioSource.pitch = 1f;
            }
            AplicarEstadoEnergiaGeneral(false);
            return;
        }

        if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo)
        {
            if (audioSource != null && clipBotonTV != null)
                audioSource.PlayOneShot(clipBotonTV);

            bool quiereEncenderOCambiar = false;
            if (!estaActivoOAbierto)
            {
                estaActivoOAbierto = true;
                encendidaPorAnomalia = false;
                pasosCanalEnSesion = 1;
                quiereEncenderOCambiar = true;
            }
            else if (encendidaPorAnomalia || pasosCanalEnSesion >= 3 || (clipsCanalesTV == null || clipsCanalesTV.Length == 0))
            {
                estaActivoOAbierto = false;
                encendidaPorAnomalia = false;
                pasosCanalEnSesion = 0;
            }
            else
            {
                pasosCanalEnSesion++;
                quiereEncenderOCambiar = true;
            }

            ActualizarMaterialPantallaTV(estaActivoOAbierto);
            if (luzInteriorOPantalla != null)
                luzInteriorOPantalla.enabled = estaActivoOAbierto;

            if (quiereEncenderOCambiar)
            {
                VideoClip clipElegido = null;
                if (clipsCanalesTV != null && clipsCanalesTV.Length > 0)
                {
                    int intentos = clipsCanalesTV.Length;
                    while (intentos-- > 0)
                    {
                        if (indiceCanalActual < 0)
                            indiceCanalActual = Random.Range(0, clipsCanalesTV.Length);
                        else
                            indiceCanalActual = (indiceCanalActual + 1) % clipsCanalesTV.Length;

                        if (clipsCanalesTV[indiceCanalActual] != null)
                        {
                            clipElegido = clipsCanalesTV[indiceCanalActual];
                            break;
                        }
                    }
                }
                else
                {
                    clipElegido = videoClipPersonalizado;
                }

                IniciarCanalVideoTV(clipElegido, esAnomalia: false);
            }
            else
            {
                esperandoFrameVideo = false;
                if (videoPlayerTV != null) videoPlayerTV.Stop();
                if (audioVideoTV != null && audioVideoTV.isPlaying) audioVideoTV.Stop();
                if (audioEstaticaLoop != null && audioEstaticaLoop.isPlaying)
                {
                    if (gameObject.activeInHierarchy) StartCoroutine(RutinaDesvanecerAudio(audioEstaticaLoop, 0.14f));
                    else audioEstaticaLoop.Stop();
                }
            }
            return;
        }

        estaActivoOAbierto = !estaActivoOAbierto;

        if (tipoInteractivo == TipoInteractivoCasa.CajonDeslizable)
        {
            if (estaActivoOAbierto && piezaMovilCajon != null && !piezaMovilCajon.gameObject.activeSelf)
                piezaMovilCajon.gameObject.SetActive(true);
            AudioClip c = clipCajonReal != null ? clipCajonReal : clipCajon;
            if (audioSource != null && c != null)
                audioSource.PlayOneShot(c, 0.75f);
        }
        else if (tipoInteractivo == TipoInteractivoCasa.PuertaElectrodomesticoOGabinete)
        {
            ReproducirSonidoPuertaElectrodomesticoOGabinete(estaActivoOAbierto);
            if (luzInteriorOPantalla != null)
                luzInteriorOPantalla.enabled = estaActivoOAbierto && hayEnergia;
        }
        else if (tipoInteractivo == TipoInteractivoCasa.RadioSonido)
        {
            if (audioSource != null && clipBotonTV != null)
                audioSource.PlayOneShot(clipBotonTV);
            if (audioEstaticaLoop != null && clipEstaticaTV != null)
            {
                audioEstaticaLoop.clip = clipEstaticaTV;
                if (estaActivoOAbierto)
                {
                    audioEstaticaLoop.volume = 0.26f;
                    audioEstaticaLoop.Play();
                }
                else if (gameObject.activeInHierarchy)
                {
                    StartCoroutine(RutinaDesvanecerAudio(audioEstaticaLoop, 0.14f));
                }
                else
                {
                    audioEstaticaLoop.Stop();
                }
            }
        }
    }

    private void ReproducirSonidoPuertaElectrodomesticoOGabinete(bool abriendo)
    {
        if (audioSource == null) return;
        string n = gameObject.name.ToLowerInvariant();

        if (n.StartsWith("refrigerator_door") && clipRefrigerador != null)
        {
            // En fridge-hum-and-door: 0.08s = abrir sello del refri; 44.92s = golpe real al cerrar la puerta con cola acústica completa
            ReproducirSegmentoExacto(clipRefrigerador, abriendo ? 0.08f : 44.92f, abriendo ? 1.25f : 1.65f, 0.82f);
            return;
        }
        if (n.StartsWith("microwave_door") && clipMicroondas != null)
        {
            // En microwave-door-open: 0.24s = abrir puerta; 3.40s = clic real al cerrar con decaimiento natural
            ReproducirSegmentoExacto(clipMicroondas, abriendo ? 0.24f : 3.40f, abriendo ? 1.08f : 1.02f, 0.80f);
            return;
        }
        if (n.StartsWith("washing_machine_d") && clipLavadora != null)
        {
            // En door-washing-machine: el pestillo empieza en 0.70s + resonancia natural sin cortar en seco
            ReproducirSegmentoExacto(clipLavadora, 0.70f, 1.32f, 0.82f);
            return;
        }
        if (clipGabinete != null)
        {
            // En opening-closing-cabinet-door: 2.22s = abrir gabinete; 6.90s = cerrar gabinete con cola suave
            ReproducirSegmentoExacto(clipGabinete, abriendo ? 2.22f : 6.90f, abriendo ? 1.04f : 0.96f, 0.80f);
            return;
        }

        if (clipElectrodomestico != null)
            audioSource.PlayOneShot(clipElectrodomestico, 0.75f);
    }

    private void ReproducirSegmentoExacto(AudioClip clip, float inicioSeg, float duracionSeg, float volumen)
    {
        if (audioSource == null || clip == null) return;
        if (rutinaRecorteAudio != null)
        {
            StopCoroutine(rutinaRecorteAudio);
            rutinaRecorteAudio = null;
        }

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = false;
        audioSource.pitch = Random.Range(0.96f, 1.04f);
        audioSource.volume = volumen;
        audioSource.time = Mathf.Clamp(inicioSeg, 0f, Mathf.Max(0f, clip.length - 0.05f));
        audioSource.Play();

        if (gameObject.activeInHierarchy)
            rutinaRecorteAudio = StartCoroutine(RutinaDetenerSegmentoAudio(duracionSeg, volumen));
    }

    private IEnumerator RutinaDetenerSegmentoAudio(float duracion, float volInicial)
    {
        float fadeSeg = Mathf.Min(0.30f, duracion * 0.35f);
        float esperaPlena = Mathf.Max(0.05f, duracion - fadeSeg);
        yield return new WaitForSeconds(esperaPlena);

        float t = 0f;
        while (t < fadeSeg && audioSource != null && audioSource.isPlaying)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / fadeSeg);
            audioSource.volume = volInicial * (0.5f * (1f + Mathf.Cos(p * Mathf.PI)));
            yield return null;
        }

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
        if (audioSource != null)
            audioSource.volume = volInicial;
        rutinaRecorteAudio = null;
    }

    private static IEnumerator RutinaDesvanecerAudio(AudioSource src, float duracion)
    {
        if (src == null || !src.isPlaying) yield break;
        float v0 = src.volume;
        float t = 0f;
        while (t < duracion && src != null && src.isPlaying)
        {
            t += Time.deltaTime;
            src.volume = Mathf.Lerp(v0, 0f, t / duracion);
            yield return null;
        }
        if (src != null)
        {
            src.Stop();
            src.volume = v0;
        }
    }

    void Update()
    {
        if (tipoInteractivo == TipoInteractivoCasa.CajonDeslizable)
        {
            if (piezaMovilCajon == null) return;
            float objetivo = estaActivoOAbierto ? 1f : 0f;
            if (Mathf.Abs(progresoActual - objetivo) > 0.002f)
            {
                if (piezaMovilCajon != transform && !piezaMovilCajon.gameObject.activeSelf)
                    piezaMovilCajon.gameObject.SetActive(true);
                progresoActual = Mathf.Lerp(progresoActual, objetivo, 1f - Mathf.Exp(-10.5f * Time.deltaTime));
                if (Mathf.Abs(progresoActual - objetivo) <= 0.004f) progresoActual = objetivo;
                piezaMovilCajon.position = posCerradaMundial + direccionDeslizamientoMundial * (progresoActual * distanciaAperturaCajon);
            }
            if (piezaMovilCajon != transform)
            {
                bool debeVerse = estaActivoOAbierto || progresoActual > 0.005f;
                if (piezaMovilCajon.gameObject.activeSelf != debeVerse)
                    piezaMovilCajon.gameObject.SetActive(debeVerse);
            }
        }
        else if (tipoInteractivo == TipoInteractivoCasa.PuertaElectrodomesticoOGabinete)
        {
            float objetivo = estaActivoOAbierto ? anguloAperturaPuerta : 0f;
            if (Mathf.Abs(progresoActual - objetivo) > 0.05f)
            {
                progresoActual = Mathf.Lerp(progresoActual, objetivo, 1f - Mathf.Exp(-9.5f * Time.deltaTime));
                if (Mathf.Abs(progresoActual - objetivo) <= 0.15f) progresoActual = objetivo;
                Vector3 eje = ejeGiroLocalOMundial.sqrMagnitude > 0.01f ? ejeGiroLocalOMundial : Vector3.up;
                Quaternion rotGiro = Quaternion.AngleAxis(progresoActual, eje);
                Vector3 offset = posCerradaMundial - puntoBisagraMundial;
                transform.position = puntoBisagraMundial + (rotGiro * offset);
                transform.rotation = rotGiro * rotCerradaMundial;
            }
        }
        else if (tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo)
        {
            bool pausadoPorSistema = VRPauseMenu.IsMenuOpen || FinalTurnoVR.EstaEnSecuenciaFinal;
            if (pausadoPorSistema)
            {
                if (videoPlayerTV != null && videoPlayerTV.isPlaying)
                {
                    videoPlayerTV.Pause();
                    audioTvPausadoPorMenu = true;
                }
                if (audioEstaticaLoop != null && audioEstaticaLoop.isPlaying)
                    audioEstaticaLoop.Pause();
                return;
            }

            if (audioTvPausadoPorMenu)
            {
                audioTvPausadoPorMenu = false;
                if (estaActivoOAbierto && InterruptorLuz.EnergiaGeneralCasaActiva && videoPlayerTV != null && videoPlayerTV.clip != null)
                    videoPlayerTV.Play();
            }

            if (audioVideoTV != null && Camera.main != null)
            {
                bool mismoPiso = (Camera.main.transform.position.y >= 3.15f) == (transform.position.y >= 3.15f);
                audioVideoTV.volume = mismoPiso ? 0.34f : 0.03f;
            }

            if (!estaActivoOAbierto) return;

            if (esperandoFrameVideo && videoPlayerTV != null && videoPlayerTV.isPrepared)
            {
                AlPrepararVideoTV(videoPlayerTV);
                return;
            }

            if (!esperandoFrameVideo && videoPlayerTV != null && videoPlayerTV.clip != null && videoPlayerTV.isPlaying)
            {
                if (materialPantallaTV != null && rtVideoTV != null && materialPantallaTV.mainTexture != rtVideoTV)
                    AsignarTexturaPantallaTV(rtVideoTV);
                return;
            }

            Texture2D[] frames = (framesGifPersonalizado != null && framesGifPersonalizado.Length > 0 && framesGifPersonalizado[0] != null)
                ? framesGifPersonalizado
                : framesGifProcedural;

            if (frames != null && frames.Length > 0 && materialPantallaTV != null)
            {
                temporizadorGif += Time.deltaTime;
                float duracionFrame = 1f / Mathf.Max(1f, fpsGif);
                if (temporizadorGif >= duracionFrame)
                {
                    temporizadorGif = 0f;
                    frameGifActual = (frameGifActual + 1) % frames.Length;
                    Texture2D tex = frames[frameGifActual];
                    if (tex != null)
                        AsignarTexturaPantallaTV(tex);
                }
            }
        }
    }

    private static void AsegurarFramesGifProcedurales()
    {
        if (framesGifProcedural != null && framesGifProcedural.Length > 0 && framesGifProcedural[0] != null)
            return;

        // Genera un GIF animado retro de 12 cuadros (64x48 px) con un personaje bailando sobre barras de colores de TV
        int numFrames = 12;
        int w = 64;
        int h = 48;
        framesGifProcedural = new Texture2D[numFrames];

        Color[] barras = new Color[]
        {
            new Color(0.85f, 0.85f, 0.85f),
            new Color(0.90f, 0.85f, 0.15f),
            new Color(0.15f, 0.85f, 0.90f),
            new Color(0.15f, 0.85f, 0.25f),
            new Color(0.85f, 0.20f, 0.85f),
            new Color(0.90f, 0.18f, 0.18f),
            new Color(0.18f, 0.25f, 0.90f)
        };

        for (int f = 0; f < numFrames; f++)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            Color[] pixels = new Color[w * h];
            int bounceY = Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(f * Mathf.PI / 3f)) * 5f);
            int offsetX = Mathf.RoundToInt(Mathf.Sin(f * Mathf.PI / 6f) * 8f);
            int cx = (w / 2) + offsetX;
            int cy = (h / 2) + bounceY;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int barraIdx = Mathf.Clamp((x * barras.Length) / w, 0, barras.Length - 1);
                    Color col = barras[barraIdx] * 0.45f;

                    // Scanlines de TV
                    if ((y + f) % 3 == 0) col *= 0.78f;

                    // Silueta pixel-art animada en el centro (personaje meme bailando)
                    int dx = x - cx;
                    int dy = y - cy;
                    bool esCabeza = (dx * dx + (dy - 6) * (dy - 6)) <= 36;
                    bool esCuerpo = Mathf.Abs(dx) <= 4 && dy >= -7 && dy <= 1;
                    int brazoY = (f % 2 == 0) ? (dy - 2) : (-dy - 2);
                    bool esBrazos = Mathf.Abs(dx) <= 10 && Mathf.Abs(dx) > 4 && Mathf.Abs(brazoY) <= 2;

                    if (esCabeza || esCuerpo || esBrazos)
                    {
                        col = new Color(0.98f, 0.96f, 0.92f, 1f);
                        // Ojos y sonrisa del personaje
                        if (esCabeza && ((Mathf.Abs(dx) == 2 && dy == 7) || (Mathf.Abs(dx) <= 2 && dy == 4)))
                            col = new Color(0.08f, 0.08f, 0.12f, 1f);
                    }

                    pixels[y * w + x] = col;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            framesGifProcedural[f] = tex;
        }
    }

    private static AudioClip CrearSonidoProcedural(string nombre, float freqInicio, float freqFin, float duracion, float volumen)
    {
        int sampleRate = 22050;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duracion));
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float p = (float)i / samples;
            float t = (float)i / sampleRate;
            float freq = Mathf.Lerp(freqInicio, freqFin, p);
            float env = Mathf.Exp(-p * 3.5f);
            float noise = (Random.value * 2f - 1f) * 0.25f;
            data[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.75f + noise) * env * volumen;
        }
        AudioClip clip = AudioClip.Create(nombre, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using CommonUsages = UnityEngine.XR.CommonUsages;
using InputDevice = UnityEngine.XR.InputDevice;

[DefaultExecutionOrder(-90)]
public class InteractorUniversalVR : MonoBehaviour
{
    public static InteractorUniversalVR Instancia;

    [Header("Distancias Realistas de Interacción (Rango de Usuario)")]
    public float distanciaMaximaPuertas = 2.05f;
    public float distanciaMaximaSwitchesYMuebles = 2.10f;
    public float distanciaMaximaTelevisores = 2.60f;

    private MonoBehaviour objetivoActual;
    private Vector3 puntoObjetivoActual;
    private string nombreObjetivo = "";
    private bool manoObjetivoEsIzquierda = false;
    private bool botonDerAnterior = false;
    private bool botonIzqAnterior = false;
    private float ultimoTiempoAccion = -10f;

    private GameObject indicadorEnfoqueObj;
    private Transform ringIndicadorEnfoque;
    private UnityEngine.UI.Text txtIndicadorEnfoque;

    private InterruptorLuz[] cacheSwitches;
    private CajaFusiblesVR[] cacheFusibles;
    private PuertaAutoCierre[] cachePuertas;
    private InteractivoMuebleYElectronicoVR[] cacheMueblesYElectronicos;
    private readonly List<XRBaseInteractor> cacheInteractorsMano = new List<XRBaseInteractor>();

    void Awake()
    {
        if (GetComponent<TabletSistemaVR>() != null || name.ToLowerInvariant().Contains("tablet"))
        {
            Destroy(this);
            return;
        }

        if (Instancia != null && Instancia != this)
        {
            Destroy(this);
            return;
        }

        Instancia = this;

        // 1. Si hay un Meta Quest 2 real activo, desactivar el simulador de PC para que no bloquee la cámara ni los mandos
        CiudadCameraLook.DesactivarSimuladorSiHayVisorReal();
        AsegurarControlDeCamaraActivo();

        // 2. Habilitar luces URP, noche oscura real, ventanas transparentes, vallas de límites, puerta faltante de Lavandería, cajones y electrónicos
        InterruptorLuz.HabilitarLucesAdicionalesEnURP();
        VentanasYLimitesVR.ConfigurarNocheOscuraReal();
        VentanasYLimitesVR.HacerVentanasTransparentes();
        VentanasYLimitesVR.ConstruirBarrerasLimitesMapa();
        VentanasYLimitesVR.RestaurarPuertaLavanderiaFaltante();
        VentanasYLimitesVR.AsegurarCollidersMueblesTangibles();
        AsegurarPuertasYSwitchesEnEscena();

        // 3. Asegurar sistema de tensión psicológica, latido, glitch de Tablet, paranoia ambiental (Fase 2) y Fin de Turno / Screamer / Death Screen (Fase 3)
        if (FindAnyObjectByType<TensionYAmbienteVR>(FindObjectsInactive.Include) == null)
            gameObject.AddComponent<TensionYAmbienteVR>();
        if (FindAnyObjectByType<FinalTurnoVR>(FindObjectsInactive.Include) == null)
            gameObject.AddComponent<FinalTurnoVR>();
        if (FindAnyObjectByType<Bloque1AnomaliasInteractivasVR>(FindObjectsInactive.Include) == null)
            gameObject.AddComponent<Bloque1AnomaliasInteractivasVR>();
    }

    void Start()
    {
        RefrescarCacheInteractivos();
    }

    private void AsegurarControlDeCamaraActivo()
    {
        CiudadCameraLook look = FindAnyObjectByType<CiudadCameraLook>(FindObjectsInactive.Include);
        if (look != null)
        {
            if (!look.gameObject.activeSelf)
                look.gameObject.SetActive(true);
            look.enabled = true;
        }
        else
        {
            gameObject.AddComponent<CiudadCameraLook>();
        }
    }

    public static bool EstaDentroDeRangoYLineaDeVision(Vector3 posObjeto, float rangoMaximo = 2.05f, Transform objetivoTransform = null)
    {
        if (Camera.main == null) return true;
        Transform cam = Camera.main.transform;

        // 1. Separación estricta entre Piso 1 (Y < 3.15m) y Piso 2 (Y >= 3.15m)
        bool jugadorEnPiso2 = cam.position.y >= 3.15f;
        bool objetoEnPiso2 = posObjeto.y >= 3.15f;
        if (jugadorEnPiso2 != objetoEnPiso2)
            return false;

        // 2. Diferencia vertical máxima realista (evita activar objetos del techo o de otro nivel al mirar hacia arriba)
        if (Mathf.Abs(cam.position.y - posObjeto.y) > 1.35f)
            return false;

        // 3. Distancia máxima 3D realista respecto al jugador
        float dist3D = Vector3.Distance(cam.position, posObjeto);
        if (dist3D > rangoMaximo)
            return false;

        // 4. Línea de visión directa (cualquier muro, mueble o collider sólido entre la cámara y el objetivo bloquea la interacción)
        return TieneLineaDeVisionDirecta(cam.position, posObjeto, objetivoTransform);
    }

    public static bool TieneLineaDeVisionDirecta(Vector3 origen, Vector3 destino, Transform objetivoTransform = null)
    {
        Vector3 dir = destino - origen;
        float dist = dir.magnitude;
        if (dist < 0.08f) return true;

        Transform raizJugador = Camera.main != null ? Camera.main.transform.root : null;
        float alcanceChequeo = Mathf.Max(0.02f, dist - 0.015f);

        if (HayObstaculoSolidoEnRayo(origen, dir.normalized, alcanceChequeo, destino, objetivoTransform, raizJugador))
            return false;

        // Raycast inverso adicional para detectar muros con MeshCollider de una sola cara (backface)
        if (HayObstaculoSolidoEnRayo(destino - dir.normalized * 0.012f, -dir.normalized, alcanceChequeo, destino, objetivoTransform, raizJugador))
            return false;

        return true;
    }

    private static bool HayObstaculoSolidoEnRayo(
        Vector3 origenRayo,
        Vector3 dirNorm,
        float distanciaMax,
        Vector3 destinoOriginal,
        Transform objetivoTransform,
        Transform raizJugador)
    {
        RaycastHit[] hits = Physics.RaycastAll(origenRayo, dirNorm, distanciaMax, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider c = hits[i].collider;
            if (c == null || c.isTrigger) continue;
            if (c is CharacterController) continue;

            Transform tc = c.transform;
            if (raizJugador != null && (tc == raizJugador || tc.IsChildOf(raizJugador)))
                continue;

            if (objetivoTransform != null && (tc == objetivoTransform || tc.IsChildOf(objetivoTransform) || objetivoTransform.IsChildOf(tc)))
                continue;

            // Si el impacto es en el collider del mueble justo pegado a su propia puerta/cajón/TV (nunca aplica a muros ni switches), no auto-bloquear
            if ((tc.name.StartsWith("Collider_Mueble") || tc.name.StartsWith("Collider_L_") ||
                 tc.name.StartsWith("colliders_0", System.StringComparison.OrdinalIgnoreCase) ||
                 (tc.parent != null && tc.parent.name == "Contenedor_Colliders_Muebles_VR")) &&
                Vector3.Distance(hits[i].point, destinoOriginal) < 0.85f)
                continue;

            return true;
        }
        return false;
    }

    public static void AsegurarPuertasYSwitchesEnEscena()
    {
        GameObject house = GameObject.Find("House");
        if (house == null) return;

        foreach (Transform t in house.GetComponentsInChildren<Transform>(true))
        {
            if (t == null) continue;
            string n = t.name.ToLowerInvariant();
            if (n.Contains("clonmimic") || n.Contains("hitbox_vr_positivo")) continue;

            bool esPuertaPrincipal = (n.StartsWith("door") || n.StartsWith("closet_door") || n.StartsWith("garden_gate")) && !n.Contains("frame");
            if (esPuertaPrincipal)
            {
                if (PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(t))
                {
                    PuertaAutoCierre puertaInvalida = t.GetComponent<PuertaAutoCierre>();
                    if (puertaInvalida != null)
                        Destroy(puertaInvalida);
                    Collider colInvalido = t.GetComponent<Collider>();
                    if (colInvalido != null)
                        colInvalido.enabled = false;
                    continue;
                }

                PuertaAutoCierre puerta = t.GetComponent<PuertaAutoCierre>();
                if (puerta == null)
                    puerta = t.gameObject.AddComponent<PuertaAutoCierre>();

                ObjetoAnomalia anom = t.GetComponent<ObjetoAnomalia>();
                if (anom != null && anom.posiblesVariantes != null)
                {
                    foreach (var v in anom.posiblesVariantes)
                    {
                        if (v != null && v.tipo == TipoAnomalia.Unknown && v.puertaQueSeAbreSola == null && v.objetoExtraActivable == null)
                            v.puertaQueSeAbreSola = puerta;
                    }
                }
                continue;
            }

            // Configurar cajones, puertas de refrigerador, microondas, lavadoras, gabinetes, TVs y radio
            bool esInteractivoMuebleOElectronico =
                n.StartsWith("washbasin_drawer") ||
                n.StartsWith("chest_drawers") ||
                n.StartsWith("tool_cabinet") ||
                n.StartsWith("refrigerator_door") ||
                n.StartsWith("microwave_door") ||
                n.StartsWith("washing_machine_d") ||
                n.StartsWith("bathroom_cabinet_door") ||
                n.StartsWith("washbasin_door") ||
                n.StartsWith("shower_door") ||
                n.StartsWith("tv_03") ||
                n.StartsWith("tv_04") ||
                n.StartsWith("radio_01");

            if (esInteractivoMuebleOElectronico && !PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(t))
            {
                if (t.GetComponent<InteractivoMuebleYElectronicoVR>() == null)
                {
                    t.gameObject.AddComponent<InteractivoMuebleYElectronicoVR>();
                }
                continue;
            }

            if (n.StartsWith("light_switch") && !PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(t))
            {
                if (t.GetComponent<InterruptorLuz>() == null)
                {
                    t.gameObject.AddComponent<InterruptorLuz>();
                }
            }
        }
    }

    public void RefrescarCacheInteractivos()
    {
        cacheSwitches = FindObjectsByType<InterruptorLuz>(FindObjectsInactive.Include);
        cacheFusibles = FindObjectsByType<CajaFusiblesVR>(FindObjectsInactive.Include);
        cacheMueblesYElectronicos = FindObjectsByType<InteractivoMuebleYElectronicoVR>(FindObjectsInactive.Include);

        PuertaAutoCierre[] todasPuertas = FindObjectsByType<PuertaAutoCierre>(FindObjectsInactive.Include);
        List<PuertaAutoCierre> puertasVisibles = new List<PuertaAutoCierre>();
        foreach (var pt in todasPuertas)
        {
            if (pt != null && !PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(pt.transform))
                puertasVisibles.Add(pt);
        }
        cachePuertas = puertasVisibles.ToArray();

        cacheInteractorsMano.Clear();
        foreach (XRBaseInteractor inter in FindObjectsByType<XRBaseInteractor>(FindObjectsInactive.Include))
        {
            if (inter == null) continue;
            string tn = inter.GetType().Name.ToLowerInvariant();
            string gn = inter.gameObject.name.ToLowerInvariant();
            if (inter is XRSocketInteractor || tn.Contains("socket") || tn.Contains("poke") || tn.Contains("direct") ||
                gn.Contains("poke") || gn.Contains("socket"))
                continue;
            cacheInteractorsMano.Add(inter);
        }
    }

    private static Transform ObtenerOrigenRayoInteractor(XRBaseInteractor inter, out bool esManoIzquierda)
    {
        string ruta = inter.gameObject.name.ToLowerInvariant();
        if (inter.transform.parent != null)
            ruta += " " + inter.transform.parent.name.ToLowerInvariant();
        esManoIzquierda = ruta.Contains("left") || ruta.Contains("izq");

        if (inter is XRRayInteractor ray && ray.rayOriginTransform != null)
            return ray.rayOriginTransform;

        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var pRay = inter.GetType().GetProperty("rayOriginTransform", flags);
        if (pRay != null && pRay.GetValue(inter, null) is Transform trRay && trRay != null)
            return trRay;

        Transform hijoRay = inter.transform.Find("Ray Origin");
        if (hijoRay != null) return hijoRay;

        return inter.transform;
    }

    void Update()
    {
        if (Time.timeScale == 0f || VRPauseMenu.IsMenuOpen || FinalTurnoVR.EstaEnSecuenciaFinal)
        {
            objetivoActual = null;
            nombreObjetivo = "";
            ActualizarIndicadorEnfoqueVR(false);
            return;
        }

        if (EstaApuntandoAInterfazUI())
        {
            objetivoActual = null;
            nombreObjetivo = "";
            ActualizarIndicadorEnfoqueVR(false);
            SincronizarEstadoPrevioMandos();
            return;
        }

        BuscarObjetoFrenteAlJugador();
        ActualizarIndicadorEnfoqueVR(objetivoActual != null);

        if (objetivoActual != null && DetectarPulsacion())
        {
            if (objetivoActual is PuertaAutoCierre pt && pt.EstaAgarradaConManoVR)
                return;

            if (Time.unscaledTime - ultimoTiempoAccion >= 0.30f)
            {
                ultimoTiempoAccion = Time.unscaledTime;
                EjecutarAccion(objetivoActual);
            }
        }
    }

    private void SincronizarEstadoPrevioMandos()
    {
        botonDerAnterior = LeerTriggerVR(XRNode.RightHand, XRController.rightHand);
        botonIzqAnterior = LeerTriggerVR(XRNode.LeftHand, XRController.leftHand);
    }

    private void ActualizarIndicadorEnfoqueVR(bool visible)
    {
        if (!visible || objetivoActual == null)
        {
            if (indicadorEnfoqueObj != null && indicadorEnfoqueObj.activeSelf)
                indicadorEnfoqueObj.SetActive(false);
            return;
        }

        if (indicadorEnfoqueObj == null)
        {
            indicadorEnfoqueObj = new GameObject("Indicador_Enfoque_VR");
            indicadorEnfoqueObj.layer = 0;

            GameObject aro = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            aro.name = "Punto_Foco";
            aro.layer = 0;
            Destroy(aro.GetComponent<Collider>());
            aro.transform.SetParent(indicadorEnfoqueObj.transform, false);
            aro.transform.localScale = Vector3.one * 0.022f;
            Shader sh = Shader.Find("Sprites/Default") ?? Shader.Find("Universal Render Pipeline/Unlit");
            MeshRenderer mr = aro.GetComponent<MeshRenderer>();
            if (mr != null && sh != null)
            {
                mr.sharedMaterial = new Material(sh) { color = new Color(0.55f, 0.94f, 0.72f, 0.88f) };
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            ringIndicadorEnfoque = aro.transform;

            GameObject cvObj = new GameObject("Etiqueta_Canvas", typeof(RectTransform), typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler));
            cvObj.layer = 0;
            cvObj.transform.SetParent(indicadorEnfoqueObj.transform, false);
            cvObj.transform.localPosition = new Vector3(0f, 0.055f, 0f);
            cvObj.transform.localScale = Vector3.one * 0.00075f;
            Canvas cv = cvObj.GetComponent<Canvas>();
            cv.renderMode = RenderMode.WorldSpace;
            cv.sortingOrder = 150;
            RectTransform rt = cvObj.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(360f, 52f);

            GameObject bgObj = new GameObject("Bg", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
            bgObj.layer = 0;
            bgObj.transform.SetParent(cvObj.transform, false);
            RectTransform rtBg = bgObj.GetComponent<RectTransform>();
            rtBg.sizeDelta = new Vector2(360f, 44f);
            UnityEngine.UI.Image imgBg = bgObj.GetComponent<UnityEngine.UI.Image>();
            imgBg.color = new Color(0.04f, 0.05f, 0.06f, 0.78f);
            imgBg.raycastTarget = false;

            GameObject txtObj = new GameObject("Txt", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Text));
            txtObj.layer = 0;
            txtObj.transform.SetParent(cvObj.transform, false);
            RectTransform rtTxt = txtObj.GetComponent<RectTransform>();
            rtTxt.sizeDelta = new Vector2(340f, 44f);
            txtIndicadorEnfoque = txtObj.GetComponent<UnityEngine.UI.Text>();
            txtIndicadorEnfoque.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txtIndicadorEnfoque.fontSize = 22;
            txtIndicadorEnfoque.fontStyle = FontStyle.Bold;
            txtIndicadorEnfoque.alignment = TextAnchor.MiddleCenter;
            txtIndicadorEnfoque.color = new Color(0.75f, 0.96f, 0.82f, 1f);
            txtIndicadorEnfoque.raycastTarget = false;
        }

        if (!indicadorEnfoqueObj.activeSelf)
            indicadorEnfoqueObj.SetActive(true);

        Camera cam = Camera.main;
        Vector3 haciaCam = cam != null ? (cam.transform.position - puntoObjetivoActual).normalized : Vector3.back;
        Vector3 metaPos = puntoObjetivoActual + haciaCam * 0.055f;
        indicadorEnfoqueObj.transform.position = Vector3.Lerp(indicadorEnfoqueObj.transform.position, metaPos, 1f - Mathf.Exp(-24f * Time.unscaledDeltaTime));
        if (cam != null)
            indicadorEnfoqueObj.transform.rotation = Quaternion.LookRotation((indicadorEnfoqueObj.transform.position - cam.transform.position).normalized, cam.transform.up);

        if (ringIndicadorEnfoque != null)
        {
            float pulso = 1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.14f;
            ringIndicadorEnfoque.localScale = Vector3.one * (0.020f * pulso);
        }

        if (txtIndicadorEnfoque != null)
        {
            int idxParen = nombreObjetivo.IndexOf(" (");
            txtIndicadorEnfoque.text = idxParen > 0 ? nombreObjetivo.Substring(0, idxParen) : nombreObjetivo;
        }
    }

    private bool EstaApuntandoAInterfazUI()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return true;

        Canvas canvasTablet = null;
        if (TabletSistemaVR.Instancia != null && TabletSistemaVR.Instancia.gameObject.activeInHierarchy)
            canvasTablet = TabletSistemaVR.Instancia.GetComponentInChildren<Canvas>(false);

        for (int i = 0; i < cacheInteractorsMano.Count; i++)
        {
            XRBaseInteractor inter = cacheInteractorsMano[i];
            if (inter == null || !inter.isActiveAndEnabled) continue;
            if (inter is XRRayInteractor ray && ray.TryGetCurrentUIRaycastResult(out RaycastResult res) && res.isValid)
                return true;

            if (canvasTablet != null && canvasTablet.isActiveAndEnabled)
            {
                Transform rayOrigin = ObtenerOrigenRayoInteractor(inter, out _);
                Ray r = new Ray(rayOrigin.position, rayOrigin.forward);
                Plane planoTab = new Plane(-canvasTablet.transform.forward, canvasTablet.transform.position);
                if (planoTab.Raycast(r, out float dist) && dist > 0.05f && dist < 3.0f)
                {
                    RectTransform rtTab = canvasTablet.transform as RectTransform;
                    if (rtTab != null)
                    {
                        Vector3 localHit = rtTab.InverseTransformPoint(r.GetPoint(dist));
                        Rect rectTab = rtTab.rect;
                        rectTab.xMin -= 24f;
                        rectTab.xMax += 24f;
                        rectTab.yMin -= 24f;
                        rectTab.yMax += 24f;
                        if (rectTab.Contains(new Vector2(localHit.x, localHit.y)))
                            return true;
                    }
                }
            }
        }
        return false;
    }

    private void BuscarObjetoFrenteAlJugador()
    {
        MonoBehaviour objetivoPrevio = objetivoActual;
        objetivoActual = null;
        nombreObjetivo = "";

        if (cacheSwitches == null || cachePuertas == null || cachePuertas.Length == 0)
            RefrescarCacheInteractivos();

        Transform cam = Camera.main != null ? Camera.main.transform : transform;
        float mejorPuntaje = float.MaxValue;

        if (cacheSwitches != null)
        {
            foreach (var sw in cacheSwitches)
            {
                if (sw == null || !sw.isActiveAndEnabled) continue;
                EvaluarCandidato(sw, sw.ObtenerPuntoFrontalInteraccion(), cam, distanciaMaximaSwitchesYMuebles, objetivoPrevio, ref mejorPuntaje, "Switch de Luz");
            }
        }

        if (cacheFusibles != null)
        {
            foreach (var cf in cacheFusibles)
            {
                if (cf == null || !cf.isActiveAndEnabled) continue;
                EvaluarCandidato(cf, ObtenerCentroReal(cf.transform), cam, distanciaMaximaPuertas, objetivoPrevio, ref mejorPuntaje, "Caja de Fusibles");
            }
        }

        if (cachePuertas != null)
        {
            foreach (var pt in cachePuertas)
            {
                if (pt == null || !pt.isActiveAndEnabled) continue;
                if (PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(pt.transform)) continue;

                Vector3 posCercana = pt.ObtenerPuntoMasCercano(cam.position);
                EvaluarCandidato(pt, posCercana, cam, distanciaMaximaPuertas, objetivoPrevio, ref mejorPuntaje, pt.estaAbierta ? "Cerrar / Jalar Puerta" : "Abrir / Jalar Puerta");
                EvaluarCandidato(pt, pt.ObtenerPosicionMundial(), cam, distanciaMaximaPuertas, objetivoPrevio, ref mejorPuntaje, pt.estaAbierta ? "Cerrar / Jalar Puerta" : "Abrir / Jalar Puerta");
            }
        }

        if (cacheMueblesYElectronicos != null)
        {
            foreach (var me in cacheMueblesYElectronicos)
            {
                if (me == null || !me.isActiveAndEnabled) continue;
                float rangoMueble = (me.tipoInteractivo == TipoInteractivoCasa.TelevisorConGifOVideo ||
                                     me.tipoInteractivo == TipoInteractivoCasa.RadioSonido)
                    ? distanciaMaximaTelevisores
                    : distanciaMaximaSwitchesYMuebles;
                Vector3 posCercana = me.ObtenerPuntoMasCercano(cam.position);
                string etiquetaMe = me.ObtenerEtiquetaHUD();
                EvaluarCandidato(me, posCercana, cam, rangoMueble, objetivoPrevio, ref mejorPuntaje, etiquetaMe);
                EvaluarCandidato(me, me.ObtenerPosicionMundial(), cam, rangoMueble, objetivoPrevio, ref mejorPuntaje, etiquetaMe);
            }
        }
    }

    private static bool RayoImpactaInteractivo(Vector3 origen, Vector3 dir, float maxDist, MonoBehaviour script, Collider hitboxExtra, out Vector3 puntoImpacto)
    {
        puntoImpacto = Vector3.zero;
        if (script == null) return false;

        RaycastHit[] hits = Physics.RaycastAll(origen, dir.normalized, maxDist, ~0, QueryTriggerInteraction.Collide);
        if (hits == null || hits.Length == 0) return false;

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        Transform raizJugador = Camera.main != null ? Camera.main.transform.root : null;
        Transform targetT = script.transform;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider c = hits[i].collider;
            if (c == null || c is CharacterController) continue;
            Transform tc = c.transform;
            if (raizJugador != null && (tc == raizJugador || tc.IsChildOf(raizJugador)))
                continue;

            if ((hitboxExtra != null && c == hitboxExtra) || tc == targetT || tc.IsChildOf(targetT))
            {
                puntoImpacto = hits[i].point;
                return true;
            }

            if (c.isTrigger) continue;

            if (tc.name.StartsWith("Collider_Mueble") || tc.name.StartsWith("Collider_L_") ||
                tc.name.StartsWith("colliders_0", System.StringComparison.OrdinalIgnoreCase) ||
                (tc.parent != null && tc.parent.name == "Contenedor_Colliders_Muebles_VR"))
                continue;

            return false;
        }
        return false;
    }

    private void EvaluarCandidato(MonoBehaviour script, Vector3 posObjeto, Transform cam, float rangoMax, MonoBehaviour objetivoPrevio, ref float mejorPuntaje, string etiqueta)
    {
        InterruptorLuz swCand = script as InterruptorLuz;
        if (swCand != null && !swCand.EstaDelLadoFrontal(cam.position))
            return;

        if (!EstaDentroDeRangoYLineaDeVision(posObjeto, rangoMax, script != null ? script.transform : null))
            return;

        InteractivoMuebleYElectronicoVR meCand = script as InteractivoMuebleYElectronicoVR;
        Collider hitboxExtra = meCand != null ? meCand.HitboxInteractivo : (swCand != null ? swCand.HitboxInteractivo : null);

        float distCam = Vector3.Distance(cam.position, posObjeto);
        float bonusEstabilidad = (script == objetivoPrevio) ? -0.08f : 0f;
        bool hayRayosActivos = false;

        // A) Verificar rayos VR por impacto directo al hitbox o cono de precisión (<10.5°)
        for (int i = 0; i < cacheInteractorsMano.Count; i++)
        {
            XRBaseInteractor inter = cacheInteractorsMano[i];
            if (inter == null || !inter.isActiveAndEnabled) continue;
            hayRayosActivos = true;

            Transform rayOrigin = ObtenerOrigenRayoInteractor(inter, out bool esIzq);
            float distMano = Vector3.Distance(rayOrigin.position, posObjeto);
            if (distMano > rangoMax + 0.35f) continue;

            if (swCand != null && !swCand.EstaDelLadoFrontal(rayOrigin.position))
                continue;

            Vector3 puntoRayoUsado = posObjeto;
            bool impactoDirecto = RayoImpactaInteractivo(rayOrigin.position, rayOrigin.forward, rangoMax, script, hitboxExtra, out Vector3 hitPt);
            if (impactoDirecto)
            {
                puntoRayoUsado = hitPt;
                distMano = Vector3.Distance(rayOrigin.position, hitPt);
            }
            else if (distMano > rangoMax || !TieneLineaDeVisionDirecta(rayOrigin.position, posObjeto, script != null ? script.transform : null))
            {
                continue;
            }

            Vector3 dirDesdeMano = (puntoRayoUsado - rayOrigin.position).normalized;
            float anguloRayo = impactoDirecto ? 0f : Vector3.Angle(rayOrigin.forward, dirDesdeMano);
            if (anguloRayo < 10.5f)
            {
                float puntajeRayo = distMano * 0.55f + (anguloRayo * 0.045f) + bonusEstabilidad;
                if (puntajeRayo < mejorPuntaje)
                {
                    mejorPuntaje = puntajeRayo;
                    objetivoActual = script;
                    puntoObjetivoActual = puntoRayoUsado;
                    manoObjetivoEsIzquierda = esIzq;
                    nombreObjetivo = $"{etiqueta} ({script.name})";
                }
            }
        }

        // B) En Meta Quest 2 con rayos de mano activos, no activar objetos por mirar con la cabeza para evitar parpadeos
        float maxAngCam = hayRayosActivos ? 0f : 14f;
        if (maxAngCam <= 0f) return;

        bool hitCamDirecto = RayoImpactaInteractivo(cam.position, cam.forward, rangoMax, script, hitboxExtra, out Vector3 ptCamHit);

        Vector3 puntoCamUsado = hitCamDirecto ? ptCamHit : posObjeto;
        float distCamUsada = Vector3.Distance(cam.position, puntoCamUsado);
        Vector3 dirHaciaObjeto = (puntoCamUsado - cam.position).normalized;
        float anguloCam = hitCamDirecto ? 0f : Vector3.Angle(cam.forward, dirHaciaObjeto);
        if (anguloCam < maxAngCam)
        {
            float puntajeCam = distCamUsada + (anguloCam * 0.05f) + bonusEstabilidad;
            if (puntajeCam < mejorPuntaje)
            {
                mejorPuntaje = puntajeCam;
                objetivoActual = script;
                puntoObjetivoActual = puntoCamUsado;
                manoObjetivoEsIzquierda = false;
                nombreObjetivo = $"{etiqueta} ({script.name})";
            }
        }
    }

    private Vector3 ObtenerCentroReal(Transform t)
    {
        MeshRenderer mr = t.GetComponentInChildren<MeshRenderer>();
        return mr != null ? mr.bounds.center : t.position;
    }

    private bool DetectarPulsacion()
    {
        bool derPres = LeerTriggerVR(XRNode.RightHand, XRController.rightHand);
        bool izqPres = LeerTriggerVR(XRNode.LeftHand, XRController.leftHand);

        bool flancoDer = derPres && !botonDerAnterior;
        bool flancoIzq = izqPres && !botonIzqAnterior;

        botonDerAnterior = derPres;
        botonIzqAnterior = izqPres;

        return manoObjetivoEsIzquierda ? flancoIzq : flancoDer;
    }

    private bool LeerTriggerVR(XRNode mano, XRController fallbackCtrl)
    {
        InputDevice dev = InputDevices.GetDeviceAtXRNode(mano);
        if (dev.isValid)
        {
            if (dev.TryGetFeatureValue(CommonUsages.triggerButton, out bool trigger) && trigger)
                return true;
            if (dev.TryGetFeatureValue(CommonUsages.trigger, out float trigVal) && trigVal > 0.72f)
                return true;
        }

        if (fallbackCtrl != null)
        {
            foreach (var control in fallbackCtrl.allControls)
            {
                if (control is UnityEngine.InputSystem.Controls.ButtonControl btn)
                {
                    string n = btn.name.ToLowerInvariant();
                    if (n.Contains("trigger") && btn.isPressed)
                        return true;
                }
            }
        }
        return false;
    }

    private void EnviarVibracionHapticaVR(float amplitud, float duracion)
    {
        XRNode mano = manoObjetivoEsIzquierda ? XRNode.LeftHand : XRNode.RightHand;
        InputDevice dev = InputDevices.GetDeviceAtXRNode(mano);
        if (dev.isValid)
            dev.SendHapticImpulse(0u, amplitud, duracion);
    }

    private void EjecutarAccion(MonoBehaviour objetivo)
    {
        if (objetivo is InterruptorLuz sw)
        {
            sw.AlternarDesdeRayo();
            EnviarVibracionHapticaVR(0.45f, 0.10f);
            Debug.Log($"[ÉXITO] Switch accionado: {sw.name}");
        }
        else if (objetivo is PuertaAutoCierre pt)
        {
            pt.AlternarPuerta();
            EnviarVibracionHapticaVR(0.55f, 0.14f);
            Debug.Log($"[ÉXITO] Puerta accionada: {pt.name}");
        }
        else if (objetivo is CajaFusiblesVR cf)
        {
            cf.RepararFusibles(null);
            EnviarVibracionHapticaVR(0.80f, 0.22f);
            Debug.Log($"[ÉXITO] Caja de fusibles accionada: {cf.name}");
        }
        else if (objetivo is InteractivoMuebleYElectronicoVR me)
        {
            me.AlternarEstado();
            EnviarVibracionHapticaVR(0.45f, 0.10f);
            Debug.Log($"[ÉXITO] Objeto accionado: {me.name}");
        }
    }
}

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
    public float distanciaMaximaSwitchesYMuebles = 1.80f;

    private MonoBehaviour objetivoActual;
    private Vector3 puntoObjetivoActual;
    private string nombreObjetivo = "";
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
    private XRRayInteractor[] cacheRayosXR;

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
            if (tc.name == "Collider_Mueble_Solido" && Vector3.Distance(hits[i].point, destinoOriginal) < 0.35f)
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

        cacheRayosXR = FindObjectsByType<XRRayInteractor>(FindObjectsInactive.Include);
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

            // Si el rayo XRI ya está interactuando nativamente con un XRSimpleInteractable (ej. Puerta/Cajón/Switch),
            // evitar disparar dos veces en el mismo instante al usar el mando VR
            if (AlgunRayoXRInteractuaNativamenteCon(objetivoActual.transform))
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

    private bool AlgunRayoXRInteractuaNativamenteCon(Transform objTarget)
    {
        if (objTarget == null || cacheRayosXR == null) return false;
        foreach (var ray in cacheRayosXR)
        {
            if (ray == null || !ray.isActiveAndEnabled) continue;
            if (ray.hasSelection) return true;
            var hovered = ray.interactablesHovered;
            for (int i = 0; i < hovered.Count; i++)
            {
                if (hovered[i] is Component c && (c.transform == objTarget || c.transform.IsChildOf(objTarget) || objTarget.IsChildOf(c.transform)))
                    return true;
            }
        }
        return false;
    }

    private void ActualizarIndicadorEnfoqueVR(bool visible)
    {
        if (!CiudadCameraLook.EsVisorVRRealActivo())
        {
            if (indicadorEnfoqueObj != null && indicadorEnfoqueObj.activeSelf)
                indicadorEnfoqueObj.SetActive(false);
            return;
        }

        if (!visible || objetivoActual == null)
        {
            if (indicadorEnfoqueObj != null && indicadorEnfoqueObj.activeSelf)
                indicadorEnfoqueObj.SetActive(false);
            return;
        }

        if (indicadorEnfoqueObj == null)
        {
            indicadorEnfoqueObj = new GameObject("Indicador_Enfoque_VR");
            indicadorEnfoqueObj.layer = 5;

            GameObject aro = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            aro.name = "Punto_Foco";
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
            cvObj.layer = 5;
            cvObj.transform.SetParent(indicadorEnfoqueObj.transform, false);
            cvObj.transform.localPosition = new Vector3(0f, 0.055f, 0f);
            cvObj.transform.localScale = Vector3.one * 0.00075f;
            Canvas cv = cvObj.GetComponent<Canvas>();
            cv.renderMode = RenderMode.WorldSpace;
            cv.sortingOrder = 150;
            RectTransform rt = cvObj.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(360f, 52f);

            GameObject bgObj = new GameObject("Bg", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
            bgObj.layer = 5;
            bgObj.transform.SetParent(cvObj.transform, false);
            RectTransform rtBg = bgObj.GetComponent<RectTransform>();
            rtBg.sizeDelta = new Vector2(360f, 44f);
            UnityEngine.UI.Image imgBg = bgObj.GetComponent<UnityEngine.UI.Image>();
            imgBg.color = new Color(0.04f, 0.05f, 0.06f, 0.78f);
            imgBg.raycastTarget = false;

            GameObject txtObj = new GameObject("Txt", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Text));
            txtObj.layer = 5;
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

        if (cacheRayosXR != null)
        {
            foreach (var ray in cacheRayosXR)
            {
                if (ray != null && ray.isActiveAndEnabled && ray.TryGetCurrentUIRaycastResult(out RaycastResult res) && res.isValid)
                    return true;
            }
        }
        return false;
    }

    private void BuscarObjetoFrenteAlJugador()
    {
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
                EvaluarCandidato(sw, sw.ObtenerPosicionMundial(), cam, distanciaMaximaSwitchesYMuebles, ref mejorPuntaje, "Switch de Luz");
            }
        }

        if (cacheFusibles != null)
        {
            foreach (var cf in cacheFusibles)
            {
                if (cf == null || !cf.isActiveAndEnabled) continue;
                EvaluarCandidato(cf, ObtenerCentroReal(cf.transform), cam, distanciaMaximaPuertas, ref mejorPuntaje, "Caja de Fusibles");
            }
        }

        if (cachePuertas != null)
        {
            foreach (var pt in cachePuertas)
            {
                if (pt == null || !pt.isActiveAndEnabled) continue;
                if (PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(pt.transform)) continue;

                Vector3 posCercana = pt.ObtenerPuntoMasCercano(cam.position);
                EvaluarCandidato(pt, posCercana, cam, distanciaMaximaPuertas, ref mejorPuntaje, pt.estaAbierta ? "Cerrar / Jalar Puerta" : "Abrir / Jalar Puerta");
                EvaluarCandidato(pt, pt.ObtenerPosicionMundial(), cam, distanciaMaximaPuertas, ref mejorPuntaje, pt.estaAbierta ? "Cerrar / Jalar Puerta" : "Abrir / Jalar Puerta");
            }
        }

        if (cacheMueblesYElectronicos != null)
        {
            foreach (var me in cacheMueblesYElectronicos)
            {
                if (me == null || !me.isActiveAndEnabled) continue;
                Vector3 posCercana = me.ObtenerPuntoMasCercano(cam.position);
                EvaluarCandidato(me, posCercana, cam, distanciaMaximaSwitchesYMuebles, ref mejorPuntaje, me.ObtenerEtiquetaHUD());
            }
        }
    }

    private void EvaluarCandidato(MonoBehaviour script, Vector3 posObjeto, Transform cam, float rangoMax, ref float mejorPuntaje, string etiqueta)
    {
        InterruptorLuz swCand = script as InterruptorLuz;
        if (swCand != null && !swCand.EstaDelLadoFrontal(cam.position))
            return;

        if (!EstaDentroDeRangoYLineaDeVision(posObjeto, rangoMax, script != null ? script.transform : null))
            return;

        float distCam = Vector3.Distance(cam.position, posObjeto);

        // A) Verificar si alguno de los rayos de los mandos VR apunta hacia el objeto (con línea de visión libre sin muros)
        if (cacheRayosXR != null)
        {
            foreach (var ray in cacheRayosXR)
            {
                if (ray == null || !ray.isActiveAndEnabled) continue;
                Transform rayOrigin = ray.rayOriginTransform != null ? ray.rayOriginTransform : ray.transform;
                float distMano = Vector3.Distance(rayOrigin.position, posObjeto);
                if (distMano > rangoMax) continue;

                if (swCand != null && !swCand.EstaDelLadoFrontal(rayOrigin.position))
                    continue;

                if (!TieneLineaDeVisionDirecta(rayOrigin.position, posObjeto, script != null ? script.transform : null))
                    continue;

                Vector3 dirDesdeMano = (posObjeto - rayOrigin.position).normalized;
                float anguloRayo = Vector3.Angle(rayOrigin.forward, dirDesdeMano);
                if (anguloRayo < 22f)
                {
                    float puntajeRayo = distMano * 0.6f + (anguloRayo * 0.04f);
                    if (puntajeRayo < mejorPuntaje)
                    {
                        mejorPuntaje = puntajeRayo;
                        objetivoActual = script;
                        puntoObjetivoActual = posObjeto;
                        nombreObjetivo = $"{etiqueta} ({script.name})";
                    }
                }
            }
        }

        // B) Verificar cono frontal de visión de la cámara principal (en Quest 2 exige enfoque más directo si no apunta un rayo)
        Vector3 dirHaciaObjeto = (posObjeto - cam.position).normalized;
        float anguloCam = Vector3.Angle(cam.forward, dirHaciaObjeto);
        float maxAngCam = CiudadCameraLook.EsVisorVRRealActivo() ? 18f : 28f;
        if (anguloCam < maxAngCam)
        {
            float puntajeCam = distCam + (anguloCam * 0.05f);
            if (puntajeCam < mejorPuntaje)
            {
                mejorPuntaje = puntajeCam;
                objetivoActual = script;
                puntoObjetivoActual = posObjeto;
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
        if (Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame ||
                Keyboard.current.fKey.wasPressedThisFrame ||
                Keyboard.current.gKey.wasPressedThisFrame)
                return true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        bool derPres = LeerTriggerVR(XRNode.RightHand, XRController.rightHand);
        bool izqPres = LeerTriggerVR(XRNode.LeftHand, XRController.leftHand);

        bool flancoDer = derPres && !botonDerAnterior;
        bool flancoIzq = izqPres && !botonIzqAnterior;

        botonDerAnterior = derPres;
        botonIzqAnterior = izqPres;

        return flancoDer || flancoIzq;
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
        InputDevice right = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (right.isValid)
            right.SendHapticImpulse(0u, amplitud, duracion);

        InputDevice left = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (left.isValid)
            left.SendHapticImpulse(0u, amplitud * 0.7f, duracion);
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

    void OnGUI()
    {
        if (CiudadCameraLook.EsVisorVRRealActivo()) return;

        if (objetivoActual != null)
        {
            GUIStyle estilo = new GUIStyle(GUI.skin.box);
            estilo.fontSize = 20;
            estilo.fontStyle = FontStyle.Bold;
            estilo.normal.textColor = Color.green;
            estilo.alignment = TextAnchor.MiddleCenter;

            Rect caja = new Rect(Screen.width / 2f - 260f, Screen.height - 85f, 520f, 45f);
            GUI.Box(caja, $"[ Clic / 'F' / Gatillo ] -> {nombreObjetivo}", estilo);
        }
    }
}

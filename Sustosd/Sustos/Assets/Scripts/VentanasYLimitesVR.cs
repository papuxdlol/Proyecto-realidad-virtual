using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;

public static class VentanasYLimitesVR
{
    private static Material materialVidrioTransparente;
    private static Material materialBasePlacaPuerta;
    private static Material materialBordeLatonPlaca;
    private static bool materialesCasaPulidos = false;

    public static void ConfigurarNocheOscuraReal()
    {
        Color colorNocheProfunda = new Color(0.008f, 0.010f, 0.016f, 1f);
        Color colorCieloNocturno = new Color(0.024f, 0.030f, 0.048f, 1f);
        Color colorHorizonteNocturno = new Color(0.013f, 0.015f, 0.022f, 1f);
        Color colorSueloOscuro = new Color(0.003f, 0.003f, 0.006f, 1f);

        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientLight = colorHorizonteNocturno;
        RenderSettings.ambientSkyColor = colorCieloNocturno;
        RenderSettings.ambientEquatorColor = colorHorizonteNocturno;
        RenderSettings.ambientGroundColor = colorSueloOscuro;
        RenderSettings.ambientIntensity = 1.0f;
        RenderSettings.reflectionIntensity = 0.06f;
        RenderSettings.subtractiveShadowColor = new Color(0.015f, 0.020f, 0.035f, 1f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorNocheProfunda;
        RenderSettings.fogDensity = 0.036f;

        foreach (Camera cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
        {
            if (cam == null) continue;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = colorNocheProfunda;
            UniversalAdditionalCameraData uacd = cam.GetComponent<UniversalAdditionalCameraData>();
            if (uacd == null) uacd = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            if (uacd != null) uacd.renderPostProcessing = true;
        }

        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
        {
            if (l != null && l.type == LightType.Directional)
            {
                l.color = new Color(0.04f, 0.05f, 0.09f, 1f);
                l.intensity = 0.01f;
            }
        }

        AsegurarVolumenPostProcesoTerror(null);
        PulirMaterialesPBRCasa();
    }

    public static void AsegurarVolumenPostProcesoTerror(VolumeProfile perfilSerializado = null)
    {
        GameObject objVol = GameObject.Find("Volumen_PostProceso_Terror_VR");
        if (objVol == null)
            objVol = new GameObject("Volumen_PostProceso_Terror_VR");
        objVol.layer = 0;

        Volume vol = objVol.GetComponent<Volume>();
        if (vol == null)
            vol = objVol.AddComponent<Volume>();

        vol.isGlobal = true;
        vol.priority = 10f;
        vol.weight = 1f;

        if (perfilSerializado != null)
            vol.sharedProfile = perfilSerializado;
        else if (vol.sharedProfile == null)
            vol.sharedProfile = ScriptableObject.CreateInstance<VolumeProfile>();

        AplicarParametrosVolumenTerror(vol.sharedProfile);
    }

    public static void AplicarParametrosVolumenTerror(VolumeProfile profile)
    {
        if (profile == null) return;

        if (!profile.TryGet(out Tonemapping tone))
            tone = profile.Add<Tonemapping>(true);
        tone.active = true;
        tone.mode.Override(TonemappingMode.Neutral);

        if (!profile.TryGet(out ColorAdjustments colorAdj))
            colorAdj = profile.Add<ColorAdjustments>(true);
        colorAdj.active = true;
        colorAdj.postExposure.Override(0.08f);
        colorAdj.contrast.Override(18f);
        colorAdj.saturation.Override(-14f);
        colorAdj.colorFilter.Override(new Color(0.93f, 0.96f, 1.0f, 1f));

        if (!profile.TryGet(out Vignette vig))
            vig = profile.Add<Vignette>(true);
        vig.active = true;
        vig.intensity.Override(0.22f);
        vig.smoothness.Override(0.42f);
        vig.color.Override(new Color(0.01f, 0.01f, 0.02f, 1f));
    }

    public static void PulirMaterialesPBRCasa()
    {
        if (materialesCasaPulidos && Application.isPlaying) return;
        GameObject house = GameObject.Find("House");
        if (house == null) return;

        HashSet<Material> visitados = new HashSet<Material>();
        foreach (Renderer r in house.GetComponentsInChildren<Renderer>(true))
        {
            if (r == null) continue;
            Material[] mats = r.sharedMaterials;
            if (mats == null) continue;

            for (int i = 0; i < mats.Length; i++)
            {
                Material m = mats[i];
                if (m == null || !visitados.Add(m)) continue;
                string mn = (m.name ?? "").ToLowerInvariant();
                if (mn.StartsWith("mat_") || mn.StartsWith("glass_") || mn.Contains("emissor")) continue;
                if (!m.HasProperty("_Smoothness")) continue;

                float smoothness = m.GetFloat("_Smoothness");
                if (mn.Contains("wall") || mn.Contains("plaster") || mn.Contains("paint") || mn.Contains("ceiling") ||
                    mn.Contains("roof") || mn.Contains("fabric") || mn.Contains("cloth") || mn.Contains("sofa") ||
                    mn.Contains("armchair") || mn.Contains("bed") || mn.Contains("pillow") || mn.Contains("carpet") ||
                    mn.Contains("rug") || mn.Contains("curtain") || mn.Contains("paper") || mn.Contains("book") ||
                    mn.Contains("magazine") || mn.Contains("grass") || mn.Contains("soil") || mn.Contains("brick") ||
                    mn.Contains("concrete") || mn.Contains("fence"))
                {
                    smoothness = 0.12f;
                }
                else if (mn.Contains("wood") || mn.Contains("floor") || mn.Contains("parquet") || mn.Contains("door") ||
                         mn.Contains("table") || mn.Contains("cabinet") || mn.Contains("wardrobe") || mn.Contains("drawer") ||
                         mn.Contains("shelv") || mn.Contains("cupboard") || mn.Contains("frame") || mn.Contains("stair"))
                {
                    smoothness = 0.35f;
                }
                else if (mn.Contains("porcelain") || mn.Contains("ceramic") || mn.Contains("toilet") || mn.Contains("washbasin") ||
                         mn.Contains("bathtub") || mn.Contains("sink") || mn.Contains("fridge") || mn.Contains("refrigerator") ||
                         mn.Contains("microwave") || mn.Contains("washing") || mn.Contains("metal") || mn.Contains("chrome") ||
                         mn.Contains("steel") || mn.Contains("electronics"))
                {
                    smoothness = 0.68f;
                }
                else if (smoothness > 0.42f)
                {
                    smoothness = 0.26f;
                }

                m.SetFloat("_Smoothness", smoothness);
            }
        }
        materialesCasaPulidos = Application.isPlaying;
    }

    public static PuertaAutoCierre RestaurarPuertaLavanderiaFaltante()
    {
        GameObject house = GameObject.Find("House");
        if (house == null) return null;

        // Verificar si ya existe Door_007
        foreach (Transform t in house.GetComponentsInChildren<Transform>(true))
        {
            if (t != null && t.name == "Door_007" && !PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(t))
            {
                PuertaAutoCierre pExistente = t.GetComponent<PuertaAutoCierre>();
                if (pExistente == null) pExistente = t.gameObject.AddComponent<PuertaAutoCierre>();
                pExistente.CalcularBisagraYHitboxPositivo();
                return pExistente;
            }
        }

        // Buscar Door_001 (misma orientación R=(-90,0,0) y escala S=(100,100,100) que el marco Door_frame_005 de Lavandería)
        Transform plantillaDoor001 = null;
        Transform marcoLavanderia = null;
        foreach (Transform t in house.GetComponentsInChildren<Transform>(true))
        {
            if (t == null || PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(t)) continue;
            if (t.name == "Door_001") plantillaDoor001 = t;
            else if (t.name == "Door_frame_005") marcoLavanderia = t;
        }

        if (plantillaDoor001 == null) return null;

        GameObject nuevaPuerta = Object.Instantiate(plantillaDoor001.gameObject, plantillaDoor001.parent);
        nuevaPuerta.name = "Door_007";
        nuevaPuerta.SetActive(true);

        // Posición exacta encajada en Door_frame_005 (X=[16.9735, 18.0009], Y=[0.3979, 2.9376], Z=-5.6047)
        if (marcoLavanderia != null)
        {
            Vector3 pMarco = marcoLavanderia.position;
            nuevaPuerta.transform.position = new Vector3(pMarco.x - 0.4391f, pMarco.y - 0.2246f, pMarco.z);
        }
        else
        {
            nuevaPuerta.transform.position = new Vector3(17.0297f, 1.6615f, -5.6047f);
        }

        nuevaPuerta.transform.localRotation = plantillaDoor001.localRotation;
        nuevaPuerta.transform.localScale = plantillaDoor001.localScale;

        PuertaAutoCierre compPuerta = nuevaPuerta.GetComponent<PuertaAutoCierre>();
        if (compPuerta == null)
            compPuerta = nuevaPuerta.AddComponent<PuertaAutoCierre>();

        PuertaAutoCierre puertaRef = plantillaDoor001.GetComponent<PuertaAutoCierre>();
        if (puertaRef != null)
        {
            compPuerta.sonidoAbrir = puertaRef.sonidoAbrir;
            compPuerta.sonidoCerrar = puertaRef.sonidoCerrar;
            compPuerta.sonidoAbrirAnomalia = puertaRef.sonidoAbrirAnomalia;
            compPuerta.sonidoAzotar = puertaRef.sonidoCerrar;
        }

        compPuerta.anguloAbierta = 90f;
        compPuerta.CalcularBisagraYHitboxPositivo();

        ObjetoAnomalia anom = nuevaPuerta.GetComponent<ObjetoAnomalia>();
        if (anom == null)
            anom = nuevaPuerta.AddComponent<ObjetoAnomalia>();

        anom.nombreCuarto = "Laundry";
        if (anom.posiblesVariantes == null)
            anom.posiblesVariantes = new List<VarianteAnomalia>();
        anom.posiblesVariantes.Clear();
        anom.posiblesVariantes.Add(new VarianteAnomalia
        {
            nombreDescriptivo = "Puerta de Lavandería se abre sola (Unknown)",
            tipo = TipoAnomalia.Unknown,
            puertaQueSeAbreSola = compPuerta
        });

        return compPuerta;
    }

    public static Material ObtenerMaterialVidrioTransparente()
    {
        if (materialVidrioTransparente != null)
            return materialVidrioTransparente;

        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        materialVidrioTransparente = new Material(sh)
        {
            name = "Glass_Transparente_VR"
        };

        ConfigurarMaterialComoVidrioURP(materialVidrioTransparente);
        return materialVidrioTransparente;
    }

    public static void ConfigurarMaterialComoVidrioURP(Material mat)
    {
        if (mat == null) return;

        Color colorCristal = new Color(0.76f, 0.88f, 0.95f, 0.16f);
        mat.SetColor("_BaseColor", colorCristal);
        mat.color = colorCristal;

        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_ZWrite", 0f);
        mat.SetFloat("_AlphaClip", 0f);
        mat.SetFloat("_Smoothness", 0.92f);
        mat.SetFloat("_Metallic", 0.08f);
        mat.SetFloat("_Cull", 0f);

        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.renderQueue = (int)RenderQueue.Transparent;
        mat.SetOverrideTag("RenderType", "Transparent");
    }

    public static int HacerVentanasTransparentes()
    {
        GameObject house = GameObject.Find("House");
        if (house == null) return 0;

        Material vidrio = ObtenerMaterialVidrioTransparente();
        int cristalesActualizados = 0;

        foreach (MeshRenderer mr in house.GetComponentsInChildren<MeshRenderer>(true))
        {
            if (mr == null) continue;
            string objName = mr.gameObject.name.ToLowerInvariant();
            if (objName.Contains("luzdedia_unknown")) continue;

            Material[] mats = mr.sharedMaterials;
            bool modificado = false;

            if (objName.StartsWith("glass"))
            {
                for (int i = 0; i < mats.Length; i++)
                {
                    mats[i] = vidrio;
                    modificado = true;
                }
            }
            else
            {
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;
                    string matName = mats[i].name.ToLowerInvariant();
                    if (matName.Contains("glass") || matName == "windows" || matName.StartsWith("windows "))
                    {
                        ConfigurarMaterialComoVidrioURP(mats[i]);
                        mats[i] = vidrio;
                        modificado = true;
                    }
                }
            }

            if (modificado)
            {
                mr.sharedMaterials = mats;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                cristalesActualizados++;
            }
        }

        return cristalesActualizados;
    }

    public static void ConstruirBarrerasLimitesMapa()
    {
        GameObject house = GameObject.Find("House");
        if (house == null) return;

        // Buscar Fence_003 (la valla perimetral de la casa: X=[7.57, 28.09], Y=[-0.31, 1.86], Z=[-24.22, 10.70])
        MeshRenderer fenceRenderer = null;
        foreach (MeshRenderer mr in house.GetComponentsInChildren<MeshRenderer>(true))
        {
            if (mr != null && mr.gameObject.name == "Fence_003")
            {
                fenceRenderer = mr;
                break;
            }
        }

        float minX = 7.61f;
        float maxX = 28.03f;
        float minZ = -24.17f;
        float maxZ = 9.25f; // Justo antes de los botes de basura y la calle para cerrar el jardín delantero con vallas

        float centroX = (minX + maxX) * 0.5f;
        float centroZ = (minZ + maxZ) * 0.5f;
        float anchoX = (maxX - minX);
        float largoZ = (maxZ - minZ);
        float alturaCollider = 6.0f;
        float centroY = 2.5f;
        float grosor = 0.25f;

        GameObject contenedor = GameObject.Find("Contenedor_Barreras_Mapa");
        if (contenedor == null)
            contenedor = new GameObject("Contenedor_Barreras_Mapa");

        // Limpiar barreras antiguas si tenían otros nombres
        for (int i = contenedor.transform.childCount - 1; i >= 0; i--)
        {
            Transform ch = contenedor.transform.GetChild(i);
            if (ch != null && ch.name.StartsWith("Barrera_"))
                Object.DestroyImmediate(ch.gameObject);
        }

        // 1. Valla visual + collider en el frente (cerrando el jardín delantero y la entrada de autos de X=7.57 a X=28.09 en Z=9.25)
        CrearOActualizarVallaVisibleConCollider(
            contenedor.transform,
            "Valla_Limite_Frente",
            new Vector3(centroX, 0.775f, maxZ),
            new Vector3(anchoX + 0.12f, 2.17f, 0.09f),
            alturaCollider,
            fenceRenderer != null ? fenceRenderer.sharedMaterials : null);

        // 2. Colliders físicos alineados exactamente con las vallas reales existentes de los lados y del patio trasero
        CrearOActualizarMuroCollider(contenedor.transform, "Valla_Collider_Izquierda",
            new Vector3(minX, centroY, centroZ),
            new Vector3(grosor, alturaCollider, largoZ + 0.5f));

        CrearOActualizarMuroCollider(contenedor.transform, "Valla_Collider_Derecha",
            new Vector3(maxX, centroY, centroZ),
            new Vector3(grosor, alturaCollider, largoZ + 0.5f));

        CrearOActualizarMuroCollider(contenedor.transform, "Valla_Collider_Atras",
            new Vector3(centroX, centroY, minZ),
            new Vector3(anchoX + 0.5f, alturaCollider, grosor));
    }

    private static void CrearOActualizarVallaVisibleConCollider(
        Transform padre,
        string nombre,
        Vector3 posicion,
        Vector3 tamanoMalla,
        float alturaCollider,
        Material[] materialesValla)
    {
        Transform hijo = padre.Find(nombre);
        if (hijo == null)
        {
            GameObject obj = new GameObject(nombre);
            obj.layer = 0;
            hijo = obj.transform;
            hijo.SetParent(padre, false);
        }

        hijo.position = posicion;
        hijo.rotation = Quaternion.identity;
        hijo.localScale = Vector3.one;

        MeshFilter mf = hijo.GetComponent<MeshFilter>();
        if (mf == null) mf = hijo.gameObject.AddComponent<MeshFilter>();

        MeshRenderer mr = hijo.GetComponent<MeshRenderer>();
        if (mr == null) mr = hijo.gameObject.AddComponent<MeshRenderer>();

        mf.sharedMesh = CrearMallaVallafrontal(tamanoMalla.x, tamanoMalla.y, tamanoMalla.z);

        if (materialesValla != null && materialesValla.Length > 0)
        {
            mr.sharedMaterials = new Material[] { materialesValla[0] };
        }
        else
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material matMadera = new Material(sh);
            matMadera.SetColor("_BaseColor", new Color(0.28f, 0.20f, 0.14f, 1f));
            matMadera.color = new Color(0.28f, 0.20f, 0.14f, 1f);
            mr.sharedMaterial = matMadera;
        }

        BoxCollider bc = hijo.GetComponent<BoxCollider>();
        if (bc == null) bc = hijo.gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = false;
        bc.center = new Vector3(0f, (alturaCollider - tamanoMalla.y) * 0.5f, 0f);
        bc.size = new Vector3(tamanoMalla.x, alturaCollider, Mathf.Max(tamanoMalla.z, 0.35f));
        bc.enabled = true;
    }

    private static Mesh CrearMallaVallafrontal(float anchoX, float altoY, float grosorZ)
    {
        float hx = anchoX * 0.5f;
        float hy = altoY * 0.5f;
        float hz = grosorZ * 0.5f;

        // Repetición UV horizontal proporcional al largo de la valla para que los tablones se vean idénticos a Fence_003
        float repeticionU = Mathf.Max(1f, anchoX / 2.2f);

        Vector3[] vertices = new Vector3[]
        {
            // Cara trasera (-Z, mirando hacia la casa)
            new Vector3(-hx, -hy, -hz), new Vector3( hx, -hy, -hz), new Vector3( hx,  hy, -hz), new Vector3(-hx,  hy, -hz),
            // Cara delantera (+Z, mirando hacia la calle)
            new Vector3( hx, -hy,  hz), new Vector3(-hx, -hy,  hz), new Vector3(-hx,  hy,  hz), new Vector3( hx,  hy,  hz),
            // Cara superior (+Y)
            new Vector3(-hx,  hy, -hz), new Vector3( hx,  hy, -hz), new Vector3( hx,  hy,  hz), new Vector3(-hx,  hy,  hz),
            // Lateral izquierdo (-X)
            new Vector3(-hx, -hy,  hz), new Vector3(-hx, -hy, -hz), new Vector3(-hx,  hy, -hz), new Vector3(-hx,  hy,  hz),
            // Lateral derecho (+X)
            new Vector3( hx, -hy, -hz), new Vector3( hx, -hy,  hz), new Vector3( hx,  hy,  hz), new Vector3( hx,  hy, -hz)
        };

        Vector2[] uvs = new Vector2[]
        {
            new Vector2(0f, 0f), new Vector2(repeticionU, 0f), new Vector2(repeticionU, 1f), new Vector2(0f, 1f),
            new Vector2(0f, 0f), new Vector2(repeticionU, 0f), new Vector2(repeticionU, 1f), new Vector2(0f, 1f),
            new Vector2(0f, 0f), new Vector2(repeticionU, 0f), new Vector2(repeticionU, 0.1f), new Vector2(0f, 0.1f),
            new Vector2(0f, 0f), new Vector2(0.1f, 0f), new Vector2(0.1f, 1f), new Vector2(0f, 1f),
            new Vector2(0f, 0f), new Vector2(0.1f, 0f), new Vector2(0.1f, 1f), new Vector2(0f, 1f)
        };

        int[] tris = new int[]
        {
            0, 3, 2,  0, 2, 1,
            4, 7, 6,  4, 6, 5,
            8, 11, 10, 8, 10, 9,
            12, 15, 14, 12, 14, 13,
            16, 19, 18, 16, 18, 17
        };

        Mesh m = new Mesh { name = "Malla_Valla_Frente_VR" };
        m.vertices = vertices;
        m.uv = uvs;
        m.triangles = tris;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    private static void CrearOActualizarMuroCollider(Transform padre, string nombre, Vector3 posicion, Vector3 tamano)
    {
        Transform hijo = padre.Find(nombre);
        if (hijo == null)
        {
            GameObject obj = new GameObject(nombre);
            obj.layer = 0;
            hijo = obj.transform;
            hijo.SetParent(padre, false);
        }

        hijo.position = posicion;
        hijo.rotation = Quaternion.identity;
        hijo.localScale = Vector3.one;

        BoxCollider bc = hijo.GetComponent<BoxCollider>();
        if (bc == null)
            bc = hijo.gameObject.AddComponent<BoxCollider>();

        bc.isTrigger = false;
        bc.center = Vector3.zero;
        bc.size = tamano;
        bc.enabled = true;
    }

    private const string NombreContenedorCollidersMuebles = "Contenedor_Colliders_Muebles_VR";

    /// <summary>
    /// Agrega colliders sólidos con escala positiva (1,1,1) en espacio mundial a todos los muebles grandes,
    /// descomponiendo la cocina y sofás en L en celdas reales para jamás crear una pared invisible en los pasillos.
    /// </summary>
    public static int AsegurarCollidersMueblesTangibles()
    {
        GameObject houseColliders = GameObject.Find("House_Colliders");
        if (houseColliders != null)
        {
            foreach (Transform tc in houseColliders.GetComponentsInChildren<Transform>(true))
            {
                if (tc != null && tc.name.Equals("colliders_014", System.StringComparison.OrdinalIgnoreCase))
                {
                    foreach (Collider c in tc.GetComponents<Collider>())
                        c.enabled = false;
                }
            }
        }

        GameObject house = GameObject.Find("House");
        if (house == null) return 0;

        GameObject contenedor = GameObject.Find(NombreContenedorCollidersMuebles);
        if (contenedor == null)
            contenedor = new GameObject(NombreContenedorCollidersMuebles);
        contenedor.transform.position = Vector3.zero;
        contenedor.transform.rotation = Quaternion.identity;
        contenedor.transform.localScale = Vector3.one;

        // Limpiar cualquier collider antiguo con escala negativa heredada del FBX bajo House
        List<GameObject> collidersAntiguos = new List<GameObject>();
        foreach (Transform t in house.GetComponentsInChildren<Transform>(true))
        {
            if (t == null) continue;
            if (t.name == "Collider_Mueble_Solido")
                collidersAntiguos.Add(t.gameObject);
        }
        for (int i = 0; i < collidersAntiguos.Count; i++)
        {
            if (collidersAntiguos[i] == null) continue;
            if (Application.isPlaying) Object.Destroy(collidersAntiguos[i]);
            else Object.DestroyImmediate(collidersAntiguos[i]);
        }

        // Limpiar colliders rectos previos en el contenedor (conservando Collider_L_* pre-horneados si la malla no es legible en runtime Android)
        List<GameObject> paraBorrar = new List<GameObject>();
        HashSet<string> prefijosLSerializados = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < contenedor.transform.childCount; i++)
        {
            Transform ch = contenedor.transform.GetChild(i);
            if (ch == null) continue;
            if (ch.name.StartsWith("Collider_L_"))
            {
                int sep = ch.name.LastIndexOf('_');
                if (sep > "Collider_L_".Length)
                    prefijosLSerializados.Add(ch.name.Substring(0, sep));
            }
            else
            {
                paraBorrar.Add(ch.gameObject);
            }
        }
        for (int i = 0; i < paraBorrar.Count; i++)
        {
            if (Application.isPlaying) Object.Destroy(paraBorrar[i]);
            else Object.DestroyImmediate(paraBorrar[i]);
        }

        int mueblesProcesados = 0;
        int idxMueble = 0;

        foreach (Transform t in house.GetComponentsInChildren<Transform>(true))
        {
            if (t == null || !t.gameObject.activeInHierarchy) continue;
            if (PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(t)) continue;

            string n = t.name.ToLowerInvariant();
            if (n.Contains("hitbox_vr") || n.Contains("collider_mueble") || n.Contains("clonmimic") || n.Contains("espejo_"))
                continue;

            if (!EsMuebleSolidoTangible(n))
                continue;

            MeshRenderer mr = t.GetComponent<MeshRenderer>();
            if (mr == null || !mr.enabled) continue;

            // Quitar cualquier MeshCollider previo de la forma en L si existía para evitar inconsistencias
            MeshCollider mcExistente = t.GetComponent<MeshCollider>();
            if (mcExistente != null && mcExistente.enabled)
                mcExistente.enabled = false;

            Bounds b = mr.bounds;
            if (b.size.x < 0.22f || b.size.y < 0.20f || b.size.z < 0.22f)
                continue;

            bool esFormaEnL = n == "kitchen" || n.StartsWith("armchair");
            if (esFormaEnL)
            {
                string prefijoL = "Collider_L_" + t.name.Trim();
                MeshFilter mf = t.GetComponent<MeshFilter>();
                bool puedeLeerMalla = mf != null && mf.sharedMesh != null && (!Application.isPlaying || mf.sharedMesh.isReadable);

                if (puedeLeerMalla)
                {
                    EliminarHijosConPrefijo(contenedor.transform, prefijoL + "_");
                    CrearCollidersDesdeMallaEnCeldas(contenedor.transform, prefijoL, t, mf.sharedMesh, b);
                    mueblesProcesados++;
                }
                else if (prefijosLSerializados.Contains(prefijoL))
                {
                    // Conservar los colliders exactos horneados previamente en el Editor
                    mueblesProcesados++;
                }
                else
                {
                    float fondoBrazo = n == "kitchen" ? 0.62f : 0.82f;
                    CrearCollidersBrazosPerimetralesEnL(contenedor.transform, prefijoL, b, fondoBrazo);
                    mueblesProcesados++;
                }
                idxMueble++;
                continue;
            }

            float margenXZ = n.StartsWith("chair") ? 0.05f : 0.03f;
            Vector3 tamano = new Vector3(
                Mathf.Max(0.18f, b.size.x - margenXZ * 2f),
                Mathf.Max(0.20f, b.size.y - 0.02f),
                Mathf.Max(0.18f, b.size.z - margenXZ * 2f)
            );
            CrearBoxColliderMuebleEnMundo(contenedor.transform, $"Collider_Mueble_{idxMueble}_{t.name}", b.center, tamano);
            idxMueble++;
            mueblesProcesados++;
        }

        return mueblesProcesados;
    }

    private static void EliminarHijosConPrefijo(Transform padre, string prefijo)
    {
        for (int i = padre.childCount - 1; i >= 0; i--)
        {
            Transform ch = padre.GetChild(i);
            if (ch != null && ch.name.StartsWith(prefijo))
            {
                if (Application.isPlaying) Object.Destroy(ch.gameObject);
                else Object.DestroyImmediate(ch.gameObject);
            }
        }
    }

    private static void CrearBoxColliderMuebleEnMundo(Transform padre, string nombre, Vector3 centroMundial, Vector3 tamano)
    {
        GameObject colObj = new GameObject(nombre);
        colObj.layer = 0;
        colObj.transform.SetParent(padre, false);
        colObj.transform.position = centroMundial;
        colObj.transform.rotation = Quaternion.identity;
        colObj.transform.localScale = Vector3.one;

        BoxCollider bc = colObj.AddComponent<BoxCollider>();
        bc.isTrigger = false;
        bc.center = Vector3.zero;
        bc.size = tamano;
        bc.enabled = true;
    }

    private static void CrearCollidersDesdeMallaEnCeldas(Transform padre, string prefijo, Transform t, Mesh mesh, Bounds b)
    {
        Vector3[] verts = mesh.vertices;
        int[] tris = mesh.triangles;
        if (verts == null || verts.Length == 0)
            return;

        const float cell = 0.28f;
        int nx = Mathf.Clamp(Mathf.CeilToInt(b.size.x / cell), 1, 24);
        int nz = Mathf.Clamp(Mathf.CeilToInt(b.size.z / cell), 1, 24);
        bool[,] ocupado = new bool[nx, nz];
        float dx = b.size.x / nx;
        float dz = b.size.z / nz;

        void MarcarPunto(Vector3 wp)
        {
            int ix = Mathf.Clamp(Mathf.FloorToInt((wp.x - b.min.x) / dx), 0, nx - 1);
            int iz = Mathf.Clamp(Mathf.FloorToInt((wp.z - b.min.z) / dz), 0, nz - 1);
            ocupado[ix, iz] = true;
        }

        for (int i = 0; i < verts.Length; i++)
            MarcarPunto(t.TransformPoint(verts[i]));

        if (tris != null)
        {
            for (int i = 0; i + 2 < tris.Length; i += 3)
            {
                Vector3 v0 = t.TransformPoint(verts[tris[i]]);
                Vector3 v1 = t.TransformPoint(verts[tris[i + 1]]);
                Vector3 v2 = t.TransformPoint(verts[tris[i + 2]]);
                MarcarPunto((v0 + v1 + v2) / 3f);
                MarcarPunto((v0 + v1) * 0.5f);
                MarcarPunto((v1 + v2) * 0.5f);
                MarcarPunto((v2 + v0) * 0.5f);
            }
        }

        // Fusión codiciosa en rectángulos mínimos para mantener muy pocos colliders sin cubrir huecos vacíos
        bool[,] visitado = new bool[nx, nz];
        int creado = 0;
        for (int z = 0; z < nz; z++)
        {
            for (int x = 0; x < nx; x++)
            {
                if (!ocupado[x, z] || visitado[x, z]) continue;

                int xEnd = x;
                while (xEnd + 1 < nx && ocupado[xEnd + 1, z] && !visitado[xEnd + 1, z])
                    xEnd++;

                int zEnd = z;
                bool expandirZ = true;
                while (expandirZ && zEnd + 1 < nz)
                {
                    for (int xx = x; xx <= xEnd; xx++)
                    {
                        if (!ocupado[xx, zEnd + 1] || visitado[xx, zEnd + 1])
                        {
                            expandirZ = false;
                            break;
                        }
                    }
                    if (expandirZ) zEnd++;
                }

                for (int zz = z; zz <= zEnd; zz++)
                    for (int xx = x; xx <= xEnd; xx++)
                        visitado[xx, zz] = true;

                float xMinR = b.min.x + x * dx + 0.015f;
                float xMaxR = b.min.x + (xEnd + 1) * dx - 0.015f;
                float zMinR = b.min.z + z * dz + 0.015f;
                float zMaxR = b.min.z + (zEnd + 1) * dz - 0.015f;
                float sxR = Mathf.Max(0.16f, xMaxR - xMinR);
                float szR = Mathf.Max(0.16f, zMaxR - zMinR);

                Vector3 centro = new Vector3((xMinR + xMaxR) * 0.5f, b.center.y, (zMinR + zMaxR) * 0.5f);
                Vector3 tam = new Vector3(sxR, Mathf.Max(0.20f, b.size.y - 0.02f), szR);
                CrearBoxColliderMuebleEnMundo(padre, $"{prefijo}_{creado++}", centro, tam);
            }
        }
    }

    private static void CrearCollidersBrazosPerimetralesEnL(Transform padre, string prefijo, Bounds b, float fondoBrazo)
    {
        float yH = Mathf.Max(0.20f, b.size.y - 0.02f);
        float fx = Mathf.Min(fondoBrazo, b.size.x * 0.45f);
        float fz = Mathf.Min(fondoBrazo, b.size.z * 0.45f);

        bool muroMinX = HayMuroEnBorde(new Vector3(b.min.x, b.center.y, b.center.z), Vector3.left);
        bool muroMaxX = HayMuroEnBorde(new Vector3(b.max.x, b.center.y, b.center.z), Vector3.right);
        bool muroMinZ = HayMuroEnBorde(new Vector3(b.center.x, b.center.y, b.min.z), Vector3.back);
        bool muroMaxZ = HayMuroEnBorde(new Vector3(b.center.x, b.center.y, b.max.z), Vector3.forward);

        int idx = 0;
        if (!muroMinX && !muroMaxX) muroMaxX = true;
        if (!muroMinZ && !muroMaxZ) muroMinZ = true;

        if (muroMaxX)
            CrearBoxColliderMuebleEnMundo(padre, $"{prefijo}_{idx++}", new Vector3(b.max.x - fx * 0.5f, b.center.y, b.center.z), new Vector3(fx, yH, b.size.z - 0.04f));
        else if (muroMinX)
            CrearBoxColliderMuebleEnMundo(padre, $"{prefijo}_{idx++}", new Vector3(b.min.x + fx * 0.5f, b.center.y, b.center.z), new Vector3(fx, yH, b.size.z - 0.04f));

        if (muroMinZ)
            CrearBoxColliderMuebleEnMundo(padre, $"{prefijo}_{idx++}", new Vector3(b.center.x, b.center.y, b.min.z + fz * 0.5f), new Vector3(b.size.x - 0.04f, yH, fz));
        else if (muroMaxZ)
            CrearBoxColliderMuebleEnMundo(padre, $"{prefijo}_{idx++}", new Vector3(b.center.x, b.center.y, b.max.z - fz * 0.5f), new Vector3(b.size.x - 0.04f, yH, fz));
    }

    private static bool HayMuroEnBorde(Vector3 origen, Vector3 dir)
    {
        RaycastHit[] hits = Physics.RaycastAll(origen - dir * 0.12f, dir, 0.55f, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider c = hits[i].collider;
            if (c == null || c.isTrigger) continue;
            Transform p = c.transform;
            if (p.name.ToLowerInvariant().StartsWith("colliders") || (p.parent != null && p.parent.name == "House_Colliders"))
                return true;
        }
        return false;
    }

    private static bool EsMuebleSolidoTangible(string n)
    {
        // Excluir partes móviles / puertas / cajones / tapas / manijas / accesorios pequeños
        if (n.Contains("door") || n.Contains("drawer") || n.Contains("manija") ||
            n.Contains("tapa") || n.Contains("paper") || n.Contains("lamp") ||
            n.Contains("frame") || n.Contains("switch") || n.Contains("focus"))
            return false;

        // Sofás y sillones
        if (n.StartsWith("armchair") || n.StartsWith("sofa") || n.StartsWith("couch"))
            return true;

        // Camas, mesas y sillas
        if (n.StartsWith("bed_") || n == "bed" ||
            n.StartsWith("table") || n.StartsWith("flower_table") || n.StartsWith("tool_table") ||
            n.StartsWith("chair_"))
            return true;

        // Muebles grandes de almacenamiento (cómodas, roperos, alacenas, estanterías)
        if (n.StartsWith("wardrobe") || n.StartsWith("chest_drawers") ||
            n.StartsWith("cupboard") || n.StartsWith("shelving") ||
            n.StartsWith("tool_cabinet") || n.StartsWith("bathroom_cabinet"))
            return true;

        // Cocina y electrodomésticos pesados
        if (n == "kitchen" || n.StartsWith("kitchen_") ||
            n.StartsWith("refrigerator") || n == "stove" ||
            n == "washing_machine" || n == "washing_machine_02")
            return true;

        // Baño (tina, lavabos, inodoros, mamparas fijas de regadera, cestos de ropa)
        if (n == "bathtub" || n.StartsWith("washbasin_0") ||
            n.StartsWith("toilet_01") || n.StartsWith("glass_shower") ||
            n == "basket" || n == "basket_01")
            return true;

        // Garaje (podadora)
        if (n == "mower")
            return true;

        return false;
    }

    /// <summary>
    /// Elimina cualquier letrero de las paredes y conserva únicamente las placas identificadoras
    /// pegadas al ras en las puertas de RECÁMARA 1, RECÁMARA 2, RECÁMARA 3 y BAÑO.
    /// </summary>
    public static int ConstruirLetrerosHabitaciones()
    {
        GameObject contenedorMural = GameObject.Find("Contenedor_Placas_Habitaciones_VR");
        if (contenedorMural != null)
        {
            if (Application.isPlaying) Object.Destroy(contenedorMural);
            else Object.DestroyImmediate(contenedorMural);
        }

        GameObject house = GameObject.Find("House");
        if (house == null) return 0;

        Shader shLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (materialBasePlacaPuerta == null)
        {
            materialBasePlacaPuerta = new Material(shLit)
            {
                name = "Mat_PlacaNogalHabitacion_VR",
                color = new Color(0.11f, 0.08f, 0.06f, 1f)
            };
            materialBasePlacaPuerta.SetColor("_BaseColor", new Color(0.11f, 0.08f, 0.06f, 1f));
            if (materialBasePlacaPuerta.HasProperty("_Smoothness")) materialBasePlacaPuerta.SetFloat("_Smoothness", 0.32f);
        }
        if (materialBordeLatonPlaca == null)
        {
            materialBordeLatonPlaca = new Material(shLit)
            {
                name = "Mat_LatonCepilladoPlaca_VR",
                color = new Color(0.66f, 0.53f, 0.31f, 1f)
            };
            materialBordeLatonPlaca.SetColor("_BaseColor", new Color(0.66f, 0.53f, 0.31f, 1f));
            if (materialBordeLatonPlaca.HasProperty("_Metallic")) materialBordeLatonPlaca.SetFloat("_Metallic", 0.55f);
            if (materialBordeLatonPlaca.HasProperty("_Smoothness")) materialBordeLatonPlaca.SetFloat("_Smoothness", 0.45f);
        }

        (string nombrePuerta, string numero, string titulo)[] puertasPiso2 = new[]
        {
            ("Door_004", "1", "RECÁMARA 1"),
            ("Door_001", "2", "RECÁMARA 2"),
            ("Door_006", "3", "RECÁMARA 3"),
            ("Door_003", "",  "BAÑO"),
            ("Door_005", "",  "BAÑO")
        };

        Dictionary<string, Transform> puertasEnEscena = new Dictionary<string, Transform>(System.StringComparer.OrdinalIgnoreCase);

        foreach (Transform t in house.GetComponentsInChildren<Transform>(true))
        {
            if (t == null || PuertaAutoCierre.EsObjetoDeHouseCollidersOInvisible(t)) continue;
            if (t.name.StartsWith("Door_00"))
                puertasEnEscena[t.name.Trim()] = t;
        }

        int placasCreadas = 0;

        for (int i = 0; i < puertasPiso2.Length; i++)
        {
            var info = puertasPiso2[i];
            if (!puertasEnEscena.TryGetValue(info.nombrePuerta, out Transform puertaT) || puertaT == null)
                continue;

            MeshRenderer mrPuerta = puertaT.GetComponent<MeshRenderer>();
            if (mrPuerta == null) continue;

            PuertaAutoCierre pac = puertaT.GetComponent<PuertaAutoCierre>();
            bool estabaAbierta = pac != null && pac.estaAbierta;
            if (!estabaAbierta)
            {
                Bounds bp = mrPuerta.bounds;
                bool hojaDelgadaEnX = bp.size.x < bp.size.z;
                Vector3 ejeNormalHoja = hojaDelgadaEnX ? Vector3.right : Vector3.forward;
                float mitadGrosorHoja = (hojaDelgadaEnX ? bp.extents.x : bp.extents.z) + 0.0015f;
                Vector3 centroPlacaHoja = new Vector3(bp.center.x, bp.min.y + 1.54f, bp.center.z);

                string textoHoja = string.IsNullOrEmpty(info.numero)
                    ? info.titulo
                    : $"{info.numero}  ·  {info.titulo}";

                CrearPlacaDobleCaraEnPuerta(puertaT, "Placa_Identificadora_VR", centroPlacaHoja, ejeNormalHoja, mitadGrosorHoja, textoHoja, !string.IsNullOrEmpty(info.numero));
                placasCreadas++;
            }
        }

        return placasCreadas;
    }

    private static void CrearPlacaDobleCaraEnPuerta(
        Transform puertaT,
        string nombreRaiz,
        Vector3 centroMundial,
        Vector3 ejeNormal,
        float offsetCara,
        string texto,
        bool esRecamara)
    {
        Transform existente = puertaT.Find(nombreRaiz);
        if (existente != null)
        {
            if (Application.isPlaying) Object.Destroy(existente.gameObject);
            else Object.DestroyImmediate(existente.gameObject);
        }

        GameObject raiz = new GameObject(nombreRaiz);
        raiz.transform.position = centroMundial;
        raiz.transform.rotation = Quaternion.LookRotation(ejeNormal, Vector3.up);
        raiz.transform.localScale = Vector3.one;
        raiz.transform.SetParent(puertaT, true);

        Vector2 tam = esRecamara ? new Vector2(0.28f, 0.086f) : new Vector2(0.20f, 0.072f);
        CrearPlacaSimpleEnMundo(raiz.transform, "Cara_A", centroMundial + ejeNormal * offsetCara, ejeNormal, texto, tam);
        CrearPlacaSimpleEnMundo(raiz.transform, "Cara_B", centroMundial - ejeNormal * offsetCara, -ejeNormal, texto, tam);
    }

    private static void CrearPlacaSimpleEnMundo(
        Transform padre,
        string nombre,
        Vector3 posMundial,
        Vector3 normalFrente,
        string texto,
        Vector2 tamano)
    {
        Transform viejo = padre.Find(nombre);
        if (viejo != null)
        {
            if (Application.isPlaying) Object.Destroy(viejo.gameObject);
            else Object.DestroyImmediate(viejo.gameObject);
        }

        GameObject nodo = new GameObject(nombre);
        nodo.transform.position = posMundial;
        nodo.transform.rotation = Quaternion.LookRotation(normalFrente, Vector3.up);
        nodo.transform.localScale = Vector3.one;

        GameObject borde = GameObject.CreatePrimitive(PrimitiveType.Cube);
        borde.name = "Marco_Laton";
        Collider c1 = borde.GetComponent<Collider>();
        if (c1 != null) { if (Application.isPlaying) Object.Destroy(c1); else Object.DestroyImmediate(c1); }
        borde.transform.SetParent(nodo.transform, false);
        borde.transform.localPosition = Vector3.zero;
        borde.transform.localScale = new Vector3(tamano.x, tamano.y, 0.003f);
        MeshRenderer mrBorde = borde.GetComponent<MeshRenderer>();
        if (mrBorde != null)
        {
            mrBorde.sharedMaterial = materialBordeLatonPlaca;
            mrBorde.shadowCastingMode = ShadowCastingMode.Off;
        }

        GameObject fondo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fondo.name = "Base_Nogal";
        Collider c2 = fondo.GetComponent<Collider>();
        if (c2 != null) { if (Application.isPlaying) Object.Destroy(c2); else Object.DestroyImmediate(c2); }
        fondo.transform.SetParent(nodo.transform, false);
        fondo.transform.localPosition = new Vector3(0f, 0f, 0.0008f);
        fondo.transform.localScale = new Vector3(tamano.x - 0.012f, tamano.y - 0.012f, 0.003f);
        MeshRenderer mrFondo = fondo.GetComponent<MeshRenderer>();
        if (mrFondo != null)
        {
            mrFondo.sharedMaterial = materialBasePlacaPuerta;
            mrFondo.shadowCastingMode = ShadowCastingMode.Off;
        }

        GameObject txtObj = new GameObject("Texto_Placa_TMP");
        txtObj.transform.SetParent(nodo.transform, false);
        txtObj.transform.localPosition = new Vector3(0f, 0f, 0.0032f);
        txtObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        txtObj.transform.localScale = Vector3.one;

        TextMeshPro tmp = txtObj.AddComponent<TextMeshPro>();
        RectTransform rt = tmp.GetComponent<RectTransform>();
        if (rt != null) rt.sizeDelta = new Vector2(tamano.x - 0.018f, tamano.y - 0.014f);

        tmp.text = texto;
        tmp.fontSize = texto.Length > 8 ? 0.27f : 0.29f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.color = new Color(0.95f, 0.89f, 0.74f, 0.98f);
        Renderer rTmp = tmp.GetComponent<Renderer>();
        if (rTmp != null) rTmp.shadowCastingMode = ShadowCastingMode.Off;

        nodo.transform.SetParent(padre, true);
    }
}

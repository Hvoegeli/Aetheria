using System.Reflection;
using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Adds 2D lights to the placeholder Stonecradle scene if URP is the active
    /// pipeline. Lights match the colour-palette spec in
    /// docs/CONTENT/stonecradle.md (cool-blue ambient + warm amber localized at
    /// the inn + banked-fire orange at the forge + cool silver at the shrine).
    ///
    /// Reflection-based: this script compiles even when URP isn't imported,
    /// and silently no-ops if Light2D isn't available at runtime. Once URP
    /// lands and the project recompiles, lights start working on the next Play.
    /// </summary>
    public class SceneLights : MonoBehaviour
    {
        public void TryApply()
        {
            System.Type light2DType = ResolveType("UnityEngine.Rendering.Universal.Light2D");
            if (light2DType == null)
            {
                return;
            }

            CreateLight(light2DType, "GlobalLight", new Vector3(0, 0, 0),
                lightTypeIndex: 4 /* Global */,
                color: new Color(0.55f, 0.62f, 0.78f),
                intensity: 0.55f,
                innerRadius: 0f, outerRadius: 0f);

            CreateLight(light2DType, "InnLantern", new Vector3(-2.5f, -1.8f, 0),
                lightTypeIndex: 3 /* Point */,
                color: new Color(1f, 0.78f, 0.45f),
                intensity: 1.4f,
                innerRadius: 0.3f, outerRadius: 3.5f);

            CreateLight(light2DType, "ForgeGlow", new Vector3(2.4f, -2.0f, 0),
                lightTypeIndex: 3 /* Point */,
                color: new Color(1f, 0.55f, 0.30f),
                intensity: 1.2f,
                innerRadius: 0.2f, outerRadius: 2.8f);

            CreateLight(light2DType, "ShrineGlint", new Vector3(0f, -0.2f, 0),
                lightTypeIndex: 3 /* Point */,
                color: new Color(0.88f, 0.94f, 1f),
                intensity: 0.6f,
                innerRadius: 0.15f, outerRadius: 2.2f);
        }

        private void CreateLight(System.Type light2DType, string name, Vector3 worldPos,
            int lightTypeIndex, Color color, float intensity, float innerRadius, float outerRadius)
        {
            GameObject go = new GameObject(name);
            go.transform.position = worldPos;
            Component light = go.AddComponent(light2DType);

            TrySetField(light, "m_LightType", lightTypeIndex);
            TrySetField(light, "m_Color", color);
            TrySetField(light, "m_LightColor", color);
            TrySetField(light, "m_Intensity", intensity);
            TrySetField(light, "m_PointLightInnerRadius", innerRadius);
            TrySetField(light, "m_PointLightOuterRadius", outerRadius);
            TrySetField(light, "m_FalloffIntensity", 0.6f);
        }

        private void TrySetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (field == null) return;
            try
            {
                if (field.FieldType.IsEnum && value is int intVal)
                {
                    field.SetValue(target, System.Enum.ToObject(field.FieldType, intVal));
                }
                else
                {
                    field.SetValue(target, value);
                }
            }
            catch
            {
                // Field exists but type mismatch — silently skip (URP version drift tolerance).
            }
        }

        private static System.Type ResolveType(string fullName)
        {
            foreach (Assembly asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                System.Type t = asm.GetType(fullName);
                if (t != null) return t;
            }
            return null;
        }
    }
}

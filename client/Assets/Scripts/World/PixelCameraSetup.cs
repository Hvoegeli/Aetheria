using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aetheria.World
{
    /// <summary>
    /// Configures the main camera for HD-pixel-art isometric rendering:
    /// - Custom transparency-sort axis (0, 1, 0) so sprites Y-sort (back-row
    ///   sprites draw first; closer-to-camera sprites draw on top).
    /// - Optional PixelPerfectCamera (added via reflection so this script
    ///   compiles even if the package isn't loaded yet).
    /// </summary>
    public static class PixelCameraSetup
    {
        public static void Apply(Camera cam, int assetsPPU = 32, int refResolutionX = 480, int refResolutionY = 270)
        {
            if (cam == null) return;

            cam.orthographic = true;
            cam.backgroundColor = new Color(0.06f, 0.07f, 0.10f);

            cam.transparencySortMode = TransparencySortMode.CustomAxis;
            cam.transparencySortAxis = new Vector3(0f, 1f, 0f);

            GraphicsSettings.transparencySortMode = TransparencySortMode.CustomAxis;
            GraphicsSettings.transparencySortAxis = new Vector3(0f, 1f, 0f);

            System.Type ppcType = ResolveType("UnityEngine.U2D.PixelPerfectCamera");
            if (ppcType == null) return;

            Component existing = cam.GetComponent(ppcType);
            Component ppc = existing != null ? existing : cam.gameObject.AddComponent(ppcType);

            TrySetField(ppc, "m_AssetsPPU", assetsPPU);
            TrySetField(ppc, "m_RefResolutionX", refResolutionX);
            TrySetField(ppc, "m_RefResolutionY", refResolutionY);
            TrySetField(ppc, "m_CropFrameX", false);
            TrySetField(ppc, "m_CropFrameY", false);
            TrySetField(ppc, "m_GridSnapping", 0); // PixelSnapping
        }

        private static void TrySetField(object target, string fieldName, object value)
        {
            FieldInfo f = target.GetType().GetField(fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (f == null) return;
            try
            {
                if (f.FieldType.IsEnum && value is int intVal)
                {
                    f.SetValue(target, System.Enum.ToObject(f.FieldType, intVal));
                }
                else
                {
                    f.SetValue(target, value);
                }
            }
            catch { }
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

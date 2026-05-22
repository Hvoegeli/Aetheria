using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// The visual "job" a villager reads as. Drives a garment layer painted
    /// over the base procedural character body. Generic means no garment (just
    /// the base body colours), used for background townsfolk.
    /// </summary>
    public enum VillagerRole
    {
        Generic,
        Innkeeper,
        Smith,
        Priest,
        Farmer,
        Guard,
        Merchant,
    }

    /// <summary>
    /// A villager's full appearance: base body colours plus a role that selects
    /// a garment overlay (apron / leather apron / robe / belt / mail / coat).
    /// Consumed by <see cref="IsometricSpriteFactory.CreatePixelCharacter(VillagerOutfit)"/>.
    ///
    /// This is purely additive — the colour-based CreatePixelCharacter overload
    /// is unchanged, so existing NPC call sites keep compiling and rendering
    /// identically until they opt in by passing an outfit.
    ///
    /// §23: the Priest garment is a plain robe + hood with NO deity iconography.
    /// The pantheon is an open question; religious garb stays generic.
    /// </summary>
    public struct VillagerOutfit
    {
        public Color Skin;
        public Color Tunic;
        public Color Trousers;
        public Color Cape;

        /// <summary>Hair/helmet bar colour on the base body (was the old "helmet" arg).</summary>
        public Color Accent;

        /// <summary>Colour of the role garment overlay (apron, mail, coat, …).</summary>
        public Color Garment;

        public VillagerRole Role;

        /// <summary>
        /// Build an outfit from a named NPC's existing tuned colours plus a
        /// role. The garment colour is chosen centrally per role so call sites
        /// only need to declare the role.
        /// </summary>
        public static VillagerOutfit ForRole(VillagerRole role, Color skin, Color tunic,
            Color trousers, Color cape, Color accent)
        {
            VillagerOutfit o;
            o.Skin = skin;
            o.Tunic = tunic;
            o.Trousers = trousers;
            o.Cape = cape;
            o.Accent = accent;
            o.Role = role;
            o.Garment = GarmentColorFor(role, tunic);
            return o;
        }

        private static Color GarmentColorFor(VillagerRole role, Color tunic)
        {
            switch (role)
            {
                case VillagerRole.Innkeeper: return new Color(0.86f, 0.82f, 0.72f); // linen apron
                case VillagerRole.Smith: return new Color(0.32f, 0.22f, 0.14f);     // dark leather
                case VillagerRole.Priest: return tunic * 0.8f;                      // hood (a shade of the robe)
                case VillagerRole.Farmer: return new Color(0.30f, 0.20f, 0.12f);    // leather belt
                case VillagerRole.Guard: return new Color(0.62f, 0.64f, 0.70f);     // steel mail
                case VillagerRole.Merchant: return tunic * 0.7f;                    // coat panels
                default: return default;
            }
        }

        /// <summary>
        /// Deterministic palette variety for unnamed background villagers so a
        /// crowd doesn't look cloned. The same seed always yields the same
        /// villager (stable across reloads). Role is Generic (no garment).
        /// </summary>
        public static VillagerOutfit Generic(int variantSeed)
        {
            float skinT = Hash01(variantSeed, 101);
            Color skin = Color.Lerp(new Color(0.95f, 0.82f, 0.68f), new Color(0.50f, 0.36f, 0.26f), skinT);

            float hue = Hash01(variantSeed, 211);
            float sat = 0.25f + Hash01(variantSeed, 307) * 0.35f;
            float val = 0.45f + Hash01(variantSeed, 401) * 0.30f;
            Color tunic = Color.HSVToRGB(hue, sat, val);
            Color trousers = Color.HSVToRGB((hue + 0.5f) % 1f, sat * 0.7f, val * 0.6f);
            Color cape = Color.HSVToRGB((hue + 0.05f) % 1f, sat * 0.8f, val * 0.85f);

            float hairT = Hash01(variantSeed, 503);
            Color accent = Color.Lerp(new Color(0.20f, 0.15f, 0.10f), new Color(0.85f, 0.80f, 0.70f), hairT);

            VillagerOutfit o;
            o.Skin = skin;
            o.Tunic = tunic;
            o.Trousers = trousers;
            o.Cape = cape;
            o.Accent = accent;
            o.Garment = default;
            o.Role = VillagerRole.Generic;
            return o;
        }

        // Irrational-multiplier hash → stable [0,1) per (seed, salt) pair.
        private static float Hash01(int seed, int salt)
        {
            unchecked
            {
                int h = seed * 374761393 + salt * 668265263;
                h = (h ^ (h >> 13)) * 1274126177;
                h = h ^ (h >> 16);
                return ((h & 0x7fffffff) % 10000) / 10000f;
            }
        }
    }
}

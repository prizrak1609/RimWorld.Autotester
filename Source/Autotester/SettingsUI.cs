using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace Autotester
{
    public class SettingsUI : Mod
    {
        public static Settings Settings;

        public SettingsUI(ModContentPack content) : base(content)
        {
            // Load or initialize settings on startup
            Settings = GetSettings<Settings>();
        }

        // Returns the display name of your mod in the Mod Options list
        public override string SettingsCategory()
        {
            return "Autotester Forked";
        }

        // Draws the UI inside the Mod Options window
        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.CheckboxLabeled($"Spawn Mod Items:", ref Settings.SpawnModItems);

            listing.Gap(12f); // Spacing

            listing.CheckboxLabeled($"Open Mod Options:", ref Settings.OpenModOptions);

            listing.Gap(12f); // Spacing

            listing.CheckboxLabeled($"Generate Translation Template Per Mod:", ref Settings.GenerateTranslationTemplatePerMod);

            listing.Gap(12f); // Spacing

            listing.CheckboxLabeled($"Generate Translation Report:", ref Settings.GenerateTranslationReport);

            listing.Label($"Test Map Size: {Settings.MapSize}");
            IntRange range = new IntRange(Settings.MapSize);
            listing.IntRange(ref range, 100, 1000);
            Settings.MapSize = range.min;

            listing.Gap(12f); // Spacing

            if (listing.ButtonText("Reset"))
            {
                Settings.Reset();
            }

            listing.End();
            base.DoSettingsWindowContents(inRect);
        }
    }
}

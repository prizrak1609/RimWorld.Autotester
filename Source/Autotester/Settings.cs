using System;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using Verse;
using System.Xml.Serialization;

namespace Autotester
{
    public class Settings: ModSettings
    {
        public bool SpawnModItems = true;
        public bool OpenModOptions = false;
        public bool GenerateTranslationTemplatePerMod = false;
        public bool GenerateTranslationReport = false;
        public int MapSize = 100;

        public Settings()
        {
        }

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look(ref SpawnModItems, "GeelAutotesterForkedSpawnModItems", true);
            Scribe_Values.Look(ref OpenModOptions, "GeelAutotesterForkedOpenModOptions", false);
            Scribe_Values.Look(ref GenerateTranslationTemplatePerMod, "GeelAutotesterForkedGenerateTranslationTemplatePerMod", false);
            Scribe_Values.Look(ref GenerateTranslationReport, "GeelAutotesterForkedGenerateTranslationReport", false);
            Scribe_Values.Look(ref MapSize, "GeelAutotesterForkedMapSize", 100);
        }

        public void Reset()
        {
            SpawnModItems = true;
            OpenModOptions = false;
            GenerateTranslationTemplatePerMod = false;
            GenerateTranslationReport = false;
            MapSize = 100;
        }
    }
}

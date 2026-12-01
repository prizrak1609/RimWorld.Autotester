using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using Verse;

namespace Autotester;

public class Main : Mod
{
    public Main(ModContentPack content) : base(content)
    {
        Log.Message($"[Geel.Autotester.Forked]: for RimWorld 1.7");
        new Harmony("Geel.Autotester.Forked").PatchAll(Assembly.GetExecutingAssembly());
    }
}
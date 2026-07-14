using BepInEx;
using Nautilus.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Custom_Developer_Menu_BZ
{
    public class Config : JsonFile
    {
        public Config()
        {
        }

        string ConfigPath => Paths.ConfigPath + Path.DirectorySeparatorChar + Main.PLUGIN_NAME;
        public override string JsonFilePath => ConfigPath + Path.DirectorySeparatorChar + "config.json";

        public List<string> commands = new List<string> { "biomesignals", "bobthebuilder", "clearinventory", "day", "ency all", "exosuitarms", "exosuitupgrades", "fastbuild", "fastscan", "fastswim", "fasthatch", "fastgrow", "filterfast", "fly", "fog", "freecam", "ghost", "instagib", "invisible", "kill", "night", "noblueprints", "nocost", "nodamage", "noenergy", "nopressure", "noshadows", "nosurvival", "oxygen", "pdalog all", "radiation", "restorecyclops", "schedule", "seatruckupgrades", "shotgun", "showresources", "stopphototour", "target", "tooltipdebug", "unlock all", "unlockdoors", "vehicleupgrades", "warpforward", "weathergui" };

        public List<string> items = new List<string> { "Constructor", "PrecursorIonCrystal", "Tank", "Fins" };

        public Dictionary<string, Dictionary<string, Vector3>> teleportLocations = new Dictionary<string, Dictionary<string, Vector3>>
        {
            {"PrecursorTechGeneric", new Dictionary<string, Vector3>{
                {"Ency_PrecursorTechStatue", new Vector3(-252, -300, -611) },
                {"Ency_PrecursorTechModularMonument", new Vector3(-515, -140, -65) },
                {"Ency_PrecursorTechEnergyGenerators", new Vector3(-1235, 4, -240) },
                {"Ency_PrecursorTechFossilExcavation", new Vector3(409, -309, -641) },
                {"Ency_PrecursorTechGreenhouse", new Vector3(-874, 70, 260) },
                {"Ency_PrecursorTechGroundSampler_1", new Vector3(812, -490, -673) },
                {"Ency_PrecursorTechGroundSampler_2", new Vector3(812, -490, -673) },
                {"Ency_PrecursorTechExplorationSite", new Vector3(-239, 7, -788) },
                {"Ency_PrecursorTechFishTrap", new Vector3(396 ,-366, -864) },
                {"Ency_PrecursorTechMineralDistillery", new Vector3(32 ,-126, -470) },
                {"Ency_PrecursorTechObelisk_1", new Vector3(-706 ,-234, -607) },
                {"Ency_PrecursorTechObelisk_2", new Vector3(-326 ,-347, -448) },
                {"Ency_PrecursorTechSatellite", new Vector3(877 ,32, -618) },
                {"Ency_PrecursorTechWaterAnalyzer_1", new Vector3(195 ,-172, -30) },
                {"Ency_PrecursorTechWaterAnalyzer_2", new Vector3(250 ,-153, -425) },
                {"PrecursorCable", new Vector3(-1171 ,36 ,-43) },
            }},
        };

    }
}

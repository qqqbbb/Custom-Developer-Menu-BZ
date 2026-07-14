using HarmonyLib;
using Nautilus.Json.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;
using static ErrorMessage;

namespace Custom_Developer_Menu_BZ
{
    public class Patches
    {
        static List<GameObject> playerBases = new List<GameObject>();
        static int teleportPosArraySize;
        static bool firstRun = true;
        static Dictionary<string, string> baseEntrances = new Dictionary<string, string> {
            {"BaseRoomHatch", "BaseCorridorHatch/ExitPoint" },
            {"BaseCorridorHatch", "ExitPoint" },
            {"BaseLargeRoomHatch", "BaseCorridorHatch/ExitPoint" },
            {"BaseLargeRoomHatchShort","BaseCorridorHatch/ExitPoint" },
            {"BaseCorridorIShapeHatchSide","ExitPoint" },
        };
        static Transform lifepodDropExit;
        static Dictionary<string, Vector3> teleportPositionsToFix = new Dictionary<string, Vector3> {
            {"deeplilypads",  new Vector3(563, -481, -1060)},
            {"deltaisland",  new Vector3(-153, 7, -594)},
            {"introarea",  new Vector3(-295, 18, 253)},
            {"introicecave",  default},
            {"miningsite",  default},
            {"purplevents",  new Vector3(180, -21, -531)},
            {"sparsearctic",  new Vector3(305, -20, -22)},
        };

        public static void CleanUp()
        {
            firstRun = true;
            playerBases.Clear();
        }

        [HarmonyPatch(typeof(SubRoot))]
        public static class SubRoot_Patch
        {
            [HarmonyPostfix, HarmonyPatch("Start")]
            static void StartPostfix(SubRoot __instance)
            {
                //AddDebug(" SubRoot Start " + __instance.name);
                playerBases.Add(__instance.gameObject);
            }
        }

        [HarmonyPatch(typeof(uGUI_DeveloperPanel))]
        class uGUI_DeveloperPanel_Patch
        {
            static int teleportTabIndex;
            static List<TeleportPosition> newTeleportPositions = new List<TeleportPosition>();
            static Vector3 yMinus2 = new Vector3(0, -2, 0);

            [HarmonyPrefix, HarmonyPatch("AddTabs")]
            public static bool AwakePrefix(uGUI_DeveloperPanel __instance)
            {
                //AddDebug("AddTabs");
                //Main.logger.LogDebug("uGUI_DeveloperPanel  tabs " + __instance.tabs.Count);
                AddCommandsTab(__instance);
                AddGiveTab(__instance);
                __instance.AddStoryTab();
                __instance.AddGraphicsTab();
                AddTeleportTab(__instance);
                //__instance.AddPhotoToursTab();
                return false;
            }

            static void ShowTab(uGUI_DeveloperPanel devPanel, int tabIndex, bool show)
            {
                uGUI_DeveloperPanel.Tab tab = devPanel.tabs[tabIndex];
                tab.tab.SetActive(show);
            }

            static void AddCommandsTab(uGUI_DeveloperPanel devPanel)
            {
                int commandsIndex = devPanel.AddTab("Commands");
                foreach (string command in Main.config.commands)
                {
                    devPanel.AddConsoleCommandButton(commandsIndex, command, command, true);
                }
            }

            static void AddGiveTab(uGUI_DeveloperPanel devPanel)
            {
                int tabIndex = devPanel.AddTab("Give");
                devPanel.AddConsoleCommandButton(tabIndex, "spawn seatruck", "Seatruck", true);
                devPanel.AddConsoleCommandButton(tabIndex, "spawn exosuit", "Exosuit", true);
                devPanel.AddConsoleCommandButton(tabIndex, "spawn hoverbike", "Snowfox", true);
                devPanel.AddConsoleCommandButton(tabIndex, "tools", "Tools", true);
                //devPanel.AddConsoleCommandButton(tabIndex, "precursorkeys", "Precursor Keys", true);
                devPanel.AddConsoleCommandButton(tabIndex, "eggs", "Eggs", true);

                foreach (string techtype in Main.config.items)
                    devPanel.AddConsoleCommandButton(tabIndex, $"item {techtype}", techtype, true);
            }

            static void AddTeleportTab(uGUI_DeveloperPanel devPanel)
            {
                //newTeleportPositions = new List<TeleportPosition>();
                teleportTabIndex = devPanel.AddTab("Teleport");
                //List<TeleportPosition> defaultList = new List<TeleportPosition>(GotoConsoleCommand.main.data.locations);
                //defaultList.Sort((a, b) => a.name.CompareTo(b.name));
                if (firstRun)
                {
                    teleportPosArraySize = GotoConsoleCommand.main.data.locations.Length;
                    Main.logger.LogDebug("AddTeleportTab last Teleport location " + GotoConsoleCommand.main.data.locations[teleportPosArraySize - 1].name);
                }
                AddPlayerBases(devPanel);
                AddAlterra(devPanel);
                AddBiomes(devPanel);
                //AddOld(devPanel);
                AddPrecursor(devPanel);
                AddTechSites(devPanel);
                AddCrashedShip(devPanel);
                AddMargBases(devPanel);
                AddCustomLocations(devPanel);
                if (firstRun == false)
                {
                    Array.Resize(ref GotoConsoleCommand.main.data.locations, teleportPosArraySize);
                    Main.logger.LogDebug("AddTeleportTab Resize last Teleport location " + GotoConsoleCommand.main.data.locations[teleportPosArraySize - 1].name);
                }
                List<TeleportPosition> teleportPositions = new List<TeleportPosition>(GotoConsoleCommand.main.data.locations);
                teleportPositions.AddRange(newTeleportPositions);
                GotoConsoleCommand.main.data.locations = teleportPositions.ToArray();
                newTeleportPositions.Clear();
                //Main.logger.LogDebug($"AddTeleportTab Positions {GotoConsoleCommand.main.data.locations.Length}");
                firstRun = false;
            }

            private static void AddCrashedShip(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> list = new List<TeleportPosition> { };
                AddTeleportPosition("Lilypad_islands_wreck", new Vector3(210, -253, -1286), list);
                AddTeleportPosition("Purple_vents_wreck_1", new Vector3(53, -104, -914), list);
                AddTeleportPosition("Purple_vents_wreck_2", new Vector3(449, -160, -631), list);
                AddTeleportLocations(devPanel, list, "Mercury II wreck");
            }

            static void AddCustomLocations(uGUI_DeveloperPanel devPanel)
            {
                //Dictionary<string, int> names = new Dictionary<string, int>();
                foreach (KeyValuePair<string, Dictionary<string, Vector3>> categoryKV in Main.config.teleportLocations)
                {
                    List<TeleportPosition> list = new List<TeleportPosition> { };
                    foreach (var kv in categoryKV.Value)
                    {
                        string name = kv.Key;
                        if (Util.IsSecondToLastCharUnderscore(name))
                        {
                            StringBuilder sb = new StringBuilder(name);
                            char lastChar = sb[sb.Length - 1];
                            sb.Remove(sb.Length - 2, 2);
                            name = Language.main.Get(sb.ToString());
                            sb.Clear();
                            sb.Append(name);
                            sb.Replace(' ', '_');
                            sb.Append('_');
                            sb.Append(lastChar);
                            name = sb.ToString();
                        }
                        AddTeleportPosition(name, kv.Value, list);
                    }
                    AddTeleportLocations(devPanel, list, categoryKV.Key);
                }
            }

            static void AddTeleportLocations(uGUI_DeveloperPanel devPanel, List<TeleportPosition> locations, string tabName)
            {
                tabName = Language.main.Get(tabName);
                int tabIndex = devPanel.AddTab(tabName);
                ShowTab(devPanel, tabIndex, false);

                foreach (TeleportPosition tp in locations)
                {
                    devPanel.AddConsoleCommandButton(tabIndex, $"goto {tp.name}", tp.name, true);
                }
                UnityAction callback = delegate
                {
                    devPanel.SetVisibleTab(tabIndex);
                };
                devPanel.AddButton(teleportTabIndex, tabName, callback);
            }

            static void AddPlayerBases(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> bases = new List<TeleportPosition> { };
                if (lifepodDropExit)
                    AddTeleportPosition("PingDropPod", lifepodDropExit.position, bases);

                int baseIndex = 1;
                foreach (GameObject base_ in playerBases)
                {
                    if (base_ == null)
                        continue;

                    Vector3 pos = GetBaseEntrancePos(base_);
                    if (pos == default)
                        continue;

                    //AddDebug("Add Player Base " + pos);
                    AddTeleportPosition($"Player_base_{baseIndex}", pos, bases);
                    baseIndex++;
                }
                AddTeleportLocations(devPanel, bases, "Player bases");
            }

            public static Vector3 GetBaseEntrancePos(GameObject base_)
            {
                List<Transform> cells = base_.transform.FindAllChildren("BaseCell(Clone)");
                //AddDebug("GetBaseEntrancePos cells " + cells.Count);
                foreach (Transform cell in cells)
                {
                    foreach (Transform piece in cell)
                    {
                        if (piece.name == "BaseMoonpool(Clone)")
                            return piece.position + yMinus2;
                        else if (piece.name.StartsWith("BaseMoonpoolExpansion"))
                            return piece.position;

                        foreach (var kv in baseEntrances)
                        {
                            if (piece.name.StartsWith(kv.Key)) // may not end with 'Clone'
                            {
                                //AddDebug("Base Entrance " + kv.Key);
                                Transform exitPoint = piece.Find(kv.Value);
                                if (exitPoint != null)
                                    return exitPoint.position;
                            }
                        }
                    }
                }
                //playerBases.Remove(base_);
                return default;
            }

            static void AddBiomes(uGUI_DeveloperPanel devPanel)
            {
                int tabIndex = devPanel.AddTab("Biomes");
                ShowTab(devPanel, tabIndex, false);
                UnityAction biomesCallback = delegate
                {
                    devPanel.SetVisibleTab(tabIndex);
                };
                devPanel.AddButton(teleportTabIndex, "Biomes", biomesCallback);
                List<TeleportPosition> biomesList = new List<TeleportPosition>(BiomeConsoleCommand.main.data.locations);

                biomesList.Sort((a, b) => a.name.CompareTo(b.name));
                foreach (TeleportPosition tp in biomesList)
                {
                    string name = tp.name;
                    if (teleportPositionsToFix.ContainsKey(name))
                    {
                        if (tp.position == default)
                            continue;

                        tp.position = teleportPositionsToFix[name];
                    }
                    devPanel.AddConsoleCommandButton(tabIndex, $"biome {name}", name, closePanel: true);
                }
            }

            static void AddTeleportPosition(string name_, Vector3 pos, List<TeleportPosition> list)
            {
                //Main.logger.LogDebug($"AddTeleportPosition {name} {pos}");
                TeleportPosition teleportPosition = new TeleportPosition
                {
                    name = name_,
                    position = pos
                };
                list.Add(teleportPosition);
                newTeleportPositions.Add(teleportPosition);
            }

            static void AddTechSites(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> techSites = new List<TeleportPosition> { };
                AddTeleportPosition("Arctic_kelp_forest_tech_site", new Vector3(-590, -32, 25), techSites);
                AddTeleportPosition("Arctic_spires_tech_site_1", new Vector3(-1094, 62, 331), techSites);
                AddTeleportPosition("Arctic_spires_tech_site_2", new Vector3(-1069, 3, 30), techSites);
                AddTeleportPosition("Arctic_spires_tech_site_3", new Vector3(-1337, 38, -265), techSites);
                AddTeleportPosition("Arctic_spires_tech_site_4", new Vector3(-966, 68, -84), techSites);
                AddTeleportPosition("Delta_island_tech_site", new Vector3(-236, 31, -730), techSites);
                AddTeleportPosition("Glacial_bay_tech_site", new Vector3(-1021, 9, -389), techSites);
                AddTeleportPosition("Glacial_basin_tech_site", new Vector3(-1510, 11, -1043), techSites);
                AddTeleportPosition("Purple_vents_tech_site", new Vector3(230, -95, -617), techSites);
                AddTeleportPosition("Sparse_arctic_tech_site", new Vector3(113, -32, -12), techSites);
                AddTeleportPosition("Tree_spires_tech_site", new Vector3(-1, -451, -1116), techSites);
                AddTeleportPosition("Twisty_bridges_tech_site_1", new Vector3(-131, -55, -175), techSites);
                AddTeleportPosition("Twisty_bridges_tech_site_2", new Vector3(-125, 3, -198), techSites);
                AddTeleportPosition("Twisty_bridges_tech_site_3", new Vector3(-254, -123, -246), techSites);
                AddTeleportPosition("Twisty_bridges_tech_site_4", new Vector3(-371, -170, -318), techSites);
                AddTeleportPosition("Twisty_bridges_tech_site_5", new Vector3(-494, -57, -497), techSites);
                AddTeleportLocations(devPanel, techSites, "Tech sites");
            }

            static void AddMargBases(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> techSites = new List<TeleportPosition> { };
                AddTeleportPosition("Marguerit's_base", new Vector3(109, -383, -912), techSites);
                AddTeleportPosition("Marguerit's_greenhouse", new Vector3(997, 30, -873), techSites);
                AddTeleportLocations(devPanel, techSites, "Marguerit's bases");
            }

            static void AddPrecursor(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> facilities = new List<TeleportPosition> { };
                AddTeleportPosition("Arctic_spires_cache", new Vector3(-1021, 20, 738), facilities);
                AddTeleportPosition("Crystal_caves_cache", new Vector3(507, -829, -697), facilities);
                AddTeleportPosition("Deep_lilypads_cave_cache", new Vector3(547, -622, -1087), facilities);
                AddTeleportPosition("Fabricator_facilitiy", new Vector3(1225, -949, -304), facilities);
                AddTeleportPosition("Signal_PrecursorGateBase", new Vector3(-53, 30, 548), facilities);
                AddTeleportPosition("Signal_Sanctuary", new Vector3(-559, -199, -487), facilities);
                string architectStructures = "Tooltip_PosterLilArchitect";
                AddTeleportLocations(devPanel, facilities, architectStructures);
            }

            static void AddAlterra(uGUI_DeveloperPanel devPanel)
            {
                List<TeleportPosition> list = new List<TeleportPosition> { };
                //AddTeleportPosition("Phi_robotics_center", new Vector3(-1185, 17, -686), list);
                AddTeleportPosition("Sign_HoverbikeBase_DoorTitle", new Vector3(-1185, 17, -686), list);
                //AddTeleportPosition("Delta_station", new Vector3(-249, 43, -779), list);
                AddTeleportPosition("BaseSign_Delta", new Vector3(-249, 43, -779), list);
                //AddTeleportPosition("Outpost_Zero", new Vector3(-72, 9, 301), list);
                AddTeleportPosition("BaseSign_Zero", new Vector3(-72, 9, 301), list);
                //AddTeleportPosition("Omega_lab", new Vector3(550, -198, -1082), list);
                AddTeleportPosition("BaseSign_Omega", new Vector3(550, -198, -1082), list);
                AddTeleportPosition("Parvan's_bunker", new Vector3(-1604, 19, -822), list);
                AddTeleportPosition("Ency_FrozenCreature_Full", new Vector3(-1619, 29, -763), list);
                //AddTeleportPosition("Koppa_mining_site", new Vector3(-351, -144, -787), list);
                AddTeleportPosition("BaseSign_Koppa", new Vector3(-351, -144, -787), list);
                AddTeleportLocations(devPanel, list, "Alterra Locations");
            }

            static void AddOld(uGUI_DeveloperPanel devPanel)
            {
                int tabIndex = devPanel.AddTab("OLD");
                ShowTab(devPanel, tabIndex, false);
                UnityAction biomesCallback = delegate
                {
                    devPanel.SetVisibleTab(tabIndex);
                };
                devPanel.AddButton(teleportTabIndex, "OLD", biomesCallback);
                //List<TeleportPosition> biomesList = new List<TeleportPosition>(BiomeConsoleCommand.main.data.locations);

                //biomesList.Sort((a, b) => a.name.CompareTo(b.name));
                TeleportPosition[] locations = GotoConsoleCommand.main.data.locations;
                for (int i = 0; i < locations.Length; i++)
                {
                    string text = locations[i].name;
                    devPanel.AddConsoleCommandButton(tabIndex, $"goto {text}", text, true);
                }
            }

            static void AddTeleportCategory(uGUI_DeveloperPanel devPanel, string oldName, string newName, bool sortNumerically = false)
            {
                //Main.logger.LogDebug($"AddTeleportCategory {oldName} {newName}");
                List<TeleportPosition> list = new List<TeleportPosition>();
                foreach (TeleportPosition tp in GotoConsoleCommand.main.data.locations)
                {
                    //Main.logger.LogDebug($"GotoConsoleCommand  locations {tp.name}");
                    if (tp.name.StartsWith(oldName))
                        list.Add(tp);
                }
                //oldList.RemoveAll(t => t?.name?.StartsWith(oldName) ?? false);

                if (sortNumerically)
                    list = list.OrderBy(s => int.Parse(Regex.Match(s.name, @"\d+").Value)).ToList();
                else
                    list.Sort((a, b) => a.name.CompareTo(b.name));

                AddTeleportLocations(devPanel, list, newName);
            }

        }

        [HarmonyPatch(typeof(IngameMenu), "OnEnable")]
        class IngameMenu_OnEnable_Patch
        {
            static void Postfix(IngameMenu __instance)
            {
                if (__instance.developerMode == false)
                {
                    __instance.developerMode = true;
                    __instance.developerButton.gameObject.SetActive(true);
                }
            }
        }

        [HarmonyPatch(typeof(LifepodDrop), "Start")]
        class LifepodDrop_Start_Patch
        {
            static void Postfix(LifepodDrop __instance)
            {
                lifepodDropExit = __instance.transform.Find("ExitPoint");
            }
        }

    }
}

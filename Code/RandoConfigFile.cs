using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using YamlDotNet.Serialization;
using System.Diagnostics;
using YamlDotNet.Core.Tokens;
using System.Runtime.InteropServices;
using YamlDotNet.Core.Events;
using System.Windows.Forms.VisualStyles;
using System.Security.Cryptography;
using System.Xml.Linq;
using static CRandomizerStudio.RandoConfigEdit;
using System.Security.Policy;
using static System.Windows.Forms.LinkLabel;

namespace CRandomizerStudio {
    public class RandoConfigFile {
        // null means the side does not exist. zero rooms means the side needs to be lazy-loaded
        public List<RandoConfigRoom> ASide { get; set; }
        public List<RandoConfigRoom> BSide { get; set; }
        public List<RandoConfigRoom> CSide { get; set; }

        public Dictionary<char, char> RedirectFGTiles = new Dictionary<char, char>();
    }
    public class RandoConfigRoom {
        [YamlIgnore]
        public List<RandoConfigHole> GetHoles {
            get {
                List<RandoConfigHole> holes = Holes == null ? new() : new(Holes);
                HoldsOfSide?.ForEach(hOs => hOs.Holes?.ForEach(h => {
                    h.Side = hOs.Side;
                    holes.Add(h);
                }));

                if (Subrooms is List<RandoConfigRoom> subrooms)
                    subrooms.ForEach(s => {
                        s.Holes?.ForEach(h2 => {
                            h2._InSubroom = s.Room;
                            holes.Add(h2);
                        });
                        s.HoldsOfSide?.ForEach(hOs2 => hOs2.Holes?.ForEach(h3 => {
                            h3._InSubroom = s.Room;
                            h3.Side = hOs2.Side;
                            holes.Add(h3);
                        }));
                    });
                return holes;
            }
        }
        [YamlIgnore]
        public List<RandoConfigHole> GetCollectables {
            get {
                List<RandoConfigHole> colls = new();
                Collectables?.ForEach(coll => {
                    RandoConfigHole coll2 = new();
                    coll2._InSubroom = "main";
                    coll2.Kind = HoleKind.inout;
                    coll2.Idx = coll.Idx ?? colls.Count;
                    colls.Add(coll2);
                });
                InternalEdges?.ForEach(coll => {
                    if (coll.Collectable is int idx) {
                        RandoConfigHole coll2 = new();
                        coll2._InSubroom = $"main_coll{idx}";
                        coll2.Kind = HoleKind.inout;
                        coll2.Idx = idx;
                        colls.Add(coll2);
                    }
                });

                if (Subrooms is List<RandoConfigRoom> subrooms)
                    subrooms.ForEach(s => {
                        s.Collectables?.ForEach(coll => {
                            RandoConfigHole coll2 = new();
                            coll2._InSubroom = s.Room;
                            coll2.Kind = HoleKind.inout;
                            coll2.Idx = coll.Idx ?? colls.Count;
                            colls.Add(coll2);
                        });
                        s.InternalEdges?.ForEach(coll => {
                            if (coll.Collectable is int idx) {
                                RandoConfigHole coll2 = new();
                                coll2._InSubroom = $"{s.Room}_coll{idx}";
                                coll2.Kind = HoleKind.inout;
                                coll2.Idx = idx;
                                colls.Add(coll2);
                            }
                        });
                    });
                return colls;
            }
        }

        public string Room;
        public bool? Hub { get; set; }

        public bool? SpinnersShatter;
        public bool? ForceMovingSpinnerToDust;
        public RandoConfigCoreMode Core { get; set; }


        public List<string> Flags {
            get {
                if (TempFlags != null) {
                    _Flags = new();
                    foreach (var f in TempFlags) {
                        _Flags.Add($"{f.Flag}:{(f.State ? "on" : "off")}");
                    }
                }
                return _Flags;
            }
            set {
                _Flags = value;
            }
        }
        [YamlIgnore]
        private List<string> _Flags { get; set; }
        [YamlIgnore]
        public List<RandoConfigFlag> TempFlags;
        public void TempHookingFlags() {
            if (Flags != null) {
                List<RandoConfigFlag> f = new();
                foreach (string Flag in Flags) {
                    string[] split = Flag?.Split(':');
                    if (split?.Length > 1) {
                        var v = split[1].ToLower();
                        bool state = v == "on" || v == "set" || v == "true" || v == "yes";
                        RandoConfigFlag f2 = new();
                        f2.Flag = split[0];
                        f2.State = state;
                        f.Add(f2);
                    }
                }
                TempFlags = f;
            }
        }


        public RandoConfigReq ReqEnd { get; set; }

        public List<RandoConfigCollectable> Collectables {
            get => _Collectables;
            set {
                if (value == null) {
                    _Collectables = null;
                    return;
                }
                _Collectables = new();
                foreach (RandoConfigCollectable col in value) {
                    if (col.ReqBoth != null || col.ReqIn != null || col.ReqOut != null) {
                        InternalEdges.Add(new RandoConfigInternalEdge() {
                            Collectable = col.Idx,
                            MustFly = col.MustFly,
                            ReqBoth = col.ReqBoth,
                            ReqIn = col.ReqIn,
                            ReqOut = col.ReqOut,
                        });
                        _CollectablesHint = false;
                    } else {
                        _Collectables.Add(col);
                    }
                }
            }
        }
        [YamlIgnore]
        private List<RandoConfigCollectable> _Collectables;
        public List<RandoConfigRectangle> ExtraSpace { get; set; }


        public List<RandoConfigHole> Holes { get; set; }

        [YamlIgnore]
        private List<RandoConfigHolesOfSide> _HoldsOfSide;

        public List<RandoConfigHolesOfSide> HoldsOfSide {
            get {
                if (TempHoldsOfSide != null) {
                    _HoldsOfSide = new();
                    if (TempHoldsOfSide.Up is List<RandoConfigHole> hole) {
                        RandoConfigHolesOfSide hos = new();
                        hos.Side = ScreenDirection.Up;
                        hos.Holes = hole;
                        _HoldsOfSide.Add(hos);
                    }
                    if (TempHoldsOfSide.Right is List<RandoConfigHole> hole2) {
                        RandoConfigHolesOfSide hos = new();
                        hos.Side = ScreenDirection.Right;
                        hos.Holes = hole2;
                        _HoldsOfSide.Add(hos);
                    }
                    if (TempHoldsOfSide.Left is List<RandoConfigHole> hole3) {
                        RandoConfigHolesOfSide hos = new();
                        hos.Side = ScreenDirection.Left;
                        hos.Holes = hole3;
                        _HoldsOfSide.Add(hos);
                    }
                    if (TempHoldsOfSide.Down is List<RandoConfigHole> hole4) {
                        RandoConfigHolesOfSide hos = new();
                        hos.Side = ScreenDirection.Down;
                        hos.Holes = hole4;
                        _HoldsOfSide.Add(hos);
                    }
                    return _HoldsOfSide;
                }
                return _HoldsOfSide;
            }
            set {
                _HoldsOfSide = value;
            }
        }
        [YamlIgnore]
        public _RandoConfigHolesOfSide TempHoldsOfSide;
        public void TempHookingHolesOfSide() {
            if (_HoldsOfSide != null) {
                TempHoldsOfSide = new();
                foreach (var hos in _HoldsOfSide) {
                    switch (hos.Side) {
                       case ScreenDirection.Up:
                            TempHoldsOfSide.Up = hos.Holes;
                            break;
                        case ScreenDirection.Right:
                            TempHoldsOfSide.Right = hos.Holes;
                            break;
                        case ScreenDirection.Left:
                            TempHoldsOfSide.Left = hos.Holes;
                            break;
                        case ScreenDirection.Down:
                            TempHoldsOfSide.Down = hos.Holes;
                            break;
                    }
                }
            }
        }


        public _RandoConfigHolesOfSide _HoldsOfSides { get; set; }


        public List<RandoConfigRoom> Subrooms { get; set; }

        [YamlIgnore]
        public List<RandoConfigInternalEdge> _InternalEdges;
        public List<RandoConfigInternalEdge> InternalEdges {
            get => _InternalEdges; set {
                if (value == null) {
                    _InternalEdges = null;
                } else {
                    if (_CollectablesHint == false)
                        _CollectablesHint = true;
                    _InternalEdges = new();
                    foreach (var edge in value) {
                        if (edge != null) {
                            _InternalEdges.Add(edge);
                        }
                    }
                }
            }
        }


        public List<RandoConfigEdit> Tweaks { get; set; }
        public float? Worth;

        [YamlIgnore]
        public bool? _CollectablesHint;
    }

    public class RandoConfigRectangle {
        public int? X, Y;
        public int? Width, Height;
    }

    public class RandoConfigHole {
        [YamlMember(Alias = "Side")]
        public ScreenDirection? _Side { get => _side; set => _side = Side = value; }

        // _side for yaml deserialization. Side for other.
        [YamlIgnore]
        public ScreenDirection? _side;
        [YamlIgnore]
        public ScreenDirection? Side;


        public int? Idx { get; set; }

        public HoleKind Kind { get; set; }
        public int? Launch;

        public bool? New;

        [YamlMember(Alias = "LowBound")]
        public int? _LowBound { get => lowBound; set => LowBound = lowBound = value; }

        [YamlIgnore]
        public int? LowBound;
        [YamlIgnore]
        public int? lowBound;

        [YamlMember(Alias = "HighBound")]
        public int? _HighBound { get => highBound; set => HighBound = highBound = value; }

        [YamlIgnore]
        public int? HighBound;
        [YamlIgnore]
        public int? highBound;

        public string Bound {
            get => _Bound; set {
                _Bound = value;
                if (value != null && value.Split(new char[] { ',' }, 2, StringSplitOptions.None) is string[] array && array.Length == 2 && int.TryParse(array[0], out int lowBound) && int.TryParse(array[1], out int highBound)) {
                    LowBound = lowBound;
                    HighBound = highBound;
                }
            }
        }
        [YamlIgnore]
        public string _Bound;

        public bool? HighOpen { get; set; }

        public RandoConfigReq ReqIn { get; set; }
        public RandoConfigReq ReqOut { get; set; }
        public RandoConfigReq ReqBoth { get; set; }


        [YamlIgnore]
        public string _InSubroom = "main";
    }

    public class RandoConfigCollectable {
        public int? Idx;
        public int? X;
        public int? Y;
        public bool? MustFly;

        public RandoConfigReq ReqIn { get; set; }
        public RandoConfigReq ReqOut { get; set; }
        public RandoConfigReq ReqBoth { get; set; }

        [YamlIgnore]
        public string _InSubroom = "main";
    }

    public class RandoConfigInternalEdge {
        public string To { get; set; }
        public string Warp { get; set; }

        public int? Collectable;
        public bool? MustFly;


        public SplitKind? Split;

        public bool? CustomWarp;
        public RandoConfigReq ReqIn { get; set; }
        public RandoConfigReq ReqOut { get; set; }
        public RandoConfigReq ReqBoth { get; set; }

        public enum SplitKind {
            TopToBottom,
            BottomToTop,
            LeftToRight,
            RightToLeft,
        }

        [YamlIgnore]
        public string _InSubroom = "main";
    }

    public class RandoConfigReq {
        public NumDashes? Dashes;
        public Difficulty? Difficulty;
        public bool? Key;
        public int? KeyholeID;
        public string Flag;

        public List<RandoConfigReq> And;
        public List<RandoConfigReq> Or;

        [YamlIgnore]
        public (string, bool)? GetFlag {
            get {
                string[] split = Flag?.Split(':');
                if (split?.Length > 1) {
                    var v = split[1].ToLower();
                    bool state = v == "on" || v == "set" || v == "true" || v == "yes";
                    return (split[0], state);
                }
                return null;
            }
        }
    }

    public class RandoConfigEdit {
        public String Name { get; set; }
        public int? ID { get; set; }
        public float? X { get; set; }
        public float? Y { get; set; }
        public RandoConfigDecalType? Decal { get; set; }
        public RandoConfigUpdate Update { get; set; }

        [YamlIgnore]
        public bool Done;

        public override string ToString() {
            string o = $"{Name ?? "*"}:{(ID == null ? "*" : ID.ToString())}, X:{(X == null ? "*" : X.ToString())}, Y:{(Y == null ? "*" : Y.ToString())}";
            if (Decal != RandoConfigDecalType.None) {
                o += $" {Decal}";
            }
            return o;
        }


        public enum fromLayers { none,  entities, triggers, tilesFg, tilesBg, decalsBg, decalsFg, Others };
        public static bool ReadLoennEntityData(out List<RandoConfigEdit> tweaks) {
            tweaks = new();
            if (Clipboard.ContainsText() && Clipboard.GetText() is string text) {
                RandoConfigEdit tweak = null;
                string[] notkey = new string[] { "_editorLayer", "originX", "originY", "_type"
                };
                bool isSpwan = false;
                fromLayers fromLayer = fromLayers.none;
                bool isNodes = false;
                int nodeIdx = -1;

                int cline = 0;
                int lineEndPoint = 0;
                while (lineEndPoint >= 0) {
                    #region Begin
                    lineEndPoint = text.IndexOf('\n', cline);
                    string line = lineEndPoint < cline ? "" : text.Substring(cline, lineEndPoint - cline - 1);
                    cline = lineEndPoint + 1;
                    if (line == "    {") {
                        tweak = new RandoConfigEdit();
                        tweak.Update = new RandoConfigUpdate();
                        isSpwan = false;
                        fromLayer = fromLayers.none;


                    } else if (line == "    }") {
                        if (fromLayer == fromLayers.tilesFg && tweak.Update.Values.TryGetValue("tiles", out string _tiles) && !string.IsNullOrEmpty(_tiles)) {
                            #region --- Tiles

                            string[] tiles = _tiles.Split('\n');
                            int width = tweak.Update.Width ?? 0;
                            int offsetX = (int)tweak.X;
                            int offsetY = (int)tweak.Y;
                            for (int y = 0; y < tweak.Update.Height; y++) {
                                for (int x = 0; x < width; x++) {
                                    char tile = y < tiles.Length && x < tiles[y].Length ? tiles[y][x] : '0';
                                    RandoConfigEdit tileObj = new RandoConfigEdit();
                                    tileObj.Name = "fgTiles";
                                    tileObj.X = x + offsetX - 1;
                                    tileObj.Y = y + offsetY - 1;

                                    tileObj.Update = new RandoConfigUpdate();
                                    tileObj.Update.Tile = tile.ToString();
                                    tweaks.Add(tileObj);
                                }
                            }
                            #endregion
                        } else if (fromLayer == fromLayers.tilesBg) {
                            // uhh randomizer 0.7 seems is not supported.
                        } else {
                            tweaks.Add(tweak);
                        }
                        tweak = null;
                    } else if (line == "            },") {
                        if (isNodes) {
                            nodeIdx++;
                        }
                    } else if (line == "        },") {
                        if (isNodes) {
                            isNodes = false;
                            nodeIdx = -1;
                        }
                    }
                if (tweak == null)
                        continue;

                    int start = YamlHelper.Level(line);
                    if (start < 0 || line.IndexOf('=') < 1)
                        continue;
                    line = line.Substring(start);
                    #endregion

                    string key = line.Remove(line.IndexOf('=') - 1);
                    if (notkey.Contains(key))
                        continue;
                    string value = line.Substring(key.Length + 3);
                    if (value.EndsWith(","))
                        value = value.Remove(value.Length - 1);
                    if (value.EndsWith("\""))
                        value = value.Remove(value.Length - 1);
                    if (value.StartsWith("\""))
                        value = value.Substring(1);
                    switch (key) {
                        case "_fromLayer":
                            if (Enum.TryParse<fromLayers>(value, true, out var layers)) {
                                fromLayer = layers;
                                if (layers == fromLayers.decalsBg) {
                                    tweak.Decal = RandoConfigDecalType.BG;
                                }
                                else if (layers == fromLayers.decalsFg) {
                                    tweak.Decal = RandoConfigDecalType.FG;
                                }
                                break;
                            }
                            break;
                        case "_name":
                            if (fromLayer == fromLayers.entities && value == "player") {
                                isSpwan = true;
                                value = "spawn";
                            }
                            tweak.Name = value;
                            break;
                        case "texture":
                            tweak.Update.Name = tweak.Name = value;
                            break;
                        case "_id":
                            if (int.TryParse(value, out int id)) {
                                tweak.ID = id;
                            }
                            break;
                        case "x":
                            if (int.TryParse(value, out int x)) {
                                if (isNodes) {
                                    var node = tweak.Update.Nodes.Find(node => node.Idx == nodeIdx);
                                    if (node == null) {
                                        tweak.Update.Nodes.Add(node = new RandoConfigNode() { Idx = nodeIdx });
                                    }
                                    node.X = x;
                                } else {
                                    tweak.Update.X = tweak.X = x;
                                }
                            }
                            break;
                        case "y":
                            if (int.TryParse(value, out int y)) {
                                if (isNodes) {
                                    var node = tweak.Update.Nodes.Find(node => node.Idx == nodeIdx);
                                    if (node == null) {
                                        tweak.Update.Nodes.Add(node = new RandoConfigNode() { Idx = nodeIdx });
                                    }
                                    node.Y = y;
                                } else {
                                    tweak.Update.Y = tweak.Y = y;
                                }
                            }
                            break;
                        case "width":
                            if (!isSpwan && int.TryParse(value, out int width)) {
                                tweak.Update.Width = width;
                            }
                            break;
                        case "height":
                            if (!isSpwan && int.TryParse(value, out int height)) {
                                tweak.Update.Height = height;
                            }
                            break;
                        case "scaleX":
                            if (int.TryParse(value, out int scaleX)) {
                                tweak.Update.ScaleX = scaleX;
                            }
                            break;
                        case "scaleY":
                            if (int.TryParse(value, out int scaleY)) {
                                tweak.Update.ScaleX = scaleY;
                            }
                            break;
                        case "color":
                            if (fromLayer == fromLayers.decalsBg || fromLayer == fromLayers.decalsFg) {
                                key = "ColorHex";
                            }
                            goto default;
                        case "rotation":
                            if (fromLayer == fromLayers.decalsBg || fromLayer == fromLayers.decalsFg) {
                                key = "Rotation";
                            }
                            goto default;
                        case "nodes":
                            isNodes = true;
                            nodeIdx = 0;
                            tweak.Update.Nodes = new();
                            break;
                        default:
                            tweak.Update.Values ??= new();
                            tweak.Update.Values[key] = value;
                            break;
                    }
                }
                return tweaks.Count > 0;
            }
            return false;
        }
    }

    public class RandoConfigUpdate {
        public bool? Remove { get; set; }
        public bool? Add { get; set; }
        public bool? Default { get; set; }

        public string Name { get; set; }
        public string Tile;
        public float? X { get; set; }
        public float? Y { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public float? ScaleX { get; set; }
        public float? ScaleY { get; set; }


        public List<RandoConfigNode> Nodes { get; set; }

        public Dictionary<string, string> Values {
            get {
                if (TempValues != null) {
                    _Values = new();
                    foreach (var pair in TempValues) {
                        _Values[pair.Key] = pair.Value;
                    }
                }
                return _Values;
            }
            set {
                _Values = value;
            }
        }
        [YamlIgnore]
        private Dictionary<string, string> _Values { get; set; }

        [YamlIgnore]
        public List<RandoConfigKeyValuePair> TempValues;
        public void TempHookingValues() {
            if (Values != null) {
                List<RandoConfigKeyValuePair> pairs = new();
                foreach (var pair in Values) {
                    var ins = new RandoConfigKeyValuePair();
                    ins.Key = pair.Key;
                    ins.Value = pair.Value;
                    pairs.Add(ins);
                }
                TempValues = pairs;
            }
        }
    }

    public enum RandoConfigDecalType {
        None, FG, BG,
    }

    public class RandoConfigNode {
        public int? Idx { get; set; }
        public float? X { get; set; }
        public float? Y { get; set; }
    }

    public class RandoConfigCoreMode {
        public CoreModes? All = null;
        public CoreModes? Left, Right, Up, Down;
    }


    public class RandoConfigHolesOfSide {
        public ScreenDirection Side { get; set; }
        public List<RandoConfigHole> Holes { get; set; }
    }
    public class _RandoConfigHolesOfSide {
        public List<RandoConfigHole> Up { get; set; }
        public List<RandoConfigHole> Right { get; set; }
        public List<RandoConfigHole> Left { get; set; }
        public List<RandoConfigHole> Down { get; set; }
    }






    public class RandoConfigKeyValuePair {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class RandoConfigFlag {
        public string Flag { get; set; }
        public bool State { get; set; }
    }
    public enum ScreenDirection {
        Up, Down, Left, Right
    }
    public enum Difficulty {
        easy,
        normal,
        hard,
        expert,
        master,
        perfect,
        Last
    }
    public enum NumDashes {
        zero,
        one,
        two,
        Last
    }
    public enum HoleKind {
        none, @in, @out, inout, unknown
    }
    public enum CoreModes {
        none,
        hot,
        cold
    }
    public enum AreaModes {
        ASide,
        BSide,
        CSide
    }
}
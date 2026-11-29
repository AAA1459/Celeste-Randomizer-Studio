using CRandomizerStudio;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System;

using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using WindowsFormsApp1.Properties;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using System.Runtime.CompilerServices;
using System.Collections;
using static CRandomizerStudio.YamlHelper;
using static CRandomizerStudio.MainContent;
using static CRandomizerStudio.RandoConfigInternalEdge;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using System.ComponentModel;
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ScrollBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace CRandomizerStudio {

    public static class NewRoomEditPanel {
        public static void Initialize() {
            Instance.NewRoomEditBox.Click += MouseClick;

            Instance.NewRoomEditBox.MouseWheel += MouseWheel;
            Instance.NewRoomEditBox.VisibleChanged += VisibleChanged;
            Instance.NewRoomEditBox.Paint += Paint;
            Instance.NewRoomEditBox.Resize += Resize;
        }

        public static void Update() {
            if (WaitingRefresh > 0f) {
                WaitingRefresh -= Rate;

                if (WaitingRefresh <= 0f) {
                    WaitingRefresh = 0f;

                    Instance.NewRoomEditBox.Invalidate(true);
                }
            }
        }
        private static float Rate = 1f / 60f;

        public static float WaitingRefresh;

        public static Font courFont => Form1.Instance.courFont;

        public static int Height = 0;
        public static VScrollBar vScrollBar;
        public static HScrollBar hScrollBar;
        public static int RightE => vScrollBar.Visible ? vScrollBar.Size.Width : 0;


        public static List<(double, List<object>)> lineInfos = new List<(double, List<object>)>();
        public static object WasRemoveItem;

        public static float spaceWidth = 7.8f;
        public static bool painting = false;

        public static void Paint(object sender, PaintEventArgs e) {
            if (painting || WaitingRefresh > 0f) {
                return;
            }
            painting = true;

            Panel panel = sender as Panel;
            Graphics g = e.Graphics;
            Font font = courFont;
            Brush textBrush = new SolidBrush(Color.Black);

            int Y = 4 - vScrollBar.Value;
            float OffsetX = 10 - hScrollBar.Value;

            int times = 12;
            for (int i = times; i > 0; i--) {
                Color Acolor = panel.BackColor;
                Color Bcolor = i % 2 == 0 ? Color.WhiteSmoke : Color.Honeydew;

                int a = 255 * (times - i) / times;
                int r = ((Acolor.R * (i)) + (Bcolor.R * (times - i))) / times;
                int g2 = ((Acolor.G * (i)) + (Bcolor.G * (times - i))) / times;
                int b = ((Acolor.B * (i)) + (Bcolor.B * (times - i))) / times;

                Brush brush = new SolidBrush(Color.FromArgb(a, r, g2, b));
                float Width = 10 + i * spaceWidth * 2;
                g.FillRectangle(brush, OffsetX - 10, 0, Width, panel.Height);
            }
            for (int i = times; i > 0; i--) {
                Color Acolor = panel.BackColor;
                Color Bcolor = i % 2 == 0 ? Color.DimGray : Color.DarkGray;

                int a = 255 * (times - i) / times;
                int r = ((Acolor.R * (i)) + (Bcolor.R * (times - i))) / times;
                int g2 = ((Acolor.G * (i)) + (Bcolor.G * (times - i))) / times;
                int b = ((Acolor.B * (i)) + (Bcolor.B * (times - i))) / times;
                Brush brush = new SolidBrush(Color.FromArgb(a, r, g2, b));
                float Width = i * spaceWidth * 2;
                g.FillRectangle(brush, panel.Width + hScrollBar.Maximum - Width + OffsetX - RightE, 0, Width, panel.Height);
            }

            int WasYAdding = 0;
            foreach (var lines in lineInfos) {
                int overrideYAdding = 16;
                if (lines.Item2 != null) {
                    float X = OffsetX;
                    List<(float, string)> deDrawString = new();
                    foreach (var obj in lines.Item2) {
                        switch (obj) {
                            case int space:
                                X += space;
                                break;
                            case float space2:
                                X += space2;
                                break;
                            case string text:
                                int width = 0;
                                width = (int)g.MeasureString(text, font).Width;
                                deDrawString.Add((X, text));
                                X += width;
                                break;
                            case ComboBox box:
                                overrideYAdding = Math.Max(overrideYAdding, 22);
                                box.Location = new Point((int)(X + 2.5f), Y);
                                X += box.Width;
                                break;
                            case TextBox box:
                                overrideYAdding = Math.Max(overrideYAdding, 22);
                                box.Location = new Point((int)(X + 2.5f), Y);
                                X += box.Width;
                                break;
                            case CheckedListBox box:
                                overrideYAdding = Math.Max(overrideYAdding, 22);
                                box.Location = new Point((int)(X + 2.5f), Y);
                                X += box.Width;
                                break;
                            case Button button:
                                overrideYAdding = Math.Max(overrideYAdding, 22);
                                button.Location = new Point((int)(X + 1.5f), Y);
                                X += button.Width;
                                break;
                        }
                    }
                    deDrawString.ForEach((text) => {
                    int Y2 = Y + ((overrideYAdding - 18) / 2);
                        g.DrawString(text.Item2, font, textBrush, text.Item1, Y2);
                    });
                }
                WasYAdding = overrideYAdding;
                Y += overrideYAdding;
            }
            painting = false;
        }

        public static void VisibleChanged(object sender, EventArgs e) {
            Panel panel = sender as Panel;
            Graphics g = panel.CreateGraphics();  // 临时图形
            Font font = courFont;
            spaceWidth = g.MeasureString("  -", font).Width - g.MeasureString(" -", font).Width;
            RoomReload();
        }
        public static void Reorder(ComboBox comboBox, int vScrollBarMove) {
            int i = comboBox.SelectionStart;
            Reorder(vScrollBarMove);
            comboBox.Focus();
            comboBox.SelectionStart = i;
            comboBox.SelectionLength = 0;
        }
        public static void Reorder(CheckedListBox checkedList, int vScrollBarMove) {
            Reorder(vScrollBarMove);
            checkedList.Focus();
        }
        public static void Reorder(TextBox textBox, int vScrollBarMove) {
            Reorder(vScrollBarMove);
            textBox.Focus();
        }
        public static void Reorder(object sender, int vScrollBarMove) {
            switch (sender) {
                case ComboBox box:
                    Reorder(box, vScrollBarMove);
                    break;
                case CheckedListBox box:
                    Reorder(box, vScrollBarMove);
                    break;
                case TextBox box:
                    Reorder(box, vScrollBarMove);
                    break;
                default:
                    Reorder(vScrollBarMove);
                    break;
            }
        }
        public static void Reorder(int vScrollBarMove) {
            if (vScrollBar == null || Instance?.NewRoomEditBox == null) {
                return;
            }
            Panel panel = Instance.NewRoomEditBox;
            int Y = 1;
            lineInfos = lineInfos.OrderBy(line => line.Item1).ToList();

            foreach (var line in lineInfos) {
                int overrideYAdding = 16;
                if (line.Item2 != null) {
                    foreach (var obj in line.Item2) {
                        if (obj is not Control sender2) {
                            continue;
                        }
                        if (!panel.Controls.Contains(sender2)) {
                            sender2.Location = new Point(0, -1000);
                            sender2.Size = new Size(60, 20);
                            sender2.TabStop = false;
                            sender2.BringToFront();

                            sender2.Invalidated += Invalidated_ReWidth;
                            sender2.TextChanged += TextChanged;
                            sender2.GotFocus += GotFocus;

                            switch (obj) {
                                case ComboBox cBox:
                                    cBox.MouseWheel += ComboBox_MouseWheel;
                                    cBox.KeyDown += ComboBox_KeyDown;
                                    cBox.TextChanged += ComboBox_TextChanged;

                                    cBox.Enter += ComboBox_Enter;
                                    cBox.GotFocus += ComboBox_GotFocus;
                                    cBox.Leave += ComboBox_RestoreDropDown;
                                    cBox.DropDown += ComboBox_RestoreDropDown;

                                    cBox.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
                                    break;
                                case TextBox tBox:
                                    tBox.KeyDown += TextBox_KeyDown;
                                    tBox.MouseWheel += TextBox_MouseWheel;
                                    break;
                                case Button button:
                                    button.BackColor = SystemColors.Control;
                                    button.UseVisualStyleBackColor = true;
                                    break;
                                case CheckedListBox cBox:
                                    cBox.Enter += CheckedListBox_EnterOrLeave;
                                    cBox.Leave += CheckedListBox_EnterOrLeave;
                                    break;
                            } 
                            panel.Controls.Add(sender2);
                            switch (obj) {
                                case ComboBox cBox:
                                    cBox.BeginInvoke(new Action(() => {
                                        cBox.SelectionStart = cBox.Text.Length;
                                        cBox.SelectionLength = 0;
                                    }));
                                    break;
                                case CheckedListBox cBox:
                                    cBox.SelectedIndex = -1;
                                    break;
                            }
                            sender2.Invalidate();
                        }
                        overrideYAdding = Math.Max(overrideYAdding, 22);
                    }
                }
                Y += overrideYAdding;
            }

            int Height = panel.Height - 180;
            if (Y > Height) {
                vScrollBar.Visible = true;
                vScrollBar.BringToFront();
                vScrollBar.Minimum = 0;
                vScrollBar.Maximum = Y - Height;

                vScrollBar.Value = Math.Min(Math.Max(vScrollBar.Minimum, vScrollBar.Value + vScrollBarMove), vScrollBar.Maximum);

            } else {
                vScrollBar.Visible = false;
                vScrollBar.Value = 0;
            }
            int Width = panel.Width - 120;
            if (hScrollBar.Visible) {
                hScrollBar.BringToFront();
                hScrollBar.Minimum = 0;
                hScrollBar.Maximum = Width;
                hScrollBar.Value = Math.Min(Math.Max(hScrollBar.Minimum, hScrollBar.Value), hScrollBar.Maximum);
            }
        }

        public static int RemoveLines(double StartIndex, double Range, bool AutoMoveVScroll = false) {
            Panel panel = Instance.NewRoomEditBox;

            Range += StartIndex;

            int vScrollBarMove = 0;
            new List<(double, List<object>)>(lineInfos).ForEach(line => {
                if (line.Item1 >= StartIndex && line.Item1 <= Range) {

                    lineInfos.Remove(line);
                    int overrideYAdding = 16;
                    if (line.Item2 != null) {
                        foreach (var obj in line.Item2) {
                            if (obj is not Control c) {
                                continue;
                            }
                            RemoveEvents(c);
                            panel.Controls.Remove(c);
                            overrideYAdding = Math.Max(overrideYAdding, 22);
                        }
                    }
                    vScrollBarMove += overrideYAdding;
                }
            });
            if (vScrollBar.Visible) {
                vScrollBar.Visible = true;
                vScrollBar.BringToFront();
                vScrollBar.Minimum = 0;

                if (vScrollBar.Maximum - vScrollBarMove < 0) {
                    vScrollBar.Visible = false;
                    vScrollBar.Value = vScrollBar.Maximum = vScrollBarMove = 0;
                } else {
                    if (AutoMoveVScroll) {
                        vScrollBar.Value = Math.Min(Math.Max(vScrollBar.Minimum, vScrollBar.Value - vScrollBarMove), vScrollBar.Maximum);
                    }
                    vScrollBar.Maximum -= vScrollBarMove;
                }
            }
            if (hScrollBar.Visible) {
                hScrollBar.BringToFront();
            }
            return vScrollBarMove;
        }
        public static int RemoveLine(double StartIndex, bool AutoMoveVScroll = false) {
            Panel panel = Instance.NewRoomEditBox;

            int vScrollBarMove = 0;

            (double, List<object>)? line = new();
            foreach (var line2 in lineInfos) {
                if (line2.Item1 == StartIndex) {
                    line = line2;
                    break;
                }
            }
            if (line is (double, List<object>) line3) {
                lineInfos.Remove(line3);
                int overrideYAdding = 16;
                if (line3.Item2 != null) {
                    foreach (var obj in line3.Item2) {
                        if (obj is not Control c) {
                            continue;
                        }
                        RemoveEvents(c);
                        panel.Controls.Remove(c);
                        overrideYAdding = Math.Max(overrideYAdding, 22);
                    }
                }
                vScrollBarMove += overrideYAdding;
            }

            if (vScrollBar.Visible) {
                vScrollBar.Visible = true;
                vScrollBar.BringToFront();
                vScrollBar.Minimum = 0;

                if (vScrollBar.Maximum - vScrollBarMove < 0) {
                    vScrollBar.Visible = false;
                    vScrollBar.Value = vScrollBar.Maximum = vScrollBarMove = 0;
                } else {
                    if (AutoMoveVScroll) {
                        vScrollBar.Value = Math.Min(Math.Max(vScrollBar.Minimum, vScrollBar.Value - vScrollBarMove), vScrollBar.Maximum);
                    }
                    vScrollBar.Maximum -= vScrollBarMove;
                }
            }
            if (hScrollBar.Visible) {
                hScrollBar.BringToFront();
            }
            return vScrollBarMove;
        }


        public static void RoomReload() {
            if (vScrollBar == null || Instance?.NewRoomEditBox == null) {
                return;
            }
            WasRemoveItem = null;
            Panel panel = Instance.NewRoomEditBox;
            foreach (var boxes in lineInfos) {
                if (boxes.Item2 != null) {
                    foreach (var obj in boxes.Item2) {
                        if (obj is Control sender2) {
                            RemoveEvents(sender2);
                            panel.Controls.Remove(sender2);
                        }
                    }
                }
            }
            lineInfos.Clear();
            if (!panel.Visible) {
                return;
            }

            if (MainContent.currentRoom is RandoConfigRoom room) {
                int level = 0;
                (int, List<object>) roomName = (-100, new List<object>() { $"{Level(level)}- Room: {room.Room}", 4 });
                lineInfos.Add(roomName);
                level += 2;
                int index = 1;

                var info = (index, new List<object>() {spaceWidth * (level) });
                #region Hub
                CheckedListBox hub = new CheckedListBox();
                hub.BackColor = Color.LightYellow;
                hub.Items.Add("Hub");
                hub.Text = "Hub";
                hub.SetItemCheckState(0, room.Hub == true ? CheckState.Checked : CheckState.Unchecked);

                hub.ItemCheck += HubItemCheck;
                void HubItemCheck(object o, EventArgs e) {
                    room.Hub = !hub.GetItemChecked(0) ? true : null;
                };
                info.Item2.Add(hub);
                #endregion
                info.Item2.Add(4);
                #region SpinnersShatter
                CheckedListBox spinnersShatter = new CheckedListBox();
                spinnersShatter.BackColor = Color.LightCyan;
                spinnersShatter.Items.Add("spinnersShatter");
                spinnersShatter.Text = "spinnersShatter";
                spinnersShatter.SetItemCheckState(0, room.SpinnersShatter == true ? CheckState.Checked : CheckState.Unchecked);

                spinnersShatter.ItemCheck += spinnersShatterItemCheck;
                void spinnersShatterItemCheck(object o, EventArgs e) {
                    room.SpinnersShatter = !spinnersShatter.GetItemChecked(0) ? true : null;
                };
                info.Item2.Add(spinnersShatter);
                #endregion
                lineInfos.Add(info);
                index++;

                info = (index, new List<object>() {spaceWidth * (level) });
                #region ForceMovingSpinnerToDust
                CheckedListBox forceMovingSpinnerToDust = new CheckedListBox();
                forceMovingSpinnerToDust.BackColor = Color.Linen;
                forceMovingSpinnerToDust.Items.Add("forceMovingSpinnerToDust");
                forceMovingSpinnerToDust.Text = "forceMovingSpinnerToDust";
                forceMovingSpinnerToDust.SetItemCheckState(0, room.ForceMovingSpinnerToDust == true ? CheckState.Checked : CheckState.Unchecked);

                forceMovingSpinnerToDust.ItemCheck += forceMovingSpinnerToDustItemCheck;
                void forceMovingSpinnerToDustItemCheck(object o, EventArgs e) {
                    room.ForceMovingSpinnerToDust = !forceMovingSpinnerToDust.GetItemChecked(0) ? true : null;
                };
                info.Item2.Add(forceMovingSpinnerToDust);
                #endregion
                lineInfos.Add(info);
                index++;

                int reqEndDepth = 1000;
                Pass(reqEndDepth, 999, level, room.ReqEnd, (value) => room.ReqEnd = value, (a,b,c) => PassReq(a,b,c, 0), "ReqEnd");

                int ExtraSpaceDepth = 2000;
                PassList(ExtraSpaceDepth, 999, 1, level, room.ExtraSpace, (value) => room.ExtraSpace = value, PassExtraSpace, "ExtraSpace");

                int CoreModeDepth = 3000;
                Pass(CoreModeDepth, 999, level, room.Core, (value) => room.Core = value, PassCoreMode, "CoreMode");

                int CollectablesDepth = 4000;
                PassList(CollectablesDepth, 999, 1, level, room.Collectables, (value) => room.Collectables = value, PassCollectable, "Collectables");

                int FlagsDepth = 5000;
                room.TempHookingFlags();
                PassList(FlagsDepth, 999, 1, level, room.TempFlags, (value) => {
                    room.TempFlags = value;
                    if (value == null) {
                        room.Flags = null;
                    }
                }, PassFlag, "Flags");

                int HolesDepth = 10000;
                if (room.Holes != null) {
                    PassList(HolesDepth, 4989999, 9999, 1, level, room.Holes, (value) => room.Holes = value, PassHole, "Holes", true);
                } else {
                    room.TempHookingHolesOfSide();
                    Pass(HolesDepth, 4999999, level, room.TempHoldsOfSide, (value) => {
                        room.TempHoldsOfSide = value;
                        if (value == null) {
                            room.HoldsOfSide = null;
                        }
                    }, PassHolesOfSide, "HolesOfSide");
                }

                int InternalEdgesDepth = 5000000;
                PassList(InternalEdgesDepth, 999999, 9999, level, room.InternalEdges, (value) => room.InternalEdges = value, PassInternalEdge, "InternalEdges");

                double SubRoomDepth = 10000000;
                PassList(SubRoomDepth, (1000000000) -1, (10000000) -1, level, room.Subrooms, (value) => room.Subrooms = value, PassSubrooms, "Subrooms");

                #region Tweaks
                double TweaksDepth = 1010000000;
                double TweaksRange = 19999999;

                Button AddTweakDataButton = new Button();
                var AddTweakDataButtonLine = (TweaksDepth + TweaksRange - 2, new List<object>() { spaceWidth * (level), AddTweakDataButton });

                AddTweakDataButton.Text = $"Add Tweaks with loenn entity data...";
                AddTweakDataButton.Click += (o, e) => {
                    if (RandoConfigEdit.ReadLoennEntityData(out List<RandoConfigEdit> tweaks)) {
                        room.Tweaks.AddRange(tweaks);
                        int offset = RemoveLines(TweaksDepth, TweaksRange);
                        DoTweaks();
                        Reorder(offset);
                    }
                };

                DoTweaks();
                void PassTweaks() {
                    PassList(TweaksDepth, 19999999, 9999, level, room.Tweaks, (value) => {
                        room.Tweaks = value;
                        RemoveLine(AddTweakDataButtonLine.Item1);
                        if (room.Tweaks != null) {
                            lineInfos.Add(AddTweakDataButtonLine);
                        }
                    }, PassTweak, "Tweaks");
                }
                void DoTweaks() {
                    PassTweaks();
                    if (room.Tweaks != null) {
                        lineInfos.Add(AddTweakDataButtonLine);
                    }
                }
                #endregion
                index++;

            } else {
                (int, List<object>) info = (-100, new List<object>() { $"Invalid Room." });
                lineInfos.Add(info);
            }
            Reorder(0);
        }

        public static void PassList<T>(double Depth, double DepthRange, double ItemRange, int level, List<T> items, Action<List<T>> setRef, Action<double, int, T> passAction, string name) where T : new() {
            PassList(Depth, DepthRange, ItemRange, 1, level, items, setRef, passAction, name, false);
        }
        public static void PassList<T>(double Depth, double DepthRange, double ItemRange, double step, int level, List<T> items, Action<List<T>> setRef, Action<double, int, T> passAction, string name) where T : new() {
            PassList(Depth, DepthRange, ItemRange, step, level, items, setRef, passAction, name, false);
        }
        public static void PassList<T>(double Depth, double DepthRange, double ItemRange, double step, int level, List<T> items, Action<List<T>> setRef, Action<double, int, T> passAction, string name, bool remove_unable) where T : new() {
            Button AddButton = new Button();
            var AddButtonL = (Depth, new List<object>() { spaceWidth * (level), AddButton });
            AddButton.Text = $"Set {name}...";
            double limit = Depth + DepthRange;

            AddButton.Click += (o, e) => {
                items = new List<T>() { new T() };
                setRef(items);
                DoButton();
                Reorder(0);
            };
            if (items != null) {
                DoButton();
            } else {
                lineInfos.Add(AddButtonL);
            }
            void DoButton() {
                RemoveLine(Depth);
                var ButtonL = (Depth, new List<object>() { $"{Level(level)}{name}:", 4 });
                DoContent();

                if (!remove_unable) {
                    Button RemoveButton = new Button();
                    RemoveButton.Text = "×";
                    RemoveButton.ForeColor = Color.DarkRed;
                    RemoveButton.Click += (o, e) => {
                        setRef(null);
                        RemoveLines(Depth, DepthRange, false);
                        lineInfos.Add(AddButtonL);
                        Reorder(0);
                    };
                    ButtonL.Item2.Add(RemoveButton);
                }
                lineInfos.Add(ButtonL);
            }

            void DoContent() {
                double index = Depth + ItemRange;
                foreach (T item in items) {
                    if (item != null) {
                        passAction(index, level + 2, item);

                        Button RemoveButton = new Button();
                        double RemoveButtonDepth = index + ItemRange;
                        var RemoveButtonL = (RemoveButtonDepth, new List<object>() { spaceWidth * (level + 1), RemoveButton });
                        RemoveButton.ForeColor = Color.DarkRed;
                        double rDepth = index;
                        RemoveButton.Click += (o, e) => {
                            items.Remove(item);
                            WasRemoveItem = item;
                            RemoveLines(rDepth, ItemRange, false);
                        };
                        if (RemoveButtonDepth == rDepth + step) {
                            RemoveButton.Text = "×";
                            lineInfos.FirstOrDefault(i => i.Item1 == rDepth).Item2.AddRange(new List<object>() { 8, RemoveButton });
                        } else {
                            RemoveButton.Text = $"×; remove item";
                            lineInfos.Add(RemoveButtonL);
                        }
                        index += ItemRange;
                        index += step;
                        if (limit <= index) {
                            break;
                        }
                    }
                }

                #region Add Item
                Button AddButton = new Button();
                var NewButtonL = (limit, new List<object>() { spaceWidth * (level), AddButton });

                AddButton.Text = $"＋; add item";
                AddButton.ForeColor = Color.DarkGreen;

                AddButton.Click += (o, e) => {
                    T item = WasRemoveItem is T t ? t : new T();
                    WasRemoveItem = null;
                    items.Add(item);
                    index += ItemRange;
                    index += step;
                    passAction(index, level + 2, item);

                    Button RemoveButton = new Button();
                    double RemoveButtonDepth = index + ItemRange;
                    var RemoveButtonL = (RemoveButtonDepth, new List<object>() { spaceWidth * (level + 1), RemoveButton });
                    RemoveButton.ForeColor = Color.DarkRed;
                    double rDepth = index;
                    RemoveButton.Click += (o, e) => {
                        items.Remove(item);
                        WasRemoveItem = item;
                        RemoveLines(rDepth, ItemRange);
                    };
                    if (RemoveButtonDepth == rDepth + step) {
                        RemoveButton.Text = "×";
                        lineInfos.FirstOrDefault(i => i.Item1 == rDepth).Item2.AddRange(new List<object>() { 8, RemoveButton });
                    } else {
                        RemoveButton.Text = $"×; remove item";
                        lineInfos.Add(RemoveButtonL);
                    }
                    if (limit <= index) {
                        RemoveLine(limit);
                    }
                    Reorder(0);
                };
                if (limit > index) {
                    lineInfos.Add(NewButtonL);
                }
                #endregion
            }
        }
        public static void Pass<T>(double Depth, double DepthRange, int level, T item, Action<T> setRef, Action<double, int, T> passAction, string name) where T : new() {

            Button AddButton = new Button();
            var AddButtonL = (Depth, new List<object>() {spaceWidth * (level), AddButton });
            AddButton.Text = $"Set {name}...";

            AddButton.Click += (o, e) => {
                item = new T();
                setRef(item);
                DoButton();
                Reorder(0);
            };

            if (item != null) {
                DoButton();
            } else {
                lineInfos.Add(AddButtonL);
            }
            void DoButton() {
                RemoveLine(Depth);

                (double, List<object>) info = (Depth, new List<object>() { $"{Level(level)}{name}:", 4 });
                passAction(Depth, level + 2, item);

                Button RemoveReqB = new Button();
                double RemoveReqDepth = Depth + DepthRange;
                RemoveReqB.Text = "×";
                RemoveReqB.ForeColor = Color.DarkRed;
                info.Item2.Add(RemoveReqB);

                RemoveReqB.Click += (o, e) => {
                    setRef(default(T));
                    RemoveLines(Depth, DepthRange, false);
                    lineInfos.Add(AddButtonL);
                    Reorder(0);
                };
                lineInfos.Add(info);
            }
        }



        public static void PassExtraSpace(double Depth, int level, RandoConfigRectangle extraSpace) {
            var info = (Depth, new List<object>() { $"{Level(level - 2)}-", 4 });

            TextBox xBox = new TextBox();
            TextBox_SetNegativeAble(xBox);
            TextBox yBox = new TextBox();
            TextBox_SetNegativeAble(yBox);
            TextBox widthBox = new TextBox();
            TextBox heightBox = new TextBox();

            #region ExtraSpace
            xBox.Text = extraSpace.X?.ToString() ?? "X..";
            xBox.BackColor = Color.PapayaWhip;
            xBox.TextChanged += XChanged;
            xBox.EnabledChanged += XChanged;
            void XChanged(object o, EventArgs e) {
                if (int.TryParse(xBox.Text, out int i)) {
                    extraSpace.X = i;
                    xBox.ForeColor = Color.Black;
                } else {
                    extraSpace.X = 0;
                    xBox.ForeColor = Color.DarkRed;
                }
            };
            info.Item2.Add(xBox);
            info.Item2.Add(",");

            yBox.Text = extraSpace.Y?.ToString() ?? "Y..";
            yBox.BackColor = Color.PapayaWhip;
            yBox.TextChanged += YChanged;
            yBox.EnabledChanged += YChanged;
            void YChanged(object o, EventArgs e) {
                if (int.TryParse(yBox.Text, out int i)) {
                    extraSpace.Y = i;
                    yBox.ForeColor = Color.Black;
                } else {
                    extraSpace.Y = null;
                    yBox.ForeColor = Color.DarkRed;
                }
            };
            info.Item2.Add(yBox);
            info.Item2.Add(",");

            widthBox.Text = extraSpace.Width?.ToString() ?? "Width..";
            widthBox.BackColor = Color.FromArgb(236,230,255);
            widthBox.TextChanged += WidthChanged;
            widthBox.EnabledChanged += WidthChanged;
            void WidthChanged(object o, EventArgs e) {
                if (int.TryParse(widthBox.Text, out int i)) {
                    extraSpace.Width = i;
                    widthBox.ForeColor = Color.Black;
                } else {
                    extraSpace.Width = null;
                    widthBox.ForeColor = Color.DarkRed;
                }
            };
            info.Item2.Add(widthBox);
            info.Item2.Add(",");

            heightBox.Text = extraSpace.Height?.ToString() ?? "Height..";
            heightBox.BackColor = Color.FromArgb(236, 230, 255);
            heightBox.TextChanged += HeightChanged;
            heightBox.EnabledChanged += HeightChanged;
            void HeightChanged(object o, EventArgs e) {
                if (int.TryParse(heightBox.Text, out int i)) {
                    extraSpace.Height = i;
                    heightBox.ForeColor = Color.Black;
                } else {
                    extraSpace.Height = null;
                    heightBox.ForeColor = Color.DarkRed;
                }
            };
            info.Item2.Add(heightBox);
            #endregion

            // 所有值为空会出现反序列化异常，所以至少设置一个默认值
            extraSpace.X ??= 0;

            lineInfos.Add(info);
        }
        public static void PassCollectable(double Depth, int level, RandoConfigCollectable collectable) {

            TextBox idxBox = new TextBox();
            //TextBox xBox = new TextBox();
            //TextBox yBox = new TextBox();
            CheckedListBox mustFlyBox = new CheckedListBox();

            var info = (Depth, new List<object>() { $"{Level(level - 2)}-", 4, idxBox, ",", mustFlyBox });

            #region Collectable
            idxBox.Text = collectable.Idx?.ToString() ?? "Idx..";
            idxBox.BackColor = Color.Honeydew;
            idxBox.TextChanged += IdxChanged;
            idxBox.EnabledChanged += IdxChanged;
            void IdxChanged(object o, EventArgs e) {
                if (int.TryParse(idxBox.Text, out int i)) {
                    collectable.Idx = i;
                    idxBox.ForeColor = Color.Black;
                } else {
                    collectable.Idx = 0;
                    idxBox.ForeColor = Color.DarkRed;
                }
            };
            /*
            xBox.Text = collectable.X?.ToString() ?? "X..";
            xBox.BackColor = Color.PapayaWhip;
            xBox.TextChanged += XChanged;
            xBox.EnabledChanged += XChanged;
            void XChanged(object o, EventArgs e) {
                if (int.TryParse(xBox.Text, out int i)) {
                    collectable.X = i;
                    xBox.ForeColor = Color.Black;
                } else {
                    collectable.X = null;
                    xBox.ForeColor = Color.DarkRed;
                }
            };
            yBox.Text = collectable.Y?.ToString() ?? "Y..";
            yBox.BackColor = Color.PapayaWhip;
            yBox.TextChanged += YChanged;
            yBox.EnabledChanged += YChanged;
            void YChanged(object o, EventArgs e) {
                if (int.TryParse(yBox.Text, out int i)) {
                    collectable.Y = i;
                    yBox.ForeColor = Color.Black;
                } else {
                    collectable.Y = null;
                    yBox.ForeColor = Color.DarkRed;
                }
            };
            */

            mustFlyBox.Items.Add("MustFly");
            mustFlyBox.Text = "MustFly";
            mustFlyBox.BackColor = Color.WhiteSmoke;
            mustFlyBox.SetItemCheckState(0, collectable.MustFly == true ? CheckState.Checked : CheckState.Unchecked);

            mustFlyBox.ItemCheck += New_ItemCheck;
            void New_ItemCheck(object o, EventArgs e) {
                collectable.MustFly = !mustFlyBox.GetItemChecked(0) ? true : null;
            };
            #endregion

            // 所有值为空会出现反序列化异常，所以至少设置一个默认值
            collectable.Idx ??= 0;

            lineInfos.Add(info);
        }
        public static void PassFlag(double Depth, int level, RandoConfigFlag flag) {

            if (flag != null) {
                ComboBox flagBox = new ComboBox();
                CheckedListBox stateBox = new CheckedListBox();

                (double, List<object>) info = (Depth, new List<object>() { $"{Level(level - 2)}-", 4, flagBox, stateBox });

                #region Flag
                flagBox.Text = flag.Flag ?? "flag..";
                flagBox.BackColor = Color.WhiteSmoke;
                flagBox.ForeColor = Color.Black;

                flagBox.SelectedIndexChanged += FlagChanged;
                flagBox.TextChanged += FlagChanged;
                void FlagChanged(object o, EventArgs e) {
                    flagBox.ForeColor = Color.Black;
                    flag.Flag = flagBox.Text;
                };

                stateBox.Items.Add("");
                stateBox.Text = "";
                stateBox.SetItemCheckState(0, flag.State ? CheckState.Checked : CheckState.Unchecked);

                stateBox.ItemCheck += stateBox_ItemCheck;
                void stateBox_ItemCheck(object o, EventArgs e) {
                    flag.State = !stateBox.GetItemChecked(0);
                };
                #endregion
                lineInfos.Add(info);
            }
        }
        public static void PassCoreMode(double Depth, int level, RandoConfigCoreMode coreMode) {

            int index = 1;
            (double, List<object>) info = new();

            ComboBox allBox = new ComboBox();
            ComboBox leftBox = new ComboBox();
            ComboBox rightBox = new ComboBox();
            ComboBox upBox = new ComboBox();
            ComboBox downBox = new ComboBox();

            #region All
            allBox.Text = coreMode.All?.ToString() ?? "mode..";
            allBox.Items.AddRange(typeof(CoreModes).GetEnumNames());
            allBox.Items.Add("");
            var c = coreMode.All;
            allBox.BackColor = Color.Honeydew;
            allBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;

            allBox.SelectedIndexChanged += AllChanged;
            allBox.TextChanged += AllChanged;
            void AllChanged(object o, EventArgs e) {
                coreMode.All = Enum.TryParse(allBox.Text, out CoreModes cmode) ? cmode : null;
                c = coreMode.All;
                allBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;

                if (!allBox.Items.Contains(allBox.Text))
                    allBox.SelectedItem = allBox.Text;
            };


            leftBox.Text = coreMode.Left?.ToString() ?? "..";
            leftBox.Items.AddRange(typeof(CoreModes).GetEnumNames());
            leftBox.Items.Add("");
            c = coreMode.Left;
            leftBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;
            leftBox.SelectedIndexChanged += LeftChanged;
            leftBox.TextChanged += LeftChanged;
            void LeftChanged(object o, EventArgs e) {
                coreMode.Left = Enum.TryParse(leftBox.Text, out CoreModes cmode) ? cmode : null;
                c = coreMode.Left;
                leftBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;

                if (!leftBox.Items.Contains(leftBox.Text))
                    leftBox.SelectedItem = leftBox.Text;
            };


            rightBox.Text = coreMode.Right?.ToString() ?? "..";
            rightBox.Items.AddRange(typeof(CoreModes).GetEnumNames());
            rightBox.Items.Add("");
            c = coreMode.Right;
            rightBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;
            rightBox.SelectedIndexChanged += RightChanged;
            rightBox.TextChanged += RightChanged;
            void RightChanged(object o, EventArgs e) {
                coreMode.Right = Enum.TryParse(rightBox.Text, out CoreModes cmode) ? cmode : null;
                c = coreMode.Right;
                rightBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;

                if (!rightBox.Items.Contains(rightBox.Text))
                    rightBox.SelectedItem = rightBox.Text;
            };

            upBox.Text = coreMode.Up?.ToString() ?? "..";
            upBox.Items.AddRange(typeof(CoreModes).GetEnumNames());
            upBox.Items.Add("");
            c = coreMode.Up;
            upBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;
            upBox.SelectedIndexChanged += UpChanged;
            upBox.TextChanged += UpChanged;
            void UpChanged(object o, EventArgs e) {
                coreMode.Up = Enum.TryParse(upBox.Text, out CoreModes cmode) ? cmode : null;
                c = coreMode.Up;
                upBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;

                if (!upBox.Items.Contains(upBox.Text))
                    upBox.SelectedItem = upBox.Text;
            };

            downBox.Text = coreMode.Down?.ToString() ?? "..";
            downBox.Items.AddRange(typeof(CoreModes).GetEnumNames());
            downBox.Items.Add("");
            c = coreMode.Down;
            downBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;
            downBox.SelectedIndexChanged += DownChanged;
            downBox.TextChanged += DownChanged;
            void DownChanged(object o, EventArgs e) {
                coreMode.Down = Enum.TryParse(downBox.Text, out CoreModes cmode) ? cmode : null;
                CoreModes? c = coreMode.Down;
                downBox.ForeColor = c == CoreModes.none ? Color.Black : c == CoreModes.hot ? Color.MediumVioletRed : c == CoreModes.cold ? Color.Blue : Color.Gray;

                if (!downBox.Items.Contains(downBox.Text))
                    downBox.SelectedItem = downBox.Text;
            };
            #endregion

            info = (Depth + index, new List<object>() { $"{Level(level)}All:", 4, allBox });
            lineInfos.Add(info);
            index++;
            info = (Depth + index, new List<object>() { $"{Level(level)}Up:", 4, upBox, ",", "Right:", 4, rightBox });
            lineInfos.Add(info);
            index++;
            info = (Depth + index, new List<object>() { $"{Level(level)}Left:", 4, leftBox, ",", "Down:", 4, downBox });
            lineInfos.Add(info);

            // 所有值为空会出现反序列化异常，所以至少设置一个默认值
            if (coreMode.Left == null && coreMode.Right == null & coreMode.Up == null & coreMode.Down == null)
                coreMode.All ??= CoreModes.none;
        }


        public static void PassHole(double Depth, int level, RandoConfigHole hole) {
            PassHole(Depth, level, hole, null);
        }
        public static void PassHole(double Depth, int level, RandoConfigHole hole, ScreenDirection? overrideSide) {
            int index = 0;
            if (hole != null) {
                var info = (Depth + index, new List<object>() { $"{Level(level - 2)}-", 4 });

                ComboBox side = new ComboBox();
                TextBox idx = new TextBox();
                ComboBox kind = new ComboBox();
                TextBox launch = new TextBox();

                CheckedListBox @new = new CheckedListBox();
                TextBox lowBound = new TextBox();
                TextBox highBound = new TextBox();

                int reqLevel = level;
                double reqBothDepth = Depth + 1000;
                double reqInDepth = Depth + 2000;
                double reqOutDepth = Depth + 3000;

                if (overrideSide == null) {
                    #region Side
                    hole.Side ??= ScreenDirection.Up;
                    side.Text = hole.Side?.ToString() ?? "Side..";
                    side.BackColor = Color.WhiteSmoke;
                    side.Items.AddRange(typeof(ScreenDirection).GetEnumNames());

                    side.SelectedIndexChanged += SideChanged;
                    side.TextChanged += SideChanged;
                    void SideChanged(object o, EventArgs e) {
                        hole._Side = Enum.TryParse(side.Text, out ScreenDirection sd) ? sd : null;
                        launch.Enabled = hole.Side == ScreenDirection.Up || hole.Side == ScreenDirection.Down;

                        if (!side.Items.Contains(side.Text))
                            side.SelectedItem = side.Text;
                        side.ForeColor = Color.Black;

                        MainContent.ReloadHolesRange();
                        MainContent.panel_WaitingRefresh = true;
                    };
                    info.Item2.Add(side);
                    #endregion
                    info.Item2.Add(",");
                }

                #region Idx
                hole.Idx ??= 0; 
                idx.Text = hole.Idx?.ToString() ?? "Idx..";
                idx.BackColor = idx.Enabled ? Color.Honeydew : SystemColors.Window;
                idx.TextChanged += IdxChanged;
                idx.EnabledChanged += IdxChanged;
                void IdxChanged(object o, EventArgs e) {
                    if (!idx.Enabled) {
                        hole.Idx = null;
                        idx.ForeColor = Color.Gray;
                    } else if (int.TryParse(idx.Text, out int i)) {
                        hole.Idx = i;
                        idx.ForeColor = Color.Black;
                    } else {
                        idx.ForeColor = Color.DarkRed;
                    }
                    idx.BackColor = idx.Enabled ? Color.Honeydew : SystemColors.Window;
                    MainContent.ReloadHolesRange();
                    MainContent.panel_WaitingRefresh = true;
                };
                info.Item2.Add(idx);
                #endregion
                info.Item2.Add(",");

                #region Kind
                kind.Text = hole.Kind.ToString();
                kind.BackColor = Color.Linen;
                kind.Items.AddRange(typeof(HoleKind).GetEnumNames());
                if (hole.Kind == HoleKind.none) {
                    kind.ForeColor = Color.Crimson;
                } else if (hole.Kind == HoleKind.unknown) {
                    kind.ForeColor = Color.DarkGoldenrod;
                } else {
                    kind.ForeColor = Color.MidnightBlue;
                }

                kind.SelectedIndexChanged += KindChanged;
                kind.TextChanged += KindChanged;
                void KindChanged(object o, EventArgs e) {
                    hole.Kind = Enum.TryParse(kind.Text, out HoleKind hk) ? hk : HoleKind.unknown;

                    CheckReqs();
                    MainContent.ReloadHolesRange();
                    MainContent.panel_WaitingRefresh = true;

                    if (hole.Kind == HoleKind.none) {
                        kind.ForeColor = Color.Crimson;
                    } else if (hole.Kind == HoleKind.unknown) {
                        kind.ForeColor = Color.DarkGoldenrod;
                    } else {
                        kind.ForeColor = Color.MidnightBlue;
                    }
                    Reorder(kind, 0);
                };
                info.Item2.Add(kind);
                #endregion

                if (overrideSide == null || overrideSide == ScreenDirection.Up || overrideSide == ScreenDirection.Down) {
                    info.Item2.Add(",");
                    #region Launch
                    launch.Text = hole.Launch?.ToString() ?? "Launch..";
                    if (overrideSide == null) {
                        launch.Enabled = hole.Side == ScreenDirection.Up || hole.Side == ScreenDirection.Down;
                    } else {
                        launch.Enabled = overrideSide == ScreenDirection.Up || overrideSide == ScreenDirection.Down;
                    }
                    launch.BackColor = launch.Enabled ? Color.LavenderBlush : SystemColors.Window;

                    launch.TextChanged += LaunchChanged;
                    launch.EnabledChanged += LaunchChanged;
                    void LaunchChanged(object o, EventArgs e) {
                        if (int.TryParse(launch.Text, out int i)) {
                            hole.Launch = i;
                            launch.ForeColor = Color.Black;
                        } else {
                            hole.Launch = null;
                            launch.ForeColor = Color.DarkRed;
                        }
                        launch.BackColor = launch.Enabled ? Color.LavenderBlush : SystemColors.Window;
                        MainContent.ReloadHolesRange();
                        MainContent.panel_WaitingRefresh = true;
                    };
                    info.Item2.Add(launch);
                    #endregion
                }

                lineInfos.Add(info);
                index++;
                info = (Depth + index, new List<object>() {spaceWidth * (level) });

                #region New
                @new.Items.Add("isNew");
                @new.BackColor = Color.WhiteSmoke;
                @new.Text = "isNew";
                @new.SetItemCheckState(0, hole.New == true ? CheckState.Checked : CheckState.Unchecked);
                idx.Enabled = hole.New != true;

                @new.ItemCheck += New_ItemCheck;
                void New_ItemCheck(object o, EventArgs e) {
                    hole.New = !@new.GetItemChecked(0) ? true : null;
                    idx.Enabled = hole.New != true;
                    MainContent.ReloadHolesRange();
                    MainContent.panel_WaitingRefresh = true;
                };
                info.Item2.Add(@new);
                #endregion
                info.Item2.Add(",");

                #region Bound
                lowBound.Text = hole._LowBound?.ToString() ?? "LowBound..";
                lowBound.TextChanged += LowBoundChanged;
                lowBound.BackColor = Color.PapayaWhip;
                void LowBoundChanged(object o, EventArgs e) {
                    hole.Bound = null;
                    if (int.TryParse(lowBound.Text, out int i)) {
                        hole._LowBound = i;
                        lowBound.ForeColor = Color.Black;
                    } else {
                        hole._LowBound = null;
                        lowBound.ForeColor = Color.DarkRed;
                    }

                    if (hole.New == true) {
                        MainContent.ReloadHolesRange();
                        MainContent.panel_WaitingRefresh = true;
                    }
                };
                info.Item2.Add(lowBound);
                info.Item2.Add(",");
                highBound.Text = hole._HighBound?.ToString() ?? "HighBound..";
                highBound.BackColor = Color.FromArgb(236, 230, 255);
                highBound.TextChanged += HighBoundChanged;
                void HighBoundChanged(object o, EventArgs e) {
                    hole.Bound = null;
                    if (int.TryParse(highBound.Text, out int i)) {
                        hole._HighBound = i;
                        highBound.ForeColor = Color.Black;
                    } else {
                        hole._HighBound = null;
                        highBound.ForeColor = Color.DarkRed;
                    }

                    if (hole.New == true) {
                        MainContent.ReloadHolesRange();
                        MainContent.panel_WaitingRefresh = true;
                    }
                };
                info.Item2.Add(highBound);

                #endregion

                lineInfos.Add(info);
                index++;

                #region Reqs
                void PassReqBoth() {
                    Pass(reqBothDepth, 999, level, hole.ReqBoth, (value) => {
                        hole.ReqBoth = value;
                        CheckReqs();
                    }, PassReq, "ReqBoth");
                }
                void PassReqIn() {
                    Pass(reqInDepth, 999, level, hole.ReqIn, (value) => {
                        hole.ReqIn = value;
                        CheckReqs();
                    }, PassReq, "ReqIn");
                }
                void PassReqOut() {
                    Pass(reqOutDepth, 999, level, hole.ReqOut, (value) => {
                        hole.ReqOut = value;
                        CheckReqs();
                    }, PassReq, "ReqOut");
                }
                CheckReqs();
                if (hole.ReqBoth != null)
                    PassReqBoth();
                if (hole.ReqIn != null)
                    PassReqIn();
                if (hole.ReqOut != null)
                    PassReqOut();

                void CheckReqs() {
                    if (hole.ReqBoth == null)
                        RemoveLine(reqBothDepth, false);
                    if ((hole.Kind == HoleKind.inout || hole.Kind == HoleKind.unknown) && hole.ReqBoth == null && hole.ReqIn == null && hole.ReqOut == null)
                        PassReqBoth();

                    if (hole.ReqIn == null)
                        RemoveLine(reqInDepth, false);
                    if ((hole.Kind == HoleKind.@in || hole.Kind == HoleKind.inout) && hole.ReqBoth == null && hole.ReqIn == null)
                        PassReqIn();

                    if (hole.ReqOut == null)
                        RemoveLine(reqOutDepth, false);
                    if ((hole.Kind == HoleKind.@out || hole.Kind == HoleKind.inout) && hole.ReqBoth == null && hole.ReqOut == null)
                        PassReqOut();
                }
                #endregion
            }
        }


        public static void PassHolesOfSide(double Depth, int level, _RandoConfigHolesOfSide holeOfSide) {


            double index = Depth + 1;
            double HolesIndex = Depth + 10000;
            var info = (index, new List<object>() { $"{Level(level - 2)}- Side: Up", 4 });
            lineInfos.Add(info);
            PassList(HolesIndex, 989999, 9999, level, holeOfSide.Up, (value) => holeOfSide.Up = value, (a, b, c) => PassHole(a, b, c, ScreenDirection.Up), "Holes");


            index += 1000000;
            HolesIndex += 1000000;
            info = (index, new List<object>() { $"{Level(level - 2)}- Side: Right", 4 });
            lineInfos.Add(info);
            PassList(HolesIndex, 989999, 9999, level, holeOfSide.Right, (value) => holeOfSide.Right = value, (a, b, c) => PassHole(a, b, c, ScreenDirection.Right), "Holes");


            index += 1000000;
            HolesIndex += 1000000;
            info = (index, new List<object>() { $"{Level(level - 2)}- Side: Left", 4 });
            lineInfos.Add(info);
            PassList(HolesIndex, 989999, 9999, level, holeOfSide.Left, (value) => holeOfSide.Left = value, (a,b,c) => PassHole(a,b,c, ScreenDirection.Left), "Holes");


            index += 1000000;
            HolesIndex += 1000000;
            info = (index, new List<object>() { $"{Level(level - 2)}- Side: Down", 4 });
            lineInfos.Add(info);
            PassList(HolesIndex, 989999, 9999, level, holeOfSide.Down, (value) => holeOfSide.Down = value, (a, b, c) => PassHole(a, b, c, ScreenDirection.Down), "Holes");
        }



        public static void PassReq(double Depth, int level, RandoConfigReq req) {
            PassReq(Depth, level, req, 0);
        }
        public static void PassReq(double Depth, int level, RandoConfigReq req, int nested = 0) {

            double index = 0;

            double step = 1;
            double range = 399;
            double i_range = 9;

            int i = nested;
            while (i > 0) {
                step = step / 1000;
                range = range / 1000;
                i_range = i_range / 1000;
                i--;
            }
            index += step;

            if (req != null) {
                (double, List<object>) info = default, dashesL = default, flagL = default, keyL = default;
                ComboBox dashes = new ComboBox();
                ComboBox difficulty = new ComboBox();
                ComboBox flagBox = new ComboBox();
                CheckedListBox stateFlag = new CheckedListBox();
                TextBox keyIDBox = new TextBox();

                double OrDepth = Depth + (step * 600);
                double AndDepth = Depth + (step * 200);

                dashesL = (Depth + index, new List<object>() { level * spaceWidth, null, dashes, ",", difficulty });
                #region Dashes
                dashes.Text = req.Dashes?.ToString() ?? "Dashes..";
                dashes.BackColor = Color.MintCream;


                dashes.Items.AddRange(new string[] { "zero", "one", "two", "" });
                dashes.ForeColor = req.Dashes != null ? Color.MidnightBlue : Color.Gray;

                dashes.SelectedIndexChanged += DashesChanged;
                dashes.TextChanged += DashesChanged;
                void DashesChanged(object o, EventArgs e) {
                    req.Dashes = Enum.TryParse(dashes.Text, out NumDashes nd) ? nd : null;

                    if (!dashes.Items.Contains(dashes.Text))
                        dashes.SelectedItem = dashes.Text;
                    dashes.ForeColor = req.Dashes != null ? Color.MidnightBlue : Color.Gray;

                    MainContent.ReloadHolesRange();
                    MainContent.panel_WaitingRefresh = true;
                    CheckReqs();
                    CheckOptions();
                    Reorder(dashes, 0);
                };
                #endregion
                #region Difficulty
                difficulty.Text = req.Difficulty?.ToString() ?? "Difficulty..";
                difficulty.BackColor = Color.PapayaWhip;
                difficulty.Items.AddRange(new string[] { "easy", "normal", "hard", "expert", "master", "perfect", "" });
                difficulty.ForeColor = req.Difficulty != null ? Color.MidnightBlue : Color.Gray;

                difficulty.SelectedIndexChanged += DifficultyChanged;
                difficulty.TextChanged += DifficultyChanged;
                void DifficultyChanged(object o, EventArgs e) {
                    req.Difficulty = Enum.TryParse(difficulty.Text, out Difficulty di) ? di : null;
                    if (!difficulty.Items.Contains(difficulty.Text))
                        difficulty.SelectedItem = difficulty.Text;
                    difficulty.ForeColor = req.Difficulty != null ? Color.MidnightBlue : Color.Gray;

                    MainContent.ReloadHolesRange();
                    MainContent.panel_WaitingRefresh = true;
                    CheckReqs();
                    CheckOptions();
                    Reorder(difficulty, 0);
                };
                #endregion
                index += step;

                flagL = (Depth + index, new List<object>() { level * spaceWidth, null, flagBox, stateFlag });
                #region Flag
                (string, bool) flag2 = req.GetFlag ?? (null, false);

                flagBox.Text = flag2.Item1 ?? "flag..";
                flagBox.BackColor = Color.WhiteSmoke;
                flagBox.ForeColor = Color.Black;

                flagBox.SelectedIndexChanged += FlagChanged;
                flagBox.TextChanged += FlagChanged;
                void FlagChanged(object o, EventArgs e) {
                    flagBox.ForeColor = Color.Black;
                    flag2.Item1 = flagBox.Text;
                    req.Flag = string.IsNullOrEmpty(flagBox.Text) ? null : $"{flagBox.Text}:{(stateFlag.GetItemChecked(0) ? "on" : "off")}";
                    stateFlag.Enabled = !string.IsNullOrEmpty(flag2.Item1);

                    MainContent.ReloadHolesRange();
                    MainContent.panel_WaitingRefresh = true;
                    CheckReqs();
                    CheckOptions();
                    Reorder(flagBox, 0);
                };

                stateFlag.Items.Add("");
                stateFlag.Text = "";
                stateFlag.SetItemCheckState(0, flag2.Item2 ? CheckState.Checked : CheckState.Unchecked);

                stateFlag.Enabled = !string.IsNullOrEmpty(flag2.Item1);
                stateFlag.BackColor = stateFlag.Enabled ? Color.White : Color.Gainsboro;

                stateFlag.ItemCheck += stateFlag_ItemCheck;
                stateFlag.EnabledChanged += stateFlag_EnabledChanged;
                void stateFlag_ItemCheck(object o, EventArgs e) {

                    flag2.Item2 = stateFlag.GetItemChecked(0);
                    req.Flag = string.IsNullOrEmpty(flagBox.Text) ? null : $"{flagBox.Text}:{(stateFlag.GetItemChecked(0) ? "on" : "off")}";
                    MainContent.ReloadHolesRange();
                    MainContent.panel_WaitingRefresh = true;
                };
                void stateFlag_EnabledChanged(object o, EventArgs e) {
                    stateFlag.BackColor = stateFlag.Enabled ? Color.White : Color.Gainsboro;
                };
                #endregion
                index += step;

                keyL = (Depth + index, new List<object>() { level * spaceWidth, null, "KeyHoleID:", 4, keyIDBox });
                #region Key
                keyIDBox.Text = req.KeyholeID?.ToString() ?? "?..";
                keyIDBox.BackColor = Color.Honeydew;
                keyIDBox.TextChanged += IdxChanged;
                keyIDBox.EnabledChanged += IdxChanged;
                void IdxChanged(object o, EventArgs e) {
                    if (int.TryParse(keyIDBox.Text, out int i)) {
                        req.KeyholeID = i;
                        req.Key = true;
                        keyIDBox.ForeColor = Color.Black;
                    } else {
                        req.KeyholeID = null;
                        req.Key = null;
                        keyIDBox.ForeColor = Color.DarkRed;
                    }
                    CheckReqs();
                    CheckOptions();
                    Reorder(keyIDBox, 0);
                };
                #endregion
                index += step;

                #region Reqs
                void PassOr() {
                    if (nested < 3) {
                        PassList(OrDepth, range - index, i_range - index, step, level, req.Or, (value) => {
                            req.Or = value;
                            CheckOptions();
                            Reorder(0);
                        }, (a, b, c) => PassReq(a, b, c, nested + 1), "Or");
                    } else if (req.Or != null) {
                        info = (OrDepth, new List<object>() { $"{Level(level)}too many nesting... ignored" });
                        lineInfos.Add(info);
                    }
                }
                void PassAnd() {
                    if (nested < 3) {
                        PassList(AndDepth, range - index, i_range - index, step, level, req.And, (value) => {
                            req.And = value;
                            CheckOptions();
                            Reorder(0);
                        }, (a, b, c) => PassReq(a, b, c, nested + 1), "And");
                    } else if (req.And != null) {
                        info = (AndDepth, new List<object>() { $"{Level(level)}too many nesting... ignored" });
                        lineInfos.Add(info);
                    }
                }
                #endregion
                CheckOptions();
                CheckReqs();
                if (req.And != null) {
                    PassAnd();
                }
                if (req.Or != null) {
                    PassOr();
                }
                void CheckReqs() {
                    if (req.Or == null)
                        RemoveLine(OrDepth, false);
                    if (req.Or == null && req.Dashes == null && req.Difficulty == null) {
                        PassOr();
                    }

                    if (req.And == null)
                        RemoveLine(AndDepth, false);
                    if (req.And == null && req.Dashes == null && req.Difficulty == null) {
                        PassAnd();
                    }
                }
                void CheckOptions() {
                    bool boolen = req.Or != null || req.And != null;

                    RemoveLine(dashesL.Item1, false);
                    RemoveLine(flagL.Item1, false);
                    RemoveLine(keyL.Item1, false);

                    if (boolen && req.Dashes == null && req.Difficulty == null) {
                    } else {
                        lineInfos.Add(dashesL);
                    }

                    if (boolen && req.Flag == null) {
                    } else {
                        lineInfos.Add(flagL);
                    }

                    if (boolen && req.KeyholeID == null) {
                    } else {
                        lineInfos.Add(keyL);
                    }
                }
            }
        }

        public static void PassInternalEdge(double Depth, int level, RandoConfigInternalEdge edge) {
            PassInternalEdge(Depth, level, edge, null);
        }
        public static void PassInternalEdge(double Depth, int level, RandoConfigInternalEdge edge, RandoConfigRoom room) {
            int index = 1;

            ComboBox ToBox = new ComboBox();
            ComboBox_SubRoomAsItemsRange(ToBox);
            ComboBox WarpBox = new ComboBox();
            TextBox collIdxBox = new TextBox();
            CheckedListBox mustFlyBox = new CheckedListBox();
            CheckedListBox customWarpBox = new CheckedListBox();

            ComboBox splitBox = new ComboBox();
            bool shouldC;

            double WarpAndToDepth = Depth + index;
            var WarpAndToInfo = (WarpAndToDepth, new List<object>() { level * spaceWidth, 4 });
            index++;

            double CollDepth = Depth + index;
            var CollInfo = (CollDepth, new List<object>() { level * spaceWidth, 4 });
            index++;

            double CWarpDepth = Depth + index;
            var CWarpInfo = (CWarpDepth, new List<object>() { level * spaceWidth, 4 });
            index++;

            bool SplitExist = edge.Split != null;
            double SplitDepth = Depth + index;
            var SplitInfo = (SplitDepth, new List<object>() { level * spaceWidth, 4 });
            index++;

            int reqLevel = level;
            double reqBothDepth = Depth + 1000;
            double reqInDepth = Depth + 2000;
            double reqOutDepth = Depth + 3000;

            #region To

            WarpBox.Text = edge.Warp;
            WarpBox.BackColor = Color.WhiteSmoke;
            WarpBox.Enabled = false;
            if (edge.Warp != null) {
                WarpAndToInfo.Item2.AddRange(new object[] { "Warp:", 4, WarpBox, "," });
            }

            ToBox.Text = edge.To?.ToString() ?? "subroom..";
            ToBox.BackColor = Color.Honeydew;
            ToBox.SelectedIndexChanged += ToChanged;
            ToBox.TextChanged += ToChanged;
            void ToChanged(object o, EventArgs e) {
                shouldC = false;
                if (!collIdxBox.Enabled) {
                    if (edge.To != null) {
                        shouldC = true;
                    }
                    edge.To = null;
                    ToBox.ForeColor = Color.Gray;
                } else if (string.IsNullOrEmpty(ToBox.Text)) {
                    if (edge.To != null) {
                        shouldC = true;
                    }
                    edge.To = null;
                    ToBox.ForeColor = Color.DarkRed;
                } else {
                    if (edge.To == null) {
                        shouldC = true;
                    }
                    edge.To = ToBox.Text;
                    ToBox.ForeColor = (room?.Room ?? "main") != ToBox.Text ? Color.Black : Color.DarkRed;
                }
                MainContent.ReloadHolesRange();
                MainContent.panel_WaitingRefresh = true;
                if (shouldC) {
                    CheckOption();
                    Reorder(ToBox, 0);
                }
            };
            WarpAndToInfo.Item2.AddRange(new object[] { "To:", 4, ToBox });
            #endregion

            #region Collectable
            collIdxBox.Text = edge.Collectable?.ToString() ?? "Idx..";
            collIdxBox.BackColor = Color.Honeydew;
            collIdxBox.TextChanged += CollIdxChanged;
            collIdxBox.EnabledChanged += CollIdxChanged;
            void CollIdxChanged(object o, EventArgs e) {
                shouldC = false;
                if (!collIdxBox.Enabled) {
                    if (edge.Collectable != null) {
                        shouldC = true;
                    }
                    edge.Collectable = null;
                    collIdxBox.ForeColor = Color.Gray;
                } else if (int.TryParse(collIdxBox.Text, out int i)) {
                    if (edge.Collectable == null) {
                        shouldC = true;
                    }
                    edge.Collectable = i;
                    collIdxBox.ForeColor = Color.Black;
                } else {
                    if (edge.Collectable != null) {
                        shouldC = true;
                    }
                    edge.Collectable = null;
                    collIdxBox.ForeColor = Color.DarkRed;
                }
                MainContent.ReloadHolesRange();
                MainContent.panel_WaitingRefresh = true;
                if (shouldC) {
                    CheckOption();
                    Reorder(collIdxBox, 0);
                }
            };
            mustFlyBox.Items.Add("MustFly");
            mustFlyBox.Text = "MustFly";
            mustFlyBox.BackColor = Color.WhiteSmoke;
            mustFlyBox.SetItemCheckState(0, edge.MustFly == true ? CheckState.Checked : CheckState.Unchecked);

            mustFlyBox.EnabledChanged += mustFlyBox_ItemCheck;
            mustFlyBox.ItemCheck += mustFlyBox_ItemCheck;
            void mustFlyBox_ItemCheck(object o, EventArgs e) {
                edge.MustFly = mustFlyBox.Enabled && !mustFlyBox.GetItemChecked(0) ? true : null;
            };
            CollInfo.Item2.AddRange(new object[] { "Collectable:", 4, collIdxBox, ",", mustFlyBox });
            #endregion

            #region CustomWarp
            customWarpBox.Items.Add("");
            customWarpBox.Text = "";
            customWarpBox.BackColor = Color.WhiteSmoke;
            customWarpBox.SetItemCheckState(0, edge.CustomWarp == true ? CheckState.Checked : CheckState.Unchecked);

            customWarpBox.ItemCheck += customWarpBox_ItemCheck;
            void customWarpBox_ItemCheck(object o, EventArgs e) {
                edge.CustomWarp = customWarpBox.Enabled && !customWarpBox.GetItemChecked(0) ? true : null;
                MainContent.ReloadHolesRange();
                MainContent.panel_WaitingRefresh = true;
                CheckOption();
                Reorder(customWarpBox, 0);
            };
            CWarpInfo.Item2.AddRange(new object[] { "CustomWarp:", 4, customWarpBox });

            #endregion

            #region Split
            splitBox.Text = edge.Split?.ToString() ?? "..";
            splitBox.BackColor = Color.WhiteSmoke;
            splitBox.ForeColor = MainContent.NormalHolesCount != 2 ? Color.DarkRed : edge.Split == null ?  Color.Gray : Color.Black;

            splitBox.Items.AddRange(typeof(SplitKind).GetEnumNames());
            splitBox.Items.Add("");

            splitBox.SelectedIndexChanged += splitBoxChanged;
            splitBox.TextChanged += splitBoxChanged;
            void splitBoxChanged(object o, EventArgs e) {
                shouldC = false;
                if (Enum.TryParse(splitBox.Text, out SplitKind hk)) {
                    if (edge.Split == null) {
                        shouldC = true;
                    }
                    edge.Split = hk;
                } else {
                    if (edge.Split != null) {
                        shouldC = true;
                    }
                    edge.Split = null;
                }
                splitBox.ForeColor = MainContent.NormalHolesCount != 2 ? Color.DarkRed : edge.Split == null ? Color.Gray : Color.Black;

                MainContent.ReloadHolesRange();
                MainContent.panel_WaitingRefresh = true;
                if (shouldC) {
                    CheckOption();
                    Reorder(splitBox, 0);
                }
            };
            SplitInfo.Item2.AddRange(new object[] { "Split:", 4, splitBox });
            #endregion

            CheckOption();
            #region CheckOption
            void CheckOption() {
                bool topL = true;
                RemoveLine(WarpAndToDepth);
                if (edge.Collectable == null && edge.CustomWarp != true && edge.Split == null) {
                    WarpAndToInfo.Item2[0] = topL ? $"{Level(level -2)}-" : level * spaceWidth;
                    WarpAndToInfo.Item2[1] = topL ? 4 : "";
                    topL = false;


                    lineInfos.Add(WarpAndToInfo);
                }

                RemoveLine(CollDepth);
                if (string.IsNullOrEmpty(edge.To) && string.IsNullOrEmpty(edge.Warp) && edge.CustomWarp != true && edge.Split == null) {
                    CollInfo.Item2[0] = topL ? $"{Level(level-2)}-" : level * spaceWidth;
                    CollInfo.Item2[1] = topL ? 4 : "";
                    topL = false;

                    mustFlyBox.Enabled = true;
                    lineInfos.Add(CollInfo);
                } else {
                    mustFlyBox.Enabled = false;
                }

                RemoveLine(CWarpDepth);
                if (edge.Collectable == null && string.IsNullOrEmpty(edge.To) && string.IsNullOrEmpty(edge.Warp) && edge.Split == null) {
                    CWarpInfo.Item2[0] = topL ? $"{Level(level - 2)}-" : level * spaceWidth;
                    CWarpInfo.Item2[1] = topL ? 4 : "";
                    topL = false;

                    lineInfos.Add(CWarpInfo);
                }

                RemoveLine(SplitDepth);
                if (SplitExist && edge.Collectable == null && string.IsNullOrEmpty(edge.To) && string.IsNullOrEmpty(edge.Warp) && edge.CustomWarp != true) {
                    SplitInfo.Item2[0] = topL ? $"{Level(level - 2)}-" : level * spaceWidth;
                    SplitInfo.Item2[1] = topL ? 4 : "";
                    topL = false;

                    lineInfos.Add(SplitInfo);
                }

                // no no no at least show one thing.
                if (topL) {
                    WarpAndToInfo.Item2[0] = topL ? $"{Level(level - 2)}-" : level * spaceWidth;
                    WarpAndToInfo.Item2[1] = topL ? 4 : "";
                    topL = false;
                    lineInfos.Add(WarpAndToInfo);

                    CollInfo.Item2[0] = topL ? $"{Level(level - 2)}-" : level * spaceWidth;
                    CollInfo.Item2[1] = topL ? 4 : "";
                    mustFlyBox.Enabled = true;
                    lineInfos.Add(CollInfo);

                    CWarpInfo.Item2[0] = topL ? $"{Level(level - 2)}-" : level * spaceWidth;
                    CWarpInfo.Item2[1] = topL ? 4 : "";
                    lineInfos.Add(CWarpInfo);

                    if (SplitExist) {
                        SplitInfo.Item2[0] = topL ? $"{Level(level - 2)}-" : level * spaceWidth;
                        SplitInfo.Item2[1] = topL ? 4 : "";
                        lineInfos.Add(SplitInfo);
                    }
                }
            }
            #endregion

            #region Reqs
            void PassReqBoth() {
                Pass(reqBothDepth, 999, level, edge.ReqBoth, (value) => {
                    edge.ReqBoth = value;
                    CheckReqs();
                }, PassReq, "ReqBoth");
            }
            void PassReqIn() {
                Pass(reqInDepth, 999, level, edge.ReqIn, (value) => {
                    edge.ReqIn = value;
                    CheckReqs();
                }, PassReq, "ReqIn");
            }
            void PassReqOut() {
                Pass(reqOutDepth, 999, level, edge.ReqOut, (value) => {
                    edge.ReqOut = value;
                    CheckReqs();
                }, PassReq, "ReqOut");
            }
            CheckReqs();
            if (edge.ReqBoth != null)
                PassReqBoth();
            if (edge.ReqIn != null)
                PassReqIn();
            if (edge.ReqOut != null)
                PassReqOut();

            void CheckReqs() {
                if (edge.ReqBoth == null)
                    RemoveLine(reqBothDepth, false);
                if (edge.ReqBoth == null && edge.ReqIn == null && edge.ReqOut == null)
                    PassReqBoth();

                if (edge.ReqIn == null)
                    RemoveLine(reqInDepth, false);
                if (edge.ReqBoth == null && edge.ReqIn == null)
                    PassReqIn();

                if (edge.ReqOut == null)
                    RemoveLine(reqOutDepth, false);
                if (edge.ReqBoth == null && edge.ReqOut == null)
                    PassReqOut();
            }
            #endregion

            // 所有值为空会出现反序列化异常，所以至少设置一个默认值
            //if (edge == null)
            //    edge.All ??= CoreModes.none;
        }

        public static void PassSubrooms(double Depth, int level, RandoConfigRoom room) {

            double index = 1;
            ComboBox nameBox = new ComboBox();
            (double, List<object>) roomName = (Depth + index, new List<object>() { $"{Level(level - 2)}- Room:", 4, nameBox });
            nameBox.Text = room.Room?.ToString() ?? "..";
            room.Room ??= "Corner";

            #region
            nameBox.BackColor = Color.Honeydew;
            nameBox.TextChanged += ToChanged;
            void ToChanged(object o, EventArgs e) {
                room.Room = string.IsNullOrEmpty(nameBox.Text) ? "Corner" : nameBox.Text;

                MainContent.ReloadHolesRange();
                MainContent.panel_WaitingRefresh = true;
                Reorder(nameBox, 0);
            };
            lineInfos.Add(roomName);

            double CollectablesDepth = Depth + 1000;
            PassList(CollectablesDepth, 999, 1, level, room.Collectables, (value) => room.Collectables = value, PassCollectable, "Collectables");

            double FlagsDepth = Depth + 2000;
            room.TempHookingFlags();
            PassList(FlagsDepth, 999, 1, level, room.TempFlags, (value) => {
                room.TempFlags = value;
                if (value == null) {
                    room.Flags = null;
                }
            }, PassFlag, "Flags");

            double HolesDepth = Depth + 10000;
            if (room.Holes != null) {
                PassList(HolesDepth, 4989999, 9999, 1, level, room.Holes, (value) => room.Holes = value, PassHole, "Holes", true);
            } else {
                room.TempHookingHolesOfSide();
                Pass(HolesDepth, 4999999, level, room.TempHoldsOfSide, (value) => {
                    room.TempHoldsOfSide = value;
                    if (value == null) {
                        room.HoldsOfSide = null;
                    }
                }, PassHolesOfSide, "HolesOfSide");
            }

            double InternalEdgesDepth = Depth + 5000000;
            PassList(InternalEdgesDepth, 999999, 9999, level, room.InternalEdges, (value) => room.InternalEdges = value, (a,b,c) => PassInternalEdge(a,b,c, room), "InternalEdges");
            #endregion
        }

        public static void PassTweak(double Depth, int level, RandoConfigEdit tweak) {
            double index = 1;
            bool wasNNameExist = false;
            ComboBox nameBox = new ComboBox();
            ComboBox_UseEntityNamePreset(nameBox);

            TextBox xBox = new TextBox();
            TextBox_SetNegativeAble(xBox);
            TextBox yBox = new TextBox();
            TextBox_SetNegativeAble(yBox);
            TextBox idBox = new TextBox();
            ComboBox decalBox = new ComboBox();

            tweak.Update ??= new RandoConfigUpdate();
            RandoConfigUpdate update = tweak.Update;

            ComboBox N_nameBox = new ComboBox();
            ComboBox tileBox = new ComboBox();
            CheckedListBox addBox = new CheckedListBox();
            CheckedListBox removeBox = new CheckedListBox();
            CheckedListBox spawnDefaultBox = new CheckedListBox();
            TextBox N_xBox = new TextBox();
            TextBox_SetNegativeAble(N_xBox);
            TextBox N_yBox = new TextBox();
            TextBox_SetNegativeAble(N_yBox);
            TextBox N_widthBox = new TextBox();
            TextBox N_heightBox = new TextBox();
            TextBox N_scaleXBox = new TextBox();
            TextBox_SetNegativeAble(N_scaleXBox);
            TextBox N_scaleYBox = new TextBox();
            TextBox_SetNegativeAble(N_scaleYBox);

            double NodesDepth = Depth + 1000;
            void PassNodes() {
                PassList(NodesDepth, 2999, 1, level, update.Nodes, (value) => {
                    update.Nodes = value;
                    CheckOptions();
                }, PassNode, "Nodes");
            }

            double ValuesDepth = Depth + 5000;
            update.TempHookingValues();
            void PassValues() {
                PassList(ValuesDepth, 2999, 1, level, update.TempValues, (value) => {
                    update.TempValues = value;
                    if (value == null) {
                        update.Values = null;
                    }
                    CheckOptions();
                }, PassKeyValuePair, "Values");
            }


            (double, List<object>) info = default, XYZL = default, DecalL = default, N_nameL = default, tileL = default, spawnDefaultL = default, AddRemoveL = default,
                N_XYZWL = default, N_XYZWL2 = default, N_XYZWL3 = default;

            info = (Depth + index, new List<object>() { (level - 2) * spaceWidth, "- Name:", nameBox });
            #region Name
            nameBox.Text = tweak.Name?.ToString() ?? "*";
            nameBox.BackColor = Color.WhiteSmoke;
            nameBox.TextChanged += nameChanged;
            nameBox.SelectedIndexChanged += nameChanged;
            nameBox.EnabledChanged += nameChanged;
            void nameChanged(object o, EventArgs e) {
                ComboBox cBox = o as ComboBox;
                if (!cBox.Enabled || cBox.Text == "*" || string.IsNullOrEmpty(cBox.Text)) {
                    tweak.Name = null;
                    cBox.ForeColor = Color.Gray;
                } else {
                    tweak.Name = cBox.Text;
                    cBox.ForeColor = Color.Black;
                }
            };
            nameBox.TextChanged += TryCheckOptions;
            nameBox.SelectedIndexChanged += TryCheckOptions;
            #endregion
            lineInfos.Add(info);
            index++;

            XYZL = (Depth + index, new List<object>() { level * spaceWidth, "ID&X,Y:", idBox, ",", xBox, ",", yBox });
            #region X, Y, ID
            idBox.Text = tweak.ID?.ToString() ?? "*";
            idBox.BackColor = Color.Honeydew;
            idBox.TextChanged += idChanged;
            idBox.EnabledChanged += idChanged;
            void idChanged(object o, EventArgs e) {
                if (!idBox.Enabled) {
                    tweak.ID = null;
                    idBox.ForeColor = Color.Gray;
                } else if (int.TryParse(idBox.Text, out int i)) {
                    tweak.ID = i;
                    idBox.ForeColor = Color.Black;
                } else {
                    tweak.ID = null;
                    idBox.ForeColor = Color.DarkRed;
                }
            };
            idBox.TextChanged += TryCheckOptions;

            xBox.Text = tweak.X?.ToString() ?? "*";
            xBox.BackColor = Color.PapayaWhip;
            xBox.TextChanged += XChanged;
            xBox.EnabledChanged += XChanged;
            void XChanged(object o, EventArgs e) {
                if (!xBox.Enabled) {
                    tweak.X = null;
                    xBox.ForeColor = Color.Gray;
                } else if (int.TryParse(xBox.Text, out int i)) {
                    tweak.X = i;
                    xBox.ForeColor = Color.Black;
                } else {
                    tweak.X = null;
                    xBox.ForeColor = Color.DarkRed;
                }
            };
            xBox.TextChanged += TryCheckOptions;

            yBox.Text = tweak.Y?.ToString() ?? "*";
            yBox.BackColor = Color.PapayaWhip;
            yBox.TextChanged += YChanged;
            yBox.EnabledChanged += YChanged;
            void YChanged(object o, EventArgs e) {
                if (!yBox.Enabled) {
                    tweak.Y = null;
                    yBox.ForeColor = Color.Gray;
                } else if (int.TryParse(yBox.Text, out int i)) {
                    tweak.Y = i;
                    yBox.ForeColor = Color.Black;
                } else {
                    tweak.Y = null;
                    yBox.ForeColor = Color.DarkRed;
                }
            };
            yBox.TextChanged += TryCheckOptions;
            #endregion
            index++;

            DecalL = (Depth + index, new List<object>() { (level) * spaceWidth, "Decal:", decalBox });
            #region Decal
            decalBox.Text = tweak.Decal?.ToString() ?? "..";
            decalBox.Items.Add("");
            decalBox.Items.AddRange(typeof(RandoConfigDecalType).GetEnumNames());
            decalBox.BackColor = Color.WhiteSmoke;
            decalBox.SelectedIndexChanged += decalChanged;
            decalBox.TextChanged += decalChanged;
            decalBox.EnabledChanged += decalChanged;
            void decalChanged(object o, EventArgs e) {
                if (!decalBox.Enabled) {
                    tweak.Decal = null;
                    decalBox.ForeColor = Color.Gray;
                } else if (Enum.TryParse<RandoConfigDecalType>(decalBox.Text, out var dType)) {
                    tweak.Decal = dType;
                    decalBox.ForeColor = Color.Black;
                } else {
                    tweak.Decal = null;
                    decalBox.ForeColor = Color.Gray;
                }
            };
            decalBox.SelectedIndexChanged += TryCheckOptions;
            decalBox.TextChanged += TryCheckOptions;
            #endregion
            index++;

            info = (Depth + index, new List<object>() { (level) * spaceWidth, "Update:" });
            lineInfos.Add(info);
            level += 2;
            index++;

            N_nameL = (Depth + index, new List<object>() { (level) * spaceWidth, "Name:", N_nameBox });
            #region Update.Name
            N_nameBox.Text = update.Name?.ToString() ?? "?..";
            N_nameBox.BackColor = Color.WhiteSmoke;
            N_nameBox.TextChanged += N_nameChanged;
            N_nameBox.SelectedIndexChanged += N_nameChanged;
            N_nameBox.EnabledChanged += N_nameChanged;
            void N_nameChanged(object o, EventArgs e) {
                ComboBox cBox = o as ComboBox;
                if (!cBox.Enabled || cBox.Text == "?.." || string.IsNullOrEmpty(cBox.Text)) {
                    update.Name = null;
                    cBox.ForeColor = Color.Gray;

                } else {
                    update.Name = cBox.Text;
                    cBox.ForeColor = Color.Black;
                }
            };
            #endregion
            index++;

            tileL = (Depth + index, new List<object>() { (level) * spaceWidth, "Tile:", tileBox });
            #region Update.Tile
            tileBox.Text = update.Tile?.ToString() ?? "?..";
            tileBox.BackColor = Color.WhiteSmoke;
            tileBox.TextChanged += N_tileChanged;
            tileBox.SelectedIndexChanged += N_tileChanged;
            tileBox.EnabledChanged += N_tileChanged;
            void N_tileChanged(object o, EventArgs e) {
                ComboBox cBox = o as ComboBox;
                if (!cBox.Enabled || cBox.Text == "?.." || string.IsNullOrEmpty(cBox.Text)) {
                    update.Tile = null;
                    cBox.ForeColor = Color.Gray;

                } else  {
                    update.Tile = cBox.Text;
                    cBox.ForeColor = update.Tile.Length == 1 ? Color.Black : Color.DarkRed;
                }
            };
            #endregion
            index++;

            AddRemoveL = (Depth + index, new List<object>() { (level) * spaceWidth, addBox, 4, removeBox });
            #region Update.Add, Update.Remove

            addBox.BackColor = Color.Honeydew;
            addBox.ForeColor = Color.Black;
            addBox.Items.Add("Add");
            addBox.Text = "Add";
            addBox.SetItemCheckState(0, update.Add == true ? CheckState.Checked : CheckState.Unchecked);

            addBox.ItemCheck += add_ItemCheck;
            addBox.EnabledChanged += add_ItemCheck;
            void add_ItemCheck(object o, EventArgs e) {
                CheckedListBox cBox = o as CheckedListBox;
                if (!cBox.Enabled) {
                    cBox.BackColor = Color.Gainsboro;
                    cBox.ForeColor = Color.Black;
                    update.Add = null;
                } else {
                    cBox.BackColor = Color.Honeydew;
                    update.Add = !cBox.GetItemChecked(0) ? true : null;
                    Color color = update.Add == true && update.Remove == true ? Color.DarkRed : Color.Black;
                    cBox.ForeColor = color;
                    removeBox.ForeColor = color;
                }
            };
            addBox.ItemCheck += TryCheckOptions;

            removeBox.BackColor = Color.Linen;
            removeBox.ForeColor = Color.Black;
            removeBox.Items.Add("Remove");
            removeBox.Text = "Remove";
            removeBox.SetItemCheckState(0, update.Remove == true ? CheckState.Checked : CheckState.Unchecked);

            removeBox.ItemCheck += remove_ItemCheck;
            removeBox.EnabledChanged += remove_ItemCheck;
            void remove_ItemCheck(object o, EventArgs e) {
                CheckedListBox cBox = o as CheckedListBox;
                if (!cBox.Enabled) {
                    cBox.BackColor = Color.Gainsboro;
                    cBox.ForeColor = Color.Black;
                    update.Remove = null;
                } else {
                    cBox.BackColor = Color.Linen;
                    update.Remove = !cBox.GetItemChecked(0) ? true : null;

                    Color color = update.Add == true && update.Remove == true ? Color.DarkRed : Color.Black;
                    cBox.ForeColor = color;
                    addBox.ForeColor = color;
                }
            };
            removeBox.ItemCheck += TryCheckOptions;
            #endregion
            index++;

            spawnDefaultL = (Depth + index, new List<object>() { (level) * spaceWidth, spawnDefaultBox });
            #region Update.Default

            spawnDefaultBox.BackColor = Color.Honeydew;
            spawnDefaultBox.ForeColor = Color.Black;
            spawnDefaultBox.Items.Add("Default");
            spawnDefaultBox.Text = "Default";
            spawnDefaultBox.SetItemCheckState(0, update.Default == true ? CheckState.Checked : CheckState.Unchecked);

            spawnDefaultBox.ItemCheck += spawnDefaultBox_ItemCheck;
            spawnDefaultBox.EnabledChanged += spawnDefaultBox_ItemCheck;
            void spawnDefaultBox_ItemCheck(object o, EventArgs e) {
                CheckedListBox cBox = o as CheckedListBox;
                if (!cBox.Enabled) {
                    cBox.BackColor = Color.Gainsboro;
                    cBox.ForeColor = Color.Black;
                    update.Default = null;
                } else {
                    cBox.BackColor = Color.Honeydew;
                    cBox.ForeColor = Color.Black;
                    update.Default = !cBox.GetItemChecked(0) ? true : null;
                }
            };
            #endregion
            index++;

            N_XYZWL = (Depth + index, new List<object>() { (level) * spaceWidth, "X,Y:", N_xBox, ",", N_yBox});
            index++;
            N_XYZWL2 = (Depth + index, new List<object>() { (level) * spaceWidth , "Width,Height:", N_widthBox, ",", N_heightBox });
            index++;
            #region Update.X, Update.Y
            N_xBox.Text = update.X?.ToString() ?? "?..";
            N_xBox.BackColor = Color.PapayaWhip;
            N_xBox.TextChanged += N_XChanged;
            N_xBox.EnabledChanged += N_XChanged;
            void N_XChanged(object o, EventArgs e) {
                if (!N_xBox.Enabled) {
                    update.X = null;
                    N_xBox.ForeColor = Color.Gray;
                } else if (int.TryParse(N_xBox.Text, out int i)) {
                    update.X = i;
                    N_xBox.ForeColor = Color.Black;
                } else {
                    update.X = null;
                    N_xBox.ForeColor = Color.DarkRed;
                }
            };

            N_yBox.Text = update.Y?.ToString() ?? "?..";
            N_yBox.BackColor = Color.PapayaWhip;
            N_yBox.TextChanged += N_YChanged;
            N_yBox.EnabledChanged += N_YChanged;
            void N_YChanged(object o, EventArgs e) {
                if (!N_yBox.Enabled) {
                    update.Y = null;
                    N_yBox.ForeColor = Color.Gray;
                } else if (int.TryParse(N_yBox.Text, out int i)) {
                    update.Y = i;
                    N_yBox.ForeColor = Color.Black;
                } else {
                    update.Y = null;
                    N_yBox.ForeColor = Color.DarkRed;
                }
            };
            #endregion
            #region Update.Width, Update.Height
            N_widthBox.Text = update.Width?.ToString() ?? "?..";
            N_widthBox.BackColor = Color.FromArgb(236, 230, 255);
            N_widthBox.TextChanged += N_widthChanged;
            N_widthBox.EnabledChanged += N_widthChanged;
            void N_widthChanged(object o, EventArgs e) {
                if (!N_widthBox.Enabled) {
                    update.Width = null;
                    N_widthBox.ForeColor = Color.Gray;
                } else if (int.TryParse(N_widthBox.Text, out int i)) {
                    update.Width = i;
                    N_widthBox.ForeColor = Color.Black;
                } else {
                    update.Width = null;
                    N_widthBox.ForeColor = Color.DarkRed;
                }
            };

            N_heightBox.Text = update.Height?.ToString() ?? "?..";
            N_heightBox.BackColor = Color.FromArgb(236, 230, 255);
            N_heightBox.TextChanged += N_heightChanged;
            N_heightBox.EnabledChanged += N_heightChanged;
            void N_heightChanged(object o, EventArgs e) {
                if (!N_heightBox.Enabled) {
                    update.Height = null;
                    N_heightBox.ForeColor = Color.Gray;
                } else if (int.TryParse(N_heightBox.Text, out int i)) {
                    update.Height = i;
                    N_heightBox.ForeColor = Color.Black;
                } else {
                    update.Height = null;
                    N_heightBox.ForeColor = Color.DarkRed;
                }
            };
            #endregion

            N_XYZWL3 = (Depth + index, new List<object>() { (level) * spaceWidth, "ScaleX,Y:", N_scaleXBox, ",", N_scaleYBox });
            #region Update.ScaleX, Update.ScaleY
            N_scaleXBox.Text = update.ScaleX?.ToString() ?? "?..";
            N_scaleXBox.BackColor = Color.Linen;
            N_scaleXBox.TextChanged += N_ScaleXChanged;
            N_scaleXBox.EnabledChanged += N_ScaleXChanged;
            void N_ScaleXChanged(object o, EventArgs e) {
                if (!N_scaleXBox.Enabled) {
                    update.ScaleX = null;
                    N_scaleXBox.ForeColor = Color.Gray;
                } else if (float.TryParse(N_scaleXBox.Text, out float i)) {
                    update.ScaleX = i;
                    N_scaleXBox.ForeColor = Color.Black;
                } else {
                    update.ScaleX = null;
                    N_scaleXBox.ForeColor = Color.DarkRed;
                }
            };

            N_scaleYBox.Text = update.ScaleY?.ToString() ?? "?..";
            N_scaleYBox.BackColor = Color.Linen;
            N_scaleYBox.TextChanged += N_ScaleYChanged;
            N_scaleYBox.EnabledChanged += N_ScaleYChanged;
            void N_ScaleYChanged(object o, EventArgs e) {
                if (!N_scaleYBox.Enabled) {
                    update.ScaleY = null;
                    N_scaleYBox.ForeColor = Color.Gray;
                } else if (float.TryParse(N_scaleYBox.Text, out float i)) {
                    update.ScaleY = i;
                    N_scaleYBox.ForeColor = Color.Black;
                } else {
                    update.ScaleY = null;
                    N_scaleYBox.ForeColor = Color.DarkRed;
                }
            };
            #endregion
            index++;

            if (update.Nodes != null) {
                PassNodes();
            }
            if (update.TempValues != null) {
                PassValues();
            }

            CheckOptions();
            void TryCheckOptions(object o, EventArgs e) {
                CheckOptions();
                Reorder(o, 0);
            };
            void CheckOptions() {
                bool IsTiles = tweak.Name == "fgTiles" || tweak.Name == "objTiles";
                bool IsSpawn = tweak.Name == "spawn";
                bool IsInitial = tweak.Name == null && tweak.ID == null && tweak.X == null && tweak.Y == null && tweak.Decal == null;

                if (IsSpawn) {
                    nameBox.BackColor = Color.Honeydew;
                } else {
                    nameBox.BackColor = Color.WhiteSmoke;
                }
                nameBox.Enabled = update.Add != true || tweak.Decal == RandoConfigDecalType.None || tweak.Decal == null;

                #region Update.Add, Update.Remove 
                RemoveLine(AddRemoveL.Item1);
                if (!IsTiles) {
                    addBox.Enabled = true;
                    removeBox.Enabled = true;
                    lineInfos.Add(AddRemoveL);
                } else {
                    addBox.Enabled = false;
                    removeBox.Enabled = false;
                }
                #endregion

                #region ID, X, Y
                RemoveLine(XYZL.Item1);
                if (update.Add != true) {
                    lineInfos.Add(XYZL);
                    xBox.Enabled = true;
                    yBox.Enabled = true;
                    idBox.Enabled = !IsTiles && !IsSpawn;
                } else {
                    xBox.Enabled = false;
                    yBox.Enabled = false;
                    idBox.Enabled = false;
                }
                #endregion

                #region Decal
                RemoveLine(DecalL.Item1);
                if (!IsTiles && !IsSpawn) {
                    decalBox.Enabled = true;
                    lineInfos.Add(DecalL);
                } else {
                    decalBox.Enabled = false;
                }
                #endregion

                #region Update.Name
                RemoveLine(N_nameL.Item1);
                if (!IsTiles && !IsSpawn && update.Remove != true && update.Add != true && (tweak.Decal != null)) {
                    N_nameBox.Enabled = true;
                    lineInfos.Add(N_nameL);
                } else if (!IsTiles && !IsSpawn && update.Remove != true && update.Add != true && (update.Name != null)) {
                    N_nameBox.Enabled = true;
                    wasNNameExist = true;
                    lineInfos.Add(N_nameL);
                } else {
                    N_nameBox.Enabled = false;
                }
                #endregion

                #region Update.Tile
                RemoveLine(tileL.Item1);
                if (IsTiles) {
                    tileBox.Enabled = true;
                    lineInfos.Add(tileL);
                } else {
                    tileBox.Enabled = false;
                }
                #endregion

                #region Update.Default 
                RemoveLine(spawnDefaultL.Item1);
                if (IsSpawn && update.Remove != true) {
                    spawnDefaultBox.Enabled = true;
                    lineInfos.Add(spawnDefaultL);
                } else {
                    spawnDefaultBox.Enabled = false;
                }
                #endregion

                #region Update.X, Update.Y
                RemoveLine(N_XYZWL.Item1);
                if (!IsTiles && update.Remove != true && (!IsInitial || update.Add == true)) {
                    lineInfos.Add(N_XYZWL);
                    N_xBox.Enabled = true;
                    N_yBox.Enabled = true;
                } else {
                    N_xBox.Enabled = false;
                    N_yBox.Enabled = false;
                }
                #endregion

                #region Update.Width, Update.Height
                RemoveLine(N_XYZWL2.Item1);
                if (!IsTiles && !IsSpawn && update.Remove != true && (!IsInitial || update.Add == true) && (tweak.Decal == null)) {
                    lineInfos.Add(N_XYZWL2);
                    N_heightBox.Enabled = true;
                    N_widthBox.Enabled = true;
                } else {
                    N_heightBox.Enabled = false;
                    N_widthBox.Enabled = false;
                }
                #endregion

                #region Update.ScaleX, Update.ScaleY
                RemoveLine(N_XYZWL3.Item1);
                if (!IsTiles && !IsSpawn && update.Remove != true && (tweak.Decal != null)) {
                    lineInfos.Add(N_XYZWL3);
                    N_scaleXBox.Enabled = true;
                    N_scaleYBox.Enabled = true;
                } else {
                    N_scaleXBox.Enabled = false;
                    N_scaleYBox.Enabled = false;
                }
                #endregion

                if (update.Nodes == null)
                    RemoveLine(NodesDepth, false);
                if (update.Nodes == null && (!IsTiles && !IsSpawn && update.Remove != true && tweak.Decal == null && (!IsInitial || update.Add == true)))
                    PassNodes();

                if (update.TempValues == null)
                    RemoveLine(ValuesDepth, false);
                if (update.TempValues == null && (!IsTiles && !IsSpawn && update.Remove != true && tweak.Decal == null && (!IsInitial || update.Add == true)))
                    PassValues();
            }
        }
        public static void PassNode(double Depth, int level, RandoConfigNode node) {
            TextBox nodeBox = new TextBox();
            TextBox xBox = new TextBox();
            TextBox_SetNegativeAble(xBox);
            TextBox yBox = new TextBox();
            TextBox_SetNegativeAble(yBox);

            (double, List<object>) info = (Depth, new List<object>() { (level - 2) * spaceWidth, "-", 4, nodeBox, ",", xBox, ",", yBox });

            #region Idx, X, Y
            nodeBox.Text = node.Idx?.ToString() ?? "Idx..";
            nodeBox.BackColor = Color.WhiteSmoke;
            nodeBox.TextChanged += idChanged;
            nodeBox.EnabledChanged += idChanged;
            void idChanged(object o, EventArgs e) {
                TextBox box = o as TextBox;
                if (!box.Enabled) {
                    node.Idx = 0;
                    box.ForeColor = Color.Gray;
                } else if (int.TryParse(box.Text, out int i)) {
                    node.Idx = i;
                    box.ForeColor = Color.Black;
                } else {
                    node.Idx = 0;
                    box.ForeColor = Color.DarkRed;
                }
            };

            xBox.Text = node.X?.ToString() ?? "X..";
            xBox.BackColor = Color.PapayaWhip;
            xBox.TextChanged += XChanged;
            xBox.EnabledChanged += XChanged;
            void XChanged(object o, EventArgs e) {
                TextBox box = o as TextBox;
                if (!box.Enabled) {
                    node.X = null;
                    box.ForeColor = Color.Gray;
                } else if (int.TryParse(box.Text, out int i)) {
                    node.X = i;
                    box.ForeColor = Color.Black;
                } else {
                    node.X = null;
                    box.ForeColor = Color.DarkRed;
                }
            };

            yBox.Text = node.Y?.ToString() ?? "Y..";
            yBox.BackColor = Color.PapayaWhip;
            yBox.TextChanged += YChanged;
            yBox.EnabledChanged += YChanged;
            void YChanged(object o, EventArgs e) {
                TextBox box = o as TextBox;
                if (!box.Enabled) {
                    node.Y = null;
                    box.ForeColor = Color.Gray;
                } else if (int.TryParse(box.Text, out int i)) {
                    node.Y = i;
                    box.ForeColor = Color.Black;
                } else {
                    node.Y = null;
                    box.ForeColor = Color.DarkRed;
                }
            };
            #endregion
            lineInfos.Add(info);

            node.Idx ??= 0;
        }
        public static void PassKeyValuePair(double Depth, int level, RandoConfigKeyValuePair pair) {
            ComboBox keyBox = new ComboBox();
            ComboBox valueBox = new ComboBox();

            (double, List<object>) info = (Depth, new List<object>() { (level) * spaceWidth, keyBox, ":", valueBox });

            #region
            keyBox.Text = pair.Key?.ToString() ?? "..";
            keyBox.BackColor = Color.WhiteSmoke;
            keyBox.TextChanged += keyChanged;
            keyBox.SelectedIndexChanged += keyChanged;
            keyBox.EnabledChanged += keyChanged;
            void keyChanged(object o, EventArgs e) {
                ComboBox cBox = o as ComboBox;
                if (!cBox.Enabled || cBox.Text == "..") {
                    pair.Key = null;
                    cBox.ForeColor = Color.Gray;

                } else {
                    pair.Key = cBox.Text;
                    cBox.ForeColor = Color.Black;
                }
            };

            valueBox.Text = pair.Value?.ToString() ?? "..";
            valueBox.BackColor = Color.WhiteSmoke;
            valueBox.TextChanged += valueChanged;
            valueBox.SelectedIndexChanged += valueChanged;
            valueBox.EnabledChanged += valueChanged;
            void valueChanged(object o, EventArgs e) {
                ComboBox cBox = o as ComboBox;
                if (!cBox.Enabled || cBox.Text == "..") {
                    pair.Value = null;
                    cBox.ForeColor = Color.Gray;

                } else {
                    pair.Value = cBox.Text;
                    cBox.ForeColor = Color.Black;
                }
            };
            #endregion
            lineInfos.Add(info);
        }

        public static void Resize(object sender, EventArgs e) {
            Panel panel = sender as Panel;
            vScrollBar = new VScrollBar();
            vScrollBar.Name = "vScrollBar";
            vScrollBar.Location = new Point(panel.Width - 18, 0);
            vScrollBar.Size = new Size(17, panel.Height);


            vScrollBar.ValueChanged += (o, e) => {
                if (WaitingRefresh <= 0f) {
                    WaitingRefresh = 0.01f;
                }
            };
            vScrollBar.VisibleChanged += (o, e) => {
                hScrollBar.Size = vScrollBar.Visible ? new Size(panel.Width - 17, 17) : new Size(panel.Width, 17);
            };
            panel.Controls.Remove(panel.Controls.Find("vScrollBar", false).FirstOrDefault());
            panel.Controls.Add(vScrollBar);
            vScrollBar.BringToFront();

            hScrollBar = new HScrollBar();
            hScrollBar.Name = "hScrollBar";
            hScrollBar.Location = new Point(0, panel.Height - 18);
            hScrollBar.Size = vScrollBar.Visible ? new Size(panel.Width - 17, 17) : new Size(panel.Width, 17);

            hScrollBar.ValueChanged += (o, e) => {
                if (WaitingRefresh <= 0f) {
                    WaitingRefresh = 0.01f;
                }
            };
            panel.Controls.Remove(panel.Controls.Find("hScrollBar", false).FirstOrDefault());
            panel.Controls.Add(hScrollBar);
            Reorder(0);
        }
        public static void RemoveEvents(Control c) {
            c.Invalidated -= Invalidated_ReWidth;
            c.TextChanged -= TextChanged;
            c.GotFocus -= GotFocus;

            c.KeyDown -= TextBox_KeyDown;
            c.MouseWheel -= TextBox_MouseWheel;

            c.MouseWheel -= ComboBox_MouseWheel;
            c.KeyDown -= ComboBox_KeyDown;
            c.TextChanged -= ComboBox_TextChanged;
            c.Enter -= ComboBox_Enter;
            c.GotFocus -= ComboBox_GotFocus;
            c.Leave -= ComboBox_RestoreDropDown;

            c.Enter -= CheckedListBox_EnterOrLeave;
            c.Leave -= CheckedListBox_EnterOrLeave;
            if (c is ComboBox c2) {
                c2.DropDown -= ComboBox_RestoreDropDown;
                c2.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
            }
        }
        public static void MouseWheel(object sender, MouseEventArgs e) {
            Panel panel = sender as Panel;
            if (e is HandledMouseEventArgs handledArgs) {
                handledArgs.Handled = true;
            }
            if (e.Delta > 0) {
                vScrollBar.Value = Math.Min(Math.Max(vScrollBar.Minimum, vScrollBar.Value - 33), vScrollBar.Maximum);
            } else {
                vScrollBar.Value = Math.Min(Math.Max(vScrollBar.Minimum, vScrollBar.Value + 33), vScrollBar.Maximum);
            }
        }
        public static void MouseClick(object sender, EventArgs e) {
            Panel panel = sender as Panel;
            panel.Focus();
        }

        private static bool InputText, WasItemsCleared;
        private static object[] WasItems;
        
        private static void ComboBox_MouseWheel(object sender, MouseEventArgs e) {
            ComboBox box = sender as ComboBox;
            if (box is null) {
                return;
            }
            if (e is HandledMouseEventArgs handledArgs) {
                handledArgs.Handled = true;
            }
            if (e.Delta > 0) {
                ComboBox_ItemsScrollUp(box);
                InputText = false;
            } else {
                ComboBox_ItemsScrollDown(box);
                InputText = false;
            }
        }
        private static void ComboBox_ItemsScrollUp(ComboBox box) {
            if (WasItemsCleared) {
                box.Items.AddRange(WasItems);
                box.SelectedItem = box.Text;
                WasItemsCleared = false;
            }
            if (box.SelectedIndex >= 0) {
                box.SelectedIndex--;
            }
        }
        private static void ComboBox_ItemsScrollDown(ComboBox box) {
            if (WasItemsCleared) {
                box.Items.AddRange(WasItems);
                box.SelectedItem = box.Text;
                WasItemsCleared = false;
            }
            if (box.SelectedIndex < box.Items.Count - 1) {
                box.SelectedIndex++;
            }
        }
        public static void ComboBox_KeyDown(object sender, KeyEventArgs e) {
            ComboBox box = sender as ComboBox;
            if (box is null)
                return;

            if (e.KeyCode == Keys.PageUp) {
                ComboBox_ItemsScrollUp(box);
                InputText = false;
                e.SuppressKeyPress = true;
            } else if (e.KeyCode == Keys.PageDown) {
                ComboBox_ItemsScrollDown(box);
                InputText = false;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.A && e.Control) {
                box.SelectionStart = 0;
                box.SelectionLength = box.Text.Length;
                InputText = false;
                e.SuppressKeyPress = true;
            } else {
                if (!WasItemsCleared) {
                    int i = box.SelectionStart;
                    int j = box.SelectionLength;
                    box.Items.Clear();
                    WasItemsCleared = true;
                    box.SelectionStart = i;
                    box.SelectionLength = j;
                }
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) {
                    box.SelectionLength = 0;
                }
                InputText = true;
            }
        }
        public static void ComboBox_TextChanged(object sender, EventArgs e) {
            ComboBox box = sender as ComboBox;
            if (box is null) 
                return;
            if (InputText) {
                if (!WasItemsCleared) {
                    int i = box.SelectionStart;
                    int j = box.SelectionLength;
                    box.Items.Clear();
                    WasItemsCleared = true;
                    box.SelectionStart = i;
                    box.SelectionLength = j;
                }
                InputText = false;
            }
        }
        public static void ComboBox_Enter(object sender, EventArgs e) {
            ComboBox box = sender as ComboBox;
            if (box is null)
                return;
            if (box.AccessibleName?.Contains("#useentitypreset") == true && Instance.Settings?.PresetEntityNameList is HashSet<string> PresetEntityNames) {
                int i = 0;
                int count = PresetEntityNames.Count;
                WasItems = new object[count];
                foreach (string n in PresetEntityNames) {
                    i++;
                    if (i > count) { break; }
                    WasItems[i - 1] = n;
                }
                box.Items.Clear();
                box.Items.AddRange(WasItems);
            }
             else   if (box.AccessibleName?.Contains("#subrooms_asitems") == true) {
                int i = MainContent.allSubRoomName.Count;
                WasItems = new object[i];
                foreach (string n in MainContent.allSubRoomName) {
                    i--;
                    if (i < 0) { break; }
                    WasItems[i] = n;
                }
                box.Items.Clear();
                box.Items.AddRange(WasItems);

            } else {
                WasItems = new object[box.Items.Count];
                box.Items.CopyTo(WasItems, 0);
            }
            WasItemsCleared = false;
            InputText = false;
        }
        public static void ComboBox_GotFocus(object sender, EventArgs e) {
            ComboBox box = sender as ComboBox;
            if (box is null)
                return;
            box.SelectionStart = box.Text.Length;
            box.SelectionLength = 0;
        }
        public static void ComboBox_RestoreDropDown(object sender, EventArgs e) {
            ComboBox box = sender as ComboBox;
            if (box is null)
                return;
            if (WasItemsCleared) {
                box.Items.AddRange(WasItems);
                box.SelectedItem = box.Text;
                WasItemsCleared = false;
            }
            box.BeginInvoke(new Action(() => {
                box.Invalidate();
            }));
            InputText = false;
        }
        public static void ComboBox_SelectedIndexChanged(object sender, EventArgs e) {
            ComboBox box = sender as ComboBox;
            if (box is null)
                return;
            box.BeginInvoke(new Action(() => {
                box.SelectionStart = box.Text.Length;
                box.SelectionLength = 0;
            }));
        }


        private static void TextBox_KeyDown(object sender, KeyEventArgs e) {
            TextBox box = sender as TextBox;
            if (box is null) {
                return;
            }
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Subtract) {
                if (int.TryParse(box.Text, out int i)) {
                    if (i > 0 || box.AccessibleName?.Contains("#negative_able") == true) {
                        box.Text = $"{i -1}";
                    } else {
                        box.Text = null;
                    }
                } else {
                    box.Text = "0";
                }
                box.SelectionStart = box.TextLength;
                box.SelectionLength = 0;
            }
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Add) {
                if (int.TryParse(box.Text, out int i)) {
                    box.Text = $"{i + 1}";
                } else {
                    box.Text = "0";
                }
                box.SelectionStart = box.TextLength;
                box.SelectionLength = 0;
            }
        }
        private static void CheckedListBox_EnterOrLeave(object sender, EventArgs e) {
            CheckedListBox box = sender as CheckedListBox;
            if (box is null) {
                return;
            }
            box.SelectedIndex = -1;
        }

        private static void TextBox_MouseWheel(object sender, MouseEventArgs e) {
            TextBox box = sender as TextBox;
            if (box is null) {
                return;
            }
            if (e is HandledMouseEventArgs handledArgs) {
                handledArgs.Handled = true;
            }
            if (e.Delta > 0) {
                if (int.TryParse(box.Text, out int i)) {
                    if (i > 0 || box.AccessibleName?.Contains("#negative_able") == true) {
                        box.Text = $"{i - 1}";
                    } else {
                        box.Text = null;
                    }
                } else {
                    box.Text = "0";
                }
                box.SelectionStart = box.TextLength;
                box.SelectionLength = 0;
            } else {
                if (int.TryParse(box.Text, out int i)) {
                    box.Text = $"{i + 1}";
                } else {
                    box.Text = "0";
                }
                box.SelectionStart = box.TextLength;
                box.SelectionLength = 0;
            }
        }
        private static void TextBox_SetNegativeAble(TextBox box) {
            box.AccessibleName += "#negative_able";
        }
        private static void ComboBox_SubRoomAsItemsRange(ComboBox box) {
            box.AccessibleName += "#subrooms_asitems";
        }
        private static void ComboBox_UseEntityNamePreset(ComboBox box) {
            box.AccessibleName += "#useentitypreset";
        }

        public static void GotFocus(object sender, EventArgs e) {
            Control c = sender as Control;
            ToLR_PrevTextLength = c.Text.Length;
            if (c is null) {
                return;
            }

            ToLR_PrevTextLength = c.Text.Length;
            Panel panel = Instance.NewRoomEditBox;
            int TLeft = c.Location.X - 40;
            int TRight = c.Location.X + c.Width;
            int Width = panel.Width - 20;
            int rightOver = TRight - Width;

            if (rightOver > 0) {
                hScrollBar.Value = Math.Min(hScrollBar.Value + rightOver, hScrollBar.Maximum);

            } else if (TLeft < 0) {
                hScrollBar.Value = Math.Max(hScrollBar.Value + TLeft, hScrollBar.Minimum);
            }
        }
        private static int ToLR_PrevTextLength = 0;
        public static void TextChanged(object sender, EventArgs e) {
            Control c = sender as Control;
            if (c is null) {
                return;
            }
            c.Invalidate();
            if (c.Focused) {
                Panel panel = Instance.NewRoomEditBox;
                int TLeft = c.Location.X - 40;
                int TRight = c.Location.X + c.Width;
                int Width = panel.Width - 20;
                int rightOver = TRight - Width;

                if (c.Text.Length > ToLR_PrevTextLength && rightOver > 0) {
                    hScrollBar.Value = Math.Min(hScrollBar.Value + rightOver, hScrollBar.Maximum);

                } else if (c.Text.Length < ToLR_PrevTextLength && TLeft < 0) {
                    hScrollBar.Value = Math.Max(hScrollBar.Value + TLeft, hScrollBar.Minimum);
                }
                ToLR_PrevTextLength = c.Text.Length;
            }
        }

        public static void Invalidated_ReWidth(object sender, EventArgs e) {
            Control c = sender as Control;
            Graphics g = c.CreateGraphics();  // 临时图形

            switch (c) {
                case ComboBox box:
                    int TextWidth = (int)g.MeasureString(c.Text, c.Font).Width + 25;
                    box.Width = Math.Max(TextWidth, 40);
                    if (box.Text.EndsWith("..") || box.Text == "*") {
                        c.ForeColor = Color.Gray;
                    }
                    break;
                case TextBox box:
                    bool d = box.Text.EndsWith("..") || box.Text == "*";
                    TextWidth = (int)g.MeasureString(box.Text, box.Font).Width + 10;
                    if (d)
                        TextWidth -= 10;
                    box.Width = Math.Max(TextWidth, 20);
                    if (d) {
                        c.ForeColor = Color.Gray;
                    }
                    break;
                case CheckedListBox box:
                    TextWidth = (int)g.MeasureString(box.Text, box.Font).Width + 20;
                    box.Width = Math.Max(TextWidth, 20);
                    break;
                case Button button:
                    TextWidth = (int)g.MeasureString(button.Text, button.Font).Width + 20;
                    button.Width = Math.Max(TextWidth, 20);
                    break;
            }
            c.Parent?.Invalidate();
        }
    }
}
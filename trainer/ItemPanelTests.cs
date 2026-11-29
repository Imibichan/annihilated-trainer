using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trainer;

internal static class ItemPanelTests
{
    static int checks;

    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
        checks++;
    }

    static T Find<T>(Control root, string name) where T : Control
    {
        Control[] found = root.Controls.Find(name, true);
        Check(found.Length == 1 && found[0] is T, "Missing inventory control: " + name);
        return (T)found[0];
    }

    static void InspectDialog(Form host, Action<Form> inspect, Action click)
    {
        InspectDialogs(host, click, inspect);
    }

    static void InspectDialogs(Form host, Action click, params Action<Form>[] inspect)
    {
        Exception failure = null;
        int shown = 0;
        using (var timer = new System.Windows.Forms.Timer { Interval = 15 })
        {
            timer.Tick += delegate
            {
                var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.Visible && f.Modal && f.Owner == host);
                if (dialog == null || dialog.DialogResult != DialogResult.None) return;
                try
                {
                    if (shown >= inspect.Length) throw new Exception("unexpected extra confirmation");
                    inspect[shown++](dialog);
                }
                catch (Exception ex) { failure = ex; }
                finally { if (dialog.DialogResult == DialogResult.None) dialog.DialogResult = DialogResult.Cancel; }
            };
            timer.Start();
            click();
        }
        if (failure != null) throw failure;
        Check(shown == inspect.Length, "action opens " + inspect.Length + " expected confirmation dialog(s)");
    }

    static void LoadedBagActions(bool readOnly)
    {
        object session = new object();
        var wand = new ItemRow(session, 1, 4, 0, "barrierWand", 12, 3, 1, 1, "Wand", nativePrimary: true, nativeMaterial: true);
        var cloak = new ItemRow(session, 1, 6, 1, "avoidCloak", 9, 0, 1, 1, "Cloak", nativePrimary: true, nativeMaterial: true);
        var rows = new[] { wand, cloak };
        var option = new ItemReinforceOption(session, 1, 2, 3, 0, 4, 5, 1, 1, 0, "");
        var replies = new Queue<object>();
        var permissions = new List<bool>();
        var runner = new Func<bool, Func<Bridge, object>, Task<object>>((write, action) =>
        {
            permissions.Add(write);
            object reply = replies.Dequeue();
            if (reply is Exception) throw (Exception)reply;
            return Task.FromResult(reply);
        });
        using (var host = new Form { Opacity = 0, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual,
            Location = new Point(-16000, -16000), ClientSize = new Size(720, 630) })
        using (var panel = new ItemPanel(readOnly, runner))
        {
            host.Controls.Add(panel);
            host.Show();
            panel.ConnectionChanged(true, true);
            var read = Find<Button>(panel, "itemRead");
            var bag = Find<ListBox>(panel, "itemInventory");
            var detail = Find<TextBox>(panel, "itemDetail");
            var status = Find<Label>(panel, "itemStatus");
            var actions = Find<TabControl>(panel, "itemActions");
            replies.Enqueue(rows);
            read.PerformClick();
            Check(bag.Items.Count == 2 && !permissions.Single(), "reading the bag requests read access");
            replies.Enqueue(new[] { "测试词条" });
            bag.SetSelected(0, true);
            DateTime deadline = DateTime.UtcNow.AddSeconds(2);
            while (!detail.Text.Contains("测试词条") && DateTime.UtcNow < deadline) { Application.DoEvents(); Thread.Sleep(5); }
            Check(detail.Text.Contains("守护之杖") && detail.Text.Contains("12") && detail.Text.Contains("测试词条"), "selected item shows its live details");
            Check(!permissions.Last(), "viewing effects requests read access");
            bag.SetSelected(1, true);
            Check(detail.Text.Contains("2 件") && detail.Text.Contains("轻身斗篷"), "batch selection lists the affected items");
            var apply = Find<Button>(panel, "itemSetDurability");
            var delete = Find<Button>(panel, "itemDelete");
            var add = Find<Button>(panel, "itemAdd");
            var catalog = Find<ListBox>(panel, "itemCatalog");
            catalog.SelectedIndex = 0;
            var prepare = Find<Button>(panel, "itemLoadReinforcements");
            Check(apply.Enabled == !readOnly && delete.Enabled == !readOnly && add.Enabled == !readOnly && prepare.Enabled == !readOnly,
                "populated read-only bag cannot edit, delete, add or prepare options");
            if (readOnly) return;

            InspectDialog(host, dialog =>
            {
                var text = Find<TextBox>(dialog, "itemConfirmationText").Text;
                Check(text.Contains("2 件") && text.Contains("守护之杖") && text.Contains("轻身斗篷"), "delete names every selected copy");
                Check(dialog.AcceptButton == dialog.CancelButton, "delete defaults to cancellation");
            }, delete.PerformClick);
            Check(permissions.Count == 2 && bag.Items.Count == 2, "cancelled delete keeps the bag without any writes");

            actions.SelectedIndex = 1;
            var first = Find<ComboBox>(panel, "itemPrimary");
            var second = Find<ComboBox>(panel, "itemMaterial");
            var preview = Find<Button>(panel, "itemPreview");
            first.SelectedItem = wand;
            Check(!second.Items.Contains(wand) && !preview.Enabled, "one item cannot be its own material");
            second.SelectedItem = cloak;
            var plan = new ItemCombination(wand, cloak, option, wand, new[] { "词条" });
            replies.Enqueue(plan);
            InspectDialog(host, dialog =>
            {
                string text = Find<TextBox>(dialog, "itemConfirmationText").Text;
                Check(text.Contains("消耗") && text.Contains(cloak.Name) && text.Contains("成品"), "preview shows the consumed material and product");
                panel.ConnectionChanged(false, false);
            }, preview.PerformClick);
            Check(permissions.Count == 3 && permissions.Last() && bag.Items.Count == 0 && !preview.Enabled,
                "disconnect during confirmation stops the second combination write");

            panel.ConnectionChanged(true, true);
            replies.Enqueue(rows);
            read.PerformClick();
            actions.SelectedIndex = 2;
            var basis = Find<ComboBox>(panel, "itemBasis");
            var effects = Find<ListBox>(panel, "itemReinforcements");
            var effectSearch = Find<TextBox>(panel, "itemEffectSearch");
            var effectCategory = Find<ComboBox>(panel, "itemEffectCategory");
            var generate = Find<Button>(panel, "itemGenerate");
            basis.SelectedIndex = 1;
            var otherOption = new ItemReinforceOption(session, 1, 2, 13, 1, 0, 10, 1, 1, 0, "");
            var fusionOption = new ItemReinforceOption(session, 1, 2, 14, 2, 65, 0, 1, 1, 0, "");
            replies.Enqueue(new[] { option, otherOption, fusionOption });
            prepare.PerformClick();
            Check(permissions.Last() && !generate.Enabled && effects.Items.Count == 2, "preparation is write-gated and requires a subsequent option choice");
            effects.SelectedIndex = 0;
            int callsAfterPreparation = permissions.Count;
            effectSearch.Text = option.Description;
            Check(effects.Items.Count == 1 && effects.SelectedItem == option && generate.Enabled, "rendered text keeps the actual chosen live option");
            effectSearch.Text = "0_no_such_effect_0";
            Check(effects.Items.Count == 0 && effects.SelectedIndex == -1 && !generate.Enabled && effectSearch.Enabled,
                "empty search hides the old effect and lets the user change the filter");
            Check(Find<Label>(panel, "itemEffectCount").Text.Contains("无匹配"), "empty filtered roll is distinguished from a roll that has not been loaded");
            effectSearch.Clear();
            Check(effects.Items.Count == 2 && effects.SelectedIndex == -1 && !generate.Enabled, "restoring results requires a new choice");
            effectCategory.SelectedItem = "光标与判定";
            Check(effects.Items.Count == 1 && effects.Items[0] == otherOption, "effect category keeps only matching objects from this roll");
            effectSearch.Text = option.Description;
            Check(effects.Items.Count == 0 && permissions.Count == callsAfterPreparation, "category and text intersect without rerolling");
            effectCategory.SelectedItem = "全部";
            effectSearch.Clear();
            effects.SelectedItem = option;
            replies.Enqueue(rows.Concat(new[] { wand }).ToArray());
            generate.PerformClick();
            Check(permissions.Last() && bag.Items.Count == 3 && status.Text.Contains("保留"), "generation reports a retained original and refreshes the bag");

            var durability = Find<NumericUpDown>(panel, "itemDurability");
            bag.SetSelected(0, true);
            bag.SetSelected(1, true);
            durability.Value = 999;
            replies.Enqueue(rows);
            apply.PerformClick();
            Check(permissions.Last() && status.Text.Contains("2 件") && status.Text.Contains("999"), "batch durability uses the requested value and count");

            actions.SelectedIndex = 0;
            Find<TextBox>(panel, "itemSearch").Text = "barrierWand";
            catalog.SelectedIndex = 0;
            replies.Enqueue(rows.Concat(new[] { wand }).ToArray());
            add.PerformClick();
            Check(permissions.Last() && bag.Items.Count == 3 && status.Text.Contains("守护之杖"), "adding a catalog match refreshes the bag and reports its name");
            bag.SetSelected(0, true);
            bag.SetSelected(1, true);
            replies.Enqueue(new[] { wand });
            InspectDialog(host, dialog => Find<Button>(dialog, "itemConfirmAccept").PerformClick(), delete.PerformClick);
            Check(permissions.Last() && bag.Items.Count == 1 && status.Text.Contains("已删除所选 2 件"), "confirmed deletion shows the returned inventory");

            actions.SelectedIndex = 1;
            replies.Enqueue(rows);
            read.PerformClick();
            first.SelectedItem = wand;
            second.SelectedItem = cloak;
            int beforePreview = permissions.Count;
            replies.Enqueue(plan);
            replies.Enqueue(new[] { wand });
            InspectDialog(host, dialog => Find<Button>(dialog, "itemConfirmAccept").PerformClick(), preview.PerformClick);
            Check(permissions.Count == beforePreview + 2 && permissions.Skip(beforePreview).All(write => write) &&
                bag.Items.Count == 1 && status.Text.Contains("已消耗材料「轻身斗篷」"), "confirmed preview applies once and reports the material consumed");

            replies.Enqueue(rows);
            read.PerformClick();
            actions.SelectedIndex = 2;
            replies.Enqueue(new[] { option });
            prepare.PerformClick();
            effects.SelectedIndex = 0;
            actions.SelectedIndex = 1;
            first.SelectedItem = wand;
            second.SelectedItem = cloak;
            int beforeCancel = permissions.Count;
            replies.Enqueue(new ItemCombinationOptionsRequiredException());
            InspectDialog(host, dialog =>
            {
                string text = Find<TextBox>(dialog, "itemConfirmationText").Text;
                Check(text.Contains("营火") && text.Contains("刷新") && text.Contains("保留"), "refresh prompt explains the existing roll and cancel outcome");
                Check(dialog.AcceptButton == dialog.CancelButton, "candidate refresh defaults to cancellation");
            }, preview.PerformClick);
            Check(permissions.Count == beforeCancel + 1 && bag.Items.Count == 2 && effects.SelectedItem == option &&
                preview.Enabled, "declining a campfire reroll makes no further call and preserves both options and inventory");

            int beforeReroll = permissions.Count;
            var replacement = new ItemReinforceOption(session, 1, 7, 8, 0, 5, 3, 1, 1, 0, "");
            replies.Enqueue(new ItemCombinationOptionsRequiredException());
            replies.Enqueue(new[] { replacement });
            replies.Enqueue(plan);
            replies.Enqueue(new[] { wand });
            InspectDialogs(host, preview.PerformClick,
                dialog => Find<Button>(dialog, "itemConfirmAccept").PerformClick(),
                dialog =>
                {
                    Check(permissions.Count == beforeReroll + 3 && Find<TextBox>(dialog, "itemConfirmationText").Text.Contains("消耗材料"),
                        "after approving one refresh, the second dialog confirms the material before applying");
                    Check(!effects.Items.Contains(option) && effects.SelectedIndex < 0, "old campfire option cannot survive the refresh");
                    Find<Button>(dialog, "itemConfirmAccept").PerformClick();
                });
            Check(permissions.Count == beforeReroll + 4 && permissions.Skip(beforeReroll).All(write => write) &&
                bag.Items.Count == 1 && status.Text.Contains("已消耗材料"), "refresh, one preview retry, and apply follow explicit approval");

            string error = new string('错', 250);
            replies.Enqueue(new InvalidOperationException(error));
            read.PerformClick();
            Application.DoEvents();
            Check(status.Height <= status.Font.Height * 2 && !panel.HorizontalScroll.Visible &&
                Find<TextBox>(panel, "itemHistory").Text.Contains(error), "long errors stay in the log without pushing the inventory off screen");
        }
    }

    static void ModifiedMaterials()
    {
        object session = new object();
        var plain = new ItemRow(session, 1, 10, 0, "ironSword", 9, 1, 1, 1, "Sword", nativePrimary: true, nativeMaterial: true);
        var other = new ItemRow(session, 1, 11, 1, "ironSword", 8, 1, 1, 1, "Sword", nativePrimary: true, nativeMaterial: true);
        var reinforced = new ItemRow(session, 1, 12, 2, "ironSword", 7, 1, 1, 1, "Sword", reinforceCount: 1, nativeMaterial: true);
        var fused = new ItemRow(session, 1, 13, 3, "ironSword", 6, 1, 1, 1, "Sword", reinforceCount: 1, combined: true, nativeMaterial: true);
        var invalid = new ItemRow(session, 1, 14, 4, "ironSword", 5, 1, 1, 1, "Sword");
        var rows = new[] { plain, other, reinforced, fused, invalid };
        using (var host = new Form { Opacity = 0, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual,
            Location = new Point(-16000, -16000), ClientSize = new Size(720, 630) })
        using (var panel = new ItemPanel(false, (write, action) => Task.FromResult((object)rows)))
        {
            host.Controls.Add(panel);
            host.Show();
            panel.ConnectionChanged(true, true);
            Find<Button>(panel, "itemRead").PerformClick();
            Find<TabControl>(panel, "itemActions").SelectedIndex = 1;
            var primary = Find<ComboBox>(panel, "itemPrimary");
            var material = Find<ComboBox>(panel, "itemMaterial");
            var hide = Find<CheckBox>(panel, "itemHideCultivated");
            var preview = Find<Button>(panel, "itemPreview");
            Check(primary.Items.Cast<ItemRow>().SequenceEqual(new[] { plain, other }), "only eligible plain copies can be bases");
            primary.SelectedItem = plain;
            Check(!hide.Checked && material.Items.Cast<ItemRow>().SequenceEqual(new[] { other, reinforced, fused }),
                "eligible modified materials are shown by default and the chosen base is omitted");
            Check(material.GetItemText(other).Contains("[未强化]") && material.GetItemText(reinforced).Contains("[已强化]") &&
                material.GetItemText(fused).Contains("[已合成]"), "same-name material choices show their cultivation history");
            material.SelectedItem = fused;
            primary.SelectedItem = other;
            Check(material.SelectedItem == fused && preview.Enabled, "changing bases keeps an eligible selected material");
            hide.Checked = true;
            Check(material.Items.Count == 1 && material.Items[0] == plain && material.SelectedIndex == -1 && !preview.Enabled,
                "hiding a selected cultivated material leaves no substitute selected");
            hide.Checked = false;
            material.SelectedItem = plain;
            primary.SelectedItem = plain;
            Check(material.SelectedIndex == -1 && !preview.Enabled, "making the current material the base clears it");
            panel.ConnectionChanged(false, false);
            panel.ConnectionChanged(true, true);
            Check(primary.Items.Count == 0 && material.Items.Count == 0 && !preview.Enabled, "reconnect discards both fusion targets");
        }
    }

    static void ReconnectWhileLoadingEffects()
    {
        var row = new ItemRow(new object(), 1, 10, 0, "ironSword", 9, 1, 1, 1, "Sword");
        var oldOption = new ItemReinforceOption(row.Session, 1, 2, 12, 0, 3, 2, 1, 1, 0, "");
        var pending = new TaskCompletionSource<object>();
        using (var host = new Form { Opacity = 0, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual,
            Location = new Point(-16000, -16000), ClientSize = new Size(720, 630) })
        using (var panel = new ItemPanel(false, (write, action) => write ? pending.Task : Task.FromResult((object)new[] { row })))
        {
            host.Controls.Add(panel);
            host.Show();
            panel.ConnectionChanged(true, true);
            var read = Find<Button>(panel, "itemRead");
            read.PerformClick();
            Find<TabControl>(panel, "itemActions").SelectedIndex = 2;
            var prepare = Find<Button>(panel, "itemLoadReinforcements");
            var effects = Find<ListBox>(panel, "itemReinforcements");
            prepare.PerformClick();
            Check(!prepare.Enabled && !read.Enabled, "a pending roll prevents a second refresh");
            panel.ConnectionChanged(false, false);
            panel.ConnectionChanged(true, false);
            read.PerformClick();
            var status = Find<Label>(panel, "itemStatus");
            string current = status.Text;
            pending.SetResult(new[] { oldOption });
            Application.DoEvents();
            Find<TextBox>(panel, "itemEffectSearch").Text = oldOption.Description;
            Check(effects.Items.Count == 0 && status.Text == current && !prepare.Enabled &&
                !Find<Button>(panel, "itemGenerate").Enabled, "a previous session's pending roll stays discarded after a read-only reconnect");
        }
    }

    static void VisibleIn(Control child, Control container)
    {
        Rectangle bounds = child.RectangleToScreen(child.ClientRectangle);
        for (Control parent = child.Parent; parent != null; parent = parent.Parent)
        {
            Rectangle viewport = parent.RectangleToScreen(parent.ClientRectangle);
            Check(viewport.Contains(bounds), child.Name + " is visible inside " + parent.GetType().Name + " (" + bounds + " within " + viewport + ")");
            if (parent == container) break;
        }
    }

    static void StandardWindowLayout()
    {
        using (var host = new TrainerWindow(true, true) { Opacity = 0, ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual, Location = new Point(-16000, -16000) })
        {
            host.Show();
            var outer = host.Controls.OfType<TabControl>().Single();
            outer.SelectedIndex = 1;
            Application.DoEvents();
            var panel = Find<ItemPanel>(host, "itemPanel");
            var actions = Find<TabControl>(panel, "itemActions");
            Check(!panel.HorizontalScroll.Visible && !panel.VerticalScroll.Visible, "standard inventory window fits without scrolling");
            foreach (string name in new[] { "itemCreditName", "itemAcquisitionNote", "itemSetDurability", "itemDelete", "itemAdd", "itemHistory" })
                VisibleIn(Find<Control>(panel, name), host);
            foreach (var entry in new[] { new { Page = 0, List = "itemCatalog" }, new { Page = 2, List = "itemReinforcements" } })
            {
                actions.SelectedIndex = entry.Page;
                Application.DoEvents();
                var choices = Find<ListBox>(panel, entry.List);
                Check(choices.ClientSize.Height >= choices.ItemHeight * 4, entry.List + " shows at least four rows together");
                VisibleIn(choices, host);
            }
            VisibleIn(Find<Button>(panel, "itemGenerate"), host);
            VisibleIn(Find<Button>(panel, "itemLoadReinforcements"), host);
            actions.SelectedIndex = 1;
            VisibleIn(Find<Button>(panel, "itemPreview"), host);
            outer.SelectedIndex = 2;
            Application.DoEvents();
            foreach (string name in new[] { "saveDirectory", "saveInspect", "saveBackup", "saveRepair", "saveRestore" })
                VisibleIn(Find<Control>(outer.SelectedTab, name), host);
        }
    }

    [STAThread]
    public static void Main()
    {
        Type panelType = Assembly.GetExecutingAssembly().GetType("ItemPanel");
        Check(panelType != null, "The trainer needs an inventory editor panel.");
        foreach (bool readOnly in new[] { false, true })
        {
            int reads = 0;
            var delayed = new TaskCompletionSource<object>();
            Func<bool, Func<Bridge, object>, Task<object>> run = (write, action) =>
            {
                if (write) throw new Exception("Unexpected write during panel setup or inventory read.");
                reads++;
                return delayed.Task;
            };
            using (var host = new Form { ShowInTaskbar = false, Opacity = 0,
                StartPosition = FormStartPosition.Manual, Location = new Point(-16000, -16000),
                ClientSize = new Size(720, 630), Font = new Font("Microsoft YaHei UI", 10) })
            using (var panel = (UserControl)Activator.CreateInstance(panelType, readOnly, run))
            {
                host.Controls.Add(panel);
                host.Show();
                Application.DoEvents();
                Label credit = Find<Label>(panel, "itemCreditName");
                Check(credit.Text == "夜随我心暗丶" && credit.Font.Bold && credit.Visible, "visible bold contributor name");
                Label prefix = Find<Label>(panel, "itemCreditPrefix");
                Check(prefix.Text == "B站：" && prefix.Right <= credit.Left, "credit line reads in the requested order");
                var acquisition = Find<Label>(panel, "itemAcquisitionNote");
                Check(acquisition.Visible && acquisition.Text.Contains("可能") && acquisition.Text.Contains("全局"),
                    "players see the possible global collection change before adding an item");
                var read = Find<Button>(panel, "itemRead");
                Check(credit.PointToScreen(Point.Empty).Y < read.PointToScreen(Point.Empty).Y, "credit precedes the inventory controls");
                Check(!read.Enabled, "inventory read unavailable while disconnected");
                string[] writes = { "itemSetDurability", "itemDelete", "itemAdd", "itemPreview", "itemLoadReinforcements", "itemGenerate" };
                foreach (string name in writes) Check(!Find<Button>(panel, name).Enabled, "disconnected: " + name);
                NumericUpDown durability = Find<NumericUpDown>(panel, "itemDurability");
                Check(durability.Minimum == 1 && durability.Maximum == 999, "durability range must be 1 through 999");
                var connect = panelType.GetMethod("ConnectionChanged");
                connect.Invoke(panel, new object[] { true, true });
                Check(read.Enabled && reads == 0, "connect enables a manual read");
                if (readOnly)
                    foreach (string name in writes) Check(!Find<Button>(panel, name).Enabled, "read-only: " + name);
                var search = Find<TextBox>(panel, "itemSearch");
                var catalog = Find<ListBox>(panel, "itemCatalog");
                Check(catalog.ClientSize.Height >= catalog.ItemHeight * 4, "at least four catalog choices are visible without opening a menu");
                var category = Find<ComboBox>(panel, "itemCategory");
                search.Text = "BARRIERWAND";
                Check(catalog.Items.Count == 1 && catalog.Items[0].ToString().Contains("守护之杖"), "search matches a resource regardless of case");
                catalog.SelectedIndex = 0;
                var wand = (CatalogEntry)catalog.SelectedItem;
                category.SelectedItem = "攻击";
                Check(catalog.Items.Count == 0 && catalog.SelectedIndex == -1, "item name search respects the selected game category");
                category.SelectedItem = "格挡";
                Check(catalog.Items.Count == 1 && catalog.Items[0] == wand && catalog.SelectedIndex == -1, "switching back keeps results available for explicit selection");
                search.Text = "宝箱池";
                Check(catalog.Items.Contains(wand) && catalog.Items.Cast<CatalogEntry>().All(x => x.Tag.Contains("宝箱池")), "source search within game category");
                category.SelectedItem = "全部";
                search.Text = "轻身斗篷";
                Check(catalog.Items.Count == 1 && catalog.Items[0].ToString().Contains("avoidCloak"), "search matches a Chinese name");
                search.Text = "0_no_such_item_0";
                Check(catalog.Items.Count == 0 && !Find<Button>(panel, "itemAdd").Enabled, "no match cannot add an old selection");
                Check(Find<Label>(panel, "itemCatalogCount").Text.Contains("无匹配"), "catalog shows when its two filters have no match");
                read.PerformClick();
                Check(reads == 1 && !read.Enabled, "in-flight refresh disables duplicate reads");
                connect.Invoke(panel, new object[] { false, false });
                connect.Invoke(panel, new object[] { true, false });
                string newStatus = Find<Label>(panel, "itemStatus").Text;
                delayed.SetException(new Exception("旧连接的读取结果"));
                Application.DoEvents();
                Check(Find<Label>(panel, "itemStatus").Text == newStatus && read.Enabled, "old refresh cannot alter a new connection");
                Check(!Find<Button>(panel, "itemLoadReinforcements").Enabled, "a write-restricted connection cannot prepare candidates");
            }
        }
        LoadedBagActions(true);
        LoadedBagActions(false);
        ModifiedMaterials();
        ReconnectWhileLoadingEffects();
        StandardWindowLayout();
        Console.WriteLine("PASS " + checks + " inventory UI assertions");
    }
}

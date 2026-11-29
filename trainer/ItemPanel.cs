using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trainer;

public sealed class ItemPanel : UserControl
{
    readonly bool readOnly;
    readonly Func<bool, Func<Bridge, object>, Task<object>> run;
    readonly Button read = ActionButton("itemRead", "读取背包");
    readonly Label status = Caption("", "itemStatus");
    readonly ListBox inventory = new ListBox { Name = "itemInventory", Dock = DockStyle.Fill,
        SelectionMode = SelectionMode.MultiExtended, IntegralHeight = false, HorizontalScrollbar = true };
    readonly TextBox detail = Readout("itemDetail");
    readonly NumericUpDown durability = new NumericUpDown { Name = "itemDurability", Minimum = 1, Maximum = 999, Width = 70 };
    readonly Button apply = ActionButton("itemSetDurability", "应用耐久");
    readonly Button delete = ActionButton("itemDelete", "删除所选…");
    readonly TextBox search = new TextBox { Name = "itemSearch", Dock = DockStyle.Fill };
    readonly ComboBox category = Picker("itemCategory");
    readonly ListBox catalog = ChoiceList("itemCatalog");
    readonly Label catalogCount = Caption("道具", "itemCatalogCount");
    readonly Button add = ActionButton("itemAdd", "添加到背包");
    readonly ComboBox primary = Picker("itemPrimary"), material = Picker("itemMaterial");
    readonly CheckBox hideCultivated = new CheckBox { Name = "itemHideCultivated", Text = "隐藏已强化、已合成的材料", AutoSize = true };
    readonly Button preview = ActionButton("itemPreview", "预览合成…");
    readonly ComboBox basis = Picker("itemBasis"), effectCategory = Picker("itemEffectCategory");
    readonly TextBox effectSearch = new TextBox { Name = "itemEffectSearch", Dock = DockStyle.Fill };
    readonly ListBox effects = ChoiceList("itemReinforcements");
    readonly Label effectCount = Caption("词条", "itemEffectCount");
    ItemReinforceOption[] currentOptions = new ItemReinforceOption[0];
    readonly Button prepare = ActionButton("itemLoadReinforcements", "刷新强化词条");
    readonly Button generate = ActionButton("itemGenerate", "生成新道具");
    readonly TextBox history = Readout("itemHistory");
    bool connected, canWrite, busy, loaded, filling;
    int revision, detailRevision;
    Form confirmation;

    public ItemPanel(bool readOnly, Func<bool, Func<Bridge, object>, Task<object>> run)
    {
        if (run == null) throw new ArgumentNullException("run");
        this.readOnly = readOnly;
        this.run = run;
        Name = "itemPanel";
        Dock = DockStyle.Fill;
        AutoScroll = true;
        Font = new Font("Microsoft YaHei UI", 10);
        BackColor = Color.FromArgb(246, 247, 250);

        var body = Grid(100);
        body.Dock = DockStyle.Top;
        body.Padding = new Padding(10, 5, 10, 7);
        Controls.Add(body);
        var creditLine = Flow();
        var creditPrefix = Caption("B站：", "itemCreditPrefix");
        var creditName = Caption("夜随我心暗丶", "itemCreditName");
        creditPrefix.Margin = creditName.Margin = new Padding(0, 3, 0, 3);
        creditName.Font = new Font(Font, FontStyle.Bold);
        creditLine.Controls.AddRange(new Control[] { creditPrefix, creditName, Caption("提供道具修改思路") });
        AddRow(body, creditLine);
        var toolbar = Grid(0, 100);
        status.AutoSize = false;
        status.AutoEllipsis = true;
        status.Dock = DockStyle.Fill;
        status.TextAlign = ContentAlignment.MiddleLeft;
        status.ForeColor = Color.FromArgb(54, 81, 87);
        AddRow(toolbar, read, status);
        AddRow(body, toolbar);

        var bag = Grid(45, 55);
        AddRow(bag, Caption("背包道具　·　Ctrl / Shift 可多选"), Caption("道具详情"));
        bag.RowStyles.Add(new RowStyle(SizeType.Absolute, Font.Height * 6 + 10));
        AddRow(bag, inventory, detail);
        AddRow(body, bag);
        var edit = Flow();
        edit.Controls.AddRange(new Control[] { Caption("所选道具耐久"), durability, Caption("（1～999）"), apply, delete });
        AddRow(body, edit);

        var tabs = new TabControl { Name = "itemActions", Dock = DockStyle.Fill,
            Margin = new Padding(3, 5, 3, 3), Height = Font.Height * 11 + 66 };
        inventory.AccessibleName = "背包道具，可按 Ctrl 或 Shift 多选";
        detail.AccessibleName = "道具详情";
        search.AccessibleName = "搜索道具名称、资源名或来源";
        category.AccessibleName = "道具分类";
        category.Items.AddRange(ItemCatalog.Categories);
        category.SelectedIndex = 0;
        catalog.AccessibleName = "可添加道具";
        primary.AccessibleName = "合成基础道具";
        material.AccessibleName = "合成材料道具";
        material.FormattingEnabled = true;
        material.Format += delegate(object sender, ListControlConvertEventArgs e)
        {
            var row = e.ListItem as ItemRow;
            if (row != null) e.Value = "[" + row.CultivationLabel + "] " + row.ToString();
        };
        basis.AccessibleName = "强化基础道具";
        effects.AccessibleName = "强化词条";
        effectCategory.AccessibleName = "强化词条分类";
        effectCategory.Items.AddRange(ReinforcementCategories.All);
        effectCategory.SelectedIndex = 0;
        effectSearch.AccessibleName = "搜索强化词条效果或数值";
        durability.AccessibleName = "所选道具目标耐久";
        var addPage = Page(tabs, "添加道具", 0, 100, 0);
        AddFilters(addPage, category, search, "搜索名称 / 资源名 / 来源");
        addPage.RowStyles.Add(new RowStyle(SizeType.Absolute, Font.Height * 6 + 10));
        AddRow(addPage, catalogCount, catalog, add);
        var note = Caption("添加后进入当前背包。原作可能同时将它记入全局「已获得道具」。", "itemAcquisitionNote");
        AddRow(addPage, note);
        addPage.SetColumnSpan(note, 3);

        var combinePage = Page(tabs, "合成道具", 0, 100, 0);
        AddRow(combinePage, Caption("基础"), primary);
        combinePage.SetColumnSpan(primary, 2);
        AddRow(combinePage, Caption("材料"), material, preview);
        AddRow(combinePage, hideCultivated);
        combinePage.SetColumnSpan(hideCultivated, 3);
        var consumption = Caption("基础道具须未强化、未合成。确认后会消耗选中的材料。");
        AddRow(combinePage, consumption);
        combinePage.SetColumnSpan(consumption, 3);

        var upgradePage = Page(tabs, "强化道具", 0, 100, 0);
        AddRow(upgradePage, Caption("原道具"), basis, prepare);
        AddFilters(upgradePage, effectCategory, effectSearch, "搜索效果 / 数值");
        upgradePage.RowStyles.Add(new RowStyle(SizeType.Absolute, Font.Height * 6 + 10));
        AddRow(upgradePage, effectCount, effects, generate);
        var copyNote = Caption("生成一件带所选强化词条的新道具，保留原道具。");
        AddRow(upgradePage, copyNote);
        upgradePage.SetColumnSpan(copyNote, 3);
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, tabs.Height + tabs.Margin.Vertical));
        AddRow(body, tabs);
        history.AccessibleName = "道具操作记录";
        AddRow(body, Caption("操作记录"));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, Font.Height * 3 + 8));
        AddRow(body, history);

        inventory.SelectedIndexChanged += async delegate { await ShowSelection(); };
        search.TextChanged += delegate { FilterCatalog(); };
        category.SelectedIndexChanged += delegate { FilterCatalog(); };
        catalog.SelectedIndexChanged += delegate { SyncControls(); };
        primary.SelectedIndexChanged += delegate { if (!filling) FilterMaterials(); };
        hideCultivated.CheckedChanged += delegate { FilterMaterials(); };
        material.SelectedIndexChanged += delegate { SyncControls(); };
        basis.SelectedIndexChanged += delegate { SyncControls(); };
        effects.SelectedIndexChanged += delegate { SyncControls(); };
        effectCategory.SelectedIndexChanged += delegate { FilterEffects(); };
        effectSearch.TextChanged += delegate { FilterEffects(); };
        read.Click += async delegate { await ReadBag(); };
        apply.Click += async delegate { await SetDurability(); };
        delete.Click += async delegate { await DeleteSelected(); };
        add.Click += async delegate { await AddItem(); };
        preview.Click += async delegate { await Combine(); };
        prepare.Click += async delegate { await PrepareEffects(); };
        generate.Click += async delegate { await Generate(); };
        FilterCatalog();
        ConnectionChanged(false, false);
    }

    static Label Caption(string text, string name = "")
    {
        return new Label { Name = name, Text = text, AutoSize = true, Anchor = AnchorStyles.Left,
            Margin = new Padding(3, 4, 6, 4) };
    }

    static Button ActionButton(string name, string text)
    {
        return new Button { Name = name, Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(5, 0, 5, 0), Anchor = AnchorStyles.Left, UseVisualStyleBackColor = true };
    }

    static TextBox Readout(string name)
    {
        return new TextBox { Name = name, Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
            ScrollBars = ScrollBars.Vertical, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
    }

    static ComboBox Picker(string name)
    {
        return new ComboBox { Name = name, Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList,
            IntegralHeight = false, DropDownHeight = 220, DropDownWidth = 600 };
    }

    static ListBox ChoiceList(string name)
    {
        return new ListBox { Name = name, Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true };
    }

    static void AddFilters(TableLayoutPanel page, ComboBox category, TextBox query, string searchLabel)
    {
        var filters = Grid(0, 30, 0, 70);
        category.DropDownWidth = 180;
        AddRow(filters, Caption("分类"), category, Caption(searchLabel), query);
        AddRow(page, filters);
        page.SetColumnSpan(filters, page.ColumnCount);
    }

    static FlowLayoutPanel Flow()
    {
        return new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill, Margin = Padding.Empty };
    }

    // A zero-width column follows its controls' preferred width. Others share the remaining space.
    static TableLayoutPanel Grid(params int[] widths)
    {
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = Padding.Empty, ColumnCount = widths.Length };
        foreach (int width in widths)
            grid.ColumnStyles.Add(width == 0 ? new ColumnStyle(SizeType.AutoSize) : new ColumnStyle(SizeType.Percent, width));
        return grid;
    }

    static void AddRow(TableLayoutPanel grid, params Control[] controls)
    {
        int row = grid.RowCount++;
        if (grid.RowStyles.Count <= row) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        for (int col = 0; col < controls.Length; col++) grid.Controls.Add(controls[col], col, row);
    }

    static TableLayoutPanel Page(TabControl tabs, string title, params int[] widths)
    {
        var page = new TabPage(title) { BackColor = Color.White, AutoScroll = true, Padding = new Padding(6, 4, 6, 4) };
        tabs.TabPages.Add(page);
        var grid = Grid(widths);
        grid.Dock = DockStyle.Top;
        page.Controls.Add(grid);
        return grid;
    }

    public void ConnectionChanged(bool connected, bool canWrite)
    {
        revision++;
        this.connected = connected;
        this.canWrite = connected && canWrite && !readOnly;
        busy = false;
        if (confirmation != null) confirmation.DialogResult = DialogResult.Cancel;
        SetBag(null);
        status.Text = !connected ? "请在「角色与战斗」页连接游戏。" :
            this.canWrite ? "已连接，可读取当前背包。" : "只读模式，可读取背包和道具详情。";
        SyncControls();
    }

    void FilterCatalog()
    {
        string query = search.Text.Trim();
        var matches = ItemCatalog.All.Where(entry => ItemCatalog.MatchesCategory(entry, category.SelectedItem as string) &&
            (Contains(entry.Name, query) || Contains(entry.Resource, query) || Contains(entry.Tag, query)));
        ShowChoices(catalog, matches.ToArray());
        catalogCount.Text = "道具" + Environment.NewLine + (catalog.Items.Count == 0 ? "无匹配" : catalog.Items.Count + " 件");
        SyncControls();
    }

    void FilterEffects()
    {
        var matches = currentOptions.Where(option => ReinforcementCategories.Matches(option, effectCategory.SelectedItem as string, effectSearch.Text));
        ShowChoices(effects, matches.ToArray());
        effectCount.Text = "词条";
        if (currentOptions.Length > 0)
            effectCount.Text += Environment.NewLine + (effects.Items.Count == 0 ? "无匹配" : effects.Items.Count + " 项");
        SyncControls();
    }

    static void ShowChoices(ListBox list, object[] choices)
    {
        object selected = list.SelectedItem;
        list.BeginUpdate();
        try
        {
            list.Items.Clear();
            list.Items.AddRange(choices);
            if (selected != null && list.Items.Contains(selected)) list.SelectedItem = selected;
        }
        finally { list.EndUpdate(); }
    }

    void FilterMaterials()
    {
        var selected = material.SelectedItem as ItemRow;
        var choices = inventory.Items.Cast<ItemRow>().Where(row => row.CanBeMaterial && row != primary.SelectedItem &&
            (!hideCultivated.Checked || !row.IsCultivated)).ToArray();
        material.BeginUpdate();
        try
        {
            material.Items.Clear();
            material.Items.AddRange(choices);
            if (selected != null && material.Items.Contains(selected)) material.SelectedItem = selected;
        }
        finally { material.EndUpdate(); }
        SyncControls();
    }

    static bool Contains(string value, string query)
    {
        return value != null && value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    void SyncControls()
    {
        if (filling) return;
        bool usable = connected && !busy;
        bool writable = usable && loaded && canWrite;
        bool hasSelection = inventory.SelectedItems.Count > 0;
        read.Enabled = usable;
        inventory.Enabled = usable && loaded;
        durability.Enabled = apply.Enabled = delete.Enabled = writable && hasSelection;
        add.Enabled = writable && catalog.SelectedItem != null;
        primary.Enabled = writable && primary.Items.Count > 0;
        material.Enabled = writable && material.Items.Count > 0;
        basis.Enabled = hideCultivated.Enabled = writable && inventory.Items.Count > 0;
        preview.Enabled = writable && primary.SelectedItem != null && material.SelectedItem != null &&
            !Object.ReferenceEquals(primary.SelectedItem, material.SelectedItem);
        prepare.Enabled = writable && inventory.Items.Count > 0;
        effectCategory.Enabled = effectSearch.Enabled = writable && currentOptions.Length > 0;
        effects.Enabled = writable && effects.Items.Count > 0;
        generate.Enabled = writable && basis.SelectedItem != null && effects.SelectedItem != null;
    }

    void SetBag(ItemRow[] rows)
    {
        detailRevision++;
        filling = true;
        inventory.BeginUpdate();
        try
        {
            loaded = rows != null;
            inventory.Items.Clear();
            foreach (ComboBox box in new[] { primary, material, basis }) box.Items.Clear();
            currentOptions = new ItemReinforceOption[0];
            FilterEffects();
            if (loaded)
            {
                inventory.Items.AddRange(rows);
                primary.Items.AddRange(rows.Where(row => row.CanBePrimary).ToArray());
                FilterMaterials();
                basis.Items.AddRange(rows);
            }
            detail.Text = !loaded ? "" : rows.Length == 0 ? "背包为空。" : "选择一件道具，查看耐久和词条。";
        }
        finally
        {
            inventory.EndUpdate();
            filling = false;
            SyncControls();
        }
    }

    async Task ShowSelection()
    {
        if (filling) return;
        int selection = ++detailRevision;
        int stamp = revision;
        SyncControls();
        var selected = inventory.SelectedItems.Cast<ItemRow>().ToArray();
        if (selected.Length != 1)
        {
            detail.Text = selected.Length == 0 ? "选择一件道具，查看耐久和词条。" :
                "已选择 " + selected.Length + " 件道具" + Environment.NewLine + String.Join(Environment.NewLine, selected.Select(Describe));
            return;
        }
        var row = selected[0];
        durability.Value = Math.Max(durability.Minimum, Math.Min(durability.Maximum, row.UseLimit));
        string head = row.Name + Environment.NewLine + "资源名　" + row.Resource + Environment.NewLine +
            "当前耐久　" + row.UseLimit + "　　 可攻击次数　" + row.AttackCount + Environment.NewLine;
        detail.Text = head + "正在读取词条…";
        await Task.Delay(100);
        if (!Current(stamp) || selection != detailRevision) return;
        try
        {
            // The shared runner can still be waiting for another game operation after the debounce.
            var lines = (string[])await run(false, b => selection == Volatile.Read(ref detailRevision) ? b.ReadItemEffects(row) : null);
            if (Current(stamp) && selection == detailRevision)
                detail.Text = head + (lines.Length == 0 ? "词条　无" : "词条" + Environment.NewLine + String.Join(Environment.NewLine, lines));
        }
        catch (Exception ex)
        {
            if (Current(stamp) && selection == detailRevision) detail.Text = head + "词条读取失败　" + ex.Message;
        }
    }

    static string Describe(ItemRow row)
    {
        return "#" + (row.Index + 1) + "  " + row.Name + "　耐久 " + row.UseLimit;
    }

    bool Current(int stamp)
    {
        return !IsDisposed && !Disposing && connected && stamp == revision;
    }

    void Report(string text)
    {
        status.Text = text;
        if (history.Lines.Length > 80) history.Lines = history.Lines.Skip(20).ToArray();
        history.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + text + Environment.NewLine);
    }

    async Task Operate(bool write, string progress, Func<int, Task> action)
    {
        if (!connected || busy || (write && (!loaded || !canWrite))) return;
        int stamp = revision;
        busy = true;
        status.Text = progress;
        SyncControls();
        try { await action(stamp); }
        catch (Exception ex)
        {
            if (Current(stamp))
            {
                SetBag(null);
                Report(ex.Message + "　请重新读取背包。");
            }
        }
        finally
        {
            if (Current(stamp)) { busy = false; SyncControls(); }
        }
    }

    async Task ReadBag()
    {
        await Operate(false, "正在读取背包…", async stamp =>
        {
            var rows = (ItemRow[])await run(false, b => b.ReadItems());
            if (!Current(stamp)) return;
            SetBag(rows);
            Report("已读取背包，共 " + rows.Length + " 件道具。");
        });
    }

    async Task WriteBag(int stamp, Func<Bridge, object> action, string result)
    {
        var rows = (ItemRow[])await run(true, action);
        if (!Current(stamp)) return;
        SetBag(rows);
        Report(result + "　背包共 " + rows.Length + " 件。");
    }

    async Task SetDurability()
    {
        var rows = inventory.SelectedItems.Cast<ItemRow>().ToArray();
        int value = Decimal.ToInt32(durability.Value);
        if (rows.Length == 0) return;
        await Operate(true, "正在修改耐久…", stamp =>
            WriteBag(stamp, b => b.SetItemDurability(rows, value), "已将所选 " + rows.Length + " 件道具的耐久设为 " + value + "。"));
    }

    async Task DeleteSelected()
    {
        var rows = inventory.SelectedItems.Cast<ItemRow>().ToArray();
        if (rows.Length == 0) return;
        await Operate(true, "请核对待删除的道具。", async stamp =>
        {
            string text = "从当前背包删除以下 " + rows.Length + " 件道具？" + Environment.NewLine + Environment.NewLine +
                String.Join(Environment.NewLine, rows.Select(Describe));
            bool yes = Confirm("删除所选道具", text, "确认删除");
            if (!Current(stamp)) return;
            if (!yes) { Report("已取消删除。"); return; }
            await WriteBag(stamp, b => b.DeleteItems(rows), "已删除所选 " + rows.Length + " 件道具。");
        });
    }

    async Task AddItem()
    {
        var entry = catalog.SelectedItem as CatalogEntry;
        if (entry == null) return;
        await Operate(true, "正在添加道具…", stamp =>
            WriteBag(stamp, b => b.AddCatalogItem(entry.Resource), "已添加「" + entry.Name + "」。"));
    }

    async Task Combine()
    {
        var source = primary.SelectedItem as ItemRow;
        var cost = material.SelectedItem as ItemRow;
        if (source == null || cost == null || Object.ReferenceEquals(source, cost)) return;
        await Operate(true, "正在预览合成…", async stamp =>
        {
            ItemCombination plan = null;
            bool needsRefresh = false;
            try { plan = (ItemCombination)await run(true, b => b.PreviewItemCombination(source, cost)); }
            catch (ItemCombinationOptionsRequiredException) { needsRefresh = true; }
            if (!Current(stamp)) return;
            if (needsRefresh)
            {
                bool refresh = Confirm("刷新营火候选？",
                    "当前营火候选中没有融合词条。继续会刷新这批候选以取得融合词条，再预览合成。取消会保留当前候选和材料。",
                    "刷新并预览");
                if (!Current(stamp)) return;
                if (!refresh) { Report("已取消刷新，营火候选和材料均已保留。"); return; }
                status.Text = "正在刷新营火候选…";
                await RefreshEffects(stamp);
                if (!Current(stamp)) return;
                status.Text = "正在预览合成…";
                plan = (ItemCombination)await run(true, b => b.PreviewItemCombination(source, cost));
            }
            if (!Current(stamp)) return;
            bool yes = Confirm("合成预览", plan.Summary, "确认合成");
            if (!Current(stamp)) return;
            if (!yes) { Report("已取消合成，材料保留。"); return; }
            await WriteBag(stamp, b => b.ApplyItemCombination(plan), "合成完成，已消耗材料「" + cost.Name + "」。");
        });
    }

    async Task RefreshEffects(int stamp)
    {
        currentOptions = new ItemReinforceOption[0];
        FilterEffects();
        var options = (ItemReinforceOption[])await run(true, b => b.ReadItemReinforcements());
        if (!Current(stamp)) return;
        currentOptions = options;
        FilterEffects();
        Report("已刷新强化词条。");
    }

    async Task PrepareEffects()
    {
        await Operate(true, "正在刷新强化词条…", RefreshEffects);
    }

    async Task Generate()
    {
        var original = basis.SelectedItem as ItemRow;
        var option = effects.SelectedItem as ItemReinforceOption;
        if (original == null || option == null) return;
        await Operate(true, "正在生成强化道具…", stamp => WriteBag(stamp,
            b => b.GenerateReinforcedItem(original, option), "已生成强化道具，原道具「" + original.Name + "」已保留。"));
    }

    bool Confirm(string title, string text, string acceptText)
    {
        using (var dialog = new Form { Text = title, Font = Font, ClientSize = new Size(500, 305),
            StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false,
            ShowInTaskbar = false, FormBorderStyle = FormBorderStyle.FixedDialog, Padding = new Padding(10) })
        {
            var content = Readout("itemConfirmationText");
            content.Text = text;
            content.TabStop = false;
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
            var cancel = ActionButton("itemConfirmCancel", "取消");
            cancel.DialogResult = DialogResult.Cancel;
            var accept = ActionButton("itemConfirmAccept", acceptText);
            accept.DialogResult = DialogResult.OK;
            buttons.Controls.AddRange(new Control[] { cancel, accept });
            dialog.Controls.Add(content);
            dialog.Controls.Add(buttons);
            dialog.CancelButton = dialog.AcceptButton = cancel;
            dialog.Shown += delegate { cancel.Focus(); };
            confirmation = dialog;
            try { return dialog.ShowDialog(FindForm()) == DialogResult.OK; }
            finally { confirmation = null; }
        }
    }
}

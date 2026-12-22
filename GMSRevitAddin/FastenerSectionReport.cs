using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using DB = Autodesk.Revit.DB;
using ElementId = Autodesk.Revit.DB.ElementId;

namespace FastenerSectionReport
{
    // ====================================================================================================
    //  FASTENER - SECTION REPORT — "Fastener Locations" ribbon button (Detail Items panel).
    // ----------------------------------------------------------------------------------------------------
    //  Reports every instance of every type of the "Fasteners - Section" detail-item family that is drawn
    //  in a DRAFTING VIEW which is PLACED ON A SHEET, as a modeless tree: type name → the sheets it
    //  appears on (instance counts at both levels). Instances anywhere else — a drafting view not on a
    //  sheet, any other view type (detail/section/plan/legend), or drawn directly on a sheet — are left
    //  out of the tree and only counted in the summary line, so the user can tell they exist.
    //
    //  Clicking a sheet row opens that sheet and selects the type's instances on it. Revit's API is
    //  single-threaded, so the click raises an ExternalEvent rather than touching the API from the
    //  WinForms callback (same idiom as ExportResultsForm / CycleWorkSets).
    // ====================================================================================================

    /// <summary>One sheet under a type: the instances of that type in drafting views placed on it.</summary>
    public class FastenerLocation
    {
        /// <summary>The sheet to open.</summary>
        public ElementId SheetId;
        /// <summary>The sheet's number — the only text the report shows for a sheet.</summary>
        public string SheetNumber;
        /// <summary>Sort key within a usage group (the sheet number).</summary>
        public string SortKey;
        /// <summary>The sheet's "Grouping - Usage" value; empty when blank or missing.</summary>
        public string Usage;
        /// <summary>The instances of this type on this sheet.</summary>
        public List<ElementId> InstanceIds = new List<ElementId>();
    }

    /// <summary>The sheets (under one type) that share a "Grouping - Usage" value.</summary>
    public class FastenerUsageGroup
    {
        /// <summary>Display name: the usage value, or "(No Grouping)".</summary>
        public string Name;
        public List<FastenerLocation> Sheets = new List<FastenerLocation>();
    }

    /// <summary>One "Fasteners - Section" type and the sheets its instances are placed on.</summary>
    public class FastenerTypeGroup
    {
        public string TypeName;
        /// <summary>The type's "Component - Description" parameter value; empty when unset.</summary>
        public string Description = string.Empty;
        public int InstanceCount;
        /// <summary>Every sheet, flat (for totals).</summary>
        public List<FastenerLocation> Locations = new List<FastenerLocation>();
        /// <summary>The same sheets grouped by "Grouping - Usage" — what the window and PDF display.</summary>
        public List<FastenerUsageGroup> Usages = new List<FastenerUsageGroup>();

        /// <summary>Heading line: the type name, with its Description beside it when it has one.</summary>
        public string HeaderText => string.IsNullOrEmpty(Description) ? TypeName : TypeName + "  —  " + Description;

        /// <summary>Second line under the heading.</summary>
        public string CountText => string.Format("{0} instance{1} on {2} sheet{3}",
            InstanceCount, InstanceCount == 1 ? "" : "s", Locations.Count, Locations.Count == 1 ? "" : "s");
    }

    /// <summary>Totals for the summary line, alongside the reported groups.</summary>
    internal class FastenerCollectStats
    {
        /// <summary>Loaded types with no instance on a drafting view placed on a sheet.</summary>
        public int TypesNotReported;
        /// <summary>Instances skipped because they aren't on a drafting view placed on a sheet.</summary>
        public int InstancesSkipped;
    }

    /// <summary>Ribbon command: collects the report and opens the results window.</summary>
    [Transaction(TransactionMode.Manual)]
    public class LaunchForm : IExternalCommand
    {
        /// <summary>The detail-item family whose types/instances are reported. Matched case-insensitively.</summary>
        internal const string FamilyName = "Fasteners - Section";

        /// <summary>Sheet parameter the sheets are grouped by under each type.</summary>
        internal const string SheetUsageParameter = "Grouping - Usage";

        private const string NoUsageName = "(No Grouping)";

        /// <summary>Groups one type's sheets by usage: groups alphabetical, "(No Grouping)" last,
        /// sheets keep their sheet-number order within a group.</summary>
        /// <summary>Type parameter shown beside each type name.</summary>
        internal const string TypeDescriptionParameter = "Component - Description";

        /// <summary>The type's "Component - Description" value; empty when unset or missing.</summary>
        private static string ReadTypeDescription(DB.FamilySymbol symbol)
            => GMSRevitAddin.RevitParameterHelper.GetDisplayString(symbol, TypeDescriptionParameter);

        private static List<FastenerUsageGroup> GroupByUsage(List<FastenerLocation> locations)
        {
            return locations
                .GroupBy(l => l.Usage ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key.Length == 0 ? 1 : 0)
                .ThenBy(g => g.Key, NaturalComparer.Instance)
                .Select(g => new FastenerUsageGroup
                {
                    Name = g.Key.Length == 0 ? NoUsageName : g.First().Usage,
                    Sheets = g.ToList()
                })
                .ToList();
        }

        public Result Execute(ExternalCommandData commandData, ref string message, DB.ElementSet elements)
        {
            try
            {
                UIDocument uiDoc = commandData.Application.ActiveUIDocument;
                DB.Document doc = uiDoc?.Document;
                if (doc == null)
                {
                    GMSRevitAddin.GmsUi.ShowWarning("Open a project first.", "Fastener Locations");
                    return Result.Cancelled;
                }

                DB.Family family = FindFamily(doc);
                if (family == null)
                    return Result.Cancelled; // FindFamily already told the user what it did find

                FastenerCollectStats stats;
                List<FastenerTypeGroup> groups = Collect(doc, family, out stats);

                int instanceTotal = groups.Sum(g => g.InstanceCount);
                int sheetTotal = groups.SelectMany(g => g.Locations)
                    .Select(l => l.SheetId)
                    .Distinct()
                    .Count();

                string summary = groups.Count == 0
                    ? "No \"" + FamilyName + "\" instances are on a drafting view placed on a sheet."
                    : string.Format("\"{0}\" on drafting views placed on sheets: {1} instance{2} of {3} type{4} across {5} sheet{6}.",
                        FamilyName,
                        instanceTotal, instanceTotal == 1 ? "" : "s",
                        groups.Count, groups.Count == 1 ? "" : "s",
                        sheetTotal, sheetTotal == 1 ? "" : "s");
                if (stats.InstancesSkipped > 0)
                    summary += string.Format(" {0} other instance{1} (not on a drafting view placed on a sheet) not listed.",
                        stats.InstancesSkipped, stats.InstancesSkipped == 1 ? "" : "s");
                if (stats.TypesNotReported > 0)
                    summary += string.Format(" {0} loaded type{1} not on any sheet.",
                        stats.TypesNotReported, stats.TypesNotReported == 1 ? " is" : "s are");

                GMSRevitAddin.GmsLog.Info("FastenerSectionReport: " + summary);
                FastenerReportController.ShowResults(summary, groups, uiDoc, GMSRevitAddin.GmsUi.Owner);
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                GMSRevitAddin.GmsUi.ShowError(ex, "Fastener Locations");
                return Result.Failed;
            }
        }

        /// <summary>
        /// Finds the "Fasteners - Section" family, tolerating differences that are invisible or easy to
        /// miss in Revit's UI: case, spacing, and which dash character was typed (en/em dash, minus
        /// sign, etc.). If several families match, the Detail Items one wins. When none match, tells the
        /// user (and logs) every family whose name starts with "Fastener", so the real name is visible
        /// instead of a bare "not loaded".
        /// </summary>
        private static DB.Family FindFamily(DB.Document doc)
        {
            List<DB.Family> families = new DB.FilteredElementCollector(doc)
                .OfClass(typeof(DB.Family))
                .Cast<DB.Family>()
                .ToList();

            string target = NormalizeName(FamilyName);
            List<DB.Family> matches = families.Where(f => NormalizeName(f.Name) == target).ToList();
            ElementId detailItemCategoryId = new ElementId(DB.BuiltInCategory.OST_DetailComponents);
            DB.Family family = matches.FirstOrDefault(f => f.FamilyCategory != null && f.FamilyCategory.Id == detailItemCategoryId)
                               ?? matches.FirstOrDefault();
            if (family != null)
            {
                GmsLogInfo("found family '" + family.Name + "' (category: " + (family.FamilyCategory?.Name ?? "none") + ")");
                return family;
            }

            List<string> similar = families
                .Where(f => NormalizeName(f.Name).StartsWith("fastener", StringComparison.Ordinal))
                .Select(f => "\"" + f.Name + "\" (" + (f.FamilyCategory?.Name ?? "no category") + ")")
                .OrderBy(s => s, NaturalComparer.Instance)
                .ToList();
            GmsLogInfo("family '" + FamilyName + "' not found among " + families.Count + " families. Fastener* families: " +
                       (similar.Count == 0 ? "none" : string.Join(", ", similar)));

            string msg = "Couldn't find a family named \"" + FamilyName + "\" in this project.";
            if (similar.Count == 0)
                msg += "\n\nNo loaded family name starts with \"Fastener\". (A family that's only nested inside another family, and not shared, isn't visible to this report.)";
            else
                msg += "\n\nFamilies starting with \"Fastener\" in this project:\n  " +
                       string.Join("\n  ", similar.Take(25)) +
                       (similar.Count > 25 ? "\n  … and " + (similar.Count - 25) + " more (see the GMS log)" : "");
            GMSRevitAddin.GmsUi.ShowWarning(msg, "Fastener Locations");
            return null;
        }

        /// <summary>Lower-cases, folds every Unicode dash variant to '-', and removes all whitespace,
        /// so "Fastener – Section", "Fastener-Section" and "fastener - section" compare equal.</summary>
        private static string NormalizeName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return string.Empty;
            var sb = new System.Text.StringBuilder(name.Length);
            foreach (char c in name)
            {
                if (char.IsWhiteSpace(c))
                    continue;
                sb.Append(char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.DashPunctuation || c == '−'
                    ? '-'
                    : char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }

        private static void GmsLogInfo(string text) => GMSRevitAddin.GmsLog.Info("FastenerSectionReport: " + text);

        /// <summary>
        /// Builds the type → sheet tree from instances whose owner view is a drafting view placed on a
        /// sheet (a drafting view can only be placed on one sheet, so each maps to exactly one).
        /// </summary>
        private static List<FastenerTypeGroup> Collect(DB.Document doc, DB.Family family, out FastenerCollectStats stats)
        {
            stats = new FastenerCollectStats();

            // drafting viewId → the sheet it's placed on
            var sheetByDraftingView = new Dictionary<ElementId, DB.ViewSheet>();
            foreach (DB.ViewSheet sheet in new DB.FilteredElementCollector(doc).OfClass(typeof(DB.ViewSheet)).Cast<DB.ViewSheet>())
            {
                foreach (ElementId vpId in sheet.GetAllViewports())
                {
                    if (doc.GetElement(vpId) is DB.Viewport vp &&
                        doc.GetElement(vp.ViewId) is DB.View view &&
                        view.ViewType == DB.ViewType.DraftingView)
                    {
                        sheetByDraftingView[vp.ViewId] = sheet;
                    }
                }
            }

            var groups = new List<FastenerTypeGroup>();

            foreach (ElementId symbolId in family.GetFamilySymbolIds())
            {
                if (!(doc.GetElement(symbolId) is DB.FamilySymbol symbol))
                    continue;

                // sheetId → location bucket
                var buckets = new Dictionary<ElementId, FastenerLocation>();
                int reported = 0;

                foreach (DB.FamilyInstance fi in new DB.FilteredElementCollector(doc)
                             .WherePasses(new DB.FamilyInstanceFilter(doc, symbolId))
                             .Cast<DB.FamilyInstance>())
                {
                    DB.ViewSheet sheet;
                    if (fi.OwnerViewId == null || !sheetByDraftingView.TryGetValue(fi.OwnerViewId, out sheet))
                    {
                        stats.InstancesSkipped++;
                        continue;
                    }

                    FastenerLocation loc;
                    if (!buckets.TryGetValue(sheet.Id, out loc))
                    {
                        buckets[sheet.Id] = loc = new FastenerLocation
                        {
                            SheetId = sheet.Id,
                            SheetNumber = sheet.SheetNumber,
                            SortKey = sheet.SheetNumber,
                            Usage = GMSRevitAddin.RevitParameterHelper.GetDisplayString(sheet, SheetUsageParameter)
                        };
                    }
                    loc.InstanceIds.Add(fi.Id);
                    reported++;
                }

                if (reported == 0)
                {
                    stats.TypesNotReported++;
                    continue;
                }

                List<FastenerLocation> locations = buckets.Values.OrderBy(l => l.SortKey, NaturalComparer.Instance).ToList();
                groups.Add(new FastenerTypeGroup
                {
                    TypeName = symbol.Name,
                    Description = ReadTypeDescription(symbol),
                    InstanceCount = reported,
                    Locations = locations,
                    Usages = GroupByUsage(locations)
                });
            }

            return groups.OrderBy(g => g.TypeName, NaturalComparer.Instance).ToList();
        }
    }

    /// <summary>Windows Explorer-style "natural" ordering ("#8" before "#10", "A2" before "A10").</summary>
    internal sealed class NaturalComparer : IComparer<string>
    {
        internal static readonly NaturalComparer Instance = new NaturalComparer();

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        private static extern int StrCmpLogicalW(string x, string y);

        public int Compare(string x, string y) => StrCmpLogicalW(x ?? string.Empty, y ?? string.Empty);
    }

    /// <summary>
    /// Bridges the modeless report window (WinForms/UI thread) to Revit's API thread. Holds the single
    /// open window, the UIDocument it reports on, and the ExternalEvent used to navigate.
    /// </summary>
    public static class FastenerReportController
    {
        private static ExternalEvent _navigateEvent;
        private static readonly NavigateHandler _handler = new NavigateHandler();
        private static FastenerReportForm _form;

        /// <summary>The UIDocument the open report describes.</summary>
        public static UIDocument UiDoc { get; private set; }
        /// <summary>The location queued by the most recent <see cref="RequestNavigate"/>.</summary>
        public static FastenerLocation Pending { get; private set; }

        /// <summary>Replaces any open report with a new one (modeless, parented to Revit).</summary>
        public static void ShowResults(string summary, List<FastenerTypeGroup> groups, UIDocument uiDoc, IWin32Window owner)
        {
            // Close any previous window FIRST: its FormClosed handler runs synchronously and clears
            // this state, so setting up the new window before this point would get wiped.
            try { if (_form != null && !_form.IsDisposed) _form.Close(); }
            catch (Exception ex) { GMSRevitAddin.GmsLog.Error("FastenerReport.CloseOld", ex); }

            UiDoc = uiDoc;
            // ExternalEvent.Create must run in a valid API context — Execute (our caller) is one.
            if (_navigateEvent == null)
                _navigateEvent = ExternalEvent.Create(_handler);

            _form = new FastenerReportForm(summary, groups, uiDoc.Document.Title);
            _form.FormClosed += OnFormClosed;
            _form.Show(owner);
        }

        /// <summary>Tears down what the window owned and hands activation back to Revit (a modeless
        /// form doesn't restore it on its own — see CLAUDE.md's "locked UI" notes).</summary>
        private static void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                if (sender is FastenerReportForm closed)
                    closed.FormClosed -= OnFormClosed;

                _form = null;
                Pending = null;
                UiDoc = null;

                if (_navigateEvent != null)
                {
                    _navigateEvent.Dispose();
                    _navigateEvent = null;
                }
            }
            catch (Exception ex) { GMSRevitAddin.GmsLog.Error("FastenerReport.OnFormClosed", ex); }

            GMSRevitAddin.GmsUi.ActivateRevit();
        }

        /// <summary>Queue a location and ask Revit to navigate to it on its own thread.</summary>
        public static void RequestNavigate(FastenerLocation location)
        {
            Pending = location;
            if (_navigateEvent != null && location != null && location.InstanceIds.Count > 0)
                _navigateEvent.Raise();
        }
    }

    /// <summary>Opens the pending location's sheet and selects its instances. Runs in Revit's API context.</summary>
    public class NavigateHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            try
            {
                UIDocument uiDoc = FastenerReportController.UiDoc;
                FastenerLocation loc = FastenerReportController.Pending;
                if (uiDoc == null || loc == null || loc.InstanceIds.Count == 0)
                    return;

                // The window outlives the command: if the user has switched projects since, the stored
                // ids belong to a document that isn't active, and activating its view would throw.
                DB.Document active = app.ActiveUIDocument?.Document;
                if (active == null || !active.Equals(uiDoc.Document))
                {
                    GMSRevitAddin.GmsUi.ShowWarning(
                        "This report is for \"" + uiDoc.Document.Title + "\". Switch back to that project, or run Fastener Locations again.",
                        "Fastener Locations");
                    return;
                }

                DB.Document doc = uiDoc.Document;
                // Drop anything deleted since the report was built.
                List<ElementId> ids = loc.InstanceIds.Where(id => doc.GetElement(id) != null).ToList();

                if (!(doc.GetElement(loc.SheetId) is DB.ViewSheet sheet))
                {
                    GMSRevitAddin.GmsUi.ShowWarning("That sheet no longer exists. Run Fastener Locations again to refresh.", "Fastener Locations");
                    return;
                }

                uiDoc.ActiveView = sheet;
                if (ids.Count > 0)
                    uiDoc.Selection.SetElementIds(ids);
            }
            catch (Exception ex)
            {
                GMSRevitAddin.GmsLog.Error("FastenerReport.Navigate", ex);
            }
        }

        public string GetName() => "GMS Fastener Locations - Navigate";
    }

    /// <summary>
    /// Modeless report window: summary, then per type a collapsible header, its sheets grouped by
    /// "Grouping - Usage", and each group's sheet numbers as a wrapping, comma-separated paragraph of
    /// links (click one to open that sheet and select the type's fasteners on it). "Export PDF…"
    /// writes the same layout to a printable PDF via <see cref="GMSRevitAddin.SimplePdfReport"/>.
    /// </summary>
    public class FastenerReportForm : Form
    {
        private const int StackLeft = 10;
        private const int BodyIndent = 18;      // usage headers, under the type header
        private const int SheetIndent = 12;     // sheet paragraph, under the usage header

        private readonly string _summary;
        private readonly string _documentTitle;
        private readonly List<FastenerTypeGroup> _groups;
        private readonly Panel _content;
        private readonly FlowLayoutPanel _stack;
        private readonly List<TypeSection> _sections = new List<TypeSection>();

        private sealed class TypeSection
        {
            public FastenerTypeGroup Group;
            public Label Header;
            public Label Counts;
            public FlowLayoutPanel Body;
            public List<FlowLayoutPanel> SheetFlows = new List<FlowLayoutPanel>();
            public bool Expanded = true;
        }

        public FastenerReportForm(string summary, List<FastenerTypeGroup> groups, string documentTitle)
        {
            _summary = summary ?? string.Empty;
            _documentTitle = documentTitle ?? string.Empty;
            _groups = groups ?? new List<FastenerTypeGroup>();

            Text = "Fastener Locations - " + _documentTitle;
            Width = 620;
            Height = 640;
            MinimumSize = new Size(420, 320);
            StartPosition = FormStartPosition.CenterScreen;
            MinimizeBox = false;
            // Keep a taskbar entry: this window outlives the command, so the user can always get back to it.
            ShowInTaskbar = true;
            Font = new Font(GMSRevitAddin.DarkTheme.UiFontName, 9f);

            Label summaryLabel = new Label
            {
                Dock = DockStyle.Top,
                Text = _summary,
                AutoSize = false,
                Height = 58,
                Padding = new Padding(10, 8, 10, 4)
            };

            Label hint = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                Padding = new Padding(10, 0, 10, 4),
                Text = _groups.Count > 0
                    ? "Click a type to collapse it. Click a sheet number to open that sheet and select the type's fasteners on it."
                    : string.Empty
            };

            _content = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            _stack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Location = new Point(StackLeft, 2),
                Margin = Padding.Empty
            };
            _content.Controls.Add(_stack);

            Button close = new Button { Text = "Close", Width = 90 };
            close.Click += (s, e) => Close();
            Button export = new Button { Text = "Export PDF…", Width = 110, Enabled = _groups.Count > 0 };
            export.Click += (s, e) => ExportPdf();
            Button expand = new Button { Text = "Expand All", Width = 100 };
            expand.Click += (s, e) => SetAllExpanded(true);
            Button collapse = new Button { Text = "Collapse All", Width = 100 };
            collapse.Click += (s, e) => SetAllExpanded(false);
            GMSRevitAddin.DarkTheme.MarkPrimary(export);
            CancelButton = close;

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 48,
                Padding = new Padding(8)
            };
            buttons.Controls.Add(close);
            buttons.Controls.Add(export);
            buttons.Controls.Add(collapse);
            buttons.Controls.Add(expand);

            BuildSections();

            // Fill first, then the edge-docked controls (last-added Top sits highest).
            Controls.Add(_content);
            Controls.Add(buttons);
            Controls.Add(hint);
            Controls.Add(summaryLabel);

            GMSRevitAddin.DarkTheme.Apply(this);
            ApplyPostThemeColors(hint);

            _content.Resize += (s, e) => UpdateWrapWidths();
            UpdateWrapWidths();
        }

        // ── Building the on-screen report ────────────────────────────────────────────────────────────

        private void BuildSections()
        {
            Font typeFont = new Font(GMSRevitAddin.DarkTheme.UiFontName, 10f, FontStyle.Bold);
            Font usageFont = new Font(GMSRevitAddin.DarkTheme.UiFontName, 9f, FontStyle.Bold);

            _stack.SuspendLayout();
            foreach (FastenerTypeGroup g in _groups)
            {
                var section = new TypeSection { Group = g };

                section.Header = new Label
                {
                    AutoSize = true,
                    Font = typeFont,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 10, 0, 0),
                    Tag = section
                };
                section.Header.Click += (s, e) => SetExpanded(section, !section.Expanded);

                // Counts sit on their own line under the name/description, lined up with the name
                // (past the ▾ glyph), and stay visible when the type is collapsed.
                section.Counts = new Label
                {
                    AutoSize = true,
                    Text = g.CountText,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(BodyIndent, 0, 0, 2),
                    Tag = section
                };
                section.Counts.Click += (s, e) => SetExpanded(section, !section.Expanded);

                section.Body = new FlowLayoutPanel
                {
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Margin = new Padding(BodyIndent, 0, 0, 0)
                };

                foreach (FastenerUsageGroup usage in g.Usages)
                {
                    section.Body.Controls.Add(new Label
                    {
                        AutoSize = true,
                        Font = usageFont,
                        Margin = new Padding(0, 6, 0, 1),
                        Text = usage.Name + "  (" + usage.Sheets.Count + " sheet" + (usage.Sheets.Count == 1 ? "" : "s") + ")"
                    });

                    // The paragraph: one LinkLabel per sheet in a wrapping flow, so it reads as
                    // "Name A, Name B, Name C" and breaks lines between names, never inside one. (One
                    // LinkLabel with many Links can't be used: WinForms measures link areas with
                    // GDI+ character ranges, which overflow past 32 links.)
                    var flow = new FlowLayoutPanel
                    {
                        FlowDirection = FlowDirection.LeftToRight,
                        WrapContents = true,
                        AutoSize = true,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        Margin = new Padding(SheetIndent, 0, 0, 2)
                    };
                    for (int i = 0; i < usage.Sheets.Count; i++)
                    {
                        FastenerLocation loc = usage.Sheets[i];
                        string name = string.IsNullOrWhiteSpace(loc.SheetNumber) ? "(no number)" : loc.SheetNumber;
                        bool last = i == usage.Sheets.Count - 1;
                        var link = new LinkLabel
                        {
                            AutoSize = true,
                            Text = last ? name : name + ",",
                            LinkArea = new LinkArea(0, name.Length), // the comma isn't part of the link
                            LinkBehavior = LinkBehavior.HoverUnderline,
                            Margin = new Padding(0, 0, 2, 1),
                            Padding = Padding.Empty,
                            Tag = loc
                        };
                        link.LinkClicked += (s, e) => FastenerReportController.RequestNavigate((FastenerLocation)((Control)s).Tag);
                        flow.Controls.Add(link);
                    }
                    section.SheetFlows.Add(flow);
                    section.Body.Controls.Add(flow);
                }

                _stack.Controls.Add(section.Header);
                _stack.Controls.Add(section.Counts);
                _stack.Controls.Add(section.Body);
                _sections.Add(section);
                SetExpanded(section, true);
            }
            _stack.ResumeLayout();
        }

        /// <summary>DarkTheme.Apply paints every Label/LinkLabel with the primary text color (and
        /// leaves LinkLabel's link colors at the system blue); restore the muted hint and the gray link
        /// colors afterwards. Same gray values ExportResultsForm uses — no accent hue.</summary>
        private void ApplyPostThemeColors(Label hint)
        {
            hint.ForeColor = GMSRevitAddin.DarkTheme.CurrentMutedText;

            bool dark = false;
            try { dark = UIThemeManager.CurrentTheme == UITheme.Dark; }
            catch { }
            Color linkColor = dark ? Color.FromArgb(0x9c, 0xa5, 0xaf) : Color.FromArgb(0x4b, 0x58, 0x63);
            Color fore = GMSRevitAddin.DarkTheme.CurrentForeText;

            foreach (TypeSection section in _sections)
            {
                section.Counts.ForeColor = GMSRevitAddin.DarkTheme.CurrentMutedText;
                foreach (FlowLayoutPanel flow in section.SheetFlows)
                {
                    foreach (LinkLabel link in flow.Controls.OfType<LinkLabel>())
                    {
                        link.ForeColor = linkColor;    // the trailing comma
                        link.LinkColor = linkColor;
                        link.VisitedLinkColor = linkColor;
                        link.ActiveLinkColor = fore;
                    }
                }
            }
        }

        private void SetExpanded(TypeSection section, bool expanded)
        {
            section.Expanded = expanded;
            section.Body.Visible = expanded;
            section.Header.Text = (expanded ? "▾  " : "▸  ") + section.Group.HeaderText;
        }

        private void SetAllExpanded(bool expanded)
        {
            _stack.SuspendLayout();
            foreach (TypeSection section in _sections)
                SetExpanded(section, expanded);
            _stack.ResumeLayout();
        }

        /// <summary>Re-wraps headers and sheet paragraphs to the visible width (leaving room for the
        /// vertical scrollbar so it never forces a horizontal one).</summary>
        private void UpdateWrapWidths()
        {
            int width = _content.ClientSize.Width - StackLeft * 2 - SystemInformation.VerticalScrollBarWidth;
            if (width < 100) width = 100;

            _stack.SuspendLayout();
            foreach (TypeSection section in _sections)
            {
                section.Header.MaximumSize = new Size(width, 0);
                section.Counts.MaximumSize = new Size(Math.Max(60, width - BodyIndent), 0);
                foreach (Control c in section.Body.Controls)
                {
                    if (c is FlowLayoutPanel flow)
                        flow.MaximumSize = new Size(Math.Max(60, width - BodyIndent - SheetIndent), 0);
                    else
                        c.MaximumSize = new Size(Math.Max(60, width - BodyIndent), 0);
                }
            }
            _stack.ResumeLayout();
        }

        // ── PDF export ───────────────────────────────────────────────────────────────────────────────

        private void ExportPdf()
        {
            string path;
            using (var dlg = new SaveFileDialog
            {
                Title = "Export Fastener Locations to PDF",
                Filter = "PDF files (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = SafeFileName("Fastener Locations - " + _documentTitle + " - " + DateTime.Now.ToString("yyyy-MM-dd") + ".pdf")
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;
                path = dlg.FileName;
            }

            try
            {
                BuildPdf().Save(path);
                GMSRevitAddin.GmsLog.Info("FastenerSectionReport: exported PDF to " + path);
            }
            catch (IOException ex)
            {
                // Most often: a previous export of the same file is still open in a PDF viewer.
                GMSRevitAddin.GmsUi.ShowError("Couldn't write the PDF — if that file is open in a PDF viewer, close it and try again.\n\n" + ex.Message,
                    "Fastener Locations", ex);
                return;
            }
            catch (Exception ex)
            {
                GMSRevitAddin.GmsUi.ShowError(ex, "Fastener Locations");
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                // No PDF viewer associated — the file is still saved; just say where.
                GMSRevitAddin.GmsLog.Error("FastenerSectionReport.OpenPdf", ex);
                GMSRevitAddin.GmsUi.Show("Saved the report to:\n" + path, "Fastener Locations");
            }
        }

        /// <summary>Lays the report out for print: title block, summary, then per type a heading,
        /// usage sub-headings, and comma-separated sheet-number paragraphs (same grouping as the window).</summary>
        private GMSRevitAddin.SimplePdfReport BuildPdf()
        {
            var pdf = new GMSRevitAddin.SimplePdfReport("Fastener Locations — " + _documentTitle);

            pdf.AddText("Fastener Locations", 18, bold: true);
            pdf.AddText(LaunchForm.FamilyName + "  —  " + _documentTitle, 11, spaceBefore: 3, gray: 0.3f);
            pdf.AddText("Generated " + DateTime.Now.ToString("MMMM d, yyyy h:mm tt"), 9, spaceBefore: 1, gray: 0.45f);
            pdf.AddText(_summary, 9.5f, spaceBefore: 8, gray: 0.15f);
            pdf.AddRule(spaceBefore: 6);

            foreach (FastenerTypeGroup g in _groups)
            {
                pdf.AddText(g.HeaderText, 12, bold: true, spaceBefore: 12, keepWithNext: true);
                pdf.AddText(g.CountText, 9.5f, indent: 14, spaceBefore: 1, gray: 0.4f, keepWithNext: true);
                foreach (FastenerUsageGroup usage in g.Usages)
                {
                    pdf.AddText(usage.Name + "  (" + usage.Sheets.Count + " sheet" + (usage.Sheets.Count == 1 ? "" : "s") + ")",
                        10, bold: true, indent: 14, spaceBefore: 5, gray: 0.25f, keepWithNext: true);

                    var names = new List<string>();
                    for (int i = 0; i < usage.Sheets.Count; i++)
                    {
                        string name = string.IsNullOrWhiteSpace(usage.Sheets[i].SheetNumber) ? "(no number)" : usage.Sheets[i].SheetNumber;
                        names.Add(i == usage.Sheets.Count - 1 ? name : name + ",");
                    }
                    pdf.AddUnits(names, 9.5f, indent: 28, spaceBefore: 1, gray: 0.1f);
                }
            }
            return pdf;
        }

        private static string SafeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name;
        }
    }
}

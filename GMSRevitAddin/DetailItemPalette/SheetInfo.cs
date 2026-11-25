using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace GMS.Tools.DetailItemPalette
{
    public class SheetInfo
    {
        public ElementId SheetId { get; set; } = ElementId.InvalidElementId;
        public string SheetNumber { get; set; } = string.Empty;
        public string SheetName { get; set; } = string.Empty;
        public int InstanceCount { get; set; }

        /// <summary>The sheet's <c>"Grouping - Usage"</c> parameter value (trimmed); empty when the
        /// sheet has no such parameter or it is blank. Drives the pane's grouped sheet list.</summary>
        public string Grouping { get; set; } = string.Empty;

        public string DisplayName => $"({InstanceCount}) {SheetNumber} - {SheetName}";
    }

    /// <summary>One heading in the pane's sheet list: every <see cref="SheetInfo"/> that shares a
    /// <c>"Grouping - Usage"</c> value.</summary>
    public class SheetGroup
    {
        public string Name { get; set; } = string.Empty;
        public List<SheetInfo> Sheets { get; set; } = [];

        /// <summary>False only when every sheet is ungrouped — a lone "(No Grouping)" header is noise.</summary>
        public bool ShowHeader { get; set; } = true;

        public string HeaderText => $"{Name} ({Sheets.Count})";
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using GMSRevitAddin;

namespace ScheduleExport
{
    /// <summary>
    /// The per-project settings for the "Export Schedules" command: two schedule names and the folder
    /// the files go to, each stored as a Text GlobalParameter (like "Parts Manager Location"). Edited in
    /// <c>SettingsForm</c>. The parameters are created only when a value is first saved, so projects
    /// that never use the command don't gain empty parameters.
    /// </summary>
    internal static class ScheduleExportSettings
    {
        // Labeled "Export Units" and "Export Pieces" in GMS Settings. The parameter names keep their
        // original wording because projects already have values saved under them.
        public const string Schedule1Parameter = "Schedule Export 1 Name";
        public const string Schedule2Parameter = "Schedule Export 2 Name";
        public const string FolderParameter = "Schedule Export Folder";

        private const string MappedDrive = "J:";
        private static readonly string ProjectsShare = GmsPaths.ProjectsFolder.TrimEnd('\\');

        /// <summary>The saved value, or "" when the parameter is missing or blank.</summary>
        public static string Read(Document doc, string parameterName)
        {
            StringParameterValue value = Find(doc, parameterName)?.GetValue() as StringParameterValue;
            return (value?.Value ?? "").Trim();
        }

        /// <summary>Saves all three values in one transaction; does nothing if none changed.
        /// Throws if Revit doesn't accept the change.</summary>
        public static void Save(Document doc, string schedule1, string schedule2, string folder)
        {
            var changed = new Dictionary<string, string>
            {
                { Schedule1Parameter, schedule1.Trim() },
                { Schedule2Parameter, schedule2.Trim() },
                { FolderParameter, folder.Trim() }
            }.Where(p => Read(doc, p.Key) != p.Value).ToList();

            if (changed.Count == 0)
                return;

            using (Transaction tr = new Transaction(doc, "Update Schedule Export Settings"))
            {
                tr.Start();
                foreach (KeyValuePair<string, string> pair in changed)
                {
                    GlobalParameter gp = Find(doc, pair.Key)
                        ?? GlobalParameter.Create(doc, pair.Key, SpecTypeId.String.Text);
                    gp.SetValue(new StringParameterValue(pair.Value));
                }
                if (tr.Commit() != TransactionStatus.Committed)
                    throw new InvalidOperationException("Revit did not save the schedule export settings.");
            }
        }

        /// <summary>Share path to J: form for display, as the Parts Manager field does.</summary>
        public static string ToMappedDrive(string path)
        {
            return ReplaceRoot(path, ProjectsShare, MappedDrive);
        }

        /// <summary>J: path to share form for storage, so it works for users without the mapping.</summary>
        public static string ToSharePath(string path)
        {
            return ReplaceRoot(path, MappedDrive, ProjectsShare);
        }

        private static string ReplaceRoot(string path, string from, string to)
        {
            path = (path ?? "").Trim();
            bool underRoot = path.StartsWith(from, StringComparison.OrdinalIgnoreCase)
                && (path.Length == from.Length || path[from.Length] == '\\');
            return underRoot ? to + path.Substring(from.Length) : path;
        }

        private static GlobalParameter Find(Document doc, string name)
        {
            if (!GlobalParametersManager.AreGlobalParametersAllowed(doc))
                return null;
            ElementId id = GlobalParametersManager.FindByName(doc, name);
            return id == null || id == ElementId.InvalidElementId ? null : doc.GetElement(id) as GlobalParameter;
        }
    }

    /// <summary>Comma-separated text formatting (RFC 4180) and file naming. No Revit API use.</summary>
    internal static class CsvText
    {
        public static string Build(IEnumerable<IList<string>> rows)
        {
            var text = new StringBuilder();
            foreach (IList<string> row in rows)
                text.Append(string.Join(",", row.Select(Quote))).Append("\r\n");
            return text.ToString();
        }

        /// <summary>Quotes a value only when it holds a comma, quote or line break; quotes are doubled.</summary>
        public static string Quote(string value)
        {
            value = value ?? "";
            return value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0
                ? value
                : "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        /// <summary>The schedule name as a .txt file name, with characters Windows rejects replaced.</summary>
        public static string FileName(string scheduleName)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            return new string(scheduleName.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim() + ".txt";
        }
    }

    /// <summary>
    /// Replaces the Export Units schedule's "Unit - Mark Number" column with "Prefix" and "Number",
    /// divided at the first "-". No Revit API use.
    /// </summary>
    internal static class UnitMarkSplit
    {
        public const string SourceHeading = "Unit - Mark Number";
        private const string PrefixHeading = "Prefix";
        private const string NumberHeading = "Number";

        /// <summary>
        /// Splits the column in place; <paramref name="rows"/> starts with the heading row. Returns false,
        /// changing nothing, if the column isn't there. A value with no "-" goes whole into Prefix and is
        /// counted in <paramref name="noDash"/>; one with several is counted in <paramref name="manyDashes"/>.
        /// </summary>
        public static bool Apply(List<IList<string>> rows, out int noDash, out int manyDashes)
        {
            noDash = 0;
            manyDashes = 0;

            int column = rows[0].ToList().FindIndex(h =>
                Normalize(h).Equals(SourceHeading, StringComparison.OrdinalIgnoreCase));
            if (column < 0)
                return false;

            rows[0] = Replace(rows[0], column, PrefixHeading, NumberHeading);
            for (int r = 1; r < rows.Count; r++)
            {
                string value = rows[r][column];
                int dash = value.IndexOf('-');
                if (dash < 0)
                {
                    if (value.Length > 0)
                        noDash++;
                    rows[r] = Replace(rows[r], column, value, "");
                    continue;
                }
                if (value.IndexOf('-', dash + 1) >= 0)
                    manyDashes++;
                rows[r] = Replace(rows[r], column, value.Substring(0, dash).Trim(), value.Substring(dash + 1).Trim());
            }
            return true;
        }

        private static IList<string> Replace(IList<string> row, int column, string first, string second)
        {
            var result = new List<string>(row);
            result[column] = first;
            result.Insert(column + 1, second);
            return result;
        }

        /// <summary>Collapses runs of spaces and line breaks, which a heading can contain.</summary>
        private static string Normalize(string heading)
        {
            return string.Join(" ", heading.Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
        }
    }

    /// <summary>
    /// "Export Schedules" ribbon command: writes each of the two schedules named in GMS Settings to its
    /// own comma-separated .txt file in the saved folder, replacing the previous export. The schedules
    /// are independent: a problem with one is reported and the other is still exported.
    /// Uses TransactionMode.Manual, not ReadOnly, because reading schedule cells can force Revit to
    /// regenerate the schedule, which ReadOnly mode forbids.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class ExportSchedules : IExternalCommand
    {
        private const string Caption = "Export Schedules";

        // The GMS Settings field labels, in the order the names are read.
        private static readonly string[] Labels = { "Export Units", "Export Pieces" };

        // Grouped headers put extra rows above the column headings; look this far down for the headings.
        private const int MaxHeaderRows = 6;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                Document doc = commandData.Application.ActiveUIDocument.Document;
                string[] names =
                {
                    ScheduleExportSettings.Read(doc, ScheduleExportSettings.Schedule1Parameter),
                    ScheduleExportSettings.Read(doc, ScheduleExportSettings.Schedule2Parameter)
                };
                string folder = ScheduleExportSettings.Read(doc, ScheduleExportSettings.FolderParameter);

                if (names.All(n => n.Length == 0))
                {
                    GmsUi.ShowWarning("No schedules are set up for export in this project. " +
                        "Enter the schedule names in GMS Settings.", Caption);
                    return Result.Cancelled;
                }
                if (folder.Length == 0)
                {
                    GmsUi.ShowWarning("The schedule export folder is not set. Choose it in GMS Settings.", Caption);
                    return Result.Cancelled;
                }
                if (!Directory.Exists(folder))
                {
                    GmsUi.ShowError("The schedule export folder could not be found:" + Environment.NewLine +
                        ScheduleExportSettings.ToMappedDrive(folder), Caption);
                    return Result.Cancelled;
                }

                var exported = new List<string>();
                var problems = new List<string>();
                var usedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < names.Length; i++)
                    ExportOne(doc, Labels[i], names[i], i == 0, folder, usedFiles, exported, problems);

                Report(folder, exported, problems);
                return exported.Count > 0 ? Result.Succeeded : Result.Cancelled;
            }
            catch (Exception ex)
            {
                GmsUi.ShowError(ex, Caption);
                return Result.Cancelled;
            }
        }

        private static void ExportOne(Document doc, string label, string name, bool splitUnitMark, string folder,
            HashSet<string> usedFiles, List<string> exported, List<string> problems)
        {
            if (name.Length == 0)
            {
                problems.Add(label + ": no schedule name is entered in GMS Settings.");
                return;
            }

            ViewSchedule schedule = FindSchedule(doc, name);
            if (schedule == null)
            {
                problems.Add(label + ": this schedule was not found in the project: \"" + name + "\"");
                return;
            }

            string fileName = CsvText.FileName(schedule.Name);
            if (!usedFiles.Add(fileName))
            {
                problems.Add(label + ": this would replace the file for " + Labels[0] + ": " + fileName);
                return;
            }

            try
            {
                List<IList<string>> rows = ReadRows(schedule, out int dataRows);
                int noDash = 0, manyDashes = 0;
                if (splitUnitMark && !UnitMarkSplit.Apply(rows, out noDash, out manyDashes))
                {
                    // Don't write a file whose columns differ from what the reader expects.
                    problems.Add(label + ": not exported, because \"" + schedule.Name + "\" has no column headed \"" +
                        UnitMarkSplit.SourceHeading + "\" to split.");
                    return;
                }

                // Plain UTF-8, without a byte order mark: some import programs read the mark as data.
                File.WriteAllText(Path.Combine(folder, fileName), CsvText.Build(rows), new UTF8Encoding(false));
                exported.Add(fileName + " (" + dataRows + (dataRows == 1 ? " row)" : " rows)"));
                if (noDash > 0)
                    problems.Add(label + ": rows with no \"-\" in " + UnitMarkSplit.SourceHeading + ": " + noDash +
                        ". The whole value is in Prefix and Number is blank.");
                if (manyDashes > 0)
                    problems.Add(label + ": rows with more than one \"-\" in " + UnitMarkSplit.SourceHeading + ": " +
                        manyDashes + ". They were split at the first one.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                GmsLog.Error("ExportSchedules: writing " + fileName, ex);
                problems.Add("Could not write " + fileName + ". It may be open in another program such as Excel, " +
                    "or you may not have permission to save there. (" + ex.Message + ")");
            }
            catch (Exception ex)
            {
                GmsLog.Error("ExportSchedules: exporting " + name, ex);
                problems.Add("Could not export \"" + name + "\": " + ex.Message);
            }
        }

        private static ViewSchedule FindSchedule(Document doc, string name)
        {
            List<ViewSchedule> matches = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewSchedule))
                .Cast<ViewSchedule>()
                .Where(vs => !vs.IsTemplate && !vs.IsTitleblockRevisionSchedule
                    && vs.Name.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return matches.FirstOrDefault(vs => vs.Name.Trim() == name) ?? matches.FirstOrDefault();
        }

        /// <summary>
        /// One row of column headings, then the schedule's rows as displayed (blank rows dropped).
        /// The headings come from the schedule's fields, so they are present even when the schedule
        /// hides its headers; the displayed header rows are skipped so they aren't repeated.
        /// </summary>
        private static List<IList<string>> ReadRows(ViewSchedule schedule, out int dataRows)
        {
            TableSectionData body = schedule.GetTableData().GetSectionData(SectionType.Body);
            var shown = new List<IList<string>>();
            for (int r = 0; r < body.NumberOfRows; r++)
            {
                var cells = new List<string>(body.NumberOfColumns);
                for (int c = 0; c < body.NumberOfColumns; c++)
                    cells.Add((schedule.GetCellText(SectionType.Body, r, c) ?? "").Trim());
                shown.Add(cells);
            }

            ScheduleDefinition definition = schedule.Definition;
            List<string> headings = Enumerable.Range(0, definition.GetFieldCount())
                .Select(i => definition.GetField(i))
                .Where(f => !f.IsHidden)
                .Select(f => (f.ColumnHeading ?? "").Trim())
                .ToList();

            int firstDataRow = 0;
            if (definition.ShowHeaders)
            {
                int headingRow = shown.Take(MaxHeaderRows).ToList().FindIndex(row => row.SequenceEqual(headings));
                // Not matched: keep every displayed row, and use the first one as the headings.
                firstDataRow = headingRow >= 0 ? headingRow + 1 : 1;
                if (headingRow < 0 && shown.Count > 0)
                    headings = shown[0].ToList();
            }

            List<IList<string>> data = shown.Skip(firstDataRow)
                .Where(row => row.Any(cell => cell.Length > 0))
                .ToList();
            dataRows = data.Count;
            data.Insert(0, headings);
            return data;
        }

        private static void Report(string folder, List<string> exported, List<string> problems)
        {
            string nl = Environment.NewLine;
            string text = exported.Count == 0
                ? "No schedules were exported."
                : "Exported to " + ScheduleExportSettings.ToMappedDrive(folder) + ":" + nl + string.Join(nl, exported);

            if (problems.Count == 0)
            {
                GmsUi.Show(text, Caption);
                return;
            }

            foreach (string problem in problems)
                GmsLog.Error("ExportSchedules: " + problem);
            GmsUi.ShowWarning(text + nl + nl + "Please check:" + nl + string.Join(nl, problems), Caption);
        }
    }
}

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using GMSRevitAddin;

namespace SettingsForm
{
    /// <summary>
    /// The dialog's styling on top of <see cref="DarkTheme"/>: muted hints, padded fields and a
    /// theme-colored title bar. Kept free of Revit API types so it can be rendered outside Revit.
    /// </summary>
    public partial class SettingsForm
    {
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        private void ApplyLook()
        {
            // buttonClose is the dialog's only "proceed" action (no separate Cancel), so it gets the
            // primary treatment; buttonPurge stays neutral gray since it's a distinct, riskier action
            // that shouldn't be the visually emphasized control.
            DarkTheme.MarkPrimary(buttonClose);
            DarkTheme.Apply(this);

            // Everything below overrides what Apply just set, so it has to come after it.
            foreach (Label hint in new[] { labelHintProject, labelHintPersonal, labelHintPurge })
                hint.ForeColor = DarkTheme.CurrentMutedText;
            textBoxBuildInfo.BackColor = BackColor;
            textBoxBuildInfo.ForeColor = DarkTheme.CurrentMutedText;

            foreach (Control input in new Control[] { textBoxPMLocation, textBoxSchedule1, textBoxSchedule2, textBoxScheduleFolder })
                StyleField(input);

            // Re-measure now that Apply has changed the font.
            foreach (CheckBox check in new CheckBox[] { checkBoxWarningSuppress, checkBoxUnitLines, checkBoxViewName,
                checkBoxOpenOrig, checkBoxOpenNew })
                check.Size = check.GetPreferredSize(Size.Empty);
            label2.Height = checkBoxOpenOrig.Height;

            // Apply gives every button a fixed pixel height; match the fields, which scale with the display.
            foreach (Button button in new[] { buttonBrowseForPM, buttonBrowseForScheduleFolder, buttonPurge, buttonClose })
                button.Height = panelPMLocation.Height;
            textBoxBuildInfo.Top = buttonClose.Top + (buttonClose.Height - textBoxBuildInfo.Height) / 2;

            // Fails harmlessly on Windows versions without dark title bars.
            int dark = BackColor.GetBrightness() < 0.5f ? 1 : 0;
            DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));
        }

        /// <summary>Makes the panel around a borderless input look like the field itself, so the text
        /// has padding, and centers the input vertically.</summary>
        private static void StyleField(Control input)
        {
            Control field = input.Parent;
            field.BackColor = input.BackColor;
            input.Top = (field.Height - input.Height) / 2;
            field.Click += (s, e) => input.Focus();
        }
    }
}

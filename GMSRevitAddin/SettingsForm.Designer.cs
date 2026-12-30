namespace SettingsForm
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            panelProject = new System.Windows.Forms.Panel();
            labelHeadingProject = new System.Windows.Forms.Label();
            labelHintProject = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            panelPMLocation = new System.Windows.Forms.Panel();
            textBoxPMLocation = new System.Windows.Forms.TextBox();
            buttonBrowseForPM = new System.Windows.Forms.Button();
            labelSchedule1 = new System.Windows.Forms.Label();
            panelSchedule1 = new System.Windows.Forms.Panel();
            textBoxSchedule1 = new System.Windows.Forms.TextBox();
            labelSchedule2 = new System.Windows.Forms.Label();
            panelSchedule2 = new System.Windows.Forms.Panel();
            textBoxSchedule2 = new System.Windows.Forms.TextBox();
            labelScheduleFolder = new System.Windows.Forms.Label();
            panelScheduleFolder = new System.Windows.Forms.Panel();
            textBoxScheduleFolder = new System.Windows.Forms.TextBox();
            buttonBrowseForScheduleFolder = new System.Windows.Forms.Button();
            panelPersonal = new System.Windows.Forms.Panel();
            labelHeadingPersonal = new System.Windows.Forms.Label();
            labelHintPersonal = new System.Windows.Forms.Label();
            checkBoxWarningSuppress = new GMSRevitAddin.ThemedCheckBox();
            checkBoxUnitLines = new GMSRevitAddin.ThemedCheckBox();
            checkBoxViewName = new GMSRevitAddin.ThemedCheckBox();
            label2 = new System.Windows.Forms.Label();
            checkBoxOpenOrig = new GMSRevitAddin.ThemedCheckBox();
            checkBoxOpenNew = new GMSRevitAddin.ThemedCheckBox();
            panelPurge = new System.Windows.Forms.Panel();
            labelHeadingPurge = new System.Windows.Forms.Label();
            labelHintPurge = new System.Windows.Forms.Label();
            buttonPurge = new System.Windows.Forms.Button();
            textBoxBuildInfo = new System.Windows.Forms.TextBox();
            buttonClose = new System.Windows.Forms.Button();
            panelProject.SuspendLayout();
            panelPMLocation.SuspendLayout();
            panelSchedule1.SuspendLayout();
            panelSchedule2.SuspendLayout();
            panelScheduleFolder.SuspendLayout();
            panelPersonal.SuspendLayout();
            panelPurge.SuspendLayout();
            SuspendLayout();
            // 
            // panelProject
            // 
            panelProject.Controls.Add(labelHeadingProject);
            panelProject.Controls.Add(labelHintProject);
            panelProject.Controls.Add(label1);
            panelProject.Controls.Add(panelPMLocation);
            panelProject.Controls.Add(buttonBrowseForPM);
            panelProject.Controls.Add(labelSchedule1);
            panelProject.Controls.Add(panelSchedule1);
            panelProject.Controls.Add(labelSchedule2);
            panelProject.Controls.Add(panelSchedule2);
            panelProject.Controls.Add(labelScheduleFolder);
            panelProject.Controls.Add(panelScheduleFolder);
            panelProject.Controls.Add(buttonBrowseForScheduleFolder);
            panelProject.Location = new System.Drawing.Point(24, 24);
            panelProject.Name = "panelProject";
            panelProject.Size = new System.Drawing.Size(1192, 312);
            // 
            // labelHeadingProject
            // 
            labelHeadingProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelHeadingProject.AutoSize = true;
            labelHeadingProject.Location = new System.Drawing.Point(21, 16);
            labelHeadingProject.Name = "labelHeadingProject";
            labelHeadingProject.Text = "Project settings";
            // 
            // labelHintProject
            // 
            labelHintProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelHintProject.AutoSize = true;
            labelHintProject.Location = new System.Drawing.Point(21, 50);
            labelHintProject.Name = "labelHintProject";
            labelHintProject.Text = "Saved in this Revit project and shared by everyone working in it.";
            // 
            // label1
            // 
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label1.Location = new System.Drawing.Point(21, 92);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(208, 40);
            label1.Text = "Parts Manager file";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelPMLocation
            // 
            panelPMLocation.Controls.Add(textBoxPMLocation);
            panelPMLocation.Location = new System.Drawing.Point(236, 92);
            panelPMLocation.Name = "panelPMLocation";
            panelPMLocation.Size = new System.Drawing.Size(808, 40);
            panelPMLocation.TabIndex = 1;
            // 
            // textBoxPMLocation
            // 
            textBoxPMLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textBoxPMLocation.Location = new System.Drawing.Point(10, 8);
            textBoxPMLocation.Name = "textBoxPMLocation";
            textBoxPMLocation.Size = new System.Drawing.Size(788, 27);
            textBoxPMLocation.TabIndex = 0;
            textBoxPMLocation.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBoxPMLocation.ReadOnly = true;
            // 
            // buttonBrowseForPM
            // 
            buttonBrowseForPM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            buttonBrowseForPM.Location = new System.Drawing.Point(1056, 92);
            buttonBrowseForPM.Name = "buttonBrowseForPM";
            buttonBrowseForPM.Size = new System.Drawing.Size(112, 40);
            buttonBrowseForPM.TabIndex = 2;
            buttonBrowseForPM.Text = "Select";
            buttonBrowseForPM.UseVisualStyleBackColor = true;
            buttonBrowseForPM.Click += buttonBrowseForPM_Click;
            // 
            // labelSchedule1
            // 
            labelSchedule1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelSchedule1.Location = new System.Drawing.Point(21, 144);
            labelSchedule1.Name = "labelSchedule1";
            labelSchedule1.Size = new System.Drawing.Size(208, 40);
            labelSchedule1.Text = "Export Units";
            labelSchedule1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelSchedule1
            // 
            panelSchedule1.Controls.Add(textBoxSchedule1);
            panelSchedule1.Location = new System.Drawing.Point(236, 144);
            panelSchedule1.Name = "panelSchedule1";
            panelSchedule1.Size = new System.Drawing.Size(932, 40);
            panelSchedule1.TabIndex = 3;
            // 
            // textBoxSchedule1
            // 
            textBoxSchedule1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textBoxSchedule1.Location = new System.Drawing.Point(10, 8);
            textBoxSchedule1.Name = "textBoxSchedule1";
            textBoxSchedule1.Size = new System.Drawing.Size(912, 27);
            textBoxSchedule1.TabIndex = 0;
            textBoxSchedule1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // labelSchedule2
            // 
            labelSchedule2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelSchedule2.Location = new System.Drawing.Point(21, 196);
            labelSchedule2.Name = "labelSchedule2";
            labelSchedule2.Size = new System.Drawing.Size(208, 40);
            labelSchedule2.Text = "Export Pieces";
            labelSchedule2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelSchedule2
            // 
            panelSchedule2.Controls.Add(textBoxSchedule2);
            panelSchedule2.Location = new System.Drawing.Point(236, 196);
            panelSchedule2.Name = "panelSchedule2";
            panelSchedule2.Size = new System.Drawing.Size(932, 40);
            panelSchedule2.TabIndex = 4;
            // 
            // textBoxSchedule2
            // 
            textBoxSchedule2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textBoxSchedule2.Location = new System.Drawing.Point(10, 8);
            textBoxSchedule2.Name = "textBoxSchedule2";
            textBoxSchedule2.Size = new System.Drawing.Size(912, 27);
            textBoxSchedule2.TabIndex = 0;
            textBoxSchedule2.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // labelScheduleFolder
            // 
            labelScheduleFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelScheduleFolder.Location = new System.Drawing.Point(21, 248);
            labelScheduleFolder.Name = "labelScheduleFolder";
            labelScheduleFolder.Size = new System.Drawing.Size(208, 40);
            labelScheduleFolder.Text = "Export folder";
            labelScheduleFolder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelScheduleFolder
            // 
            panelScheduleFolder.Controls.Add(textBoxScheduleFolder);
            panelScheduleFolder.Location = new System.Drawing.Point(236, 248);
            panelScheduleFolder.Name = "panelScheduleFolder";
            panelScheduleFolder.Size = new System.Drawing.Size(808, 40);
            panelScheduleFolder.TabIndex = 5;
            // 
            // textBoxScheduleFolder
            // 
            textBoxScheduleFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textBoxScheduleFolder.Location = new System.Drawing.Point(10, 8);
            textBoxScheduleFolder.Name = "textBoxScheduleFolder";
            textBoxScheduleFolder.Size = new System.Drawing.Size(788, 27);
            textBoxScheduleFolder.TabIndex = 0;
            textBoxScheduleFolder.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // buttonBrowseForScheduleFolder
            // 
            buttonBrowseForScheduleFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            buttonBrowseForScheduleFolder.Location = new System.Drawing.Point(1056, 248);
            buttonBrowseForScheduleFolder.Name = "buttonBrowseForScheduleFolder";
            buttonBrowseForScheduleFolder.Size = new System.Drawing.Size(112, 40);
            buttonBrowseForScheduleFolder.TabIndex = 6;
            buttonBrowseForScheduleFolder.Text = "Select";
            buttonBrowseForScheduleFolder.UseVisualStyleBackColor = true;
            buttonBrowseForScheduleFolder.Click += buttonBrowseForScheduleFolder_Click;
            // 
            // panelPersonal
            // 
            panelPersonal.Controls.Add(labelHeadingPersonal);
            panelPersonal.Controls.Add(labelHintPersonal);
            panelPersonal.Controls.Add(checkBoxWarningSuppress);
            panelPersonal.Controls.Add(checkBoxUnitLines);
            panelPersonal.Controls.Add(checkBoxViewName);
            panelPersonal.Controls.Add(label2);
            panelPersonal.Controls.Add(checkBoxOpenOrig);
            panelPersonal.Controls.Add(checkBoxOpenNew);
            panelPersonal.Location = new System.Drawing.Point(24, 352);
            panelPersonal.Name = "panelPersonal";
            panelPersonal.Size = new System.Drawing.Size(1192, 264);
            // 
            // labelHeadingPersonal
            // 
            labelHeadingPersonal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelHeadingPersonal.AutoSize = true;
            labelHeadingPersonal.Location = new System.Drawing.Point(21, 16);
            labelHeadingPersonal.Name = "labelHeadingPersonal";
            labelHeadingPersonal.Text = "Personal settings";
            // 
            // labelHintPersonal
            // 
            labelHintPersonal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelHintPersonal.AutoSize = true;
            labelHintPersonal.Location = new System.Drawing.Point(21, 50);
            labelHintPersonal.Name = "labelHintPersonal";
            labelHintPersonal.Text = "Saved for you on this computer and used in every project.";
            // 
            // checkBoxWarningSuppress
            // 
            checkBoxWarningSuppress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            checkBoxWarningSuppress.Location = new System.Drawing.Point(24, 92);
            checkBoxWarningSuppress.Name = "checkBoxWarningSuppress";
            checkBoxWarningSuppress.Size = new System.Drawing.Size(300, 30);
            checkBoxWarningSuppress.TabIndex = 7;
            checkBoxWarningSuppress.Text = "Suppress family type parameter change warnings";
            checkBoxWarningSuppress.AutoSize = true;
            checkBoxWarningSuppress.CheckedChanged += checkBoxWarningSuppress_CheckedChanged;
            // 
            // checkBoxUnitLines
            // 
            checkBoxUnitLines.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            checkBoxUnitLines.Location = new System.Drawing.Point(24, 130);
            checkBoxUnitLines.Name = "checkBoxUnitLines";
            checkBoxUnitLines.Size = new System.Drawing.Size(300, 30);
            checkBoxUnitLines.TabIndex = 8;
            checkBoxUnitLines.Text = "Convert unit control lines to \"Not a Reference\" automatically";
            checkBoxUnitLines.AutoSize = true;
            checkBoxUnitLines.Checked = true;
            checkBoxUnitLines.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxUnitLines.CheckedChanged += checkBoxUnitLines_CheckedChanged;
            // 
            // checkBoxViewName
            // 
            checkBoxViewName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            checkBoxViewName.Location = new System.Drawing.Point(24, 168);
            checkBoxViewName.Name = "checkBoxViewName";
            checkBoxViewName.Size = new System.Drawing.Size(300, 30);
            checkBoxViewName.TabIndex = 9;
            checkBoxViewName.Text = "Name views from their sheet automatically";
            checkBoxViewName.AutoSize = true;
            checkBoxViewName.Checked = true;
            checkBoxViewName.CheckState = System.Windows.Forms.CheckState.Checked;
            // 
            // label2
            // 
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            label2.Location = new System.Drawing.Point(21, 210);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(390, 33);
            label2.Text = "When duplicating a drafting view, open:";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxOpenOrig
            // 
            checkBoxOpenOrig.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            checkBoxOpenOrig.Location = new System.Drawing.Point(420, 210);
            checkBoxOpenOrig.Name = "checkBoxOpenOrig";
            checkBoxOpenOrig.Size = new System.Drawing.Size(300, 30);
            checkBoxOpenOrig.TabIndex = 10;
            checkBoxOpenOrig.Text = "Original view";
            checkBoxOpenOrig.AutoSize = true;
            checkBoxOpenOrig.Checked = true;
            checkBoxOpenOrig.CheckState = System.Windows.Forms.CheckState.Checked;
            // 
            // checkBoxOpenNew
            // 
            checkBoxOpenNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            checkBoxOpenNew.Location = new System.Drawing.Point(600, 210);
            checkBoxOpenNew.Name = "checkBoxOpenNew";
            checkBoxOpenNew.Size = new System.Drawing.Size(300, 30);
            checkBoxOpenNew.TabIndex = 11;
            checkBoxOpenNew.Text = "New duplicated view";
            checkBoxOpenNew.AutoSize = true;
            checkBoxOpenNew.Checked = true;
            checkBoxOpenNew.CheckState = System.Windows.Forms.CheckState.Checked;
            // 
            // panelPurge
            // 
            panelPurge.Controls.Add(labelHeadingPurge);
            panelPurge.Controls.Add(labelHintPurge);
            panelPurge.Controls.Add(buttonPurge);
            panelPurge.Location = new System.Drawing.Point(24, 632);
            panelPurge.Name = "panelPurge";
            panelPurge.Size = new System.Drawing.Size(1192, 96);
            // 
            // labelHeadingPurge
            // 
            labelHeadingPurge.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelHeadingPurge.AutoSize = true;
            labelHeadingPurge.Location = new System.Drawing.Point(21, 16);
            labelHeadingPurge.Name = "labelHeadingPurge";
            labelHeadingPurge.Text = "Purge linked model";
            // 
            // labelHintPurge
            // 
            labelHintPurge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            labelHintPurge.AutoSize = true;
            labelHintPurge.Location = new System.Drawing.Point(21, 50);
            labelHintPurge.Name = "labelHintPurge";
            labelHintPurge.Text = "Detached copies only. Deletes links, schedules, and every view and sheet except the active one.";
            // 
            // buttonPurge
            // 
            buttonPurge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            buttonPurge.Location = new System.Drawing.Point(1056, 28);
            buttonPurge.Name = "buttonPurge";
            buttonPurge.Size = new System.Drawing.Size(112, 40);
            buttonPurge.TabIndex = 12;
            buttonPurge.Text = "Purge";
            buttonPurge.UseVisualStyleBackColor = true;
            buttonPurge.Click += buttonPurge_Click;
            // 
            // textBoxBuildInfo
            // 
            textBoxBuildInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            textBoxBuildInfo.Location = new System.Drawing.Point(48, 754);
            textBoxBuildInfo.Name = "textBoxBuildInfo";
            textBoxBuildInfo.Size = new System.Drawing.Size(760, 25);
            textBoxBuildInfo.Text = "GMSRevitAddin";
            textBoxBuildInfo.ReadOnly = true;
            textBoxBuildInfo.TabStop = false;
            textBoxBuildInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            // 
            // buttonClose
            // 
            buttonClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            buttonClose.Location = new System.Drawing.Point(1040, 744);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new System.Drawing.Size(176, 40);
            buttonClose.TabIndex = 13;
            buttonClose.Text = "Save and Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // openFileDialog1
            // 
            openFileDialog1.DefaultExt = "accdb";
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "Access DB Files (.accdb)|*.accdb";
            openFileDialog1.InitialDirectory = "\\\\gmsfs01\\Common\\Projects";
            openFileDialog1.Title = "Select Project Parts Manager File";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = buttonClose;
            ClientSize = new System.Drawing.Size(1240, 808);
            Controls.Add(panelProject);
            Controls.Add(panelPersonal);
            Controls.Add(panelPurge);
            Controls.Add(textBoxBuildInfo);
            Controls.Add(buttonClose);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "GMS Settings";
            Load += SettingsForm_Load;
            panelPurge.ResumeLayout(false);
            panelPurge.PerformLayout();
            panelPersonal.ResumeLayout(false);
            panelPersonal.PerformLayout();
            panelScheduleFolder.ResumeLayout(false);
            panelScheduleFolder.PerformLayout();
            panelSchedule2.ResumeLayout(false);
            panelSchedule2.PerformLayout();
            panelSchedule1.ResumeLayout(false);
            panelSchedule1.PerformLayout();
            panelPMLocation.ResumeLayout(false);
            panelPMLocation.PerformLayout();
            panelProject.ResumeLayout(false);
            panelProject.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Panel panelProject;
        private System.Windows.Forms.Label labelHeadingProject;
        private System.Windows.Forms.Label labelHintProject;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelPMLocation;
        private System.Windows.Forms.TextBox textBoxPMLocation;
        private System.Windows.Forms.Button buttonBrowseForPM;
        private System.Windows.Forms.Label labelSchedule1;
        private System.Windows.Forms.Panel panelSchedule1;
        private System.Windows.Forms.TextBox textBoxSchedule1;
        private System.Windows.Forms.Label labelSchedule2;
        private System.Windows.Forms.Panel panelSchedule2;
        private System.Windows.Forms.TextBox textBoxSchedule2;
        private System.Windows.Forms.Label labelScheduleFolder;
        private System.Windows.Forms.Panel panelScheduleFolder;
        private System.Windows.Forms.TextBox textBoxScheduleFolder;
        private System.Windows.Forms.Button buttonBrowseForScheduleFolder;
        private System.Windows.Forms.Panel panelPersonal;
        private System.Windows.Forms.Label labelHeadingPersonal;
        private System.Windows.Forms.Label labelHintPersonal;
        private GMSRevitAddin.ThemedCheckBox checkBoxWarningSuppress;
        private GMSRevitAddin.ThemedCheckBox checkBoxUnitLines;
        private GMSRevitAddin.ThemedCheckBox checkBoxViewName;
        private System.Windows.Forms.Label label2;
        private GMSRevitAddin.ThemedCheckBox checkBoxOpenOrig;
        private GMSRevitAddin.ThemedCheckBox checkBoxOpenNew;
        private System.Windows.Forms.Panel panelPurge;
        private System.Windows.Forms.Label labelHeadingPurge;
        private System.Windows.Forms.Label labelHintPurge;
        private System.Windows.Forms.Button buttonPurge;
        private System.Windows.Forms.TextBox textBoxBuildInfo;
        private System.Windows.Forms.Button buttonClose;
    }
}

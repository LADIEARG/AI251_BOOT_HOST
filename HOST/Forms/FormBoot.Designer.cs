namespace HOST
{
    partial class FormBoot
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonUpdate = new Button();
            checkBoxEraseStudies = new CheckBox();
            checkBoxUpdateFlash = new CheckBox();
            labelFlashPercentage = new Label();
            progressBarFlash = new ProgressBar();
            checkBoxUpdateEeprom = new CheckBox();
            labelEepromPercentage = new Label();
            progressBarEeprom = new ProgressBar();
            SuspendLayout();
            // 
            // buttonUpdate
            // 
            buttonUpdate.Anchor = AnchorStyles.Top;
            buttonUpdate.Location = new Point(141, 12);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(147, 23);
            buttonUpdate.TabIndex = 0;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // checkBoxEraseStudies
            //
            checkBoxEraseStudies.AutoSize = true;
            checkBoxEraseStudies.Checked = false;
            checkBoxEraseStudies.Location = new Point(18, 45);
            checkBoxEraseStudies.Name = "checkBoxEraseStudies";
            checkBoxEraseStudies.TabIndex = 1;
            checkBoxEraseStudies.Text = "Forzar borrado de todos los estudios";
            checkBoxEraseStudies.UseVisualStyleBackColor = true;
            //
            // checkBoxUpdateFlash
            //
            checkBoxUpdateFlash.AutoSize = true;
            checkBoxUpdateFlash.Checked = true;
            checkBoxUpdateFlash.Location = new Point(18, 82);
            checkBoxUpdateFlash.Name = "checkBoxUpdateFlash";
            checkBoxUpdateFlash.TabIndex = 2;
            checkBoxUpdateFlash.Text = "Actualizar Flash";
            checkBoxUpdateFlash.UseVisualStyleBackColor = true;
            checkBoxUpdateFlash.CheckedChanged += UpdateSelectionChanged;
            //
            // labelFlashPercentage
            //
            labelFlashPercentage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelFlashPercentage.Location = new Point(357, 83);
            labelFlashPercentage.Name = "labelFlashPercentage";
            labelFlashPercentage.Size = new Size(55, 17);
            labelFlashPercentage.Text = "0 %";
            labelFlashPercentage.TextAlign = ContentAlignment.MiddleRight;
            //
            // progressBarFlash
            //
            progressBarFlash.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBarFlash.Location = new Point(162, 81);
            progressBarFlash.Name = "progressBarFlash";
            progressBarFlash.Size = new Size(190, 20);
            //
            // checkBoxUpdateEeprom
            //
            checkBoxUpdateEeprom.AutoSize = true;
            checkBoxUpdateEeprom.Checked = true;
            checkBoxUpdateEeprom.Location = new Point(18, 126);
            checkBoxUpdateEeprom.Name = "checkBoxUpdateEeprom";
            checkBoxUpdateEeprom.TabIndex = 3;
            checkBoxUpdateEeprom.Text = "Actualizar EEPROM";
            checkBoxUpdateEeprom.UseVisualStyleBackColor = true;
            checkBoxUpdateEeprom.CheckedChanged += UpdateSelectionChanged;
            //
            // labelEepromPercentage
            //
            labelEepromPercentage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelEepromPercentage.Location = new Point(357, 127);
            labelEepromPercentage.Name = "labelEepromPercentage";
            labelEepromPercentage.Size = new Size(55, 17);
            labelEepromPercentage.Text = "0 %";
            labelEepromPercentage.TextAlign = ContentAlignment.MiddleRight;
            //
            // progressBarEeprom
            //
            progressBarEeprom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBarEeprom.Location = new Point(162, 125);
            progressBarEeprom.Name = "progressBarEeprom";
            progressBarEeprom.Size = new Size(190, 20);
            //
            // FormBoot
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 166);
            MinimumSize = new Size(386, 205);
            Controls.Add(progressBarEeprom);
            Controls.Add(labelEepromPercentage);
            Controls.Add(checkBoxUpdateEeprom);
            Controls.Add(progressBarFlash);
            Controls.Add(labelFlashPercentage);
            Controls.Add(checkBoxUpdateFlash);
            Controls.Add(checkBoxEraseStudies);
            Controls.Add(buttonUpdate);
            Name = "FormBoot";
            Text = "Update";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonUpdate;
        private CheckBox checkBoxEraseStudies;
        private CheckBox checkBoxUpdateFlash;
        private Label labelFlashPercentage;
        private ProgressBar progressBarFlash;
        private CheckBox checkBoxUpdateEeprom;
        private Label labelEepromPercentage;
        private ProgressBar progressBarEeprom;
    }
}

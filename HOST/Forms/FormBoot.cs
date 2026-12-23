using System.Windows.Forms;

namespace HOST
{
    public partial class FormBoot : Form
    {
        public delegate void UpdateFormDelegate(object sender);     //para comunicar BootRoutine con form

        public FormBoot()
        {
            InitializeComponent();
            UpdateSelectionChanged(this, EventArgs.Empty);
            BootRoutine.OnUpdateFormDelegate += new UpdateFormDelegate(UpdateFormDelegateFound);            
        }


        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            bool updateFlash = checkBoxUpdateFlash.Checked;
            bool updateEeprom = checkBoxUpdateEeprom.Checked;
            if (!updateFlash && !updateEeprom)
                return;

            bool forceEraseStudies = updateEeprom && checkBoxEraseStudies.Checked;
            SetProgress(progressBarFlash, labelFlashPercentage, 0);
            SetProgress(progressBarEeprom, labelEepromPercentage, 0);
            UpdateSelectionChanged(this, EventArgs.Empty);
            ThreadStart ts = () => BootRoutine.GoRoutine(
                updateFlash,
                updateEeprom,
                forceEraseStudies,
                percentage => SetProgress(progressBarFlash, labelFlashPercentage, percentage),
                percentage => SetProgress(progressBarEeprom, labelEepromPercentage, percentage));
            buttonUpdate.Enabled = false;
            checkBoxEraseStudies.Enabled = false;
            checkBoxUpdateFlash.Enabled = false;
            checkBoxUpdateEeprom.Enabled = false;
            Thread nuevoThread = new Thread(ts);
            nuevoThread.Name = "Comunication Thread";
            nuevoThread.Start();
        }

        private void UpdateSelectionChanged(object? sender, EventArgs e)
        {
            bool updateFlash = checkBoxUpdateFlash.Checked;
            bool updateEeprom = checkBoxUpdateEeprom.Checked;

            buttonUpdate.Enabled = updateFlash || updateEeprom;
            if (!updateEeprom)
                checkBoxEraseStudies.Checked = false;
            checkBoxEraseStudies.Enabled = updateEeprom;

            progressBarFlash.Enabled = updateFlash;
            progressBarEeprom.Enabled = updateEeprom;
            labelFlashPercentage.Text = updateFlash ? progressBarFlash.Value + " %" : "Omitida";
            labelEepromPercentage.Text = updateEeprom ? progressBarEeprom.Value + " %" : "Omitida";
        }

        private void SetProgress(ProgressBar progressBar, Label label, int percentage)
        {
            if (InvokeRequired)
            {
                Invoke((Action)(() => SetProgress(progressBar, label, percentage)));
                return;
            }

            progressBar.Value = percentage;
            label.Text = percentage + " %";
        }

        public void UpdateFormDelegateFound(object value)
        {
            //this.Invoke(UpdateControlsEvent, value);
            this.Invoke(new EventHandler(UpdateControls), value);
        }

        public void UpdateControls(object sender, EventArgs e)
        {
            if (((FormResponse)sender).Percentage != null)
            {
                //progressBarUpdate.Value = (int)((FormResponse)sender).Percentage;
                //labelUpdate.Text = ((FormResponse)sender).Percentage.ToString() + " %";
            }
            if (((FormResponse)sender).Textlog != null)
            {
                //richTextLog.Text += ((FormResponse)sender).Textlog + "\n";
                //richTextLog.Select(richTextLog.Text.Length, 0);
                //richTextLog.ScrollToCaret();
            }
            if (((FormResponse)sender).Versions != null)
            {
                //labelVerPic.Text = TXT_LAB_PIC + (((FormResponse)sender).Versions)[0];
                //labelVerDsPic.Text = TXT_LAB_DSPIC + (((FormResponse)sender).Versions)[1];
                //labelVerPicEnc.Text = TXT_LAB_PICENC + (((FormResponse)sender).Versions)[2];
                //labelVerBoot.Text = TXT_LAB_BOOT + (((FormResponse)sender).Versions)[3];
            }

            if (((FormResponse)sender).Status == true)
                MessageBox.Show(((FormResponse)sender).Textlog, "Update");
            else
                //MessageBox.Show("Error durante actualizacion", "Error");
                MessageBox.Show(((FormResponse)sender).Textlog, "Error");            
            checkBoxUpdateFlash.Enabled = true;
            checkBoxUpdateEeprom.Enabled = true;
            UpdateSelectionChanged(this, EventArgs.Empty);
            
            //btnClose.Enabled = ((FormResponse)sender).Status;
            //exit = ((FormResponse)sender).Status;


        }

    }
}

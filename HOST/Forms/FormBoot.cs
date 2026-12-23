using System.Windows.Forms;

namespace HOST
{
    public partial class FormBoot : Form
    {
        public delegate void UpdateFormDelegate(object sender);     //para comunicar BootRoutine con form

        public FormBoot()
        {
            InitializeComponent();
            BootRoutine.OnUpdateFormDelegate += new UpdateFormDelegate(UpdateFormDelegateFound);            
        }


        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            ThreadStart ts = new ThreadStart(BootRoutine.GoRoutine);
            buttonUpdate.Enabled = false;
            Thread nuevoThread = new Thread(ts);
            nuevoThread.Name = "Comunication Thread";
            nuevoThread.Start();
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
            buttonUpdate.Enabled = true;
            
            //btnClose.Enabled = ((FormResponse)sender).Status;
            //exit = ((FormResponse)sender).Status;


        }

    }
}

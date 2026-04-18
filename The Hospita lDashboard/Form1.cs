using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace The_Hospita_lDashboard
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.IsMdiContainer = true;

        }
        private void OpenChildForm(Form childForm)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm.GetType() == childForm.GetType())
                {
                    openForm.Activate();
                    return;
                }
            }

            childForm.MdiParent = this;
            childForm.Show();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PatientForm());
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DoctorForm());
        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BillingForm());
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
        private void btnPatient_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PatientForm());
        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DoctorForm());
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BillingForm());
        }

        private void btnArrange_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }


        private void ctxOpenPatient_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PatientForm());
        }

        private void ctxOpenDoctor_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DoctorForm());
        }

        private void ctxCloseAll_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }
    }
}


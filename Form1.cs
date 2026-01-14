namespace WinFormsApp1.MDIForm
{
    public partial class Form1 : Form
    {
        private FormA? formA;
        private FormB? formB;
        private FormC? formC;

        public Form1()
        {
            InitializeComponent();
        }

        private void gToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mnuformA_Click(object sender, EventArgs e)
        {
            if (formA == null || formA.IsDisposed)
            {
                formA = new FormA();
                formA.MdiParent = this;
                formA.Show();
            }
            else
            {
                formA.Activate();
            }
        }

        private void mnuformB_Click(object sender, EventArgs e)
        {
            if (formB == null || formB.IsDisposed)
            {
                formB = new FormB();
                formB.MdiParent = this;
                formB.Show();
            }
            else
            {
                formB.Activate();
            }
        }

        private void mnufromC_Click(object sender, EventArgs e)
        {
            if (formC == null || formC.IsDisposed)
            {
                formC = new FormC();
                formC.MdiParent = this;
                formC.Show();
            }
            else
            {
                formC.Activate();
            }
        }

        private void mnuformMax_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void mnuformMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void mnuformExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuBack_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        // ปิดฟอร์มที่ Active อยู่
        private void mnuCloseForm_Click(object sender, EventArgs e)
        {
            this.ActiveMdiChild?.Close();
        }

        // ปิดฟอร์มทั้งหมด
        private void mnuCloseAll_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                childForm.Close();
            }
        }

        // จัดเรียงแนวตั้ง
        private void mnuTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        // จัดเรียงแนวนอน
        private void mnuTileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        // จัดเรียงปกติ (Cascade)
        private void mnuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}

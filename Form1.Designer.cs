namespace WinFormsApp1.MDIForm
{
    partial class Form1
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
            menuStrip1 = new MenuStrip();
            mnuform = new ToolStripMenuItem();
            mnuformMax = new ToolStripMenuItem();
            mnuformMin = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            mnuformExit = new ToolStripMenuItem();
            mnuBack = new ToolStripMenuItem();
            mnuCloseForm = new ToolStripMenuItem();
            mnuCloseAll = new ToolStripMenuItem();
            mnuformA = new ToolStripMenuItem();
            mnuformB = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            mnufromC = new ToolStripMenuItem();
            mnuArrange = new ToolStripMenuItem();
            mnuTileVertical = new ToolStripMenuItem();
            mnuTileHorizontal = new ToolStripMenuItem();
            mnuCascade = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuform, mnuformA, mnuformB, toolStripMenuItem1, mnufromC, mnuArrange });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "ฟอร์ม";
            // 
            // mnuform
            // 
            mnuform.DropDownItems.AddRange(new ToolStripItem[] { mnuformMax, mnuformMin, toolStripMenuItem2, mnuformExit, mnuBack, mnuCloseForm, mnuCloseAll });
            mnuform.Name = "mnuform";
            mnuform.Size = new Size(45, 20);
            mnuform.Text = "ฟอร์ม";
            // 
            // mnuformMax
            // 
            mnuformMax.Name = "mnuformMax";
            mnuformMax.Size = new Size(201, 22);
            mnuformMax.Text = "ขยาย (Maximize)";
            mnuformMax.Click += mnuformMax_Click;
            // 
            // mnuformMin
            // 
            mnuformMin.Name = "mnuformMin";
            mnuformMin.Size = new Size(201, 22);
            mnuformMin.Text = "ย่อ (Minimiaze)";
            mnuformMin.Click += mnuformMin_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(198, 6);
            // 
            // mnuformExit
            // 
            mnuformExit.Name = "mnuformExit";
            mnuformExit.Size = new Size(201, 22);
            mnuformExit.Text = "ปิดโปรแกรม (Exit)";
            mnuformExit.Click += mnuformExit_Click;
            // 
            // mnuBack
            // 
            mnuBack.Name = "mnuBack";
            mnuBack.Size = new Size(201, 22);
            mnuBack.Text = "กลับเป็นปกติ (Normal)";
            mnuBack.Click += mnuBack_Click;
            // 
            // mnuCloseForm
            // 
            mnuCloseForm.Name = "mnuCloseForm";
            mnuCloseForm.Size = new Size(201, 22);
            mnuCloseForm.Text = "ปิดฟอร์ม (CloseForm)";
            mnuCloseForm.Click += mnuCloseForm_Click;
            // 
            // mnuCloseAll
            // 
            mnuCloseAll.Name = "mnuCloseAll";
            mnuCloseAll.Size = new Size(201, 22);
            mnuCloseAll.Text = "ปิดฟอร์มทั้งหมด(Close All)";
            mnuCloseAll.Click += mnuCloseAll_Click;
            // 
            // mnuformA
            // 
            mnuformA.Name = "mnuformA";
            mnuformA.Size = new Size(73, 20);
            mnuformA.Text = "เปิดฟอร์ม A";
            mnuformA.Click += mnuformA_Click;
            // 
            // mnuformB
            // 
            mnuformB.Name = "mnuformB";
            mnuformB.Size = new Size(72, 20);
            mnuformB.Text = "เปิดฟอร์ม B";
            mnuformB.Click += mnuformB_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(12, 20);
            // 
            // mnufromC
            // 
            mnufromC.Name = "mnufromC";
            mnufromC.Size = new Size(73, 20);
            mnufromC.Text = "เปิดฟอร์ม C";
            mnufromC.Click += mnufromC_Click;
            // 
            // mnuArrange
            // 
            mnuArrange.DropDownItems.AddRange(new ToolStripItem[] { mnuTileVertical, mnuTileHorizontal, mnuCascade });
            mnuArrange.Name = "mnuArrange";
            mnuArrange.Size = new Size(77, 20);
            mnuArrange.Text = "จัดเรียงฟอร์ม";
            // 
            // mnuTileVertical
            // 
            mnuTileVertical.Name = "mnuTileVertical";
            mnuTileVertical.Size = new Size(180, 22);
            mnuTileVertical.Text = "เรียงแนวตั้ง";
            mnuTileVertical.Click += mnuTileVertical_Click;
            // 
            // mnuTileHorizontal
            // 
            mnuTileHorizontal.Name = "mnuTileHorizontal";
            mnuTileHorizontal.Size = new Size(180, 22);
            mnuTileHorizontal.Text = "เรียงแนวนอน";
            mnuTileHorizontal.Click += mnuTileHorizontal_Click;
            // 
            // mnuCascade
            // 
            mnuCascade.Name = "mnuCascade";
            mnuCascade.Size = new Size(180, 22);
            mnuCascade.Text = "จัดเรียง";
            mnuCascade.Click += mnuCascade_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "ทดสอบ MDI Form";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuform;
        private ToolStripMenuItem mnuformA;
        private ToolStripMenuItem mnuformB;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem mnuformMax;
        private ToolStripMenuItem mnuformMin;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem mnuformExit;
        private ToolStripMenuItem mnufromC;
        private ToolStripMenuItem mnuBack;
        private ToolStripMenuItem mnuArrange;
        private ToolStripMenuItem mnuCloseForm;
        private ToolStripMenuItem mnuCloseAll;
        private ToolStripMenuItem mnuTileVertical;
        private ToolStripMenuItem mnuTileHorizontal;
        private ToolStripMenuItem mnuCascade;
    }
}

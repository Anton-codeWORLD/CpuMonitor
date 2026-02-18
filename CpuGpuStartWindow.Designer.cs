namespace CpuMonitor
{
    partial class CpuGpuStartWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CpuGpuStartWindow));
            this.label_main = new System.Windows.Forms.Label();
            this.label_version = new System.Windows.Forms.Label();
            this.label_company = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_main
            // 
            this.label_main.AutoSize = true;
            this.label_main.BackColor = System.Drawing.Color.Transparent;
            this.label_main.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_main.ForeColor = System.Drawing.Color.White;
            this.label_main.Location = new System.Drawing.Point(260, 163);
            this.label_main.Name = "label_main";
            this.label_main.Size = new System.Drawing.Size(205, 31);
            this.label_main.TabIndex = 0;
            this.label_main.Text = "CpuGpuMonitor";
            // 
            // label_version
            // 
            this.label_version.AutoSize = true;
            this.label_version.BackColor = System.Drawing.Color.Transparent;
            this.label_version.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_version.ForeColor = System.Drawing.Color.White;
            this.label_version.Location = new System.Drawing.Point(663, 372);
            this.label_version.Name = "label_version";
            this.label_version.Size = new System.Drawing.Size(54, 16);
            this.label_version.TabIndex = 1;
            this.label_version.Text = "v:1.0.0.0";
            // 
            // label_company
            // 
            this.label_company.AutoSize = true;
            this.label_company.BackColor = System.Drawing.Color.Transparent;
            this.label_company.ForeColor = System.Drawing.Color.White;
            this.label_company.Location = new System.Drawing.Point(7, 375);
            this.label_company.Name = "label_company";
            this.label_company.Size = new System.Drawing.Size(109, 13);
            this.label_company.TabIndex = 2;
            this.label_company.Text = "AntonEngenProEditor";
            // 
            // CpuGpuStartWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(729, 397);
            this.Controls.Add(this.label_company);
            this.Controls.Add(this.label_version);
            this.Controls.Add(this.label_main);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CpuGpuStartWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CpuGpuStartWindow";
            this.Load += new System.EventHandler(this.CpuGpuStartWindow_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label_version;
        private System.Windows.Forms.Label label_company;
        public System.Windows.Forms.Label label_main;
    }
}
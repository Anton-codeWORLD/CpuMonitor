using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CpuMonitor
{
    public partial class CpuGpuStartWindow : Form
    {
        public CpuGpuStartWindow()
        {
            InitializeComponent();
            
        }

        private void CpuGpuStartWindow_Load(object sender, EventArgs e)
        {
            label_version.Text = $"v:{Application.ProductVersion}";
        }
    }
}

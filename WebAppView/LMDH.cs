using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lmdh_portal.WebAppView
{
    public partial class LMDH : Form
    {
        public LMDH()
        {
            InitializeComponent();
        }

        private async void LMDH_Load(object sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async(null);
            webView21.Source = new Uri("https://www.google.com");
        }
    }
}

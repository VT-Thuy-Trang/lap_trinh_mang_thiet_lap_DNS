using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prj_cuoiky_ltm
{
    public partial class Map : Form
    {
        public Map(string url)
        {
            InitializeComponent();
            MapWebView.Source = new Uri(url);
        }

        private void Map_Load(object sender, EventArgs e)
        {

        }
    }
}

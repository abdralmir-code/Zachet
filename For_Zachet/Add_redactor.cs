using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace For_Zachet
{
    public partial class Add_redactor : Form
    {
        public Add_redactor()
        {
            InitializeComponent();
        }
        public Add_redactor(Pocupka pocupka)
        {
            InitializeComponent();
            textBoxforname.Text = pocupka.name;
            dateTimePickerfor.Text = pocupka.time.ToString();
        }

        private void buttonforcancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

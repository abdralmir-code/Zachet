using System;
using System.Windows.Forms;
namespace For_Zachet
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }
        public Main(Pocupka pocupka)
        {
            InitializeComponent();
            Columnforname.HeaderText = pocupka.name;
            Columnforprice.HeaderText = pocupka.Price.ToString();
            ColumnforCategory.HeaderText = pocupka.Category.ToString();
            ColumnforDate.HeaderText = pocupka.time.ToString();
            Columnforcheckbox.HeaderText = pocupka.Checkbox.ToString();
        }

        private void buttonadd_Click(object sender, EventArgs e)
        {
            Add_redactor add_Redactor = new Add_redactor();
            add_Redactor.ShowDialog();
        }
    }
}

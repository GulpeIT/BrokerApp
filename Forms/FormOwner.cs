using System;
using System.Windows.Forms;

namespace BrokerApp.Forms
{
    public partial class FormOwner: Form
    {
        public FormOwner()
        {
            InitializeComponent();
        }

        private void FormOwner_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppClinet
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            RegForm frm = new RegForm();
            frm.ShowDialog();
        }

        private void btnCreateReq_Click(object sender, EventArgs e)
        {
            CreateReqForm createReq = new CreateReqForm();
            createReq.Show();
        }

        private void btnStatusReq_Click(object sender, EventArgs e)
        {
            StatusReqForm statusReq = new StatusReqForm();
            statusReq.Show();
        }

        private void btnListReq_Click(object sender, EventArgs e)
        {
            ReqForm listReq = new ReqForm(); 
            listReq.Show();
        }

        private void btnEditReq_Click(object sender, EventArgs e)
        {
            CreateReqForm editReq = new CreateReqForm();
            editReq.Show();
        }

        private void btnEditUsers_Click(object sender, EventArgs e)
        {
            UsersForms UsersForms = new UsersForms();
            UsersForms.Show();
        }
    }
}

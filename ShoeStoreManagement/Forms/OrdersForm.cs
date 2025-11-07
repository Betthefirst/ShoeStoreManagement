using ShoeStoreManagement.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoeStoreManagement.Forms
{
    public partial class OrdersForm : Form
    {
        private readonly AuthService _authService;

        public OrdersForm(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
            ApplyStyles();
        }

        private void ApplyStyles()
        {
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Times New Roman", 10);
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}

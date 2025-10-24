using System;
using System.Windows.Forms;

namespace CafeProject
{
    public partial class ChoiceProduct : Form
    {
        private MainWindow form1;
        public ChoiceProduct(MainWindow form1, string itemName)
        {
            InitializeComponent();
            this.form1 = form1;
            menuName.Text = itemName;
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void goCartBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                string.Format("선택한 메뉴 : {0} \n선택한 수량 : {1}\n장바구니에 추가하시겠습니까?", menuName.Text, cntField.Value.ToString()), 
                "장바구니에 추가하기", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("장바구니에 추가되었습니다 !");
                form1.AddToCart(menuName.Text, cntField.Value.ToString());
                form1.CalculateTotalPrice();
                Close();
            }
        }
    }
}

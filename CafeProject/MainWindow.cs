using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class MainWindow : Form
    {
        private List<Button> myButtons = new List<Button>();
        private bool adminMod = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateButtons(1);
        }

        private void CreateButtons(int categoryID)
        {
            foreach (Button btn in myButtons) { Controls.Remove(btn); } // 기존에 있던 버튼들 전부 제거하는 전처리
            myButtons.Clear();

            string connectInfo = DBConn.GetConnectionString();
            using (OracleConnection conn = new OracleConnection(connectInfo))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT menuName, price, stock FROM menuitem WHERE categoryid = :CategoryId";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("CategoryId", categoryID));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            int i = 0;

                            while (reader.Read())
                            {
                                bool isSoldOut = Convert.ToInt32(reader["stock"]) <= 0 ? true : false;

                                myButtons.Add(new Button());
                                myButtons[i].Location = new Point(15 + 125 * (i % 6), 75 + 125 * (i / 6));
                                myButtons[i].Font = new Font("굴림", 10);
                                myButtons[i].Size = new Size(125, 125);
                                myButtons[i].Enabled = isSoldOut ? false : true;
                                myButtons[i].Name = reader["menuName"].ToString();
                                myButtons[i].UseVisualStyleBackColor = true;
                                myButtons[i].Text = reader["menuName"].ToString() + "\n\n" +
                                   Convert.ToInt32(reader["price"]).ToString() + "\\" + (isSoldOut ? "\n\n[품절]" : "");
                                myButtons[i].Click += new EventHandler(btnClick);
                                Controls.Add(myButtons[i]);
                                i++;
                            }
                        }
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("오류 발생: " + ex.Message);
                    conn.Close();
                }
            }
        }

        public void AddToCart(string menuName, string quantity)
        {
            for (int i = 0; i < cart.Items.Count; i++)
            {
                string item = cart.Items[i].ToString();
                if (menuName == item.Split('/')[0])
                {
                    int newQuantity = Convert.ToInt32(item.Split('/')[1]) + Convert.ToInt32(quantity);
                    cart.Items[i] = menuName + "/" + newQuantity.ToString();
                    return;
                }
            }
            cart.Items.Add(menuName + "/" + quantity);
        }

        public void ResetCart()
        {
            cart.Items.Clear();
            CalculateTotalPrice();
            CreateButtons(1);
        }

        public void CalculateTotalPrice()
        {
            string connectInfo = DBConn.GetConnectionString();
            int totalPrice = 0;

            using (OracleConnection conn = new OracleConnection(connectInfo))
            {
                try
                {
                    conn.Open();

                    for (int i = 0; i < cart.Items.Count; i++)
                    {
                        string item = cart.Items[i].ToString();
                        string name = item.Split('/')[0];
                        int quantity = Convert.ToInt32(item.Split('/')[1]);

                        string query = "SELECT price FROM menuitem WHERE menuName = :name";
                        using (OracleCommand cmd = new OracleCommand(query, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter(":name", name));

                            using (OracleDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read()) { totalPrice += Convert.ToInt32(reader["price"]) * quantity; }
                            }
                        }
                    }
                    totalPriceBox.Text = totalPrice.ToString() + "\\";
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("오류 발생: " + ex.Message);
                }
            }
        }

        public void AddOrderDetails(int orderID, bool isMember, int stampCnt = 0)
        {
            string connectInfo = DBConn.GetConnectionString();

            using (OracleConnection conn = new OracleConnection(connectInfo))
            {
                try
                {
                    conn.Open();

                    for (int i = 0; i < cart.Items.Count; i++)
                    {
                        string name = cart.Items[i].ToString().Split('/')[0];
                        int quantity = Convert.ToInt32(cart.Items[i].ToString().Split('/')[1]);

                        string selectQuery = "SELECT MenuItemID FROM MenuItem WHERE MenuName = :name";
                        int menuItemID = 0;

                        using (OracleCommand selectCmd = new OracleCommand(selectQuery, conn))
                        {
                            selectCmd.Parameters.Add(new OracleParameter(":name", name));

                            using (OracleDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    menuItemID = Convert.ToInt32(reader["MenuItemID"]);
                                }
                                else
                                {
                                    MessageBox.Show("해당 메뉴를 찾을 수 없습니다: " + name, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                        }

                        // 주문 상세 추가
                        string insertQuery = @"INSERT INTO OrderDetails (OrderDetailID, OrderID, MenuItemID, Quantity)
                                       VALUES (ORDERDETAILS_SEQ.NEXTVAL, :OrderID, :MenuItemID, :Quantity)";

                        using (OracleCommand insertCmd = new OracleCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.Add(new OracleParameter("OrderID", orderID));
                            insertCmd.Parameters.Add(new OracleParameter("MenuItemID", menuItemID));
                            insertCmd.Parameters.Add(new OracleParameter("Quantity", quantity));

                            if (insertCmd.ExecuteNonQuery() <= 0)
                            {
                                MessageBox.Show("'실패.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // 재고량 감소
                        string updateQuery = "UPDATE MenuItem SET Stock = Stock - :Quantity WHERE MenuItemID = :MenuItemID";

                        using (OracleCommand updateCmd = new OracleCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.Add(new OracleParameter("Quantity", quantity));
                            updateCmd.Parameters.Add(new OracleParameter("MenuItemID", menuItemID));

                            if (updateCmd.ExecuteNonQuery() <= 0)
                            {
                                MessageBox.Show("재고량 감소 실패.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("오류 발생: " + ex.Message);
                    return;
                }
            }

            if (isMember) 
            { 
                MessageBox.Show(string.Format("주문이 완료되었습니다! \n스탬프 {0}개가 적립되었습니다 !", stampCnt), "주문 완료", 
                MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }
            else 
            { 
                MessageBox.Show("주문이 완료되었습니다!", "주문 완료", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }
        }

        private void btnClick(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            ChoiceProduct form2 = new ChoiceProduct(this, btn.Name);
            form2.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateButtons(1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreateButtons(2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CreateButtons(3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CreateButtons(4);
        }

        private void delBtn_Click(object sender, EventArgs e)
        {
            if (cart.SelectedItem != null)
            {
                DialogResult result = MessageBox.Show("선택한 상품을 정말 제거하시겠습니까?", "ㄹㅇ?", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes) { cart.Items.Remove(cart.SelectedItem); }
            }
            else { MessageBox.Show("선택한 상품이 없습니다."); }

            CalculateTotalPrice();
        }

        private void payBtn_Click(object sender, EventArgs e)
        {
            if (cart.Items.Count == 0)
            {
                MessageBox.Show("장바구니에 아무것도 없습니다.", "구매 실패", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PaymentWindow paymentWindow = new PaymentWindow(this, Convert.ToInt32(totalPriceBox.Text.Split('\\')[0]));
            paymentWindow.ShowDialog();
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D0)
            {
                if (adminMod)
                {
                    MessageBox.Show("관리자 모드가 종료되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    adminBtn.BackColor = Color.DeepPink;
                }
                else
                {
                    MessageBox.Show("관리자 모드가 실행되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    adminBtn.BackColor = Color.SpringGreen;
                }
                adminMod = !adminMod;
            } 
        }

        private void adminBtn_Click(object sender, EventArgs e)
        {
            if (adminMod)
            {
                Form1 form = new Form1();
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("관리자만 접근할 수 있습니다 !", "접근 거부", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
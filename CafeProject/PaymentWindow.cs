using System;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class PaymentWindow : Form
    {
        private MainWindow form1;
        private int payValue;
        private string payMethod = "CARD";

        public PaymentWindow(MainWindow form1, int totalPrice)
        {
            InitializeComponent();
            this.form1 = form1;
            valueTxt.Text = "결제 금액 : " + totalPrice.ToString() + "\\";
            discountTxt.Text = "할인 금액 : 0\\";
            finalValueTxt.Text = "최종 결제 금액 : " + totalPrice.ToString() + "\\";
            payValue = totalPrice;
        }

        public void UpdatePayInfo(int usedStamp)
        {
            int discountValue = usedStamp * 100;
            discountTxt.Text = "할인 금액 : " + discountValue.ToString() + "\\";
            finalValueTxt.Text = "최종 결제 금액 : " + (payValue - discountValue).ToString() + "\\";
            payValue -= Math.Max(0,discountValue);
        }

        private void registerBtn_Click(object sender, EventArgs e)
        {
            Register form3 = new Register();
            form3.ShowDialog();
        }

        private void stampCheckBtn_Click(object sender, EventArgs e)
        {
            InquiryStamp form4 = new InquiryStamp();
            form4.ShowDialog();
        }

        private void stampUseBtn_Click(object sender, EventArgs e)
        {
            UseStamp form5 = new UseStamp(this);
            form5.ShowDialog();
        }

        private void cashCheckBtn_CheckedChanged(object sender, EventArgs e)
        {
            payMethod = "CASH";
        }

        private void cardCheckBtn_CheckedChanged(object sender, EventArgs e)
        {
            payMethod = "CARD";
        }

        private void memberNoBtn_Click(object sender, EventArgs e)
        {
            string connectInfo = DBConn.GetConnectionString();
            int orderID = 0;

            using (OracleConnection conn = new OracleConnection(connectInfo))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT ORDER_SEQ.NEXTVAL FROM DUAL";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        orderID = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    string insertQuery = @"INSERT INTO Orders (OrderID, OrderDate, PayMethod, CustomerPhone, OrderStatus) 
                                   VALUES (:OrderID, :OrderDate, :PayMethod, Null, :OrderStatus)";
                    using (OracleCommand cmd = new OracleCommand(insertQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("OrderID", orderID));
                        cmd.Parameters.Add(new OracleParameter("OrderDate", DateTime.Now));
                        cmd.Parameters.Add(new OracleParameter("PayMethod", payMethod));
                        cmd.Parameters.Add(new OracleParameter("OrderStatus", "Pending"));

                        if (cmd.ExecuteNonQuery() <= 0)
                        {
                            MessageBox.Show("실패", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("오류 발생: " + ex.Message);
                    return;
                }
            }

            form1.AddOrderDetails(orderID, false);
            form1.ResetCart();
            Close();
        }


        private void memberBtn_Click(object sender, EventArgs e)
        {
            string connectionString = DBConn.GetConnectionString();
            string phone = phoneBox.Text;
            int orderID = 0;
            int raiseStampCnt = payValue / 2000;

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string stampQuery = "SELECT stampCount FROM customer WHERE phone = :Phone";
                    using (OracleCommand stampCmd = new OracleCommand(stampQuery, conn))
                    {
                        stampCmd.Parameters.Add(new OracleParameter("Phone", phone));

                        using (OracleDataReader reader = stampCmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    string updateQuery = @"UPDATE Customer 
                                       SET StampCount = StampCount + :RaiseStampCnt 
                                       WHERE Phone = :Phone";

                                    using (OracleCommand updateCmd = new OracleCommand(updateQuery, conn))
                                    {
                                        updateCmd.Parameters.Add(new OracleParameter("RaiseStampCnt", raiseStampCnt));
                                        updateCmd.Parameters.Add(new OracleParameter("Phone", phone));

                                        int result = updateCmd.ExecuteNonQuery();

                                        if (result <= 0)
                                        {
                                            MessageBox.Show("스탬프 업데이트 실패.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("등록되지 않은 회원입니다.\n입력을 확인한 후 다시 시도해주세요.", "미등록 회원", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        string query = "SELECT ORDER_SEQ.NEXTVAL FROM DUAL";
                        using (OracleCommand seqCmd = new OracleCommand(query, conn))
                        {
                            orderID = Convert.ToInt32(seqCmd.ExecuteScalar());
                        }

                        string insertQuery = @"INSERT INTO Orders (OrderID, OrderDate, PayMethod, CustomerPhone, OrderStatus) 
                                   VALUES (:OrderID, :OrderDate, :PayMethod, :CustomerPhone, :OrderStatus)";
                        using (OracleCommand cmd = new OracleCommand(insertQuery, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter("OrderID", orderID));
                            cmd.Parameters.Add(new OracleParameter("OrderDate", DateTime.Now));
                            cmd.Parameters.Add(new OracleParameter("PayMethod", payMethod));
                            cmd.Parameters.Add(new OracleParameter("CustomerPhone", phone));
                            cmd.Parameters.Add(new OracleParameter("OrderStatus", "Pending"));

                            if (cmd.ExecuteNonQuery() <= 0)
                            {
                                MessageBox.Show("실패", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        conn.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("오류 발생: " + ex.Message);
                    return;
                }
            }

            form1.AddOrderDetails(orderID, true, raiseStampCnt);
            form1.ResetCart();
            Close();
        }
    }
}
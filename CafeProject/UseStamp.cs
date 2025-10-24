using System;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class UseStamp : Form
    {
        PaymentWindow paymentWindow;
        public UseStamp(PaymentWindow paymentWindow)
        {
            InitializeComponent();
            this.paymentWindow = paymentWindow;
        }

        private void okBtn_Click(object sender, EventArgs e)
        {
            string connectionString = DBConn.GetConnectionString();
            string phoneNumber = phoneBox.Text;
            int useStamp = Convert.ToInt32(stampCnt.Value); // 사용할 스탬프 개수

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT stampCount FROM customer WHERE phone = :Phone";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        // 매개변수 설정
                        cmd.Parameters.Add(new OracleParameter("Phone", phoneNumber));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows) // 데이터가 존재하면
                            {
                                while (reader.Read())
                                {
                                    int currentStampCount = Convert.ToInt32(reader["stampCount"]);

                                    if (useStamp > currentStampCount)
                                    {
                                        MessageBox.Show("보유하고 있는 스탬프 개수가 부족합니다.", "사용가능량 초과", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        return;
                                    }
                                    else
                                    {
                                        // UPDATE 쿼리로 스탬프 개수 차감
                                        string updateQuery = "UPDATE customer SET stampCount = :NewStampCount WHERE phone = :Phone";

                                        using (OracleCommand updateCmd = new OracleCommand(updateQuery, conn))
                                        {
                                            // 매개변수 설정
                                            updateCmd.Parameters.Add(new OracleParameter("NewStampCount", currentStampCount - useStamp));
                                            updateCmd.Parameters.Add(new OracleParameter("Phone", phoneNumber));

                                            int rowsAffected = updateCmd.ExecuteNonQuery();

                                            if (rowsAffected > 0)
                                            {
                                                MessageBox.Show("스탬프 할인이 성공적으로 적용되었습니다.", "성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            }
                                            else
                                            {
                                                MessageBox.Show("스탬프 차감에 실패했습니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // 회원 데이터가 없으면 경고 메시지 출력
                                MessageBox.Show("입력한 번호에 해당하는 회원이 없습니다.", "!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            paymentWindow.UpdatePayInfo(useStamp);
            Close();
        }

        private void ccBtn_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

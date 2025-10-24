using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class InquiryStamp : Form
    {
        public InquiryStamp()
        {
            InitializeComponent();
        }

        private void btn_check_Click(object sender, EventArgs e)
        {
            string connectInfo = DBConn.GetConnectionString();

            try
            {
                using (OracleConnection conn = new OracleConnection(connectInfo))
                {
                    conn.Open();
                    string query = "SELECT StampCount as RemainingStamps FROM Customer WHERE Phone = :Phone";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("Phone", txtPhone.Text));

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int stamps = Convert.ToInt32(result);
                            MessageBox.Show($"보유하신 스탬프는 {stamps}개 입니다.", "스탬프 조회 결과", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("등록되지 않은 휴대폰 번호입니다.", "조회 실패", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"조회 중 오류가 발생했습니다: {ex.Message}",
                              "오류",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void btnJ_calcel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_AddStamp_Click(object sender, EventArgs e) // 스탬프 1개씩 넣어주는 임시 이벤트
        {
            string connectInfo = DBConn.GetConnectionString();
            string phone = txtPhone.Text;

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("전화번호를 입력해주세요.", "입력값 없음", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(connectInfo))
                {
                    conn.Open();

                    // 전화번호로 사용자 확인
                    string checkQuery = "SELECT COUNT(*) FROM Customer WHERE Phone = :Phone";
                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.Add(new OracleParameter("Phone", phone));
                        int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (userExists == 0)
                        {
                            MessageBox.Show("등록되지 않은 전화번호입니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // 스탬프 적립
                    string updateQuery = "UPDATE Customer SET StampCount = StampCount + 50 WHERE Phone = :Phone";
                    using (OracleCommand updateCmd = new OracleCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.Add(new OracleParameter("Phone", phone));
                        int rowsAffected = updateCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("스탬프가 적립되었습니다!", "확인", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("스탬프 적립에 실패했습니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"스탬프 적립 중 오류가 발생했습니다: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
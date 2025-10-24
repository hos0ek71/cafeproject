using System;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            // 텍스트박스에서 값 가져오기
            string name = txtbox_name.Text;
            string phone = txtbox_phonenum.Text;
            string email = txtbox_email.Text;
            string connectInfo = DBConn.GetConnectionString();

            if (name == "") { MessageBox.Show("이름을 입력해주세요.", "필수 입력", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            else if (phone == "") { MessageBox.Show("전화번호를 입력해주세요.", "필수 입력", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            else if (!int.TryParse(phone, out int result)) { MessageBox.Show("전화번호는 숫자로만 입력해주세요.", "입력 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                using (OracleConnection conn = new OracleConnection(connectInfo))
                {
                    conn.Open();
                    string query = "INSERT INTO Customer (Phone, CustomerName, Email, StampCount) " + "VALUES (:Phone, :Name, :Email, 1)";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {  
                        cmd.Parameters.Add(new OracleParameter("Phone", phone));
                        cmd.Parameters.Add(new OracleParameter("Name", name));
                        cmd.Parameters.Add(new OracleParameter("Email", email == "" ? null : email));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("회원가입 완료!\n회원가입 기념으로 스탬프 1개가 적립되었습니다 !", "확인", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("회원 등록에 실패했습니다.", "오류",  MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (OracleException ex) when (ex.Number == 1)
            {
                MessageBox.Show("이미 등록된 전화번호입니다.", "중복 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"회원 등록 중 오류가 발생했습니다: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
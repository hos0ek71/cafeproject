using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace CafeProject
{
    public partial class Form6 : Form
    {
        private Form5 form5;

        public Form6(Form5 form5instance)
        {
            InitializeComponent();
            form5 = form5instance;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("이름과 전화번호를 입력하세요.");
                return;
            }

            try
            {
                // 데이터 조회
                DataTable dt = FetchCustomerData(name, phone);

                if (dt.Rows.Count > 0)
                {
                    // Form5의 DataGridView를 업데이트
                    form5.UpdateDataGridView(dt);
                    MessageBox.Show("데이터가 성공적으로 조회되었습니다.");
                    Close();
                }
                else
                {
                    MessageBox.Show("해당 회원 정보를 찾을 수 없습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }

        private DataTable FetchCustomerData(string name, string phone)
        {
            string connectionString = DBConn.GetConnectionString();
            DataTable dt = new DataTable();

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();

                // 전화번호에서 "-" 제거 후 비교
                string query = @"
        SELECT 
            CustomerName AS Name, 
            Phone, 
            StampCount 
        FROM 
            Customer
        WHERE 
            CustomerName = :CustomerName AND REPLACE(Phone, '-', '') = :Phone";

                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(new OracleParameter("CustomerName", name));
                    cmd.Parameters.Add(new OracleParameter("Phone", phone)); // 숫자만 남긴 전화번호 전달

                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}

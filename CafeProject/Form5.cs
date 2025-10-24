using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{

    public partial class Form5 : Form
    {
        OracleDataAdapter DBAdapter;
        DataSet DS;
        OracleCommandBuilder myCommandBuilder;

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            DBGrid.DataSource = null;
        }
        public void UpdateDataGridView(DataTable data)
        {
            if (data == null || data.Rows.Count == 0)
            {
                MessageBox.Show("표시할 데이터가 없습니다.");
                return;
            }

            try
            {
                // DataGridView 초기화 후 새로운 데이터 바인딩
                DBGrid.DataSource = null;
                DBGrid.DataSource = data;

                // 컬럼 헤더 설정
                DBGrid.Columns["Name"].HeaderText = "이름";
                DBGrid.Columns["Phone"].HeaderText = "전화번호";
                DBGrid.Columns["StampCount"].HeaderText = "스탬프 갯수";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"DataGridView 업데이트 중 오류 발생: {ex.Message}");
            }
        }

        private void customer_Open()
        {
            try
            {
                string connectionString = DBConn.GetConnectionString();
                string commandString = "select * from Customer";

                DBAdapter = new OracleDataAdapter(connectionString, commandString);
                myCommandBuilder = new OracleCommandBuilder(DBAdapter);

                DS = new DataSet();
            }

            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
        }
        private void stamp_Open()
        {
            try
            {
                string connectionString = DBConn.GetConnectionString();
                string commandString = "select StampCount, StampUsed from Customer";

                DBAdapter = new OracleDataAdapter(connectionString, commandString);
                DS = new DataSet();
            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputName = txtName.Text.Trim(); // 사용자가 입력한 이름
            string inputPhone = txtPhone.Text.Trim(); // 사용자가 입력한 전화번호

            if (string.IsNullOrEmpty(inputName) || string.IsNullOrEmpty(inputPhone))
            {
                MessageBox.Show("이름과 전화번호를 모두 입력하세요.", "입력 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 입력된 전화번호에서 숫자만 추출
            string sanitizedPhone = Regex.Replace(inputPhone, @"\D", "");

            try
            {
                string connectionString = DBConn.GetConnectionString();
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT COUNT(*)
                FROM Customer
                WHERE CustomerName = :CustomerName
                AND REGEXP_REPLACE(Phone, '\D', '') = :Phone";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":CustomerName", inputName));
                        cmd.Parameters.Add(new OracleParameter(":Phone", sanitizedPhone));

                        int result = Convert.ToInt32(cmd.ExecuteScalar());

                        if (result > 0)
                        {
                            MessageBox.Show("회원이 맞습니다.", "회원 확인", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("회원이 아닙니다.", "회원 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6(this);
            form6.Show();
        }
    }
}

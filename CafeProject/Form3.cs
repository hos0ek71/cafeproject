using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class Form3 : Form
    {
        private OracleDataAdapter DBAdapter;
        private DataSet DS;

        public Form3()
        {
            InitializeComponent();
        }

        private void LoadOrders()
        {
            try
            {
                string connectionString = DBConn.GetConnectionString();

                // 금일 날짜만 필터링하는 SQL 쿼리
                string commandString = @"
        SELECT 
            OrderID, 
          
            PayMethod, 
            CustomerPhone, 
            OrderStatus
        FROM 
            Orders
        WHERE 
            TRUNC(OrderDate) = TRUNC(SYSDATE)"; // 금일 날짜 필터링

                DBAdapter = new OracleDataAdapter(commandString, connectionString);
                DS = new DataSet();
                DBAdapter.Fill(DS, "Orders");

                // DataGridView에 데이터 바인딩
                dataGridView1.DataSource = null; // 기존 데이터 초기화
                dataGridView1.DataSource = DS.Tables["Orders"];

                // 열 헤더 설정
                dataGridView1.Columns["OrderID"].HeaderText = "주문번호";
                
                dataGridView1.Columns["PayMethod"].HeaderText = "결제방식";
                dataGridView1.Columns["CustomerPhone"].HeaderText = "전화번호";
                dataGridView1.Columns["OrderStatus"].HeaderText = "주문상태";
            }
            catch (Exception ex)
            {
                MessageBox.Show("오류 발생: " + ex.Message);
            }
        }


        private void LoadOrderDetails()
        {
            try
            {
                string connectionString = DBConn.GetConnectionString();

                // 금일 날짜만 필터링하는 SQL 쿼리
                string commandString = @"
        SELECT 
            OD.OrderID, 
            OD.MenuItemID, 
            OD.Quantity
        FROM 
            OrderDetails OD
        JOIN 
            Orders O ON OD.OrderID = O.OrderID
        WHERE 
            TRUNC(O.OrderDate) = TRUNC(SYSDATE)"; // 금일 날짜 필터링

                DBAdapter = new OracleDataAdapter(commandString, connectionString);
                DS = new DataSet();
                DBAdapter.Fill(DS, "OrderDetails");

                // DataGridView에 데이터 바인딩
                dataGridView1.DataSource = null; // 기존 데이터 초기화
                dataGridView1.DataSource = DS.Tables["OrderDetails"];

                // 열 헤더 설정
                dataGridView1.Columns["OrderID"].HeaderText = "주문번호";
                dataGridView1.Columns["MenuItemID"].HeaderText = "메뉴 번호";
                dataGridView1.Columns["Quantity"].HeaderText = "수량";
            }
            catch (Exception ex)
            {
                MessageBox.Show("오류 발생: " + ex.Message);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadOrderDetails();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("변경할 주문을 선택하세요.");
                return;
            }

            int selectedOrderID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["OrderID"].Value);

            DialogResult result = MessageBox.Show("주문 상태를 변경하시겠습니까?", "확인", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string connectionString = DBConn.GetConnectionString();
                    string newStatus = "Completed";

                    using (OracleConnection conn = new OracleConnection(connectionString))
                    {
                        conn.Open();

                        string updateQuery = "UPDATE Orders SET OrderStatus = :NewStatus WHERE OrderID = :OrderID";
                        OracleCommand cmd = new OracleCommand(updateQuery, conn);
                        cmd.Parameters.Add("NewStatus", newStatus);
                        cmd.Parameters.Add("OrderID", selectedOrderID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("주문 상태가 변경되었습니다.");
                            LoadOrders();
                        }

                        
                        else
                        {
                            MessageBox.Show("주문 상태 변경에 실패했습니다.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("오류 발생: " + ex.Message);
                }
            }
        }
    }
}
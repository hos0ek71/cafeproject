using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadDailySalesWithDetails();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadWeeklySalesWithDetails();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadMonthlySales();
        }

        private void LoadDailySalesWithDetails()
        {
            string query = @"
    SELECT 
        TO_CHAR(O.OrderDate, 'YYYY-MM-DD') AS PurchaseDate, -- 판매일
        M.MenuName AS MenuName, -- 메뉴 이름
        OD.Quantity AS Quantity -- 구매 수량
    FROM 
        Orders O
    JOIN 
        OrderDetails OD ON O.OrderID = OD.OrderID
    JOIN 
        MenuItem M ON OD.MenuItemID = M.MenuItemID
    WHERE 
        TRUNC(O.OrderDate) = TRUNC(SYSDATE) -- 현재 날짜
    ORDER BY 
        O.OrderDate";

            try
            {
                // 데이터베이스 연결
                string connectionString = DBConn.GetConnectionString();
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataSet ds = new DataSet();
                        adapter.Fill(ds, "DailySalesDetails");

                        // 데이터 확인
                        if (ds.Tables["DailySalesDetails"].Rows.Count == 0)
                        {
                            MessageBox.Show("오늘 날짜의 구매 내역이 없습니다.");
                            return;
                        }

                        // DataGridView에 데이터 바인딩
                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = ds.Tables["DailySalesDetails"];

                        // 열 헤더 설정
                        dataGridView1.Columns["PurchaseDate"].HeaderText = "판매일";
                        dataGridView1.Columns["MenuName"].HeaderText = "메뉴 이름";
                        dataGridView1.Columns["Quantity"].HeaderText = "수량";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void LoadWeeklySalesWithDetails()
        {
            string query = @"
    SELECT 
        TO_CHAR(O.OrderDate, 'YYYY-MM-DD') AS PurchaseDate, -- 판매일
        M.MenuName AS MenuName, -- 메뉴 이름
        OD.Quantity AS Quantity -- 구매 수량
    FROM 
        Orders O
    JOIN 
        OrderDetails OD ON O.OrderID = OD.OrderID
    JOIN 
        MenuItem M ON OD.MenuItemID = M.MenuItemID
    WHERE 
        TRUNC(O.OrderDate) BETWEEN TRUNC(SYSDATE, 'IW') AND TRUNC(SYSDATE, 'IW') + 4 -- 주간 매출
    ORDER BY 
        O.OrderDate";

            try
            {
                // 데이터베이스 연결
                string connectionString = DBConn.GetConnectionString();

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataSet ds = new DataSet();
                        adapter.Fill(ds, "WeeklySalesDetails");

                        // 데이터 확인
                        if (ds.Tables["WeeklySalesDetails"].Rows.Count == 0)
                        {
                            MessageBox.Show("이번 주 구매 내역이 없습니다.");
                            return;
                        }

                        // DataGridView 초기화 후 데이터 바인딩
                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = ds.Tables["WeeklySalesDetails"];

                        // 열 헤더 설정
                        dataGridView1.Columns["PurchaseDate"].HeaderText = "판매일";
                        dataGridView1.Columns["MenuName"].HeaderText = "메뉴 이름";
                        dataGridView1.Columns["Quantity"].HeaderText = "수량";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonthlySales()
        {
            string query = @"
    SELECT 
        TO_CHAR(O.OrderDate, 'YYYY-MM-DD') AS PurchaseDate, -- 판매일
        M.MenuName AS MenuName, -- 메뉴 이름
        OD.Quantity AS Quantity -- 구매 수량
    FROM 
        Orders O
    JOIN 
        OrderDetails OD ON O.OrderID = OD.OrderID
    JOIN 
        MenuItem M ON OD.MenuItemID = M.MenuItemID
    WHERE 
        TO_CHAR(O.OrderDate, 'YYYY-MM') = TO_CHAR(SYSDATE, 'YYYY-MM') -- 현재 월
    ORDER BY 
        O.OrderDate";

            try
            {
                // 데이터베이스 연결
                string connectionString = DBConn.GetConnectionString();
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataSet ds = new DataSet();
                        adapter.Fill(ds, "MonthlySales");

                        // 데이터 확인
                        if (ds.Tables["MonthlySales"].Rows.Count == 0)
                        {
                            MessageBox.Show("이번 달 구매 내역이 없습니다.");
                            return;
                        }

                        // DataGridView에 데이터 바인딩
                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = ds.Tables["MonthlySales"];

                        // 열 헤더 설정
                        dataGridView1.Columns["PurchaseDate"].HeaderText = "판매일";
                        dataGridView1.Columns["MenuName"].HeaderText = "메뉴 이름";
                        dataGridView1.Columns["Quantity"].HeaderText = "수량";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}





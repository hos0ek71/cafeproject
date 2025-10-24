using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class Form2 : Form
    {
        new Form1 Parent;
        private OracleDataAdapter DBAdapter;
        private DataSet DS;
        private DataTable MenuTable;

        public Form2()
        {
            InitializeComponent();
            DB_Open();

        }
        public string TxtS { get; set; } // 읽기/쓰기 가능하게 설정


        private void DB_Open()
        {
            try
            {
                string connectionString = DBConn.GetConnectionString();
                string commandString = "SELECT * FROM MenuItem";

                DBAdapter = new OracleDataAdapter(commandString, connectionString);
                DS = new DataSet();
                DBAdapter.Fill(DS, "MenuItem");

                MenuTable = DS.Tables["MenuItem"];
            }
            catch (Exception ex)
            {
                MessageBox.Show($"DB 연결 오류: {ex.Message}");
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                Parent = Owner as Form1;
                if (Parent == null)
                {
                    throw new InvalidOperationException("Parent 객체가 null입니다.");
                }

                if (string.IsNullOrWhiteSpace(TxtS))
                {
                    MessageBox.Show("검색어가 비어 있습니다.");
                    return;
                }

                // 한글 입력값을 영어 카테고리명으로 변환
                string categoryEnglishName = null;
                if (TxtS.Trim() == "커피") categoryEnglishName = "COFFEE";
                else if (TxtS.Trim() == "음료") categoryEnglishName = "BEVERAGES";
                else if (TxtS.Trim() == "티") categoryEnglishName = "TEA";
                else if (TxtS.Trim() == "빵") categoryEnglishName = "BAKERY";
                else
                {
                    MessageBox.Show($"'{TxtS}'는 유효한 카테고리가 아닙니다.");
                    return;
                }


                if (categoryEnglishName == null)
                {
                    MessageBox.Show($"'{TxtS}'는 유효한 카테고리가 아닙니다.");
                    return;
                }

                // 데이터 로드
                DS.Clear();
                DBAdapter.Fill(DS, "MenuItem");

                if (!DS.Tables.Contains("MenuItem"))
                {
                    MessageBox.Show("MenuItem 테이블이 DataSet에 없습니다.");
                    return;
                }

                MenuTable = DS.Tables["MenuItem"];
                MenuTable.PrimaryKey = new DataColumn[] { MenuTable.Columns["MenuItemID"] };

                // Category 테이블 로드
                string categoryQuery = "SELECT * FROM Category";
                OracleDataAdapter categoryAdapter = new OracleDataAdapter(categoryQuery, DBAdapter.SelectCommand.Connection);
                DataTable categoryTable = new DataTable();
                categoryAdapter.Fill(categoryTable);

                // CategoryName으로 CategoryID 찾기
                DataRow[] categoryRows = categoryTable.Select($"CategoryName = '{categoryEnglishName}'");
                if (categoryRows.Length == 0)
                {
                    MessageBox.Show($"'{TxtS}'에 해당하는 카테고리가 없습니다.");
                    return;
                }

                int categoryId = Convert.ToInt32(categoryRows[0]["CategoryID"]);

                // MenuItem에서 CategoryID로 필터링
                string filter = $"CategoryID = {categoryId}";
                DataRow[] filteredRows = MenuTable.Select(filter);

                재고.Items.Clear();
                if (filteredRows.Length > 0)
                {
                    foreach (DataRow row in filteredRows)
                    {
                        string stock = row["Stock"] != DBNull.Value ? row["Stock"].ToString() : "0";
                        재고.Items.Add($"{row["MenuName"]} - 재고: {stock}");
                    }
                }
                else
                {
                    MessageBox.Show("해당 카테고리에 대한 재고 정보가 없습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}\n스택 트레이스: {ex.StackTrace}");
            }
        }















        private void mailLabel_Click(object sender, EventArgs e)
        {

        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

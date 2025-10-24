using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace CafeProject
{
    public partial class Form1 : Form
    {
        //수정하거나 삭제하기 위해 선택된 행의 인덱스를 저장합니다.
        private int SelectedRowIndex;

        // Data Provider인 DBAdapter 입니다.
        OracleDataAdapter DBAdapter;

        // 추가, 수정, 삭제시에 필요한 명령문을 
        // 자동으로 작성해주는 객체입니다.
        OracleCommandBuilder myCommandBuilder;

        DataTable menutable;
        DataSet DS;
        ContextMenuStrip contextMenuStrip1 = new ContextMenuStrip();


        private void ClearTextBoxes()
        {
            txtid.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtMail.Clear();
        }



        private void DB_Open()
        {
            try
            {
                string connectionString = DBConn.GetConnectionString();
                string commandString = "select * from MenuItem";

                DBAdapter = new OracleDataAdapter(commandString, connectionString);
                myCommandBuilder = new OracleCommandBuilder(DBAdapter);

                DS = new DataSet();
            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
        }


        public Form1()
        {
            InitializeComponent();
            DB_Open();
        }
        private void ChangeLanguage()
        {
            if (!menutable.Columns.Contains("CategoryName"))
            {
                menutable.Columns.Add("CategoryName", typeof(string));
            }

            foreach (DataRow row in menutable.Rows)
            {
                if (row["CategoryID"] != DBNull.Value)
                {
                    int categoryId = Convert.ToInt32(row["CategoryID"]);
                    row["CategoryName"] = GetCategoryName(categoryId); // 한글로 변환
                }
            }
        }

        private void DAOpenBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // 데이터셋 초기화
                DS.Clear();
                DBAdapter.Fill(DS, "MenuItem");
                DBGrid.DataSource = null; // 기존 데이터 소스 초기화
                DBGrid.DataSource = DS.Tables["MenuItem"].DefaultView;
                menutable = DS.Tables["MenuItem"];

                // 카테고리 ID를 한글로 변환하여 DataTable에 추가
                ChangeLanguage();

                // DataGridView에 DataTable 바인딩 (열 생성/삭제 방지)
                DBGrid.DataSource = menutable;

                // 열 헤더를 한글로 설정
                DBGrid.Columns["MenuItemID"].HeaderText = "메뉴 ID";
                DBGrid.Columns["MenuName"].HeaderText = "상품 이름";
                DBGrid.Columns["Price"].HeaderText = "가격";
                DBGrid.Columns["CategoryName"].HeaderText = "카테고리";
                DBGrid.Columns["Stock"].HeaderText = "재고";

                // 불필요한 열 숨기기 (CategoryID)
                if (DBGrid.Columns.Contains("CategoryID"))
                {
                    DBGrid.Columns["CategoryID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }

        // 카테고리 ID를 한글 이름으로 변환
        private string GetCategoryName(int categoryId)
        {
            if (categoryId == 1) return "커피";
            else if (categoryId == 2) return "음료";
            else if (categoryId == 3) return "티";
            else if (categoryId == 4) return "빵";
            else return "기타";
        }

        private void AppendBtn_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("텍스트 상자에 모든 데이터를 입력하셨으면 추가합니다!");

                // DataTable 초기화
                menutable = DS.Tables["MenuItem"];

                // 새 행 생성
                DataRow newRow = menutable.NewRow();
                newRow["MenuItemID"] = Convert.ToInt32(txtid.Text); // MenuItemID
                newRow["MenuName"] = txtName.Text; // Name
                newRow["Price"] = txtPhone.Text; // Price
                newRow["CategoryID"] = Convert.ToInt32(txtMail.Text); // CategoryID
                newRow["Stock"] = 0; // Stock 초기값

                // 새 행 추가
                menutable.Rows.Add(newRow);

                // 데이터베이스 업데이트
                DBAdapter.Update(DS, "MenuItem");
                DS.AcceptChanges();

                // 카테고리 이름 추가 및 DataGridView 업데이트
                ChangeLanguage();

                // DataGridView 데이터 소스 새로 설정
                DBGrid.DataSource = null;
                DBGrid.DataSource = menutable.DefaultView;

                DBGrid.Columns["MenuItemID"].HeaderText = "메뉴 ID";
                DBGrid.Columns["MenuName"].HeaderText = "상품 이름";
                DBGrid.Columns["Price"].HeaderText = "가격";
                DBGrid.Columns["CategoryName"].HeaderText = "카테고리";
                DBGrid.Columns["Stock"].HeaderText = "재고";
                if (DBGrid.Columns.Contains("CategoryID"))
                {
                    DBGrid.Columns["CategoryID"].Visible = false;
                }

                // 텍스트 상자 초기화
                ClearTextBoxes();

                MessageBox.Show("상품이 성공적으로 등록되었습니다.");
            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
            catch (Exception DE)
            {
                MessageBox.Show(DE.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // DataSet DS = new DataSet();//*
                //DBAdapter.Fill(DS, "Phone");

                DataTable menutable = DS.Tables["MenuItem"];

                if (e.RowIndex < 0)
                {
                    // DBGrid의 컬럼 헤더를 클릭하면 컬럼을 정렬하므로
                    // 아무 메시지도 띄우지 않습니다.
                    return;
                }
                else if (e.RowIndex > menutable.Rows.Count - 1)
                {
                    MessageBox.Show("해당하는 데이터가 존재하지 않습니다.");
                    return;
                }

                DataRow currRow = menutable.Rows[e.RowIndex];
                txtid.Text = currRow["MenuItemid"].ToString();
                txtName.Text = currRow["MenuName"].ToString();
                txtPhone.Text = currRow["Price"].ToString();
                txtMail.Text = currRow["CategoryId"].ToString();

                SelectedRowIndex = Convert.ToInt32(currRow["MenuItemID"]);
            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
            catch (Exception DE)
            {
                MessageBox.Show(DE.Message);
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //DS.Clear();    
                //DBAdapter.Fill(DS, "Phone");

                menutable = DS.Tables["MenuItem"];//*
                DataColumn[] PrimaryKey = new DataColumn[1];
                PrimaryKey[0] = menutable.Columns["MenuItemID"];
                menutable.PrimaryKey = PrimaryKey;

                DataRow currRow = menutable.Rows.Find(SelectedRowIndex);


                currRow.BeginEdit();
                currRow["MenuitemId"] = txtid.Text;
                currRow["MenuName"] = txtName.Text;
                currRow["Price"] = txtPhone.Text;
                currRow["CategoryID"] = txtMail.Text;

                DBGrid.Columns["MenuItemID"].HeaderText = "메뉴 ID";
                DBGrid.Columns["MenuName"].HeaderText = "상품 이름";
                DBGrid.Columns["Price"].HeaderText = "가격";
                DBGrid.Columns["CategoryName"].HeaderText = "카테고리";
                DBGrid.Columns["Stock"].HeaderText = "재고";

                currRow.EndEdit();

                DataSet UpdatedSet = DS.GetChanges(DataRowState.Modified);
                if (UpdatedSet.HasErrors)
                {
                    MessageBox.Show("변경된 데이터에 문제가 있습니다.");
                }
                else
                {
                    DBAdapter.Update(UpdatedSet, "MenuItem");
                    DS.AcceptChanges();
                }

                DBGrid.DataSource = DS.Tables["MenuItem"].DefaultView;

            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
            catch (Exception DE)
            {
                MessageBox.Show(DE.Message);
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // 삭제할 데이터의 Primary Key 설정
                menutable = DS.Tables["MenuItem"];
                DataColumn[] PrimaryKey = new DataColumn[1];
                PrimaryKey[0] = menutable.Columns["MenuItemID"];
                menutable.PrimaryKey = PrimaryKey;

                // 선택된 행 찾기
                DataRow currRow = menutable.Rows.Find(SelectedRowIndex);
                if (currRow == null)
                {
                    MessageBox.Show("삭제할 항목이 존재하지 않습니다.");
                    return;
                }

                // 행 삭제
                currRow.Delete();

                // 데이터베이스 업데이트
                DBAdapter.Update(DS, "MenuItem");

                // DataSet 동기화
                DS.AcceptChanges();

                // DataGridView 업데이트
                DBGrid.DataSource = menutable.DefaultView;

                // 열 헤더 재설정 (필요한 경우)
                DBGrid.Columns["MenuItemID"].HeaderText = "메뉴 ID";
                DBGrid.Columns["MenuName"].HeaderText = "상품 이름";
                DBGrid.Columns["Price"].HeaderText = "가격";
                DBGrid.Columns["CategoryName"].HeaderText = "카테고리";
                DBGrid.Columns["Stock"].HeaderText = "재고";

                MessageBox.Show("삭제가 성공적으로 완료되었습니다.");
            }
            catch (DataException DE)
            {
                MessageBox.Show($"데이터 오류: {DE.Message}");
            }
            catch (Exception DE)
            {
                MessageBox.Show($"오류 발생: {DE.Message}");
            }
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("검색어를 입력하세요.");
                return;
            }

            Form2 frm2 = new Form2
            {
                Owner = this, // Form1을 Owner로 설정
                TxtS = txtSearch.Text.Trim() // TxtS 값 전달
            };

            frm2.ShowDialog();
            frm2.Dispose();
        }


        public String TxtS
        {
            get { return txtSearch.Text.Trim(); }
            set { txtSearch.Text = value; }
        }

        private void 주문관리ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 orderForm = new Form3();
            orderForm.Show();
        }

        private void 매출조회ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
        }

        private void 회원관리ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // TextBox에 입력된 값 가져오기
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("추가할 재고 수량을 입력하세요.");
                    return;
                }

                // 숫자인지 확인
                if (!int.TryParse(textBox1.Text, out int stockToAdd))
                {
                    MessageBox.Show("유효한 숫자를 입력하세요.");
                    return;
                }

                if (stockToAdd < 0)
                {
                    MessageBox.Show("재고 수량은 0보다 커야 합니다.");
                    return;
                }

                // 선택된 MenuItemID 가져오기
                if (string.IsNullOrWhiteSpace(txtid.Text))
                {
                    MessageBox.Show("재고를 추가할 메뉴를 선택하세요.");
                    return;
                }

                int menuItemId = int.Parse(txtid.Text);

                string connectionString = DBConn.GetConnectionString();

                // 데이터베이스 업데이트
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // 현재 Stock 값 가져오기
                    string selectQuery = "SELECT Stock FROM MenuItem WHERE MenuItemID = :MenuItemID";
                    using (OracleCommand selectCmd = new OracleCommand(selectQuery, conn))
                    {
                        selectCmd.Parameters.Add("MenuItemID", menuItemId);
                        object result = selectCmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("선택한 메뉴가 존재하지 않습니다.");
                            return;
                        }

                        int currentStock = Convert.ToInt32(result);

                        // Stock 값 업데이트
                        string updateQuery = "UPDATE MenuItem SET Stock = :NewStock WHERE MenuItemID = :MenuItemID";
                        using (OracleCommand updateCmd = new OracleCommand(updateQuery, conn))
                        {
                            int newStock = currentStock + stockToAdd;
                            updateCmd.Parameters.Add("NewStock", newStock);
                            updateCmd.Parameters.Add("MenuItemID", menuItemId);

                            int rowsAffected = updateCmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show($"재고가 성공적으로 업데이트되었습니다. 현재 재고: {newStock}");
                                // DataGridView 갱신
                                DAOpenBtn_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("재고 업데이트에 실패했습니다.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // TextBox에 입력된 값 가져오기
                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("삭제할 재고 수량을 입력하세요.");
                    return;
                }

                // 숫자인지 확인
                if (!int.TryParse(textBox2.Text, out int stockToRemove))
                {
                    MessageBox.Show("유효한 숫자를 입력하세요.");
                    return;
                }

                if (stockToRemove <= 0)
                {
                    MessageBox.Show("삭제할 재고 수량은 0보다 커야 합니다.");
                    return;
                }

                // 선택된 MenuItemID 가져오기
                if (string.IsNullOrWhiteSpace(txtid.Text))
                {
                    MessageBox.Show("재고를 삭제할 메뉴를 선택하세요.");
                    return;
                }

                int menuItemId = int.Parse(txtid.Text);

                string connectionString = DBConn.GetConnectionString();

                // 데이터베이스 업데이트
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // 현재 Stock 값 가져오기
                    string selectQuery = "SELECT Stock FROM MenuItem WHERE MenuItemID = :MenuItemID";
                    using (OracleCommand selectCmd = new OracleCommand(selectQuery, conn))
                    {
                        selectCmd.Parameters.Add("MenuItemID", menuItemId);
                        object result = selectCmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("선택한 메뉴가 존재하지 않습니다.");
                            return;
                        }

                        int currentStock = Convert.ToInt32(result);

                        // 재고 감소 계산
                        if (currentStock < stockToRemove)
                        {
                            MessageBox.Show($"재고가 부족합니다. 현재 재고: {currentStock}");
                            return;
                        }

                        // Stock 값 업데이트
                        string updateQuery = "UPDATE MenuItem SET Stock = :NewStock WHERE MenuItemID = :MenuItemID";
                        using (OracleCommand updateCmd = new OracleCommand(updateQuery, conn))
                        {
                            int newStock = currentStock - stockToRemove;
                            updateCmd.Parameters.Add("NewStock", newStock);
                            updateCmd.Parameters.Add("MenuItemID", menuItemId);

                            int rowsAffected = updateCmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show($"재고가 성공적으로 감소되었습니다. 현재 재고: {newStock}");
                                // DataGridView 갱신
                                DAOpenBtn_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("재고 감소에 실패했습니다.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }
    }
}
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace BOX.App
{
    public partial class ManagerForm : Form
    {
        private bool isOldestFirst = false; // false: 최신순(DESC), true: 오래된순(ASC)
        // DB 연결 및 선택된 로그 ID 관리용 객체
        DBClass dbc = new DBClass();

        // 실시간 CCTV 화면 갱신용 타이머 및 현재 관제 상태 변수
        private Timer liveTimer = new Timer();
        private bool isLiveMode = false;
        private string currentLocker = "101호";
        private string currentBranch = "전체 지점";
        private string currentStatus = "NORMAL";
        private string currentDesc = "";

        // ==========================================================
        // 생성자: 폼 초기화 및 모든 컨트롤 이벤트 연결
        // ==========================================================
        public ManagerForm()
        {
            InitializeComponent();

            // 1) 날짜 조회 / 초기화 버튼 이벤트 연결
            btnDateFilter.Click += (s, e) =>
            {
                string bName = cmbBranch.SelectedItem?.ToString() ?? "전체";
                string lType = cmbLogType.SelectedItem?.ToString() ?? "전체";
                LoadLogs(lType, bName);
            };

            btnDateReset.Click += (s, e) =>
            {
                if (cmbYear.Items.Count > 0) cmbYear.SelectedIndex = 0;
                if (cmbMonth.Items.Count > 0) cmbMonth.SelectedIndex = 0;
                if (cmbDay.Items.Count > 0) cmbDay.SelectedIndex = 0;
                if (cmbHour.Items.Count > 0) cmbHour.SelectedIndex = 0;

                string bName = cmbBranch.SelectedItem?.ToString() ?? "전체";
                string lType = cmbLogType.SelectedItem?.ToString() ?? "전체";
                LoadLogs(lType, bName);
            };

            // 2) 빠른 분류 버튼 이벤트 연결
            btnFilterAll.Click += (s, e) => ApplyQuickFilter("전체");
            btnFilterStore.Click += (s, e) => ApplyQuickFilter("보관");
            btnFilterRetrieve.Click += (s, e) => ApplyQuickFilter("수령");
            btnFilterError.Click += (s, e) => ApplyQuickFilter("오류");
            btnFilterLogin.Click += (s, e) => ApplyQuickFilter("로그인");

            // 3) 통계 보기 버튼 이벤트 연결
            btnStats.Click -= btnStats_Click;
            btnStats.Click += btnStats_Click;

            // 4) 창을 X 버튼으로 닫을 때 숨겨진 다른 폼까지 완전히 종료
            this.FormClosed += (s, e) => Application.Exit();

            // 5) ListView 한 줄 전체 선택 활성화 및 행 클릭 이벤트 연결
            lvSystemLogs.FullRowSelect = true;
            lvSystemLogs.SelectedIndexChanged -= lvSystemLogs_SelectedIndexChanged;
            lvSystemLogs.SelectedIndexChanged += lvSystemLogs_SelectedIndexChanged;

            // 6) CCTV 시간 선택기 클릭 시 실시간 타이머 정지
            dtpCctvTime.Enter += (s, e) => { liveTimer.Stop(); isLiveMode = false; };
            dtpCctvTime.MouseDown += (s, e) => { liveTimer.Stop(); isLiveMode = false; };

            // 7) [시점 이동] 버튼 이벤트 연결
            btnTimeMove.Click -= btnTimeMove_Click;
            btnTimeMove.Click += btnTimeMove_Click;

            // 8) DB 연결 초기화
            dbc.DB_ObjCreate();
            dbc.DB_Open();

            // 9) CCTV 시간 선택기(DateTimePicker) 포맷 설정
            dtpCctvTime.Format = DateTimePickerFormat.Custom;
            dtpCctvTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpCctvTime.ShowUpDown = true;
            dtpCctvTime.ValueChanged += dtpCctvTime_ValueChanged;

            // 10) 실시간 CCTV 갱신 타이머 설정 (1초 간격)
            liveTimer.Interval = 1000;
            liveTimer.Tick += LiveTimer_Tick;
        }

        // ==========================================================
        // 폼 로드 시 초기 데이터 세팅
        // ==========================================================
        private void ManagerForm_Load(object sender, EventArgs e)
        {

            LoadBranches();
            InitDateFilters();

            // 기록 구분 콤보박스 한글로 통일
            cmbLogType.Items.Clear();
            cmbLogType.Items.AddRange(new object[] { "전체", "보관", "수령", "오류", "로그인" });
            cmbLogType.SelectedIndex = 0;

            LoadLogs("전체", "전체");
            StartLiveMode();
        }


        // ==========================================================
        // 날짜 필터(년/월/일/시간) 콤보박스 초기값 채우기
        // ==========================================================
        private void InitDateFilters()
        {
            cmbYear.Items.Clear();
            cmbYear.Items.Add("전체");
            for (int y = 2024; y <= DateTime.Now.Year; y++)
                cmbYear.Items.Add(y.ToString());
            cmbYear.SelectedIndex = 0;

            cmbMonth.Items.Clear();
            cmbMonth.Items.Add("전체");
            for (int m = 1; m <= 12; m++)
                cmbMonth.Items.Add(m.ToString("D2"));
            cmbMonth.SelectedIndex = 0;

            cmbDay.Items.Clear();
            cmbDay.Items.Add("전체");
            for (int d = 1; d <= 31; d++)
                cmbDay.Items.Add(d.ToString("D2"));
            cmbDay.SelectedIndex = 0;

            cmbHour.Items.Clear();
            cmbHour.Items.Add("전체");
            for (int h = 0; h <= 23; h++)
                cmbHour.Items.Add(h.ToString("D2"));
            cmbHour.SelectedIndex = 0;
        }

        // ==========================================================
        // DB에서 지점(Branches) 목록 가져와 콤보박스에 채우기
        // ==========================================================
        private void LoadBranches()
        {
            cmbBranch.Items.Clear();
            cmbBranch.Items.Add("전체");

            try
            {
                DataTable dt = DBHelper.ExecuteQuery("SELECT branch_name FROM Branches ORDER BY branch_id");
                foreach (DataRow row in dt.Rows)
                {
                    cmbBranch.Items.Add(row["branch_name"].ToString());
                }
            }
            catch
            {
                cmbBranch.Items.Add("부천대 본관점");
                cmbBranch.Items.Add("한길체육관점");
            }

            if (cmbBranch.Items.Count > 0)
                cmbBranch.SelectedIndex = 0;
        }

        // ==========================================================
        // 1. ListView 시스템 로그 조회 (유형 + 지점 + 년/월/일/시간 동적 필터)
        // ==========================================================
        private void LoadLogs(string logType, string branchName)
        {

            lvSystemLogs.Items.Clear();

            string sql = @"
                SELECT s.log_id,
                       TO_CHAR(s.created_at, 'YYYY-MM-DD HH24:MI:SS') AS created_str,
                       NVL(s.user_id, '-') AS user_str,
                       NVL(TO_CHAR(s.locker_id), '-') AS locker_str,
                       CASE WHEN UPPER(TRIM(s.type)) IN ('RETRIEVE', 'RETRIEVED', 'PICKUP', '수령') THEN '수령'
                            WHEN UPPER(TRIM(s.type)) IN ('STORE', 'STORED', 'RESERVE', 'RESERVED', 'DEPOSIT', '보관') THEN '보관'
                            WHEN UPPER(TRIM(s.type)) IN ('LOGIN', '로그인') THEN '로그인'
                            WHEN UPPER(TRIM(s.type)) IN ('LOGOUT', '로그아웃') THEN '로그아웃'
                            WHEN UPPER(TRIM(s.type)) IN ('ERROR', 'ERR', 'BROKEN', '오류') THEN '오류'
                            WHEN UPPER(TRIM(s.type)) IN ('RESOLVED', '조치완료') THEN '조치완료'
                            ELSE s.type END AS type_kr,
                       s.description,
                       NVL(b.branch_name, '시스템') AS branch_name
                FROM SystemLogs s
                LEFT JOIN Lockers l ON s.locker_id = l.locker_id
                LEFT JOIN Branches b ON l.branch_id = b.branch_id
                WHERE 1=1";

            // [필터 1] 기록 유형 (영어/한글 모두 호환)
            if (logType == "수령")
                sql += " AND UPPER(TRIM(s.type)) IN ('RETRIEVE', 'RETRIEVED', 'PICKUP', '수령')";
            else if (logType == "보관")
                sql += " AND UPPER(TRIM(s.type)) IN ('STORE', 'STORED', 'RESERVE', 'RESERVED', 'DEPOSIT', '보관')";
            else if (logType == "오류")
                sql += " AND UPPER(TRIM(s.type)) IN ('ERROR', 'ERR', 'BROKEN', '오류')";
            else if (logType == "로그인")
                sql += " AND UPPER(TRIM(s.type)) IN ('LOGIN', '로그인')";
            else if (logType != "전체" && !string.IsNullOrEmpty(logType))
                sql += $" AND s.type = '{logType.Replace("'", "''")}'";

            // [필터 1] 기록 유형 (영어/한글 모두 호환)
            if (logType == "RETRIEVE" || logType == "수령")
                sql += " AND s.type IN ('RETRIEVE', 'RETRIEVED', '수령')";
            else if (logType == "STORE" || logType == "보관")
                sql += " AND s.type IN ('STORE', 'STORED', '보관')";
            else if (logType == "ERROR" || logType == "오류")
                sql += " AND s.type IN ('ERROR', '오류')";
            else if (logType == "LOGIN" || logType == "로그인")
                sql += " AND s.type IN ('LOGIN', '로그인')";
            else if (logType != "전체" && !string.IsNullOrEmpty(logType))
                sql += $" AND s.type = '{logType.Replace("'", "''")}'";

            // [필터 2] 지점명
            if (branchName != "전체" && !string.IsNullOrEmpty(branchName))
                sql += $" AND NVL(b.branch_name, '시스템') = '{branchName.Replace("'", "''")}'";

            // [필터 3] 년도 / 월 / 일 / 시간
            string selYear = cmbYear.SelectedItem?.ToString() ?? "전체";
            string selMonth = cmbMonth.SelectedItem?.ToString() ?? "전체";
            string selDay = cmbDay.SelectedItem?.ToString() ?? "전체";
            string selHour = cmbHour.SelectedItem?.ToString() ?? "전체";

            if (selYear != "전체")
                sql += $" AND TO_CHAR(s.created_at, 'YYYY') = '{selYear}'";

            if (selMonth != "전체")
                sql += $" AND TO_CHAR(s.created_at, 'MM') = '{selMonth}'";

            if (selDay != "전체")
                sql += $" AND TO_CHAR(s.created_at, 'DD') = '{selDay}'";

            if (selHour != "전체")
                sql += $" AND TO_CHAR(s.created_at, 'HH24') = '{selHour}'";

            string orderDir = isOldestFirst ? "ASC" : "DESC";
            sql += $" ORDER BY s.created_at {orderDir}, s.log_id {orderDir}";
            DataTable dt = DBHelper.ExecuteQuery(sql);

            foreach (DataRow row in dt.Rows)
            {
                ListViewItem item = new ListViewItem(row["log_id"].ToString());
                item.SubItems.Add(row["created_str"].ToString());
                item.SubItems.Add(row["user_str"].ToString());

                string l_str = row["locker_str"].ToString();
                if (l_str == "-")
                    item.SubItems.Add("-");
                else
                    item.SubItems.Add($"[{row["branch_name"]}] {l_str}호");

                string typeStr = row["type_kr"].ToString();
                item.SubItems.Add(typeStr);
                item.SubItems.Add(row["description"].ToString());

                if (typeStr == "오류" || typeStr == "ERROR")
                {
                    item.ForeColor = Color.Red;
                }

                lvSystemLogs.Items.Add(item);
            }
        }

        // ==========================================================
        // 2. ListView 행 클릭 시 -> 해당 시점의 과거 녹화(REPLAY) CCTV 표시
        // ==========================================================
        private void lvSystemLogs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSystemLogs.SelectedItems.Count == 0) return;

            liveTimer.Stop();
            isLiveMode = false;

            ListViewItem item = lvSystemLogs.SelectedItems[0];
            dbc.SelectedLogId = Convert.ToInt32(item.SubItems[0].Text);

            string timeStr = item.SubItems[1].Text;
            string fullLockerStr = item.SubItems[3].Text;
            currentStatus = item.SubItems[4].Text;
            currentDesc = item.SubItems[5].Text;

            if (fullLockerStr.Contains("]"))
            {
                int endIdx = fullLockerStr.IndexOf("]");
                currentBranch = fullLockerStr.Substring(1, endIdx - 1);
                currentLocker = fullLockerStr.Substring(endIdx + 1).Trim();
            }
            else
            {
                currentBranch = "시스템";
                currentLocker = "-";
            }

            if (DateTime.TryParse(timeStr, out DateTime parsedTime))
            {
                dtpCctvTime.Value = parsedTime;
            }

            UpdateCctvLabels();
            DrawCctvScreen(currentLocker, currentStatus, dtpCctvTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), false, currentDesc);
        }

        // ==========================================================
        // 3. [시점 이동] 버튼 클릭 시 -> 선택한 시간 ±30분 이내 가장 가까운 로그 조회
        // ==========================================================
        private void btnTimeMove_Click(object sender, EventArgs e)
        {
            liveTimer.Stop();
            isLiveMode = false;

            string selectedTime = dtpCctvTime.Value.ToString("yyyy-MM-dd HH:mm:ss");

            try
            {
                string sql = $@"
                    SELECT * FROM (
                        SELECT NVL(TO_CHAR(s.locker_id), '-') AS locker_str,
                               s.type,
                               s.description,
                               NVL(b.branch_name, '시스템') AS branch_name
                        FROM SystemLogs s
                        LEFT JOIN Lockers l ON s.locker_id = l.locker_id
                        LEFT JOIN Branches b ON l.branch_id = b.branch_id
                        WHERE ABS(s.created_at - TO_DATE('{selectedTime}', 'YYYY-MM-DD HH24:MI:SS')) <= (30 / 1440)
                        ORDER BY ABS(s.created_at - TO_DATE('{selectedTime}', 'YYYY-MM-DD HH24:MI:SS')) ASC
                    ) WHERE ROWNUM = 1";

                DataTable dt = DBHelper.ExecuteQuery(sql);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string l_str = row["locker_str"].ToString();
                    currentLocker = (l_str == "-") ? "-" : $"{l_str}호";
                    currentBranch = row["branch_name"].ToString();
                    currentStatus = row["type"].ToString();
                    currentDesc = row["description"].ToString();
                }
                else
                {
                    currentBranch = cmbBranch.SelectedItem?.ToString() ?? "전체 지점";
                    currentLocker = "-";
                    currentStatus = "정상";
                    currentDesc = "해당 시점 특이사항 없음";
                }
            }
            catch
            {
                currentStatus = "정상";
                currentDesc = "해당 시점 녹화 재생";
            }

            UpdateCctvLabels();
            DrawCctvScreen(currentLocker, currentStatus, selectedTime, false, currentDesc);
        }

        // CCTV 하단 감시 구역 및 센서 상태 라벨 갱신
        private void UpdateCctvLabels()
        {
            lblCctvLocation.Text = $"감시 구역: {currentBranch} 무인택배 부스";

            if (currentStatus == "오류" || currentStatus == "ERROR")
            {
                lblCctvStatus.Text = $"센서 상태: ⚠ {currentDesc} (오류)";
                lblCctvStatus.ForeColor = Color.Red;
            }
            else
            {
                lblCctvStatus.Text = $"센서 상태: ✔ {currentDesc} ({currentStatus})";
                lblCctvStatus.ForeColor = Color.SeaGreen;
            }
        }

        private void dtpCctvTime_ValueChanged(object sender, EventArgs e)
        {
            if (!isLiveMode)
            {
                string selectedTime = dtpCctvTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                DrawCctvScreen(currentLocker, currentStatus, selectedTime, false, currentDesc);
            }
        }

        private void btnLiveNow_Click(object sender, EventArgs e)
        {
            StartLiveMode();
        }

        private void StartLiveMode()
        {
            isLiveMode = true;
            currentStatus = "LIVE";
            currentDesc = "";
            dtpCctvTime.Value = DateTime.Now;

            string selectedBranch = cmbBranch.SelectedItem?.ToString() ?? "전체 지점";
            lblCctvLocation.Text = $"감시 구역: {selectedBranch} 실시간 모니터링 (LIVE)";
            lblCctvStatus.Text = "센서 상태: ✔ 현재 모든 보관함 센서 정상 작동 중";
            lblCctvStatus.ForeColor = Color.RoyalBlue;

            DrawCctvScreen("-", "LIVE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), true, "");
            liveTimer.Start();
        }

        private void LiveTimer_Tick(object sender, EventArgs e)
        {
            if (isLiveMode)
            {
                dtpCctvTime.Value = DateTime.Now;
                DrawCctvScreen("-", "LIVE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), true, "");
            }
        }

        // ==========================================================
        // GDI+를 이용한 가상 CCTV 화면 렌더링
        // ==========================================================
        private void DrawCctvScreen(string lockerNo, string logType, string timeStr, bool isLive, string desc = "")
        {
            bool isError = (logType == "오류" || logType == "ERROR");

            Bitmap bmp = new Bitmap(380, 220);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(28, 33, 43));

                if (isError)
                {
                    using (Pen errPen = new Pen(Color.Red, 4))
                    {
                        g.DrawRectangle(errPen, 2, 2, 376, 216);
                    }
                }

                int startX = 45, startY = 55;
                string[] lockers = { "101호", "102호", "103호", "104호", "105호" };

                using (Font lockerFont = new Font("맑은 고딕", 9, FontStyle.Bold))
                using (Font warnFont = new Font("맑은 고딕", 8, FontStyle.Bold))
                using (Font camFont = new Font("Consolas", 10, FontStyle.Bold))
                using (Font timeFont = new Font("Consolas", 9, FontStyle.Bold))
                using (Font footerFont = new Font("맑은 고딕", 9, FontStyle.Bold))
                {
                    for (int i = 0; i < lockers.Length; i++)
                    {
                        Rectangle rect = new Rectangle(startX + (i * 58), startY, 52, 110);
                        bool isTarget = (lockers[i] == lockerNo);

                        Brush boxBrush = Brushes.DimGray;
                        if (isTarget)
                        {
                            boxBrush = isError ? Brushes.Crimson : Brushes.SteelBlue;
                        }

                        g.FillRectangle(boxBrush, rect);
                        g.DrawRectangle(Pens.Silver, rect);
                        g.DrawString(lockers[i], lockerFont, Brushes.White, rect.X + 6, rect.Y + 40);

                        if (isTarget && isError)
                        {
                            g.DrawString("⚠오류", warnFont, Brushes.Yellow, rect.X + 5, rect.Y + 65);
                        }
                    }

                    Brush recBrush = isLive ? Brushes.LimeGreen : Brushes.Red;
                    string modeText = isLive ? "LIVE" : "REPLAY";
                    string camText = (lockerNo == "-") ? "CAM-ALL" : $"CAM-{lockerNo.Replace("호", "")}";

                    g.FillEllipse(recBrush, 12, 12, 12, 12);
                    g.DrawString($"{camText} ({modeText})", camFont, Brushes.White, 30, 10);
                    g.DrawString(timeStr, timeFont, Brushes.Yellow, 225, 11);

                    string footerText = isLive
                        ? "[실시간 관제 중] 이상 없음"
                        : (isError
                            ? $"[오류 감지] ⚠ {(string.IsNullOrEmpty(desc) ? "보관함 문 열림 센서 오류" : desc)}"
                            : (lockerNo == "-" ? $"[과거 기록] {desc}" : $"[과거 기록] {lockerNo} 작업 시점 재생 중"));

                    Brush footerBrush = isError ? Brushes.Yellow : Brushes.LightGreen;
                    g.DrawString(footerText, footerFont, footerBrush, 15, 185);
                }
            }

            Image oldImg = picCCTV.Image;
            picCCTV.Image = bmp;
            oldImg?.Dispose();
        }

        private void btnFilterSearch_Click(object sender, EventArgs e)
        {
            string bName = cmbBranch.SelectedItem?.ToString() ?? "전체";
            string lType = cmbLogType.SelectedItem?.ToString() ?? "전체";
            LoadLogs(lType, bName);
            StartLiveMode();
        }

        // ==========================================================
        // 선택된 로그 기록 삭제
        // ==========================================================
        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {

            if (lvSystemLogs.SelectedItems.Count == 0)
            {
                MessageBox.Show("삭제할 기록을 먼저 선택해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dbc.SelectedLogId = Convert.ToInt32(lvSystemLogs.SelectedItems[0].SubItems[0].Text);

            if (MessageBox.Show($"로그 번호 [{dbc.SelectedLogId}] 기록을 삭제하시겠습니까?\n(연결된 보관함도 빈 상태로 복구됩니다.)", "삭제 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 1) 삭제할 로그에 연결된 보관함 번호(locker_id) 확인
                object lockerObj = DBHelper.ExecuteScalar($"SELECT locker_id FROM SystemLogs WHERE log_id = {dbc.SelectedLogId}");

                // 2) 보관함 번호가 있으면 해당 보관함을 빈 상태('EMPTY')로 복구
                if (lockerObj != null && lockerObj != DBNull.Value)
                {
                    int lockerId = Convert.ToInt32(lockerObj);
                    DBHelper.ExecuteNonQuery($"UPDATE Lockers SET status = 'EMPTY' WHERE locker_id = {lockerId}");
                }

                // 3) 로그 기록 삭제
                DBHelper.ExecuteNonQuery($"DELETE FROM SystemLogs WHERE log_id = {dbc.SelectedLogId}");

                MessageBox.Show("기록 삭제 및 보관함 복구가 완료되었습니다.", "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                string bName = cmbBranch.SelectedItem?.ToString() ?? "전체";
                string lType = cmbLogType.SelectedItem?.ToString() ?? "전체";
                LoadLogs(lType, bName);
                StartLiveMode();
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ==========================================================
        // 신규 지점 등록 팝업창
        // ==========================================================
        private void btnAddBranch_Click(object sender, EventArgs e)
        {
            Form popup = new Form()
            {
                Width = 340,
                Height = 230,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "신규 지점 등록",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblName = new Label() { Left = 20, Top = 23, Text = "지점명 *", Width = 65 };
            TextBox txtName = new TextBox() { Left = 90, Top = 20, Width = 210 };

            Label lblAddr = new Label() { Left = 20, Top = 63, Text = "주소", Width = 65 };
            TextBox txtAddr = new TextBox() { Left = 90, Top = 60, Width = 210 };

            Label lblContact = new Label() { Left = 20, Top = 103, Text = "연락처", Width = 65 };
            TextBox txtContact = new TextBox() { Left = 90, Top = 100, Width = 210 };

            Button btnSave = new Button() { Text = "등록", Left = 135, Width = 80, Top = 145 };
            Button btnCancel = new Button() { Text = "취소", Left = 220, Width = 80, Top = 145, DialogResult = DialogResult.Cancel };

            btnSave.Click += (s, ev) =>
            {
                string branchName = txtName.Text.Trim();
                string address = txtAddr.Text.Trim();
                string contact = txtContact.Text.Trim();

                if (string.IsNullOrEmpty(branchName))
                {
                    MessageBox.Show("지점명을 입력해주세요.", "입력 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                try
                {
                    string sql = @"
                        INSERT INTO Branches (branch_id, branch_name, address, contact)
                        VALUES ((SELECT NVL(MAX(branch_id), 0) + 1 FROM Branches), :name, :addr, :contact)";

                    OracleParameter[] parameters = new OracleParameter[]
                    {
                        new OracleParameter("name", branchName),
                        new OracleParameter("addr", address),
                        new OracleParameter("contact", contact)
                    };

                    DBHelper.ExecuteNonQuery(sql, parameters);

                    MessageBox.Show($"[{branchName}] 지점이 등록되었습니다.", "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadBranches();
                    popup.DialogResult = DialogResult.OK;
                    popup.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"지점 등록 중 오류가 발생했습니다.\n{ex.Message}", "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            popup.Controls.AddRange(new Control[] { lblName, txtName, lblAddr, txtAddr, lblContact, txtContact, btnSave, btnCancel });
            popup.AcceptButton = btnSave;
            popup.CancelButton = btnCancel;

            popup.ShowDialog(this);
        }

        // ==========================================================
        // 빠른 분류 버튼 클릭 시 필터 적용 및 콤보박스 동기화
        // ==========================================================
        private void ApplyQuickFilter(string logType)
        {
            string bName = cmbBranch.SelectedItem?.ToString() ?? "전체";
            LoadLogs(logType, bName);

            int idx = cmbLogType.Items.IndexOf(logType);
            if (idx >= 0) cmbLogType.SelectedIndex = idx;
        }

        // ==========================================================
        // 통계 보기 팝업 (요약 카드 + 막대그래프 2종 + 표 + 더블클릭 상세)
        // ==========================================================
        private void btnStats_Click(object sender, EventArgs e)
        {
            Form statsForm = new Form()
            {
                Text = "시스템 종합 이용 및 오류 통계 대시보드",
                Width = 980,
                Height = 740,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.WhiteSmoke
            };

            // ------------------------------------------------------
            // 1. 상단 기간 필터 영역
            // ------------------------------------------------------
            Label lblPeriod = new Label() { Text = "기간:", Left = 20, Top = 19, AutoSize = true, Font = new Font("맑은 고딕", 9, FontStyle.Bold) };
            ComboBox cmbPeriod = new ComboBox()
            {
                Left = 60,
                Top = 15,
                Width = 85,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPeriod.Items.AddRange(new object[] { "전체", "일별", "주별", "월별", "시간별" });
            cmbPeriod.SelectedIndex = 0;

            DateTimePicker dtpStatsDate = new DateTimePicker()
            {
                Left = 152,
                Top = 15,
                Width = 115,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd",
                Value = DateTime.Now,
                Enabled = false
            };

            ComboBox cmbStatsHour = new ComboBox()
            {
                Left = 274,
                Top = 15,
                Width = 75,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Enabled = false
            };
            cmbStatsHour.Items.Add("전체시");
            for (int h = 0; h <= 23; h++)
                cmbStatsHour.Items.Add($"{h:D2}시");
            cmbStatsHour.SelectedIndex = 0;

            Button btnStatsSearch = new Button() { Text = "조회", Left = 358, Top = 14, Width = 65, Height = 25 };
            Button btnStatsReset = new Button() { Text = "초기화", Left = 429, Top = 14, Width = 65, Height = 25 };

            Label lblHint = new Label()
            {
                Text = "※ 아래 표나 로그 행을 더블클릭하면 사용자·일시·상세내용을 크게 볼 수 있습니다.",
                Left = 510,
                Top = 19,
                AutoSize = true,
                ForeColor = Color.DimGray,
                Font = new Font("맑은 고딕", 8.5f)
            };

            cmbPeriod.SelectedIndexChanged += (s, ev) =>
            {
                string mode = cmbPeriod.SelectedItem.ToString();
                dtpStatsDate.Enabled = (mode != "전체");
                cmbStatsHour.Enabled = (mode == "시간별");
            };

            // ------------------------------------------------------
            // 2. KPI 요약 카드 4개
            // ------------------------------------------------------
            Label lblCardTotal = CreateKpiCard(statsForm, 20, 50, 220, "총 시스템 기록", Color.RoyalBlue);
            Label lblCardStoreRetrieve = CreateKpiCard(statsForm, 255, 50, 220, "보관 / 수령", Color.SeaGreen);
            Label lblCardError = CreateKpiCard(statsForm, 490, 50, 220, "오류 건수 (오류율)", Color.Crimson);
            Label lblCardPeak = CreateKpiCard(statsForm, 725, 50, 220, "최다 지점 / 피크 시간", Color.DarkOrange);

            // ------------------------------------------------------
            // 3. 중단 좌측: 구분별 표 + 지점별 표
            // ------------------------------------------------------
            Label lblTypeTitle = new Label() { Left = 20, Top = 132, Text = "■ 기록 구분별 통계 (더블클릭: 해당 구분 필터)", AutoSize = true, Font = new Font("맑은 고딕", 9, FontStyle.Bold) };
            DataGridView dgvType = new DataGridView()
            {
                Left = 20,
                Top = 154,
                Width = 445,
                Height = 135,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Label lblBranchTitle = new Label() { Left = 20, Top = 300, Text = "■ 지점별 로그 및 오류 현황 (더블클릭: 해당 지점 필터)", AutoSize = true, Font = new Font("맑은 고딕", 9, FontStyle.Bold) };
            DataGridView dgvBranch = new DataGridView()
            {
                Left = 20,
                Top = 322,
                Width = 445,
                Height = 140,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            // ------------------------------------------------------
            // 4. 중단 우측: 막대그래프 2종 (구분별 / 시간대별)
            // ------------------------------------------------------
            Label lblChartTypeTitle = new Label() { Left = 485, Top = 132, Text = "■ 기록 구분별 막대그래프", AutoSize = true, Font = new Font("맑은 고딕", 9, FontStyle.Bold) };
            PictureBox picChartType = new PictureBox()
            {
                Left = 485,
                Top = 154,
                Width = 460,
                Height = 135,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            Label lblChartHourTitle = new Label() { Left = 485, Top = 300, Text = "■ 시간대별(00~23시) 이용량 막대그래프", AutoSize = true, Font = new Font("맑은 고딕", 9, FontStyle.Bold) };
            PictureBox picChartHour = new PictureBox()
            {
                Left = 485,
                Top = 322,
                Width = 460,
                Height = 140,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            // ------------------------------------------------------
            // 5. 하단: 상세 로그 목록 (더블클릭 시 상세 팝업)
            // ------------------------------------------------------
            Label lblDetailTitle = new Label() { Left = 20, Top = 474, Text = "■ 상세 로그 목록 (행을 더블클릭하면 사용자·일시 상세 보기)", AutoSize = true, Font = new Font("맑은 고딕", 9, FontStyle.Bold) };
            DataGridView dgvLogs = new DataGridView()
            {
                Left = 20,
                Top = 496,
                Width = 925,
                Height = 155,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Button btnCloseStats = new Button() { Text = "닫기", Left = 865, Top = 662, Width = 80, Height = 28, DialogResult = DialogResult.OK };

            // 현재 조건 SQL WHERE 절 생성 함수
            Func<string> buildWhereClause = () =>
            {
                string mode = cmbPeriod.SelectedItem.ToString();
                string selDate = dtpStatsDate.Value.ToString("yyyy-MM-dd");
                string selMonth = dtpStatsDate.Value.ToString("yyyy-MM");
                string selHourStr = cmbStatsHour.SelectedItem.ToString();

                string whereClause = " WHERE 1=1";
                if (mode == "일별")
                {
                    whereClause += $" AND TO_CHAR(s.created_at, 'YYYY-MM-DD') = '{selDate}'";
                }
                else if (mode == "주별")
                {
                    whereClause += $" AND s.created_at >= TO_DATE('{selDate}', 'YYYY-MM-DD') - 6" +
                                   $" AND s.created_at < TO_DATE('{selDate}', 'YYYY-MM-DD') + 1";
                }
                else if (mode == "월별")
                {
                    whereClause += $" AND TO_CHAR(s.created_at, 'YYYY-MM') = '{selMonth}'";
                }
                else if (mode == "시간별")
                {
                    whereClause += $" AND TO_CHAR(s.created_at, 'YYYY-MM-DD') = '{selDate}'";
                    if (selHourStr != "전체시")
                    {
                        string hh = selHourStr.Replace("시", "");
                        whereClause += $" AND TO_CHAR(s.created_at, 'HH24') = '{hh}'";
                    }
                }
                return whereClause;
            };

            // 하단 상세 로그 목록 로드 함수 (구분/지점 추가 필터 지원)
            Action<string, string> loadDetailLogs = (extraType, extraBranch) =>
            {
                try
                {
                    string whereClause = buildWhereClause();
                    if (!string.IsNullOrEmpty(extraType))
                    {
                        if (extraType == "수령") whereClause += " AND UPPER(TRIM(s.type)) IN ('RETRIEVE', 'RETRIEVED', 'PICKUP', '수령')";
                        else if (extraType == "보관") whereClause += " AND UPPER(TRIM(s.type)) IN ('STORE', 'STORED', 'RESERVE', 'RESERVED', 'DEPOSIT', '보관')";
                        else if (extraType == "오류") whereClause += " AND UPPER(TRIM(s.type)) IN ('ERROR', 'ERR', 'BROKEN', '오류')";
                        else if (extraType == "로그인") whereClause += " AND UPPER(TRIM(s.type)) IN ('LOGIN', '로그인')";
                        else whereClause += $" AND s.type = '{extraType.Replace("'", "''")}'";
                    }
                    if (!string.IsNullOrEmpty(extraBranch))
                    {
                        whereClause += $" AND NVL(b.branch_name, '시스템(공통)') = '{extraBranch.Replace("'", "''")}'";
                    }

                    DataTable dtLogs = DBHelper.ExecuteQuery($@"
                        SELECT s.log_id AS 번호,
                               TO_CHAR(s.created_at, 'YYYY-MM-DD HH24:MI:SS') AS 발생일시,
                               NVL(s.user_id, '-') AS 사용자,
                               NVL(b.branch_name, '시스템(공통)') AS 지점명,
                               NVL(TO_CHAR(s.locker_id) || '호', '-') AS 보관함,
                               CASE WHEN UPPER(TRIM(s.type)) IN ('RETRIEVE', 'RETRIEVED', 'PICKUP', '수령') THEN '수령'
                                    WHEN UPPER(TRIM(s.type)) IN ('STORE', 'STORED', 'RESERVE', 'RESERVED', 'DEPOSIT', '보관') THEN '보관'
                                    WHEN UPPER(TRIM(s.type)) IN ('ERROR', 'ERR', 'BROKEN', '오류') THEN '오류'
                                    WHEN UPPER(TRIM(s.type)) IN ('LOGIN', '로그인') THEN '로그인'
                                    WHEN UPPER(TRIM(s.type)) IN ('LOGOUT', '로그아웃') THEN '로그아웃'
                                    ELSE s.type END AS 구분,
                               s.description AS 상세내용
                        FROM SystemLogs s
                        LEFT JOIN Lockers l ON s.locker_id = l.locker_id
                        LEFT JOIN Branches b ON l.branch_id = b.branch_id
                        {whereClause}
                        ORDER BY s.created_at DESC, s.log_id DESC");

                    dgvLogs.DataSource = dtLogs;
                    string filterTag = !string.IsNullOrEmpty(extraType) ? $" [필터: {extraType}]"
                                     : (!string.IsNullOrEmpty(extraBranch) ? $" [필터: {extraBranch}]" : "");
                    lblDetailTitle.Text = $"■ 상세 로그 목록 ({dtLogs.Rows.Count}건){filterTag} - 행을 더블클릭하면 사용자·일시 상세 보기";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"상세 로그 조회 오류:\n{ex.Message}", "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // 전체 통계 로드 함수
            Action loadStats = () =>
            {
                try
                {
                    string whereClause = buildWhereClause();

                    // 1) KPI 요약 쿼리
                    DataTable dtSummary = DBHelper.ExecuteQuery($@"
                        SELECT COUNT(*) AS total_cnt,
                               NVL(SUM(CASE WHEN UPPER(TRIM(s.type)) IN ('STORE', 'STORED', 'RESERVE', 'RESERVED', 'DEPOSIT', '보관') THEN 1 ELSE 0 END), 0) AS store_cnt,
                               NVL(SUM(CASE WHEN UPPER(TRIM(s.type)) IN ('RETRIEVE', 'RETRIEVED', 'PICKUP', '수령') THEN 1 ELSE 0 END), 0) AS retrieve_cnt,
                               NVL(SUM(CASE WHEN UPPER(TRIM(s.type)) IN ('오류', 'ERROR', 'ERR', 'BROKEN') THEN 1 ELSE 0 END), 0) AS err_cnt
                        FROM SystemLogs s
                        {whereClause}");

                    int totalCnt = 0, storeCnt = 0, retrieveCnt = 0, errCnt = 0;
                    if (dtSummary.Rows.Count > 0)
                    {
                        totalCnt = Convert.ToInt32(dtSummary.Rows[0]["total_cnt"]);
                        storeCnt = Convert.ToInt32(dtSummary.Rows[0]["store_cnt"]);
                        retrieveCnt = Convert.ToInt32(dtSummary.Rows[0]["retrieve_cnt"]);
                        errCnt = Convert.ToInt32(dtSummary.Rows[0]["err_cnt"]);
                    }
                    double errRate = totalCnt > 0 ? (errCnt * 100.0 / totalCnt) : 0.0;

                    lblCardTotal.Text = $"{totalCnt}건";
                    lblCardStoreRetrieve.Text = $"보관 {storeCnt} / 수령 {retrieveCnt}";
                    lblCardError.Text = $"{errCnt}건 ({errRate:F1}%)";

                    // 2) 기록 유형별 집계
                    DataTable dtType = DBHelper.ExecuteQuery($@"
                        SELECT CASE WHEN UPPER(TRIM(s.type)) IN ('RETRIEVE', 'RETRIEVED', 'PICKUP', '수령') THEN '수령'
                                    WHEN UPPER(TRIM(s.type)) IN ('STORE', 'STORED', 'RESERVE', 'RESERVED', 'DEPOSIT', '보관') THEN '보관'
                                    WHEN UPPER(TRIM(s.type)) IN ('ERROR', 'ERR', 'BROKEN', '오류') THEN '오류'
                                    WHEN UPPER(TRIM(s.type)) IN ('LOGIN', '로그인') THEN '로그인'
                                    WHEN UPPER(TRIM(s.type)) IN ('LOGOUT', '로그아웃') THEN '로그아웃'
                                    ELSE s.type END AS 구분,
                               COUNT(*) AS 건수
                        FROM SystemLogs s
                        {whereClause}
                        GROUP BY CASE WHEN UPPER(TRIM(s.type)) IN ('RETRIEVE', 'RETRIEVED', 'PICKUP', '수령') THEN '수령'
                                      WHEN UPPER(TRIM(s.type)) IN ('STORE', 'STORED', 'RESERVE', 'RESERVED', 'DEPOSIT', '보관') THEN '보관'
                                      WHEN UPPER(TRIM(s.type)) IN ('ERROR', 'ERR', 'BROKEN', '오류') THEN '오류'
                                      WHEN UPPER(TRIM(s.type)) IN ('LOGIN', '로그인') THEN '로그인'
                                      WHEN UPPER(TRIM(s.type)) IN ('LOGOUT', '로그아웃') THEN '로그아웃'
                                      ELSE s.type END
                        ORDER BY 건수 DESC");
                    dgvType.DataSource = dtType;
                    DrawTypeBarChart(picChartType, dtType);

                    // 3) 지점별 집계
                    DataTable dtBranch = DBHelper.ExecuteQuery($@"
                        SELECT NVL(b.branch_name, '시스템(공통)') AS 지점명,
                               COUNT(*) AS 전체기록,
                               NVL(SUM(CASE WHEN UPPER(TRIM(s.type)) IN ('오류', 'ERROR', 'ERR', 'BROKEN') THEN 1 ELSE 0 END), 0) AS 오류건수
                        FROM SystemLogs s
                        LEFT JOIN Lockers l ON s.locker_id = l.locker_id
                        LEFT JOIN Branches b ON l.branch_id = b.branch_id
                        {whereClause}
                        GROUP BY NVL(b.branch_name, '시스템(공통)')
                        ORDER BY 전체기록 DESC");
                    dgvBranch.DataSource = dtBranch;

                    string topBranch = dtBranch.Rows.Count > 0 ? dtBranch.Rows[0]["지점명"].ToString() : "-";

                    // 4) 시간대별(00~23시) 집계
                    DataTable dtHour = DBHelper.ExecuteQuery($@"
                        SELECT TO_CHAR(s.created_at, 'HH24') AS 시간대,
                               COUNT(*) AS 건수
                        FROM SystemLogs s
                        {whereClause}
                        GROUP BY TO_CHAR(s.created_at, 'HH24')
                        ORDER BY 시간대 ASC");

                    int[] hourCounts = new int[24];
                    int peakHour = -1, peakCnt = 0;
                    foreach (DataRow r in dtHour.Rows)
                    {
                        if (int.TryParse(r["시간대"].ToString(), out int h) && h >= 0 && h < 24)
                        {
                            int cnt = Convert.ToInt32(r["건수"]);
                            hourCounts[h] = cnt;
                            if (cnt > peakCnt) { peakCnt = cnt; peakHour = h; }
                        }
                    }
                    DrawHourlyBarChart(picChartHour, hourCounts);
                    lblCardPeak.Text = peakHour >= 0 ? $"{topBranch} / {peakHour:D2}시({peakCnt}건)" : $"{topBranch} / -";

                    // 5) 하단 상세 로그 목록 로드
                    loadDetailLogs(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"통계 조회 중 오류 발생:\n{ex.Message}", "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // [더블클릭 이벤트 1] 구분별 표 더블클릭 -> 하단 로그를 해당 구분으로 필터링
            dgvType.CellDoubleClick += (s, ev) =>
            {
                if (ev.RowIndex < 0) return;
                string selectedType = dgvType.Rows[ev.RowIndex].Cells["구분"].Value?.ToString();
                loadDetailLogs(selectedType, null);
            };

            // [더블클릭 이벤트 2] 지점별 표 더블클릭 -> 하단 로그를 해당 지점으로 필터링
            dgvBranch.CellDoubleClick += (s, ev) =>
            {
                if (ev.RowIndex < 0) return;
                string selectedBranch = dgvBranch.Rows[ev.RowIndex].Cells["지점명"].Value?.ToString();
                loadDetailLogs(null, selectedBranch);
            };

            // [더블클릭 이벤트 3] 하단 로그 행 더블클릭 -> 사용자·일시·보관함 상세 팝업
            dgvLogs.CellDoubleClick += (s, ev) =>
            {
                if (ev.RowIndex < 0) return;
                DataGridViewRow row = dgvLogs.Rows[ev.RowIndex];
                string logId = row.Cells["번호"].Value?.ToString();
                string createdAt = row.Cells["발생일시"].Value?.ToString();
                string userId = row.Cells["사용자"].Value?.ToString();
                string branchName = row.Cells["지점명"].Value?.ToString();
                string lockerNo = row.Cells["보관함"].Value?.ToString();
                string type = row.Cells["구분"].Value?.ToString();
                string desc = row.Cells["상세내용"].Value?.ToString();

                string detailMsg =
                    $"■ 로그 번호: {logId}\n" +
                    $"■ 발생 일시: {createdAt}\n" +
                    $"■ 사용자 ID: {userId}\n" +
                    $"■ 이용 지점: {branchName}\n" +
                    $"■ 보관함 번호: {lockerNo}\n" +
                    $"■ 기록 구분: {type}\n" +
                    $"■ 상세 내용: {desc}";

                MessageBox.Show(detailMsg, $"로그 #{logId} 상세 정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // 버튼 이벤트 연결
            btnStatsSearch.Click += (s, ev) => loadStats();
            btnStatsReset.Click += (s, ev) =>
            {
                cmbPeriod.SelectedIndex = 0;
                dtpStatsDate.Value = DateTime.Now;
                cmbStatsHour.SelectedIndex = 0;
                loadStats();
            };

            loadStats();

            statsForm.Controls.AddRange(new Control[]
            {
                lblPeriod, cmbPeriod, dtpStatsDate, cmbStatsHour, btnStatsSearch, btnStatsReset, lblHint,
                lblTypeTitle, dgvType, lblBranchTitle, dgvBranch,
                lblChartTypeTitle, picChartType, lblChartHourTitle, picChartHour,
                lblDetailTitle, dgvLogs, btnCloseStats
            });
            statsForm.ShowDialog(this);
        }

        // KPI 요약 카드 생성 헬퍼
        private Label CreateKpiCard(Form parent, int left, int top, int width, string title, Color accentColor)
        {
            Panel card = new Panel()
            {
                Left = left,
                Top = top,
                Width = width,
                Height = 68,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label()
            {
                Text = title,
                Left = 10,
                Top = 8,
                Width = width - 20,
                Height = 18,
                ForeColor = Color.DimGray,
                Font = new Font("맑은 고딕", 8.5f, FontStyle.Bold)
            };

            Label lblValue = new Label()
            {
                Text = "-",
                Left = 10,
                Top = 30,
                Width = width - 20,
                Height = 28,
                ForeColor = accentColor,
                Font = new Font("맑은 고딕", 11.5f, FontStyle.Bold)
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            parent.Controls.Add(card);
            return lblValue;
        }

        // 기록 구분별 가로 막대그래프 그리기 (GDI+)
        private void DrawTypeBarChart(PictureBox pic, DataTable dt)
        {
            Bitmap bmp = new Bitmap(pic.Width, pic.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                if (dt == null || dt.Rows.Count == 0)
                {
                    using (Font f = new Font("맑은 고딕", 9))
                        g.DrawString("표시할 데이터가 없습니다.", f, Brushes.Gray, 145, 58);
                }
                else
                {
                    int maxVal = 1;
                    int totalVal = 0;
                    foreach (DataRow r in dt.Rows)
                    {
                        int v = Convert.ToInt32(r["건수"]);
                        if (v > maxVal) maxVal = v;
                        totalVal += v;
                    }

                    int rowCount = Math.Min(dt.Rows.Count, 5);
                    int startY = 12;
                    int barHeight = 18;
                    int gap = 6;
                    int labelW = 65;
                    int maxBarW = pic.Width - labelW - 95;

                    using (Font f = new Font("맑은 고딕", 8.5f, FontStyle.Bold))
                    {
                        for (int i = 0; i < rowCount; i++)
                        {
                            string name = dt.Rows[i]["구분"].ToString();
                            int val = Convert.ToInt32(dt.Rows[i]["건수"]);
                            double pct = totalVal > 0 ? (val * 100.0 / totalVal) : 0;
                            int barW = (int)(maxBarW * (val / (double)maxVal));
                            if (barW < 4 && val > 0) barW = 4;

                            int y = startY + i * (barHeight + gap);

                            Brush barBrush = Brushes.SteelBlue;
                            if (name == "오류") barBrush = Brushes.Crimson;
                            else if (name == "수령") barBrush = Brushes.SeaGreen;
                            else if (name == "보관") barBrush = Brushes.RoyalBlue;
                            else if (name == "로그인") barBrush = Brushes.DarkOrange;

                            g.DrawString(name, f, Brushes.Black, 10, y + 2);
                            g.FillRectangle(barBrush, labelW, y, barW, barHeight);
                            g.DrawString($"{val}건 ({pct:F0}%)", f, Brushes.DimGray, labelW + barW + 6, y + 2);
                        }
                    }
                }
            }

            Image old = pic.Image;
            pic.Image = bmp;
            old?.Dispose();
        }

        // 시간대별(00~23시) 세로 막대그래프 그리기 (GDI+)
        private void DrawHourlyBarChart(PictureBox pic, int[] hourCounts)
        {
            Bitmap bmp = new Bitmap(pic.Width, pic.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                int maxVal = 1;
                for (int h = 0; h < 24; h++)
                    if (hourCounts[h] > maxVal) maxVal = hourCounts[h];

                int leftPad = 18, bottomPad = 24, topPad = 18;
                int chartH = pic.Height - topPad - bottomPad;
                int slotW = (pic.Width - leftPad - 10) / 24;

                using (Pen axisPen = new Pen(Color.LightGray))
                using (Font labelFont = new Font("맑은 고딕", 7f))
                using (Font valFont = new Font("맑은 고딕", 7f, FontStyle.Bold))
                {
                    g.DrawLine(axisPen, leftPad, topPad + chartH, pic.Width - 10, topPad + chartH);

                    for (int h = 0; h < 24; h++)
                    {
                        int val = hourCounts[h];
                        int barH = (int)(chartH * (val / (double)maxVal));
                        int x = leftPad + h * slotW + 2;
                        int y = topPad + chartH - barH;

                        if (val > 0)
                        {
                            Brush b = (val == maxVal) ? Brushes.DarkOrange : Brushes.CornflowerBlue;
                            g.FillRectangle(b, x, y, slotW - 4, barH);
                            g.DrawString(val.ToString(), valFont, Brushes.Black, x, y - 12);
                        }

                        if (h % 3 == 0)
                        {
                            g.DrawString($"{h:D2}", labelFont, Brushes.DimGray, x - 1, topPad + chartH + 4);
                        }
                    }
                }
            }

            Image old = pic.Image;
            pic.Image = bmp;
            old?.Dispose();
        }

    }
}
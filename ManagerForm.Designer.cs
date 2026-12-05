namespace BOX.App
{
    partial class ManagerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnOldest = new System.Windows.Forms.Button();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.btnDateReset = new System.Windows.Forms.Button();
            this.la = new System.Windows.Forms.Label();
            this.btnDateFilter = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.cmbHour = new System.Windows.Forms.ComboBox();
            this.cmbDay = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnResolveError_Click = new System.Windows.Forms.Button();
            this.btnFilterRetrieve = new System.Windows.Forms.Button();
            this.btnFilterLogin = new System.Windows.Forms.Button();
            this.btnFilterStore = new System.Windows.Forms.Button();
            this.btnFilterAll = new System.Windows.Forms.Button();
            this.btnFilterError = new System.Windows.Forms.Button();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnFilterSearch = new System.Windows.Forms.Button();
            this.cmbLogType = new System.Windows.Forms.ComboBox();
            this.lvSystemLogs = new System.Windows.Forms.ListView();
            this.로그번호 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.일시 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.사용자 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.보관함 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.구분 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.처리내용 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.picCCTV = new System.Windows.Forms.PictureBox();
            this.btnTimeMove = new System.Windows.Forms.Button();
            this.btnLiveNow = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDeleteRecord = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtpCctvTime = new System.Windows.Forms.DateTimePicker();
            this.lblCctvStatus = new System.Windows.Forms.Label();
            this.lblCctvLocation = new System.Windows.Forms.Label();
            this.btnAddBranch = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCCTV)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.cmbBranch);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnFilterSearch);
            this.groupBox1.Controls.Add(this.cmbLogType);
            this.groupBox1.Controls.Add(this.lvSystemLogs);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 23);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(457, 601);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "로그 및 시스템 기록";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnOldest);
            this.groupBox4.Controls.Add(this.cmbMonth);
            this.groupBox4.Controls.Add(this.btnDateReset);
            this.groupBox4.Controls.Add(this.la);
            this.groupBox4.Controls.Add(this.btnDateFilter);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.cmbYear);
            this.groupBox4.Controls.Add(this.cmbHour);
            this.groupBox4.Controls.Add(this.cmbDay);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Location = new System.Drawing.Point(20, 28);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(414, 86);
            this.groupBox4.TabIndex = 30;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "날짜 구분";
            // 
            // btnOldest
            // 
            this.btnOldest.Location = new System.Drawing.Point(236, 57);
            this.btnOldest.Name = "btnOldest";
            this.btnOldest.Size = new System.Drawing.Size(81, 23);
            this.btnOldest.TabIndex = 30;
            this.btnOldest.Text = "오래된 순";
            this.btnOldest.UseVisualStyleBackColor = true;
            // 
            // cmbMonth
            // 
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Location = new System.Drawing.Point(156, 19);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(50, 20);
            this.cmbMonth.TabIndex = 20;
            // 
            // btnDateReset
            // 
            this.btnDateReset.Location = new System.Drawing.Point(323, 57);
            this.btnDateReset.Name = "btnDateReset";
            this.btnDateReset.Size = new System.Drawing.Size(81, 23);
            this.btnDateReset.TabIndex = 29;
            this.btnDateReset.Text = "날짜 초기화";
            this.btnDateReset.UseVisualStyleBackColor = true;
            // 
            // la
            // 
            this.la.AutoSize = true;
            this.la.Location = new System.Drawing.Point(102, 22);
            this.la.Name = "la";
            this.la.Size = new System.Drawing.Size(48, 12);
            this.la.TabIndex = 21;
            this.la.Text = "Month :";
            // 
            // btnDateFilter
            // 
            this.btnDateFilter.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnDateFilter.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDateFilter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDateFilter.Location = new System.Drawing.Point(9, 57);
            this.btnDateFilter.Name = "btnDateFilter";
            this.btnDateFilter.Size = new System.Drawing.Size(87, 23);
            this.btnDateFilter.TabIndex = 28;
            this.btnDateFilter.Text = "날짜 조회";
            this.btnDateFilter.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 12);
            this.label4.TabIndex = 22;
            this.label4.Text = "Year :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(306, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 12);
            this.label6.TabIndex = 27;
            this.label6.Text = "Time :";
            // 
            // cmbYear
            // 
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Location = new System.Drawing.Point(46, 19);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(50, 20);
            this.cmbYear.TabIndex = 23;
            // 
            // cmbHour
            // 
            this.cmbHour.FormattingEnabled = true;
            this.cmbHour.Location = new System.Drawing.Point(354, 19);
            this.cmbHour.Name = "cmbHour";
            this.cmbHour.Size = new System.Drawing.Size(50, 20);
            this.cmbHour.TabIndex = 26;
            // 
            // cmbDay
            // 
            this.cmbDay.FormattingEnabled = true;
            this.cmbDay.Location = new System.Drawing.Point(250, 19);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(50, 20);
            this.cmbDay.TabIndex = 24;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(212, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 12);
            this.label5.TabIndex = 25;
            this.label5.Text = "Day :";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnResolveError_Click);
            this.groupBox3.Controls.Add(this.btnFilterRetrieve);
            this.groupBox3.Controls.Add(this.btnFilterLogin);
            this.groupBox3.Controls.Add(this.btnFilterStore);
            this.groupBox3.Controls.Add(this.btnFilterAll);
            this.groupBox3.Controls.Add(this.btnFilterError);
            this.groupBox3.Location = new System.Drawing.Point(20, 495);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(404, 86);
            this.groupBox3.TabIndex = 18;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "빠른 구분 버튼";
            // 
            // btnResolveError_Click
            // 
            this.btnResolveError_Click.BackColor = System.Drawing.Color.Red;
            this.btnResolveError_Click.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnResolveError_Click.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnResolveError_Click.Location = new System.Drawing.Point(305, 46);
            this.btnResolveError_Click.Name = "btnResolveError_Click";
            this.btnResolveError_Click.Size = new System.Drawing.Size(93, 23);
            this.btnResolveError_Click.TabIndex = 19;
            this.btnResolveError_Click.Text = "오류 조치하기";
            this.btnResolveError_Click.UseVisualStyleBackColor = false;
            // 
            // btnFilterRetrieve
            // 
            this.btnFilterRetrieve.Location = new System.Drawing.Point(161, 20);
            this.btnFilterRetrieve.Name = "btnFilterRetrieve";
            this.btnFilterRetrieve.Size = new System.Drawing.Size(75, 20);
            this.btnFilterRetrieve.TabIndex = 14;
            this.btnFilterRetrieve.Text = "수령";
            this.btnFilterRetrieve.UseVisualStyleBackColor = true;
            // 
            // btnFilterLogin
            // 
            this.btnFilterLogin.Location = new System.Drawing.Point(305, 20);
            this.btnFilterLogin.Name = "btnFilterLogin";
            this.btnFilterLogin.Size = new System.Drawing.Size(75, 20);
            this.btnFilterLogin.TabIndex = 16;
            this.btnFilterLogin.Text = "로그인";
            this.btnFilterLogin.UseVisualStyleBackColor = true;
            // 
            // btnFilterStore
            // 
            this.btnFilterStore.Location = new System.Drawing.Point(8, 46);
            this.btnFilterStore.Name = "btnFilterStore";
            this.btnFilterStore.Size = new System.Drawing.Size(75, 20);
            this.btnFilterStore.TabIndex = 17;
            this.btnFilterStore.Text = "보관";
            this.btnFilterStore.UseVisualStyleBackColor = true;
            // 
            // btnFilterAll
            // 
            this.btnFilterAll.Location = new System.Drawing.Point(8, 20);
            this.btnFilterAll.Name = "btnFilterAll";
            this.btnFilterAll.Size = new System.Drawing.Size(75, 20);
            this.btnFilterAll.TabIndex = 13;
            this.btnFilterAll.Text = "전체";
            this.btnFilterAll.UseVisualStyleBackColor = true;
            // 
            // btnFilterError
            // 
            this.btnFilterError.Location = new System.Drawing.Point(161, 46);
            this.btnFilterError.Name = "btnFilterError";
            this.btnFilterError.Size = new System.Drawing.Size(75, 20);
            this.btnFilterError.TabIndex = 15;
            this.btnFilterError.Text = "오류";
            this.btnFilterError.UseVisualStyleBackColor = true;
            // 
            // cmbBranch
            // 
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Items.AddRange(new object[] {
            "전체",
            "수령",
            "STORE",
            "RETRIEVE",
            "ERROR",
            "LOGIN"});
            this.cmbBranch.Location = new System.Drawing.Point(96, 123);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(159, 20);
            this.cmbBranch.TabIndex = 12;
            this.cmbBranch.Text = "지점을 선택해주세요.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "지점 선택";
            // 
            // btnFilterSearch
            // 
            this.btnFilterSearch.Location = new System.Drawing.Point(349, 151);
            this.btnFilterSearch.Name = "btnFilterSearch";
            this.btnFilterSearch.Size = new System.Drawing.Size(75, 23);
            this.btnFilterSearch.TabIndex = 1;
            this.btnFilterSearch.Text = "조회";
            this.btnFilterSearch.UseVisualStyleBackColor = true;
            this.btnFilterSearch.Click += new System.EventHandler(this.btnFilterSearch_Click);
            // 
            // cmbLogType
            // 
            this.cmbLogType.FormattingEnabled = true;
            this.cmbLogType.Items.AddRange(new object[] {
            "전체",
            "수령",
            "STORE",
            "RETRIEVE",
            "ERROR",
            "LOGIN"});
            this.cmbLogType.Location = new System.Drawing.Point(96, 154);
            this.cmbLogType.Name = "cmbLogType";
            this.cmbLogType.Size = new System.Drawing.Size(159, 20);
            this.cmbLogType.TabIndex = 4;
            this.cmbLogType.Text = "전체";
            // 
            // lvSystemLogs
            // 
            this.lvSystemLogs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.로그번호,
            this.일시,
            this.사용자,
            this.보관함,
            this.구분,
            this.처리내용});
            this.lvSystemLogs.FullRowSelect = true;
            this.lvSystemLogs.GridLines = true;
            this.lvSystemLogs.HideSelection = false;
            this.lvSystemLogs.Location = new System.Drawing.Point(20, 200);
            this.lvSystemLogs.Name = "lvSystemLogs";
            this.lvSystemLogs.Size = new System.Drawing.Size(404, 289);
            this.lvSystemLogs.TabIndex = 2;
            this.lvSystemLogs.UseCompatibleStateImageBehavior = false;
            this.lvSystemLogs.View = System.Windows.Forms.View.Details;
            // 
            // 로그번호
            // 
            this.로그번호.Text = "로그번호";
            // 
            // 일시
            // 
            this.일시.Text = "일시";
            this.일시.Width = 98;
            // 
            // 사용자
            // 
            this.사용자.Text = "사용자";
            // 
            // 보관함
            // 
            this.보관함.Text = "보관함";
            // 
            // 구분
            // 
            this.구분.Text = "구분";
            // 
            // 처리내용
            // 
            this.처리내용.Text = "처리내용";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 157);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "기록 구분  ";
            // 
            // picCCTV
            // 
            this.picCCTV.BackColor = System.Drawing.Color.Black;
            this.picCCTV.Location = new System.Drawing.Point(22, 54);
            this.picCCTV.Name = "picCCTV";
            this.picCCTV.Size = new System.Drawing.Size(417, 294);
            this.picCCTV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCCTV.TabIndex = 5;
            this.picCCTV.TabStop = false;
            // 
            // btnTimeMove
            // 
            this.btnTimeMove.Location = new System.Drawing.Point(289, 17);
            this.btnTimeMove.Name = "btnTimeMove";
            this.btnTimeMove.Size = new System.Drawing.Size(75, 28);
            this.btnTimeMove.TabIndex = 6;
            this.btnTimeMove.Text = "시점 이동";
            this.btnTimeMove.UseVisualStyleBackColor = true;
            // 
            // btnLiveNow
            // 
            this.btnLiveNow.Location = new System.Drawing.Point(370, 16);
            this.btnLiveNow.Name = "btnLiveNow";
            this.btnLiveNow.Size = new System.Drawing.Size(75, 28);
            this.btnLiveNow.TabIndex = 7;
            this.btnLiveNow.Text = "현재 시점";
            this.btnLiveNow.UseVisualStyleBackColor = true;
            this.btnLiveNow.Click += new System.EventHandler(this.btnLiveNow_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(383, 479);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "닫기";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDeleteRecord
            // 
            this.btnDeleteRecord.Location = new System.Drawing.Point(282, 479);
            this.btnDeleteRecord.Name = "btnDeleteRecord";
            this.btnDeleteRecord.Size = new System.Drawing.Size(95, 23);
            this.btnDeleteRecord.TabIndex = 9;
            this.btnDeleteRecord.Text = "선택 기록 삭제";
            this.btnDeleteRecord.UseVisualStyleBackColor = true;
            this.btnDeleteRecord.Click += new System.EventHandler(this.btnDeleteRecord_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 12);
            this.label2.TabIndex = 10;
            this.label2.Text = "시점 선택";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtpCctvTime);
            this.groupBox2.Controls.Add(this.lblCctvStatus);
            this.groupBox2.Controls.Add(this.lblCctvLocation);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.btnDeleteRecord);
            this.groupBox2.Controls.Add(this.btnClose);
            this.groupBox2.Controls.Add(this.picCCTV);
            this.groupBox2.Controls.Add(this.btnLiveNow);
            this.groupBox2.Controls.Add(this.btnTimeMove);
            this.groupBox2.Location = new System.Drawing.Point(475, 23);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(461, 518);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "실시간 보관함 CCTV 화면";
            // 
            // dtpCctvTime
            // 
            this.dtpCctvTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpCctvTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCctvTime.Location = new System.Drawing.Point(83, 21);
            this.dtpCctvTime.Name = "dtpCctvTime";
            this.dtpCctvTime.ShowUpDown = true;
            this.dtpCctvTime.Size = new System.Drawing.Size(134, 21);
            this.dtpCctvTime.TabIndex = 13;
            // 
            // lblCctvStatus
            // 
            this.lblCctvStatus.AutoSize = true;
            this.lblCctvStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblCctvStatus.Location = new System.Drawing.Point(20, 398);
            this.lblCctvStatus.Name = "lblCctvStatus";
            this.lblCctvStatus.Size = new System.Drawing.Size(38, 12);
            this.lblCctvStatus.TabIndex = 12;
            this.lblCctvStatus.Text = "label4";
            // 
            // lblCctvLocation
            // 
            this.lblCctvLocation.AutoSize = true;
            this.lblCctvLocation.Location = new System.Drawing.Point(20, 370);
            this.lblCctvLocation.Name = "lblCctvLocation";
            this.lblCctvLocation.Size = new System.Drawing.Size(38, 12);
            this.lblCctvLocation.TabIndex = 11;
            this.lblCctvLocation.Text = "label3";
            // 
            // btnAddBranch
            // 
            this.btnAddBranch.Location = new System.Drawing.Point(477, 598);
            this.btnAddBranch.Name = "btnAddBranch";
            this.btnAddBranch.Size = new System.Drawing.Size(93, 23);
            this.btnAddBranch.TabIndex = 14;
            this.btnAddBranch.Text = "[+ 지점 추가]";
            this.btnAddBranch.UseVisualStyleBackColor = true;
            this.btnAddBranch.Click += new System.EventHandler(this.btnAddBranch_Click);
            // 
            // btnStats
            // 
            this.btnStats.Location = new System.Drawing.Point(477, 567);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(75, 20);
            this.btnStats.TabIndex = 17;
            this.btnStats.Text = "통계 보기";
            this.btnStats.UseVisualStyleBackColor = true;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            // 
            // ManagerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 683);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.btnAddBranch);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "ManagerForm";
            this.Text = "오류 및 시스템 기록(CCTV)";
            this.Load += new System.EventHandler(this.ManagerForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCCTV)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnFilterSearch;
        private System.Windows.Forms.ComboBox cmbLogType;
        private System.Windows.Forms.ListView lvSystemLogs;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox picCCTV;
        private System.Windows.Forms.Button btnTimeMove;
        private System.Windows.Forms.Button btnLiveNow;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDeleteRecord;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblCctvStatus;
        private System.Windows.Forms.Label lblCctvLocation;
        private System.Windows.Forms.ColumnHeader 로그번호;
        private System.Windows.Forms.ColumnHeader 일시;
        private System.Windows.Forms.ColumnHeader 사용자;
        private System.Windows.Forms.ColumnHeader 보관함;
        private System.Windows.Forms.ColumnHeader 구분;
        private System.Windows.Forms.ColumnHeader 처리내용;
        private System.Windows.Forms.DateTimePicker dtpCctvTime;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAddBranch;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnFilterRetrieve;
        private System.Windows.Forms.Button btnFilterLogin;
        private System.Windows.Forms.Button btnFilterStore;
        private System.Windows.Forms.Button btnFilterAll;
        private System.Windows.Forms.Button btnFilterError;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnResolveError_Click;
        private System.Windows.Forms.Label la;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbHour;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbDay;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnDateReset;
        private System.Windows.Forms.Button btnDateFilter;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnOldest;
    }
}
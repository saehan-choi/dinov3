namespace IKS_LM_AI
{
    partial class FormMain
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.label21 = new System.Windows.Forms.Label();
            this.ShowMsg = new System.Windows.Forms.RichTextBox();
            this.LogMsg = new System.Windows.Forms.RichTextBox();
            this.PicBox_TCPServer_Enable = new System.Windows.Forms.PictureBox();
            this.lbl_TCPServer_Enable = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label_Receive_INC = new System.Windows.Forms.Label();
            this.label_LineName = new System.Windows.Forms.Label();
            this.label_Send_INC = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label_Coil_EntryID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label_Coil_ExitID = new System.Windows.Forms.Label();
            this.label_Coil_EntryWidth = new System.Windows.Forms.Label();
            this.label_Coil_ExitWidth = new System.Windows.Forms.Label();
            this.label_Coil_EntryThickn = new System.Windows.Forms.Label();
            this.label_Coil_ExitThickn = new System.Windows.Forms.Label();
            this.label_Coil_WeldingSpeed = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label_Coil_EntryMertialCode = new System.Windows.Forms.Label();
            this.label_Coil_ExitMertialCode = new System.Windows.Forms.Label();
            this.label_Coil_EntrySteelGrade = new System.Windows.Forms.Label();
            this.label_Coil_ExitSteelGrade = new System.Windows.Forms.Label();
            this.label_Image_Path = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label_Image_File = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label_CameraFind = new System.Windows.Forms.Label();
            this.label_CameraGrab = new System.Windows.Forms.Label();
            this.label_bLaser_Welding = new System.Windows.Forms.Label();
            this.label_bScanStrip = new System.Windows.Forms.Label();
            this.label_bFindStripEdge = new System.Windows.Forms.Label();
            this.label_ScanFindEndNum = new System.Windows.Forms.Label();
            this.label_dwStart = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label_ReWeld = new System.Windows.Forms.Label();
            this.label_AnnealingMode = new System.Windows.Forms.Label();
            this.label_LowCameraUSE = new System.Windows.Forms.Label();
            this.label_Coil_WeldingON = new System.Windows.Forms.Label();
            this.label_Weld_Stop = new System.Windows.Forms.Label();
            this.label_CarrPosDS = new System.Windows.Forms.Label();
            this.label_LWM_Connect = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label_Grab_Seq = new System.Windows.Forms.Label();
            this.label_Grab_BufMAX = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label_AI_Status = new System.Windows.Forms.Label();
            this.label_AI_Result_ImgCount = new System.Windows.Forms.Label();
            this.label_AI_Result_Msg = new System.Windows.Forms.Label();
            this.label_AI_Result_Int = new System.Windows.Forms.Label();
            this.button_DL_Test = new System.Windows.Forms.Button();
            this.label_AI_Result_Seq = new System.Windows.Forms.Label();
            this.label_AI_Model_Load = new System.Windows.Forms.Label();
            this.label_Time_Now = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PicBox_TCPServer_Enable)).BeginInit();
            this.SuspendLayout();
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label21.Location = new System.Drawing.Point(743, 734);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(216, 12);
            this.label21.TabIndex = 31;
            this.label21.Text = "Copyright IBA RnD, All right Reserved";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ShowMsg
            // 
            this.ShowMsg.Font = new System.Drawing.Font("굴림체", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ShowMsg.Location = new System.Drawing.Point(12, 314);
            this.ShowMsg.Name = "ShowMsg";
            this.ShowMsg.Size = new System.Drawing.Size(1560, 274);
            this.ShowMsg.TabIndex = 32;
            this.ShowMsg.Text = "";
            // 
            // LogMsg
            // 
            this.LogMsg.Location = new System.Drawing.Point(13, 594);
            this.LogMsg.Name = "LogMsg";
            this.LogMsg.Size = new System.Drawing.Size(1356, 122);
            this.LogMsg.TabIndex = 34;
            this.LogMsg.Text = "";
            // 
            // PicBox_TCPServer_Enable
            // 
            this.PicBox_TCPServer_Enable.BackColor = System.Drawing.Color.Green;
            this.PicBox_TCPServer_Enable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PicBox_TCPServer_Enable.Location = new System.Drawing.Point(13, 732);
            this.PicBox_TCPServer_Enable.Name = "PicBox_TCPServer_Enable";
            this.PicBox_TCPServer_Enable.Size = new System.Drawing.Size(16, 16);
            this.PicBox_TCPServer_Enable.TabIndex = 20;
            this.PicBox_TCPServer_Enable.TabStop = false;
            // 
            // lbl_TCPServer_Enable
            // 
            this.lbl_TCPServer_Enable.AutoSize = true;
            this.lbl_TCPServer_Enable.Location = new System.Drawing.Point(32, 734);
            this.lbl_TCPServer_Enable.Name = "lbl_TCPServer_Enable";
            this.lbl_TCPServer_Enable.Size = new System.Drawing.Size(66, 12);
            this.lbl_TCPServer_Enable.TabIndex = 7;
            this.lbl_TCPServer_Enable.Text = "Connected";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(338, 734);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(34, 12);
            this.label20.TabIndex = 30;
            this.label20.Text = "Send";
            // 
            // label_Receive_INC
            // 
            this.label_Receive_INC.Location = new System.Drawing.Point(182, 730);
            this.label_Receive_INC.Name = "label_Receive_INC";
            this.label_Receive_INC.Size = new System.Drawing.Size(92, 21);
            this.label_Receive_INC.TabIndex = 20;
            this.label_Receive_INC.Text = "0";
            this.label_Receive_INC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_LineName
            // 
            this.label_LineName.AutoSize = true;
            this.label_LineName.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_LineName.Location = new System.Drawing.Point(1374, 660);
            this.label_LineName.Name = "label_LineName";
            this.label_LineName.Size = new System.Drawing.Size(198, 47);
            this.label_LineName.TabIndex = 48;
            this.label_LineName.Text = "Line Name";
            this.label_LineName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Send_INC
            // 
            this.label_Send_INC.Location = new System.Drawing.Point(388, 730);
            this.label_Send_INC.Name = "label_Send_INC";
            this.label_Send_INC.Size = new System.Drawing.Size(92, 21);
            this.label_Send_INC.TabIndex = 20;
            this.label_Send_INC.Text = "0";
            this.label_Send_INC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(123, 734);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 12);
            this.label2.TabIndex = 30;
            this.label2.Text = "Receive";
            // 
            // label_Coil_EntryID
            // 
            this.label_Coil_EntryID.BackColor = System.Drawing.Color.Black;
            this.label_Coil_EntryID.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_EntryID.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_EntryID.Location = new System.Drawing.Point(150, 42);
            this.label_Coil_EntryID.Name = "label_Coil_EntryID";
            this.label_Coil_EntryID.Size = new System.Drawing.Size(162, 36);
            this.label_Coil_EntryID.TabIndex = 30;
            this.label_Coil_EntryID.Text = "EntryID";
            this.label_Coil_EntryID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(177, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 30);
            this.label1.TabIndex = 48;
            this.label1.Text = "Entry Coil";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(355, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 30);
            this.label3.TabIndex = 48;
            this.label3.Text = "Exit Coil";
            // 
            // label_Coil_ExitID
            // 
            this.label_Coil_ExitID.BackColor = System.Drawing.Color.Black;
            this.label_Coil_ExitID.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_ExitID.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_ExitID.Location = new System.Drawing.Point(321, 42);
            this.label_Coil_ExitID.Name = "label_Coil_ExitID";
            this.label_Coil_ExitID.Size = new System.Drawing.Size(162, 36);
            this.label_Coil_ExitID.TabIndex = 30;
            this.label_Coil_ExitID.Text = "EntryID";
            this.label_Coil_ExitID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_EntryWidth
            // 
            this.label_Coil_EntryWidth.BackColor = System.Drawing.Color.Black;
            this.label_Coil_EntryWidth.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_EntryWidth.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_EntryWidth.Location = new System.Drawing.Point(150, 116);
            this.label_Coil_EntryWidth.Name = "label_Coil_EntryWidth";
            this.label_Coil_EntryWidth.Size = new System.Drawing.Size(162, 36);
            this.label_Coil_EntryWidth.TabIndex = 30;
            this.label_Coil_EntryWidth.Text = "EntryWidth";
            this.label_Coil_EntryWidth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_ExitWidth
            // 
            this.label_Coil_ExitWidth.BackColor = System.Drawing.Color.Black;
            this.label_Coil_ExitWidth.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_ExitWidth.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_ExitWidth.Location = new System.Drawing.Point(321, 116);
            this.label_Coil_ExitWidth.Name = "label_Coil_ExitWidth";
            this.label_Coil_ExitWidth.Size = new System.Drawing.Size(162, 36);
            this.label_Coil_ExitWidth.TabIndex = 30;
            this.label_Coil_ExitWidth.Text = "EntryID";
            this.label_Coil_ExitWidth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_EntryThickn
            // 
            this.label_Coil_EntryThickn.BackColor = System.Drawing.Color.Black;
            this.label_Coil_EntryThickn.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_EntryThickn.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_EntryThickn.Location = new System.Drawing.Point(150, 79);
            this.label_Coil_EntryThickn.Name = "label_Coil_EntryThickn";
            this.label_Coil_EntryThickn.Size = new System.Drawing.Size(162, 36);
            this.label_Coil_EntryThickn.TabIndex = 30;
            this.label_Coil_EntryThickn.Text = "EntryThickn";
            this.label_Coil_EntryThickn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_ExitThickn
            // 
            this.label_Coil_ExitThickn.BackColor = System.Drawing.Color.Black;
            this.label_Coil_ExitThickn.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_ExitThickn.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_ExitThickn.Location = new System.Drawing.Point(321, 79);
            this.label_Coil_ExitThickn.Name = "label_Coil_ExitThickn";
            this.label_Coil_ExitThickn.Size = new System.Drawing.Size(162, 36);
            this.label_Coil_ExitThickn.TabIndex = 30;
            this.label_Coil_ExitThickn.Text = "EntryID";
            this.label_Coil_ExitThickn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_WeldingSpeed
            // 
            this.label_Coil_WeldingSpeed.BackColor = System.Drawing.Color.Black;
            this.label_Coil_WeldingSpeed.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_WeldingSpeed.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_WeldingSpeed.Location = new System.Drawing.Point(490, 42);
            this.label_Coil_WeldingSpeed.Name = "label_Coil_WeldingSpeed";
            this.label_Coil_WeldingSpeed.Size = new System.Drawing.Size(159, 36);
            this.label_Coil_WeldingSpeed.TabIndex = 30;
            this.label_Coil_WeldingSpeed.Text = "25.0 mpm";
            this.label_Coil_WeldingSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(490, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(159, 30);
            this.label5.TabIndex = 48;
            this.label5.Text = "WeldingSpeed";
            // 
            // label_Coil_EntryMertialCode
            // 
            this.label_Coil_EntryMertialCode.BackColor = System.Drawing.Color.Black;
            this.label_Coil_EntryMertialCode.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_EntryMertialCode.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_EntryMertialCode.Location = new System.Drawing.Point(150, 153);
            this.label_Coil_EntryMertialCode.Name = "label_Coil_EntryMertialCode";
            this.label_Coil_EntryMertialCode.Size = new System.Drawing.Size(55, 36);
            this.label_Coil_EntryMertialCode.TabIndex = 30;
            this.label_Coil_EntryMertialCode.Text = "14";
            this.label_Coil_EntryMertialCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_ExitMertialCode
            // 
            this.label_Coil_ExitMertialCode.BackColor = System.Drawing.Color.Black;
            this.label_Coil_ExitMertialCode.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_ExitMertialCode.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_ExitMertialCode.Location = new System.Drawing.Point(321, 153);
            this.label_Coil_ExitMertialCode.Name = "label_Coil_ExitMertialCode";
            this.label_Coil_ExitMertialCode.Size = new System.Drawing.Size(55, 36);
            this.label_Coil_ExitMertialCode.TabIndex = 30;
            this.label_Coil_ExitMertialCode.Text = "14";
            this.label_Coil_ExitMertialCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_EntrySteelGrade
            // 
            this.label_Coil_EntrySteelGrade.BackColor = System.Drawing.Color.Black;
            this.label_Coil_EntrySteelGrade.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_EntrySteelGrade.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_EntrySteelGrade.Location = new System.Drawing.Point(204, 153);
            this.label_Coil_EntrySteelGrade.Name = "label_Coil_EntrySteelGrade";
            this.label_Coil_EntrySteelGrade.Size = new System.Drawing.Size(108, 36);
            this.label_Coil_EntrySteelGrade.TabIndex = 30;
            this.label_Coil_EntrySteelGrade.Text = "H780D";
            this.label_Coil_EntrySteelGrade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_ExitSteelGrade
            // 
            this.label_Coil_ExitSteelGrade.BackColor = System.Drawing.Color.Black;
            this.label_Coil_ExitSteelGrade.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_ExitSteelGrade.ForeColor = System.Drawing.Color.Yellow;
            this.label_Coil_ExitSteelGrade.Location = new System.Drawing.Point(375, 153);
            this.label_Coil_ExitSteelGrade.Name = "label_Coil_ExitSteelGrade";
            this.label_Coil_ExitSteelGrade.Size = new System.Drawing.Size(108, 36);
            this.label_Coil_ExitSteelGrade.TabIndex = 30;
            this.label_Coil_ExitSteelGrade.Text = "H780G";
            this.label_Coil_ExitSteelGrade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Image_Path
            // 
            this.label_Image_Path.AutoSize = true;
            this.label_Image_Path.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Image_Path.Location = new System.Drawing.Point(85, 259);
            this.label_Image_Path.Name = "label_Image_Path";
            this.label_Image_Path.Size = new System.Drawing.Size(731, 25);
            this.label_Image_Path.TabIndex = 48;
            this.label_Image_Path.Text = "D:\\LOG_IKS_MV_LWM\\Welding\\2024\\11\\28\\20241128144847_C067205_C067244";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(13, 259);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 25);
            this.label4.TabIndex = 48;
            this.label4.Text = "Path";
            // 
            // label_Image_File
            // 
            this.label_Image_File.AutoSize = true;
            this.label_Image_File.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Image_File.Location = new System.Drawing.Point(85, 286);
            this.label_Image_File.Name = "label_Image_File";
            this.label_Image_File.Size = new System.Drawing.Size(1077, 25);
            this.label_Image_File.TabIndex = 48;
            this.label_Image_File.Text = "D:\\LOG_IKS_MV_LWM\\Welding\\2024\\11\\28\\20241128144847_C067205_C067244\\2024112814484" +
    "7_C067205_C067244.bin";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(13, 286);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 25);
            this.label6.TabIndex = 48;
            this.label6.Text = "File";
            // 
            // label_CameraFind
            // 
            this.label_CameraFind.BackColor = System.Drawing.Color.DarkGray;
            this.label_CameraFind.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_CameraFind.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CameraFind.ForeColor = System.Drawing.Color.Black;
            this.label_CameraFind.Location = new System.Drawing.Point(697, 208);
            this.label_CameraFind.Name = "label_CameraFind";
            this.label_CameraFind.Size = new System.Drawing.Size(131, 36);
            this.label_CameraFind.TabIndex = 30;
            this.label_CameraFind.Text = "Camera 연결";
            this.label_CameraFind.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_CameraGrab
            // 
            this.label_CameraGrab.BackColor = System.Drawing.Color.DarkGray;
            this.label_CameraGrab.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_CameraGrab.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CameraGrab.ForeColor = System.Drawing.Color.Black;
            this.label_CameraGrab.Location = new System.Drawing.Point(971, 208);
            this.label_CameraGrab.Name = "label_CameraGrab";
            this.label_CameraGrab.Size = new System.Drawing.Size(131, 36);
            this.label_CameraGrab.TabIndex = 30;
            this.label_CameraGrab.Text = "Grabbing";
            this.label_CameraGrab.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_bLaser_Welding
            // 
            this.label_bLaser_Welding.BackColor = System.Drawing.Color.DarkGray;
            this.label_bLaser_Welding.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_bLaser_Welding.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_bLaser_Welding.ForeColor = System.Drawing.Color.Black;
            this.label_bLaser_Welding.Location = new System.Drawing.Point(560, 153);
            this.label_bLaser_Welding.Name = "label_bLaser_Welding";
            this.label_bLaser_Welding.Size = new System.Drawing.Size(131, 36);
            this.label_bLaser_Welding.TabIndex = 30;
            this.label_bLaser_Welding.Text = "Welding";
            this.label_bLaser_Welding.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_bLaser_Welding.Visible = false;
            // 
            // label_bScanStrip
            // 
            this.label_bScanStrip.BackColor = System.Drawing.Color.DarkGray;
            this.label_bScanStrip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_bScanStrip.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_bScanStrip.ForeColor = System.Drawing.Color.Black;
            this.label_bScanStrip.Location = new System.Drawing.Point(834, 208);
            this.label_bScanStrip.Name = "label_bScanStrip";
            this.label_bScanStrip.Size = new System.Drawing.Size(131, 36);
            this.label_bScanStrip.TabIndex = 30;
            this.label_bScanStrip.Text = "Scanning";
            this.label_bScanStrip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_bFindStripEdge
            // 
            this.label_bFindStripEdge.BackColor = System.Drawing.Color.DarkGray;
            this.label_bFindStripEdge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_bFindStripEdge.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_bFindStripEdge.ForeColor = System.Drawing.Color.Black;
            this.label_bFindStripEdge.Location = new System.Drawing.Point(697, 153);
            this.label_bFindStripEdge.Name = "label_bFindStripEdge";
            this.label_bFindStripEdge.Size = new System.Drawing.Size(131, 36);
            this.label_bFindStripEdge.TabIndex = 30;
            this.label_bFindStripEdge.Text = "StripEdge";
            this.label_bFindStripEdge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_ScanFindEndNum
            // 
            this.label_ScanFindEndNum.BackColor = System.Drawing.SystemColors.Control;
            this.label_ScanFindEndNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_ScanFindEndNum.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_ScanFindEndNum.ForeColor = System.Drawing.Color.Black;
            this.label_ScanFindEndNum.Location = new System.Drawing.Point(834, 153);
            this.label_ScanFindEndNum.Name = "label_ScanFindEndNum";
            this.label_ScanFindEndNum.Size = new System.Drawing.Size(131, 36);
            this.label_ScanFindEndNum.TabIndex = 30;
            this.label_ScanFindEndNum.Text = "EndNum";
            this.label_ScanFindEndNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_dwStart
            // 
            this.label_dwStart.BackColor = System.Drawing.SystemColors.Control;
            this.label_dwStart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_dwStart.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_dwStart.ForeColor = System.Drawing.Color.Black;
            this.label_dwStart.Location = new System.Drawing.Point(971, 153);
            this.label_dwStart.Name = "label_dwStart";
            this.label_dwStart.Size = new System.Drawing.Size(131, 36);
            this.label_dwStart.TabIndex = 30;
            this.label_dwStart.Text = "dwStart";
            this.label_dwStart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(850, 119);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 30);
            this.label7.TabIndex = 48;
            this.label7.Text = "EndNum";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(991, 119);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 30);
            this.label8.TabIndex = 48;
            this.label8.Text = "dwStart";
            // 
            // label_ReWeld
            // 
            this.label_ReWeld.BackColor = System.Drawing.Color.DarkGray;
            this.label_ReWeld.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_ReWeld.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_ReWeld.ForeColor = System.Drawing.Color.Black;
            this.label_ReWeld.Location = new System.Drawing.Point(149, 208);
            this.label_ReWeld.Name = "label_ReWeld";
            this.label_ReWeld.Size = new System.Drawing.Size(131, 36);
            this.label_ReWeld.TabIndex = 30;
            this.label_ReWeld.Text = "ReWeld";
            this.label_ReWeld.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_AnnealingMode
            // 
            this.label_AnnealingMode.BackColor = System.Drawing.Color.DarkGray;
            this.label_AnnealingMode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_AnnealingMode.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_AnnealingMode.ForeColor = System.Drawing.Color.Black;
            this.label_AnnealingMode.Location = new System.Drawing.Point(423, 208);
            this.label_AnnealingMode.Name = "label_AnnealingMode";
            this.label_AnnealingMode.Size = new System.Drawing.Size(131, 36);
            this.label_AnnealingMode.TabIndex = 30;
            this.label_AnnealingMode.Text = "Annealing";
            this.label_AnnealingMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_LowCameraUSE
            // 
            this.label_LowCameraUSE.BackColor = System.Drawing.Color.DarkGray;
            this.label_LowCameraUSE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_LowCameraUSE.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_LowCameraUSE.ForeColor = System.Drawing.Color.Black;
            this.label_LowCameraUSE.Location = new System.Drawing.Point(560, 208);
            this.label_LowCameraUSE.Name = "label_LowCameraUSE";
            this.label_LowCameraUSE.Size = new System.Drawing.Size(131, 36);
            this.label_LowCameraUSE.TabIndex = 30;
            this.label_LowCameraUSE.Text = "LowCamera";
            this.label_LowCameraUSE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Coil_WeldingON
            // 
            this.label_Coil_WeldingON.BackColor = System.Drawing.Color.DarkGray;
            this.label_Coil_WeldingON.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Coil_WeldingON.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Coil_WeldingON.ForeColor = System.Drawing.Color.Black;
            this.label_Coil_WeldingON.Location = new System.Drawing.Point(1108, 208);
            this.label_Coil_WeldingON.Name = "label_Coil_WeldingON";
            this.label_Coil_WeldingON.Size = new System.Drawing.Size(131, 36);
            this.label_Coil_WeldingON.TabIndex = 30;
            this.label_Coil_WeldingON.Text = "Weld End";
            this.label_Coil_WeldingON.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Weld_Stop
            // 
            this.label_Weld_Stop.BackColor = System.Drawing.Color.DarkGray;
            this.label_Weld_Stop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Weld_Stop.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Weld_Stop.ForeColor = System.Drawing.Color.Black;
            this.label_Weld_Stop.Location = new System.Drawing.Point(286, 208);
            this.label_Weld_Stop.Name = "label_Weld_Stop";
            this.label_Weld_Stop.Size = new System.Drawing.Size(131, 36);
            this.label_Weld_Stop.TabIndex = 30;
            this.label_Weld_Stop.Text = "Weld Stop";
            this.label_Weld_Stop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_CarrPosDS
            // 
            this.label_CarrPosDS.BackColor = System.Drawing.Color.DarkGray;
            this.label_CarrPosDS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_CarrPosDS.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_CarrPosDS.ForeColor = System.Drawing.Color.Black;
            this.label_CarrPosDS.Location = new System.Drawing.Point(1245, 208);
            this.label_CarrPosDS.Name = "label_CarrPosDS";
            this.label_CarrPosDS.Size = new System.Drawing.Size(131, 36);
            this.label_CarrPosDS.TabIndex = 30;
            this.label_CarrPosDS.Text = "CarrPosDS";
            this.label_CarrPosDS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_LWM_Connect
            // 
            this.label_LWM_Connect.BackColor = System.Drawing.Color.DarkGray;
            this.label_LWM_Connect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_LWM_Connect.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_LWM_Connect.ForeColor = System.Drawing.Color.Black;
            this.label_LWM_Connect.Location = new System.Drawing.Point(12, 208);
            this.label_LWM_Connect.Name = "label_LWM_Connect";
            this.label_LWM_Connect.Size = new System.Drawing.Size(131, 36);
            this.label_LWM_Connect.TabIndex = 30;
            this.label_LWM_Connect.Text = "LWM 연결";
            this.label_LWM_Connect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(10, 45);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 30);
            this.label9.TabIndex = 48;
            this.label9.Text = "Coil ID";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.Location = new System.Drawing.Point(10, 82);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(111, 30);
            this.label10.TabIndex = 48;
            this.label10.Text = "Thickness";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label11.Location = new System.Drawing.Point(10, 119);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(74, 30);
            this.label11.TabIndex = 48;
            this.label11.Text = "Width";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.Location = new System.Drawing.Point(10, 156);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(135, 30);
            this.label12.TabIndex = 48;
            this.label12.Text = "MertialCode";
            // 
            // label_Grab_Seq
            // 
            this.label_Grab_Seq.BackColor = System.Drawing.SystemColors.Control;
            this.label_Grab_Seq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Grab_Seq.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Grab_Seq.ForeColor = System.Drawing.Color.Black;
            this.label_Grab_Seq.Location = new System.Drawing.Point(1108, 153);
            this.label_Grab_Seq.Name = "label_Grab_Seq";
            this.label_Grab_Seq.Size = new System.Drawing.Size(131, 36);
            this.label_Grab_Seq.TabIndex = 30;
            this.label_Grab_Seq.Text = "Grab_Seq";
            this.label_Grab_Seq.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Grab_BufMAX
            // 
            this.label_Grab_BufMAX.BackColor = System.Drawing.SystemColors.Control;
            this.label_Grab_BufMAX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Grab_BufMAX.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Grab_BufMAX.ForeColor = System.Drawing.Color.Black;
            this.label_Grab_BufMAX.Location = new System.Drawing.Point(1245, 153);
            this.label_Grab_BufMAX.Name = "label_Grab_BufMAX";
            this.label_Grab_BufMAX.Size = new System.Drawing.Size(131, 36);
            this.label_Grab_BufMAX.TabIndex = 30;
            this.label_Grab_BufMAX.Text = "Grab_MAX";
            this.label_Grab_BufMAX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.Location = new System.Drawing.Point(1120, 119);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(106, 30);
            this.label13.TabIndex = 48;
            this.label13.Text = "Grab_Seq";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label14.Location = new System.Drawing.Point(1251, 119);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(118, 30);
            this.label14.TabIndex = 48;
            this.label14.Text = "Grab_MAX";
            // 
            // label_AI_Status
            // 
            this.label_AI_Status.BackColor = System.Drawing.Color.DarkGray;
            this.label_AI_Status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_AI_Status.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_AI_Status.ForeColor = System.Drawing.Color.Black;
            this.label_AI_Status.Location = new System.Drawing.Point(697, 42);
            this.label_AI_Status.Name = "label_AI_Status";
            this.label_AI_Status.Size = new System.Drawing.Size(131, 36);
            this.label_AI_Status.TabIndex = 30;
            this.label_AI_Status.Text = "Status";
            this.label_AI_Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_AI_Result_ImgCount
            // 
            this.label_AI_Result_ImgCount.BackColor = System.Drawing.SystemColors.Control;
            this.label_AI_Result_ImgCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_AI_Result_ImgCount.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_AI_Result_ImgCount.ForeColor = System.Drawing.Color.Black;
            this.label_AI_Result_ImgCount.Location = new System.Drawing.Point(834, 42);
            this.label_AI_Result_ImgCount.Name = "label_AI_Result_ImgCount";
            this.label_AI_Result_ImgCount.Size = new System.Drawing.Size(131, 36);
            this.label_AI_Result_ImgCount.TabIndex = 30;
            this.label_AI_Result_ImgCount.Text = "59";
            this.label_AI_Result_ImgCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_AI_Result_Msg
            // 
            this.label_AI_Result_Msg.AutoSize = true;
            this.label_AI_Result_Msg.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_AI_Result_Msg.Location = new System.Drawing.Point(703, 84);
            this.label_AI_Result_Msg.Name = "label_AI_Result_Msg";
            this.label_AI_Result_Msg.Size = new System.Drawing.Size(94, 21);
            this.label_AI_Result_Msg.TabIndex = 48;
            this.label_AI_Result_Msg.Text = "Result_Msg";
            // 
            // label_AI_Result_Int
            // 
            this.label_AI_Result_Int.BackColor = System.Drawing.Color.DarkGray;
            this.label_AI_Result_Int.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_AI_Result_Int.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_AI_Result_Int.ForeColor = System.Drawing.Color.Black;
            this.label_AI_Result_Int.Location = new System.Drawing.Point(971, 42);
            this.label_AI_Result_Int.Name = "label_AI_Result_Int";
            this.label_AI_Result_Int.Size = new System.Drawing.Size(131, 36);
            this.label_AI_Result_Int.TabIndex = 30;
            this.label_AI_Result_Int.Text = "None";
            this.label_AI_Result_Int.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button_DL_Test
            // 
            this.button_DL_Test.Enabled = false;
            this.button_DL_Test.Location = new System.Drawing.Point(1256, 725);
            this.button_DL_Test.Name = "button_DL_Test";
            this.button_DL_Test.Size = new System.Drawing.Size(76, 24);
            this.button_DL_Test.TabIndex = 49;
            this.button_DL_Test.Text = "DL_Test";
            this.button_DL_Test.UseVisualStyleBackColor = true;
            this.button_DL_Test.Visible = false;
            this.button_DL_Test.Click += new System.EventHandler(this.button_DL_Test_Click);
            // 
            // label_AI_Result_Seq
            // 
            this.label_AI_Result_Seq.AutoSize = true;
            this.label_AI_Result_Seq.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_AI_Result_Seq.Location = new System.Drawing.Point(703, 14);
            this.label_AI_Result_Seq.Name = "label_AI_Result_Seq";
            this.label_AI_Result_Seq.Size = new System.Drawing.Size(90, 21);
            this.label_AI_Result_Seq.TabIndex = 48;
            this.label_AI_Result_Seq.Text = "Result_Seq";
            // 
            // label_AI_Model_Load
            // 
            this.label_AI_Model_Load.BackColor = System.Drawing.SystemColors.Control;
            this.label_AI_Model_Load.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_AI_Model_Load.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_AI_Model_Load.ForeColor = System.Drawing.Color.Black;
            this.label_AI_Model_Load.Location = new System.Drawing.Point(1245, 42);
            this.label_AI_Model_Load.Name = "label_AI_Model_Load";
            this.label_AI_Model_Load.Size = new System.Drawing.Size(327, 36);
            this.label_AI_Model_Load.TabIndex = 30;
            this.label_AI_Model_Load.Text = "AI Model Loading(6/6)";
            this.label_AI_Model_Load.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Time_Now
            // 
            this.label_Time_Now.AutoSize = true;
            this.label_Time_Now.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Time_Now.Location = new System.Drawing.Point(1408, 725);
            this.label_Time_Now.Name = "label_Time_Now";
            this.label_Time_Now.Size = new System.Drawing.Size(164, 21);
            this.label_Time_Now.TabIndex = 48;
            this.label_Time_Now.Text = "2024-12-18 10:26:38";
            this.label_Time_Now.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1584, 755);
            this.Controls.Add(this.button_DL_Test);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label_Time_Now);
            this.Controls.Add(this.label_AI_Result_Seq);
            this.Controls.Add(this.label_AI_Result_Msg);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label_Image_File);
            this.Controls.Add(this.label_Image_Path);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label_LineName);
            this.Controls.Add(this.label_Send_INC);
            this.Controls.Add(this.label_Receive_INC);
            this.Controls.Add(this.label_Coil_ExitThickn);
            this.Controls.Add(this.label_Coil_WeldingSpeed);
            this.Controls.Add(this.label_Coil_ExitWidth);
            this.Controls.Add(this.label_Coil_EntryThickn);
            this.Controls.Add(this.label_Coil_ExitMertialCode);
            this.Controls.Add(this.label_Coil_ExitSteelGrade);
            this.Controls.Add(this.label_Coil_EntrySteelGrade);
            this.Controls.Add(this.label_Grab_BufMAX);
            this.Controls.Add(this.label_Grab_Seq);
            this.Controls.Add(this.label_dwStart);
            this.Controls.Add(this.label_AI_Model_Load);
            this.Controls.Add(this.label_AI_Result_ImgCount);
            this.Controls.Add(this.label_ScanFindEndNum);
            this.Controls.Add(this.label_bFindStripEdge);
            this.Controls.Add(this.label_bScanStrip);
            this.Controls.Add(this.label_LowCameraUSE);
            this.Controls.Add(this.label_AnnealingMode);
            this.Controls.Add(this.label_CarrPosDS);
            this.Controls.Add(this.label_Weld_Stop);
            this.Controls.Add(this.label_LWM_Connect);
            this.Controls.Add(this.label_ReWeld);
            this.Controls.Add(this.label_Coil_WeldingON);
            this.Controls.Add(this.label_AI_Result_Int);
            this.Controls.Add(this.label_AI_Status);
            this.Controls.Add(this.label_bLaser_Welding);
            this.Controls.Add(this.label_CameraGrab);
            this.Controls.Add(this.label_CameraFind);
            this.Controls.Add(this.label_Coil_EntryMertialCode);
            this.Controls.Add(this.label_Coil_EntryWidth);
            this.Controls.Add(this.label_Coil_ExitID);
            this.Controls.Add(this.label_Coil_EntryID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.LogMsg);
            this.Controls.Add(this.lbl_TCPServer_Enable);
            this.Controls.Add(this.PicBox_TCPServer_Enable);
            this.Controls.Add(this.ShowMsg);
            this.Controls.Add(this.label21);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.Text = "IKS-SE-Series Ver5 Build 8.10.16";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.Load += new System.EventHandler(this.FormMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PicBox_TCPServer_Enable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.RichTextBox ShowMsg;
        private System.Windows.Forms.RichTextBox LogMsg;
        private System.Windows.Forms.PictureBox PicBox_TCPServer_Enable;
        private System.Windows.Forms.Label lbl_TCPServer_Enable;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label_Receive_INC;
        private System.Windows.Forms.Label label_LineName;
        private System.Windows.Forms.Label label_Send_INC;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label_Coil_EntryID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label_Coil_ExitID;
        private System.Windows.Forms.Label label_Coil_EntryWidth;
        private System.Windows.Forms.Label label_Coil_ExitWidth;
        private System.Windows.Forms.Label label_Coil_EntryThickn;
        private System.Windows.Forms.Label label_Coil_ExitThickn;
        private System.Windows.Forms.Label label_Coil_WeldingSpeed;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label_Coil_EntryMertialCode;
        private System.Windows.Forms.Label label_Coil_ExitMertialCode;
        private System.Windows.Forms.Label label_Coil_EntrySteelGrade;
        private System.Windows.Forms.Label label_Coil_ExitSteelGrade;
        private System.Windows.Forms.Label label_Image_Path;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label_Image_File;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label_CameraFind;
        private System.Windows.Forms.Label label_CameraGrab;
        private System.Windows.Forms.Label label_bLaser_Welding;
        private System.Windows.Forms.Label label_bScanStrip;
        private System.Windows.Forms.Label label_bFindStripEdge;
        private System.Windows.Forms.Label label_ScanFindEndNum;
        private System.Windows.Forms.Label label_dwStart;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label_ReWeld;
        private System.Windows.Forms.Label label_AnnealingMode;
        private System.Windows.Forms.Label label_LowCameraUSE;
        private System.Windows.Forms.Label label_Coil_WeldingON;
        private System.Windows.Forms.Label label_Weld_Stop;
        private System.Windows.Forms.Label label_CarrPosDS;
        private System.Windows.Forms.Label label_LWM_Connect;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label_Grab_Seq;
        private System.Windows.Forms.Label label_Grab_BufMAX;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label_AI_Status;
        private System.Windows.Forms.Label label_AI_Result_ImgCount;
        private System.Windows.Forms.Label label_AI_Result_Msg;
        private System.Windows.Forms.Label label_AI_Result_Int;
        private System.Windows.Forms.Button button_DL_Test;
        private System.Windows.Forms.Label label_AI_Result_Seq;
        private System.Windows.Forms.Label label_AI_Model_Load;
        private System.Windows.Forms.Label label_Time_Now;
    }
}


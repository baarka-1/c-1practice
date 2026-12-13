namespace student_calculator2
{
    partial class Form1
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
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblProgammingMarks = new System.Windows.Forms.Label();
            this.lblDatabasemarks = new System.Windows.Forms.Label();
            this.lblNetworkingmarks = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.txtProgramming = new System.Windows.Forms.TextBox();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.txtNetworking = new System.Windows.Forms.TextBox();
            this.btnCalculateResult = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Location = new System.Drawing.Point(43, 31);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(112, 20);
            this.lblStudentName.TabIndex = 0;
            this.lblStudentName.Text = "StudentName:";
            // 
            // lblProgammingMarks
            // 
            this.lblProgammingMarks.AutoSize = true;
            this.lblProgammingMarks.Location = new System.Drawing.Point(43, 70);
            this.lblProgammingMarks.Name = "lblProgammingMarks";
            this.lblProgammingMarks.Size = new System.Drawing.Size(149, 20);
            this.lblProgammingMarks.TabIndex = 1;
            this.lblProgammingMarks.Text = "Progamming Marks:";
            // 
            // lblDatabasemarks
            // 
            this.lblDatabasemarks.AutoSize = true;
            this.lblDatabasemarks.Location = new System.Drawing.Point(57, 117);
            this.lblDatabasemarks.Name = "lblDatabasemarks";
            this.lblDatabasemarks.Size = new System.Drawing.Size(130, 20);
            this.lblDatabasemarks.TabIndex = 2;
            this.lblDatabasemarks.Text = "Database marks:";
            // 
            // lblNetworkingmarks
            // 
            this.lblNetworkingmarks.AutoSize = true;
            this.lblNetworkingmarks.Location = new System.Drawing.Point(57, 161);
            this.lblNetworkingmarks.Name = "lblNetworkingmarks";
            this.lblNetworkingmarks.Size = new System.Drawing.Size(139, 20);
            this.lblNetworkingmarks.TabIndex = 3;
            this.lblNetworkingmarks.Text = "Networking marks:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PaleGreen;
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.lblGrade);
            this.panel1.Controls.Add(this.lblAverage);
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(183, 272);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(453, 259);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(33, 43);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Total marks:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(46, 71);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 20);
            this.label6.TabIndex = 1;
            this.label6.Text = "Average:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(46, 112);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 20);
            this.label7.TabIndex = 2;
            this.label7.Text = "Grade:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(22, 149);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 20);
            this.label8.TabIndex = 3;
            this.label8.Text = "ResultStatus:";
            // 
            // lblTotal
            // 
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Location = new System.Drawing.Point(272, 29);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(139, 23);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "                         ";
            // 
            // lblAverage
            // 
            this.lblAverage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAverage.Location = new System.Drawing.Point(272, 68);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(132, 23);
            this.lblAverage.TabIndex = 5;
            this.lblAverage.Text = "                      ";
            // 
            // lblGrade
            // 
            this.lblGrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrade.Location = new System.Drawing.Point(262, 112);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(124, 23);
            this.lblGrade.TabIndex = 6;
            this.lblGrade.Text = "                         ";
            this.lblGrade.Click += new System.EventHandler(this.label11_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Location = new System.Drawing.Point(262, 159);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(132, 23);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "                     ";
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(361, 28);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(208, 26);
            this.txtStudentName.TabIndex = 5;
            // 
            // txtProgramming
            // 
            this.txtProgramming.Location = new System.Drawing.Point(361, 64);
            this.txtProgramming.Name = "txtProgramming";
            this.txtProgramming.Size = new System.Drawing.Size(205, 26);
            this.txtProgramming.TabIndex = 6;
            // 
            // txtDatabase
            // 
            this.txtDatabase.Location = new System.Drawing.Point(364, 117);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(194, 26);
            this.txtDatabase.TabIndex = 7;
            // 
            // txtNetworking
            // 
            this.txtNetworking.Location = new System.Drawing.Point(364, 161);
            this.txtNetworking.Name = "txtNetworking";
            this.txtNetworking.Size = new System.Drawing.Size(173, 26);
            this.txtNetworking.TabIndex = 8;
            // 
            // btnCalculateResult
            // 
            this.btnCalculateResult.Location = new System.Drawing.Point(396, 209);
            this.btnCalculateResult.Name = "btnCalculateResult";
            this.btnCalculateResult.Size = new System.Drawing.Size(181, 47);
            this.btnCalculateResult.TabIndex = 9;
            this.btnCalculateResult.Text = "CalculateResult:";
            this.btnCalculateResult.UseVisualStyleBackColor = true;
            this.btnCalculateResult.Click += new System.EventHandler(this.btnCalculateResult_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(800, 543);
            this.Controls.Add(this.btnCalculateResult);
            this.Controls.Add(this.txtNetworking);
            this.Controls.Add(this.txtDatabase);
            this.Controls.Add(this.txtProgramming);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblNetworkingmarks);
            this.Controls.Add(this.lblDatabasemarks);
            this.Controls.Add(this.lblProgammingMarks);
            this.Controls.Add(this.lblStudentName);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblProgammingMarks;
        private System.Windows.Forms.Label lblDatabasemarks;
        private System.Windows.Forms.Label lblNetworkingmarks;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtProgramming;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.TextBox txtNetworking;
        private System.Windows.Forms.Button btnCalculateResult;
    }
}


namespace Vcc.Nolvus.Dashboard.Frames
{ 
    partial class ResumeFrame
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.RdBtnNoThreshold = new System.Windows.Forms.RadioButton();
            this.RdBtnThreshold = new System.Windows.Forms.RadioButton();
            this.RdBtnOneError = new System.Windows.Forms.RadioButton();
            this.label13 = new System.Windows.Forms.Label();
            this.DrpDwnLstDownLoc = new Syncfusion.WinForms.ListView.SfComboBox();
            this.LblDownLoc = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.DrpDwnLstInstances = new Syncfusion.WinForms.ListView.SfComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label20 = new System.Windows.Forms.Label();
            this.BtnCancel = new Vcc.Nolvus.Components.Controls.FlatButton();
            this.label5 = new System.Windows.Forms.Label();
            this.BtnResume = new Vcc.Nolvus.Components.Controls.FlatButton();
            this.label4 = new System.Windows.Forms.Label();
            this.LblStepText = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DrpDwnLstDownLoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DrpDwnLstInstances)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.DrpDwnLstDownLoc);
            this.panel2.Controls.Add(this.LblDownLoc);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.DrpDwnLstInstances);
            this.panel2.Location = new System.Drawing.Point(7, 30);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(707, 642);
            this.panel2.TabIndex = 16;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.RdBtnNoThreshold);
            this.panel3.Controls.Add(this.RdBtnThreshold);
            this.panel3.Controls.Add(this.RdBtnOneError);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Location = new System.Drawing.Point(16, 120);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(673, 192);
            this.panel3.TabIndex = 35;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(10, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(176, 13);
            this.label2.TabIndex = 82;
            this.label2.Text = "Action to take when an error occurs";
            // 
            // RdBtnNoThreshold
            // 
            this.RdBtnNoThreshold.AutoSize = true;
            this.RdBtnNoThreshold.ForeColor = System.Drawing.Color.White;
            this.RdBtnNoThreshold.Location = new System.Drawing.Point(30, 138);
            this.RdBtnNoThreshold.Name = "RdBtnNoThreshold";
            this.RdBtnNoThreshold.Size = new System.Drawing.Size(442, 17);
            this.RdBtnNoThreshold.TabIndex = 81;
            this.RdBtnNoThreshold.Text = "Don\'t stop installation and display all error messages at the end of the process " +
    "(overnight)";
            this.RdBtnNoThreshold.UseVisualStyleBackColor = true;
            // 
            // RdBtnThreshold
            // 
            this.RdBtnThreshold.AutoSize = true;
            this.RdBtnThreshold.Checked = true;
            this.RdBtnThreshold.ForeColor = System.Drawing.Color.White;
            this.RdBtnThreshold.Location = new System.Drawing.Point(30, 108);
            this.RdBtnThreshold.Name = "RdBtnThreshold";
            this.RdBtnThreshold.Size = new System.Drawing.Size(85, 17);
            this.RdBtnThreshold.TabIndex = 80;
            this.RdBtnThreshold.TabStop = true;
            this.RdBtnThreshold.Text = "radioButton2";
            this.RdBtnThreshold.UseVisualStyleBackColor = true;
            // 
            // RdBtnOneError
            // 
            this.RdBtnOneError.AutoSize = true;
            this.RdBtnOneError.ForeColor = System.Drawing.Color.White;
            this.RdBtnOneError.Location = new System.Drawing.Point(30, 78);
            this.RdBtnOneError.Name = "RdBtnOneError";
            this.RdBtnOneError.Size = new System.Drawing.Size(526, 17);
            this.RdBtnOneError.TabIndex = 79;
            this.RdBtnOneError.Text = "Stop installation and display the error message (recommended if you don\'t have a " +
    "Nexus Premium account)";
            this.RdBtnOneError.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Orange;
            this.label13.Location = new System.Drawing.Point(5, 5);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(160, 21);
            this.label13.TabIndex = 78;
            this.label13.Text = "Errors Management";
            // 
            // DrpDwnLstDownLoc
            // 
            this.DrpDwnLstDownLoc.DropDownPosition = Syncfusion.WinForms.Core.Enums.PopupRelativeAlignment.Center;
            this.DrpDwnLstDownLoc.DropDownStyle = Syncfusion.WinForms.ListView.Enums.DropDownStyle.DropDownList;
            this.DrpDwnLstDownLoc.Location = new System.Drawing.Point(116, 57);
            this.DrpDwnLstDownLoc.Name = "DrpDwnLstDownLoc";
            this.DrpDwnLstDownLoc.Size = new System.Drawing.Size(261, 28);
            this.DrpDwnLstDownLoc.Style.TokenStyle.CloseButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.DrpDwnLstDownLoc.TabIndex = 33;
            this.DrpDwnLstDownLoc.ThemeName = "Office2016Black";
            this.DrpDwnLstDownLoc.SelectedIndexChanged += new System.EventHandler(this.DrpDwnLstDownLoc_SelectedIndexChanged);
            // 
            // LblDownLoc
            // 
            this.LblDownLoc.AutoSize = true;
            this.LblDownLoc.ForeColor = System.Drawing.Color.White;
            this.LblDownLoc.Location = new System.Drawing.Point(13, 64);
            this.LblDownLoc.Name = "LblDownLoc";
            this.LblDownLoc.Size = new System.Drawing.Size(95, 13);
            this.LblDownLoc.TabIndex = 32;
            this.LblDownLoc.Text = "Download location";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(13, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 13);
            this.label1.TabIndex = 21;
            this.label1.Text = "Instance to resume";
            // 
            // DrpDwnLstInstances
            // 
            this.DrpDwnLstInstances.DropDownPosition = Syncfusion.WinForms.Core.Enums.PopupRelativeAlignment.Center;
            this.DrpDwnLstInstances.DropDownStyle = Syncfusion.WinForms.ListView.Enums.DropDownStyle.DropDownList;
            this.DrpDwnLstInstances.Location = new System.Drawing.Point(116, 17);
            this.DrpDwnLstInstances.Name = "DrpDwnLstInstances";
            this.DrpDwnLstInstances.Size = new System.Drawing.Size(261, 28);
            this.DrpDwnLstInstances.Style.TokenStyle.CloseButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.DrpDwnLstInstances.TabIndex = 20;
            this.DrpDwnLstInstances.ThemeName = "Office2016Black";
            this.DrpDwnLstInstances.SelectedIndexChanged += new System.EventHandler(this.DrpDwnLstInstances_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label20);
            this.panel1.Controls.Add(this.BtnCancel);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.BtnResume);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(720, 30);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(344, 642);
            this.panel1.TabIndex = 15;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.Orange;
            this.label20.Location = new System.Drawing.Point(5, 5);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(41, 21);
            this.label20.TabIndex = 70;
            this.label20.Text = "Info";
            // 
            // BtnCancel
            // 
            this.BtnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(54)))), ((int)(((byte)(54)))));
            this.BtnCancel.BorderColor = System.Drawing.Color.Gray;
            this.BtnCancel.ForeColor = System.Drawing.Color.White;
            this.BtnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.BtnCancel.Location = new System.Drawing.Point(148, 587);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.OnHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(83)))), ((int)(((byte)(83)))));
            this.BtnCancel.Size = new System.Drawing.Size(88, 40);
            this.BtnCancel.TabIndex = 4;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.UseVisualStyleBackColor = false;
            this.BtnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(10, 45);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(336, 35);
            this.label5.TabIndex = 2;
            this.label5.Text = "A previous instance installation has not been completed.";
            // 
            // BtnResume
            // 
            this.BtnResume.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnResume.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(54)))), ((int)(((byte)(54)))));
            this.BtnResume.BorderColor = System.Drawing.Color.Gray;
            this.BtnResume.ForeColor = System.Drawing.Color.White;
            this.BtnResume.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.BtnResume.Location = new System.Drawing.Point(242, 587);
            this.BtnResume.Name = "BtnResume";
            this.BtnResume.OnHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(83)))), ((int)(((byte)(83)))));
            this.BtnResume.Size = new System.Drawing.Size(88, 40);
            this.BtnResume.TabIndex = 1;
            this.BtnResume.Text = "Resume";
            this.BtnResume.UseVisualStyleBackColor = false;
            this.BtnResume.Click += new System.EventHandler(this.BtnResume_Click);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(10, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(336, 35);
            this.label4.TabIndex = 0;
            this.label4.Text = "Select the instance you want to resume and click on Resume";
            // 
            // LblStepText
            // 
            this.LblStepText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LblStepText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(54)))), ((int)(((byte)(54)))));
            this.LblStepText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblStepText.ForeColor = System.Drawing.Color.White;
            this.LblStepText.Location = new System.Drawing.Point(3, 0);
            this.LblStepText.Name = "LblStepText";
            this.LblStepText.Size = new System.Drawing.Size(1065, 20);
            this.LblStepText.TabIndex = 14;
            this.LblStepText.Text = "Resume Nolvus Instance installation";
            this.LblStepText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ResumeFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(54)))), ((int)(((byte)(54)))));
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.LblStepText);
            this.Name = "ResumeFrame";
            this.Size = new System.Drawing.Size(1071, 679);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DrpDwnLstDownLoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DrpDwnLstInstances)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private Syncfusion.WinForms.ListView.SfComboBox DrpDwnLstInstances;
        private System.Windows.Forms.Panel panel1;
        private Components.Controls.FlatButton BtnResume;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label LblStepText;
        private System.Windows.Forms.Label label5;
        private Syncfusion.WinForms.ListView.SfComboBox DrpDwnLstDownLoc;
        private System.Windows.Forms.Label LblDownLoc;
        private Components.Controls.FlatButton BtnCancel;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.RadioButton RdBtnOneError;
        private System.Windows.Forms.RadioButton RdBtnThreshold;
        private System.Windows.Forms.RadioButton RdBtnNoThreshold;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label20;
    }
}

namespace BaiTap3_WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            chau = new Label();
            Minh = new Label();
            textFirstName = new TextBox();
            textLastName = new TextBox();
            textPhone = new TextBox();
            SuspendLayout();
            // 
            // btnThem
            // 
            btnThem.Location = new Point(316, 269);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(475, 268);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(658, 271);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listView1.GridLines = true;
            listView1.Location = new Point(44, 23);
            listView1.Name = "listView1";
            listView1.Size = new Size(343, 221);
            listView1.TabIndex = 3;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "FirstName";
            columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "LastName";
            columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Phone";
            columnHeader3.Width = 100;
            // 
            // chau
            // 
            chau.AutoSize = true;
            chau.Location = new Point(438, 36);
            chau.Name = "chau";
            chau.Size = new Size(0, 25);
            chau.TabIndex = 4;
            // 
            // Minh
            // 
            Minh.AutoSize = true;
            Minh.Location = new Point(453, 78);
            Minh.Name = "Minh";
            Minh.Size = new Size(0, 25);
            Minh.TabIndex = 5;
            // 
            // textFirstName
            // 
            textFirstName.Location = new Point(562, 36);
            textFirstName.Name = "textFirstName";
            textFirstName.Size = new Size(150, 31);
            textFirstName.TabIndex = 6;
            // 
            // textLastName
            // 
            textLastName.Location = new Point(562, 87);
            textLastName.Name = "textLastName";
            textLastName.Size = new Size(150, 31);
            textLastName.TabIndex = 7;
            // 
            // textPhone
            // 
            textPhone.Location = new Point(562, 138);
            textPhone.Name = "textPhone";
            textPhone.Size = new Size(150, 31);
            textPhone.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textPhone);
            Controls.Add(textLastName);
            Controls.Add(textFirstName);
            Controls.Add(Minh);
            Controls.Add(chau);
            Controls.Add(listView1);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private ListView listView1;
        private Label chau;
        private Label Minh;
        private TextBox textFirstName;
        private TextBox textLastName;
        private TextBox textPhone;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
    }
}

namespace Region_Editor
{
    partial class ModifyArea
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModifyArea));
            this.label1 = new System.Windows.Forms.Label();
            this.x1 = new Region_Editor.FilteredTextBox("1234567890","0");
            this.setbutton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.y1 = new Region_Editor.FilteredTextBox("1234567890","0");
            this.label2 = new System.Windows.Forms.Label();
            this.x2 = new Region_Editor.FilteredTextBox("1234567890",  "0");
            this.label3 = new System.Windows.Forms.Label();
            this.y2 = new Region_Editor.FilteredTextBox("1234567890","0");
            this.label4 = new System.Windows.Forms.Label();
            this.ZMin = new Region_Editor.FilteredTextBox("1234567890-","");
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "X1";
            // 
            // x
            // 
            this.x1.AllowedChars = "1234567890";
            this.x1.Location = new System.Drawing.Point(33, 8);
            this.x1.MaxLength = 4;
            this.x1.Name = "x1";
            this.x1.Size = new System.Drawing.Size(43, 20);
            this.x1.TabIndex = 1;
            // 
            // setbutton
            // 
            this.setbutton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.setbutton.Location = new System.Drawing.Point(432, 7);
            this.setbutton.Name = "setbutton";
            this.setbutton.Size = new System.Drawing.Size(42, 23);
            this.setbutton.TabIndex = 10;
            this.setbutton.TabStop = false;
            this.setbutton.Text = "Set";
            this.setbutton.UseVisualStyleBackColor = true;
            this.setbutton.Click += new System.EventHandler(this.setbutton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(480, 7);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(53, 23);
            this.cancelButton.TabIndex = 11;
            this.cancelButton.TabStop = false;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // y
            // 
            this.y1.AllowedChars = "1234567890";
            this.y1.Location = new System.Drawing.Point(102, 8);
            this.y1.MaxLength = 4;
            this.y1.Name = "y1";
            this.y1.Size = new System.Drawing.Size(43, 20);
            this.y1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(82, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Y1";
            // 
            // w
            // 
            this.x2.AllowedChars = "1234567890";
            this.x2.Location = new System.Drawing.Point(192, 8);
            this.x2.MaxLength = 4;
            this.x2.Name = "x2";
            this.x2.Size = new System.Drawing.Size(43, 20);
            this.x2.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(151, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "X2";
            // 
            // h
            // 
            this.y2.AllowedChars = "1234567890";
            this.y2.Location = new System.Drawing.Point(282, 8);
            this.y2.MaxLength = 4;
            this.y2.Name = "y2";
            this.y2.Size = new System.Drawing.Size(43, 20);
            this.y2.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(241, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Y2";
            // 
            // ZMin
            // 
            this.ZMin.AllowedChars = "1234567890-";
            this.ZMin.Location = new System.Drawing.Point(373, 8);
            this.ZMin.MaxLength = 4;
            this.ZMin.Name = "ZMin";
            this.ZMin.Size = new System.Drawing.Size(43, 20);
            this.ZMin.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(333, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Z Min";
            // 
            // SpecifyArea
            // 
            this.AcceptButton = this.setbutton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(538, 33);
            this.Controls.Add(this.ZMin);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.y2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.x2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.y1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.setbutton);
            this.Controls.Add(this.x1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "SpecifyArea";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Specify Region Area";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private FilteredTextBox x1;
        private System.Windows.Forms.Button setbutton;
        private System.Windows.Forms.Button cancelButton;
        private FilteredTextBox y1;
        private System.Windows.Forms.Label label2;
        private FilteredTextBox x2;
        private System.Windows.Forms.Label label3;
        private FilteredTextBox y2;
        private System.Windows.Forms.Label label4;
        private FilteredTextBox ZMin;
        private System.Windows.Forms.Label label5;
    }
}
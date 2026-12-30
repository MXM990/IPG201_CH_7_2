namespace IPG201_CH_7_2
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
            this.hell1 = new IPG201_CH_7_2.Hell();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(130, 224);
            this.button2.Size = new System.Drawing.Size(87, 40);
            // 
            // hell1
            // 
            this.hell1.Location = new System.Drawing.Point(401, 92);
            this.hell1.Name = "hell1";
            this.hell1.Size = new System.Drawing.Size(150, 150);
            this.hell1.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.hell1);
            this.Name = "Form1";
            this.Controls.SetChildIndex(this.button2, 0);
            this.Controls.SetChildIndex(this.hell1, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Hell hell1;
    }
}


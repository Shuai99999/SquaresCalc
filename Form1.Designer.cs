namespace SquaresCalc
{
    partial class SquaresCalc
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
            btn_calculate = new Button();
            label1 = new Label();
            label2 = new Label();
            txt_lowerLimit = new TextBox();
            txt_upperLimit = new TextBox();
            listbox_result = new ListBox();
            lbl_countBy = new Label();
            txt_countBy = new TextBox();
            SuspendLayout();
            // 
            // btn_calculate
            // 
            btn_calculate.Location = new Point(36, 38);
            btn_calculate.Name = "btn_calculate";
            btn_calculate.Size = new Size(80, 50);
            btn_calculate.TabIndex = 0;
            btn_calculate.Text = "Calculate";
            btn_calculate.UseVisualStyleBackColor = true;
            btn_calculate.Click += btn_calculate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(134, 41);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 1;
            label1.Text = "Lower limit:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(134, 68);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 2;
            label2.Text = "Upper limit:";
            // 
            // txt_lowerLimit
            // 
            txt_lowerLimit.Location = new Point(209, 38);
            txt_lowerLimit.Name = "txt_lowerLimit";
            txt_lowerLimit.Size = new Size(100, 23);
            txt_lowerLimit.TabIndex = 3;
            txt_lowerLimit.Text = "3";
            // 
            // txt_upperLimit
            // 
            txt_upperLimit.Location = new Point(209, 65);
            txt_upperLimit.Name = "txt_upperLimit";
            txt_upperLimit.Size = new Size(100, 23);
            txt_upperLimit.TabIndex = 4;
            txt_upperLimit.Text = "12";
            // 
            // listbox_result
            // 
            listbox_result.FormattingEnabled = true;
            listbox_result.ItemHeight = 15;
            listbox_result.Location = new Point(36, 114);
            listbox_result.Name = "listbox_result";
            listbox_result.Size = new Size(302, 424);
            listbox_result.TabIndex = 5;
            // 
            // lbl_countBy
            // 
            lbl_countBy.AutoSize = true;
            lbl_countBy.Location = new Point(329, 41);
            lbl_countBy.Name = "lbl_countBy";
            lbl_countBy.Size = new Size(59, 15);
            lbl_countBy.TabIndex = 6;
            lbl_countBy.Text = "Count By:";
            // 
            // txt_countBy
            // 
            txt_countBy.Location = new Point(394, 38);
            txt_countBy.Name = "txt_countBy";
            txt_countBy.Size = new Size(73, 23);
            txt_countBy.TabIndex = 7;
            txt_countBy.Text = "3";
            // 
            // SquaresCalc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(499, 600);
            Controls.Add(txt_countBy);
            Controls.Add(lbl_countBy);
            Controls.Add(listbox_result);
            Controls.Add(txt_upperLimit);
            Controls.Add(txt_lowerLimit);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_calculate);
            Name = "SquaresCalc";
            Text = "Squares Calc";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_calculate;
        private Label label1;
        private Label label2;
        private TextBox txt_lowerLimit;
        private TextBox txt_upperLimit;
        private ListBox listbox_result;
        private Label lbl_countBy;
        private TextBox txt_countBy;
    }
}

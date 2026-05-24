namespace MOPR7_HierarchyAnalysis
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
            dataGridViewPareto1 = new DataGridView();
            dataGridViewPareto = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label_acceptance = new Label();
            label4 = new Label();
            label_vector = new Label();
            button_Array = new Button();
            button_ArrayOverwrite = new Button();
            button_Calculate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewPareto1
            // 
            dataGridViewPareto1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPareto1.Location = new Point(12, 373);
            dataGridViewPareto1.Name = "dataGridViewPareto1";
            dataGridViewPareto1.Size = new Size(1334, 323);
            dataGridViewPareto1.TabIndex = 0;
            // 
            // dataGridViewPareto
            // 
            dataGridViewPareto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPareto.Location = new Point(12, 12);
            dataGridViewPareto.Name = "dataGridViewPareto";
            dataGridViewPareto.Size = new Size(1334, 323);
            dataGridViewPareto.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(598, 355);
            label1.Name = "label1";
            label1.Size = new Size(173, 15);
            label1.TabIndex = 2;
            label1.Text = "Нормализированная матрица";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 710);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 3;
            label2.Text = "Индекс";
            // 
            // label_acceptance
            // 
            label_acceptance.AutoSize = true;
            label_acceptance.Location = new Point(108, 710);
            label_acceptance.Name = "label_acceptance";
            label_acceptance.Size = new Size(67, 15);
            label_acceptance.TabIndex = 4;
            label_acceptance.Text = "acceptance";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(281, 710);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 5;
            label4.Text = "Вектор";
            // 
            // label_vector
            // 
            label_vector.AutoSize = true;
            label_vector.Location = new Point(366, 710);
            label_vector.Name = "label_vector";
            label_vector.Size = new Size(38, 15);
            label_vector.TabIndex = 6;
            label_vector.Text = "label5";
            // 
            // button_Array
            // 
            button_Array.Location = new Point(1028, 705);
            button_Array.Name = "button_Array";
            button_Array.Size = new Size(75, 23);
            button_Array.TabIndex = 7;
            button_Array.Text = "Массив";
            button_Array.UseVisualStyleBackColor = true;
            button_Array.Click += button_Array_Click;
            // 
            // button_ArrayOverwrite
            // 
            button_ArrayOverwrite.Location = new Point(1109, 705);
            button_ArrayOverwrite.Name = "button_ArrayOverwrite";
            button_ArrayOverwrite.Size = new Size(139, 23);
            button_ArrayOverwrite.TabIndex = 8;
            button_ArrayOverwrite.Text = "Перезапись массива";
            button_ArrayOverwrite.UseVisualStyleBackColor = true;
            button_ArrayOverwrite.Click += button_ArrayOverwrite_Click;
            // 
            // button_Calculate
            // 
            button_Calculate.Location = new Point(1254, 705);
            button_Calculate.Name = "button_Calculate";
            button_Calculate.Size = new Size(92, 23);
            button_Calculate.TabIndex = 9;
            button_Calculate.Text = "Вычислить";
            button_Calculate.UseVisualStyleBackColor = true;
            button_Calculate.Click += button_Calculate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1358, 740);
            Controls.Add(button_Calculate);
            Controls.Add(button_ArrayOverwrite);
            Controls.Add(button_Array);
            Controls.Add(label_vector);
            Controls.Add(label4);
            Controls.Add(label_acceptance);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridViewPareto);
            Controls.Add(dataGridViewPareto1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPareto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewPareto1;
        private DataGridView dataGridViewPareto;
        private Label label1;
        private Label label2;
        private Label label_acceptance;
        private Label label4;
        private Label label_vector;
        private Button button_Array;
        private Button button_ArrayOverwrite;
        private Button button_Calculate;
    }
}

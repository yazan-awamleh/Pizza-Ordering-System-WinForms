namespace Pizza_Project
{
    partial class CoverForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoverForm));
            this.lbPizzaHouse = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbPizzaHouse
            // 
            this.lbPizzaHouse.AutoSize = true;
            this.lbPizzaHouse.BackColor = System.Drawing.Color.Transparent;
            this.lbPizzaHouse.Font = new System.Drawing.Font("Monotype Corsiva", 80F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPizzaHouse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbPizzaHouse.Location = new System.Drawing.Point(-11, 9);
            this.lbPizzaHouse.Name = "lbPizzaHouse";
            this.lbPizzaHouse.Size = new System.Drawing.Size(672, 164);
            this.lbPizzaHouse.TabIndex = 0;
            this.lbPizzaHouse.Text = "Pizza House";
            // 
            // CoverForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Pizza_Project.Properties.Resources.ivan_torres_MQUqbmszGGM_unsplash;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1143, 758);
            this.Controls.Add(this.lbPizzaHouse);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CoverForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbPizzaHouse;
    }
}


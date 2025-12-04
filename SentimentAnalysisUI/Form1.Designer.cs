namespace SentimentAnalysisUI
{
    partial class Form1
    {
       
        private System.ComponentModel.IContainer components = null;

        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            this.txtReview = new System.Windows.Forms.TextBox();
            this.btnPredict = new System.Windows.Forms.Button();
            this.lblPrediction = new System.Windows.Forms.Label();
            this.lblProbability = new System.Windows.Forms.Label();
            this.cmbCorrectLabel = new System.Windows.Forms.ComboBox();
            this.btnRetrain = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtReview
            // 
            this.txtReview.Location = new System.Drawing.Point(12, 23);
            this.txtReview.Name = "txtReview";
            this.txtReview.Size = new System.Drawing.Size(722, 22);
            this.txtReview.TabIndex = 0;
            this.txtReview.TextChanged += new System.EventHandler(this.txtReview_TextChanged);
            // 
            // btnPredict
            // 
            this.btnPredict.Location = new System.Drawing.Point(12, 70);
            this.btnPredict.Name = "btnPredict";
            this.btnPredict.Size = new System.Drawing.Size(135, 23);
            this.btnPredict.TabIndex = 1;
            this.btnPredict.Text = "Predict Sentiment";
            this.btnPredict.UseVisualStyleBackColor = true;
            this.btnPredict.Click += new System.EventHandler(this.btnPredict_Click);
            // 
            // lblPrediction
            // 
            this.lblPrediction.AutoSize = true;
            this.lblPrediction.Location = new System.Drawing.Point(22, 119);
            this.lblPrediction.Name = "lblPrediction";
            this.lblPrediction.Size = new System.Drawing.Size(70, 16);
            this.lblPrediction.TabIndex = 2;
            this.lblPrediction.Text = "Prediction:";
            this.lblPrediction.Click += new System.EventHandler(this.lblPrediction_Click);
            // 
            // lblProbability
            // 
            this.lblProbability.AutoSize = true;
            this.lblProbability.Location = new System.Drawing.Point(22, 163);
            this.lblProbability.Name = "lblProbability";
            this.lblProbability.Size = new System.Drawing.Size(74, 16);
            this.lblProbability.TabIndex = 3;
            this.lblProbability.Text = "Probability:";
            this.lblProbability.Click += new System.EventHandler(this.lblProbability_Click);
            // 
            // cmbCorrectLabel
            // 
            this.cmbCorrectLabel.FormattingEnabled = true;
            this.cmbCorrectLabel.Location = new System.Drawing.Point(12, 201);
            this.cmbCorrectLabel.Name = "cmbCorrectLabel";
            this.cmbCorrectLabel.Size = new System.Drawing.Size(121, 24);
            this.cmbCorrectLabel.TabIndex = 4;
            this.cmbCorrectLabel.SelectedIndexChanged += new System.EventHandler(this.cmbCorrectLabel_SelectedIndexChanged);
            // 
            // btnRetrain
            // 
            this.btnRetrain.Location = new System.Drawing.Point(341, 415);
            this.btnRetrain.Name = "btnRetrain";
            this.btnRetrain.Size = new System.Drawing.Size(113, 23);
            this.btnRetrain.TabIndex = 5;
            this.btnRetrain.Text = "Retrain Model";
            this.btnRetrain.UseVisualStyleBackColor = true;
            this.btnRetrain.Click += new System.EventHandler(this.btnRetrain_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRetrain);
            this.Controls.Add(this.cmbCorrectLabel);
            this.Controls.Add(this.lblProbability);
            this.Controls.Add(this.lblPrediction);
            this.Controls.Add(this.btnPredict);
            this.Controls.Add(this.txtReview);
            this.Name = "Form1";
            this.Text = "Sentiment Analysis App";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtReview;
        private System.Windows.Forms.Button btnPredict;
        private System.Windows.Forms.Label lblPrediction;
        private System.Windows.Forms.Label lblProbability;
        private System.Windows.Forms.ComboBox cmbCorrectLabel;
        private System.Windows.Forms.Button btnRetrain;
    }
}


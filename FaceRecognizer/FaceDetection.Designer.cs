namespace AIPESAS.FaceRecognition
{
    partial class FaceDetection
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
            this.SuspendLayout();
            // 
            // FaceDetection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Name = "FaceDetection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Face Detection Diagnostics - Smart Attendance System";
            this.Load += new System.EventHandler(this.FaceDetection_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FaceDetection_FormClosing);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
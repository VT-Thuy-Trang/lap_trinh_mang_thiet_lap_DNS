namespace prj_cuoiky_ltm
{
    partial class Map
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
            MapWebView = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)MapWebView).BeginInit();
            SuspendLayout();
            // 
            // MapWebView
            // 
            MapWebView.AllowExternalDrop = true;
            MapWebView.CreationProperties = null;
            MapWebView.DefaultBackgroundColor = Color.White;
            MapWebView.Location = new Point(12, 12);
            MapWebView.Name = "MapWebView";
            MapWebView.Size = new Size(776, 426);
            MapWebView.TabIndex = 0;
            MapWebView.ZoomFactor = 1D;
            // 
            // Map
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(MapWebView);
            Name = "Map";
            Text = "Map";
            Load += Map_Load;
            ((System.ComponentModel.ISupportInitialize)MapWebView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 MapWebView;
    }
}
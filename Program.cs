namespace prj_cuoiky_ltm
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        { 

            ApplicationConfiguration.Initialize();

            // BƯỚC 1: Khởi tạo Form ConnectDB
            ConnectDB connectForm = new ConnectDB();

            // BƯỚC 2: Hiển thị ConnectDB dưới dạng Dialog.
            // Code sẽ tạm dừng ở đây cho đến khi connectForm đóng lại.
            if (connectForm.ShowDialog() == DialogResult.OK)
            {
                // BƯỚC 3: Nếu kết nối thành công, mở Form Login
                Login loginForm = new Login();

                // BƯỚC 4: Hiển thị Login dưới dạng Dialog.
                // Code sẽ tạm dừng ở đây cho đến khi loginForm đóng lại.
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // BƯỚC 5: Nếu đăng nhập thành công, chạy Form chính.
                    // (Bạn cần thay 'DashboardForm' bằng tên Form chính của bạn)
                    Application.Run(new dasboard());
                }
                // Nếu loginForm bị hủy (nhấn X), hàm Main() kết thúc, app thoát.
            }
            // Nếu connectForm bị hủy (nhấn X), hàm Main() kết thúc, app thoát.
        }
    }
}
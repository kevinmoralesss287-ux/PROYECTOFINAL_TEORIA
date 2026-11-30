using System;
using System.Drawing;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    class ScreenshotRejected
    {
        [STAThread]
        static void Main()
        {
            try
            {
                MainForm form = new MainForm();
                form.Size = new Size(1140, 760);
                form.Show();
                Application.DoEvents();

                form.SetInput("aba");
                for (int i = 0; i < 6; i++)
                {
                    form.StepForward();
                    Application.DoEvents();
                }

                Bitmap bmp = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                bmp.Save("screenshot_rejected.png", System.Drawing.Imaging.ImageFormat.Png);
                bmp.Dispose();
                Console.WriteLine("Rejected screenshot saved successfully!");

                form.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}

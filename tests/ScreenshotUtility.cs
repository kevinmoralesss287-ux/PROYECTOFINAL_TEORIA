using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    class ScreenshotUtility
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (MainForm form = new MainForm())
            {
                form.Show();
                Application.DoEvents();
                Save(form, "screenshot_initial.png");

                form.SetInput("abba");
                for (int i = 0; i < 3; i++) form.StepForward();
                Save(form, "screenshot_step.png");

                for (int i = 0; i < 4; i++) form.StepForward();
                Save(form, "screenshot_simulated.png");
            }
        }

        private static void Save(MainForm form, string fileName)
        {
            Application.DoEvents();
            using (Bitmap image = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(image, new Rectangle(0, 0, form.Width, form.Height));
                image.Save(fileName, ImageFormat.Png);
            }
        }
    }
}

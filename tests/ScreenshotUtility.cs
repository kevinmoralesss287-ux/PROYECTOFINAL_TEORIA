using System;
using System.Drawing;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    class ScreenshotUtility
    {
        [STAThread]
        static void Main()
        {
            try
            {
                MainForm form = new MainForm();
                form.Size = new Size(1240, 820);
                form.Show();
                Application.DoEvents();

                // Save initial
                Bitmap bmp1 = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bmp1, new Rectangle(0, 0, form.Width, form.Height));
                bmp1.Save("capturas/screenshot_initial.png", System.Drawing.Imaging.ImageFormat.Png);
                bmp1.Dispose();

                // Mid-step with items in stack ("abba", step 3 -> stack has "ba")
                form.SetInput("abba");
                for (int i = 0; i < 3; i++)
                {
                    form.StepForward();
                    Application.DoEvents();
                }
                Bitmap bmpMid = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bmpMid, new Rectangle(0, 0, form.Width, form.Height));
                bmpMid.Save("capturas/screenshot_midstep.png", System.Drawing.Imaging.ImageFormat.Png);
                bmpMid.Dispose();

                // Finish "abba" (6 steps total, matching slide Page 15)
                for (int i = 0; i < 3; i++)
                {
                    form.StepForward();
                    Application.DoEvents();
                }
                Bitmap bmp2 = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bmp2, new Rectangle(0, 0, form.Width, form.Height));
                bmp2.Save("capturas/screenshot_simulated.png", System.Drawing.Imaging.ImageFormat.Png);
                bmp2.Dispose();

                // Rejected "aba"
                form.SetInput("aba");
                for (int i = 0; i < 4; i++)
                {
                    form.StepForward();
                    Application.DoEvents();
                }
                Bitmap bmp3 = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bmp3, new Rectangle(0, 0, form.Width, form.Height));
                bmp3.Save("capturas/screenshot_rejected.png", System.Drawing.Imaging.ImageFormat.Png);
                bmp3.Dispose();

                Console.WriteLine("All screenshots saved successfully!");
                form.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}

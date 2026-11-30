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
                form.Size = new Size(1140, 760);
                form.Show();
                Application.DoEvents();

                // Save initial
                Bitmap bmp1 = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bmp1, new Rectangle(0, 0, form.Width, form.Height));
                bmp1.Save("screenshot_initial.png", System.Drawing.Imaging.ImageFormat.Png);
                bmp1.Dispose();

                // Find txtInput and simulate "abba"
                TextBox txt = null;
                Button btnStep = null;

                foreach (Control c in form.Controls)
                {
                    if (c is Panel)
                    {
                        foreach (Control sub in c.Controls)
                        {
                            if (sub is TextBox) txt = (TextBox)sub;
                            if (sub is Button && sub.Text.Contains("Paso a Paso")) btnStep = (Button)sub;
                        }
                    }
                }

                if (txt != null && btnStep != null)
                {
                    txt.Text = "abba";
                    // Advance through all steps
                    for (int i = 0; i < 7; i++)
                    {
                        btnStep.PerformClick();
                        Application.DoEvents();
                    }

                    Bitmap bmp2 = new Bitmap(form.Width, form.Height);
                    form.DrawToBitmap(bmp2, new Rectangle(0, 0, form.Width, form.Height));
                    bmp2.Save("screenshot_simulated.png", System.Drawing.Imaging.ImageFormat.Png);
                    bmp2.Dispose();
                    Console.WriteLine("Simulated screenshot saved successfully!");
                }

                form.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}

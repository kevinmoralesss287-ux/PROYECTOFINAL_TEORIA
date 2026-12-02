using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AutomataPilaPalindromos
{
    public class AutomatonRenderer
    {
        // =====================================================================
        // PALETA "VICE CITY NEON SUNSET" (GTA VI AESTHETIC)
        // =====================================================================
        public static readonly Color BgMidnight = Color.FromArgb(9, 4, 24);         // #090418
        public static readonly Color BgDeepPurple = Color.FromArgb(26, 11, 46);     // #1A0B2E
        public static readonly Color BgDarkMagenta = Color.FromArgb(45, 15, 65);    // #2D0F41
        public static readonly Color PanelGlassDark = Color.FromArgb(204, 18, 10, 36); // #CC120A24
        public static readonly Color RadarGridLine = Color.FromArgb(95, 30, 17, 58);   // #1E113A

        public static readonly Color VicePink = Color.FromArgb(255, 42, 133);       // #FF2A85
        public static readonly Color ViceOrange = Color.FromArgb(255, 107, 0);      // #FF6B00
        public static readonly Color ElectricCyan = Color.FromArgb(0, 240, 255);    // #00F0FF
        public static readonly Color SunsetGold = Color.FromArgb(255, 174, 0);      // #FFAE00
        public static readonly Color NeonMint = Color.FromArgb(0, 255, 157);        // #00FF9D
        public static readonly Color CrimsonNeon = Color.FromArgb(255, 30, 86);     // #FF1E56

        private static void DrawViceCityBackdrop(Graphics g, Rectangle bounds)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            // Diagonal / vertical sunset gradient
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                bounds, BgMidnight, BgDarkMagenta, 115f))
            {
                ColorBlend cb = new ColorBlend();
                cb.Positions = new float[] { 0f, 0.55f, 1f };
                cb.Colors = new Color[] { BgMidnight, BgDeepPurple, BgDarkMagenta };
                bgBrush.InterpolationColors = cb;
                g.FillRectangle(bgBrush, bounds);
            }

            // Subtle ambient neon glows (Vice Pink + Electric Cyan)
            using (GraphicsPath p1 = new GraphicsPath())
            {
                p1.AddEllipse(bounds.X - bounds.Width / 4, bounds.Y - bounds.Height / 4, bounds.Width, bounds.Height);
                using (PathGradientBrush b1 = new PathGradientBrush(p1))
                {
                    b1.CenterColor = Color.FromArgb(30, 255, 42, 133);
                    b1.SurroundColors = new Color[] { Color.FromArgb(0, 9, 4, 24) };
                    g.FillRectangle(b1, bounds);
                }
            }

            using (GraphicsPath p2 = new GraphicsPath())
            {
                p2.AddEllipse(bounds.X + bounds.Width / 3, bounds.Y + bounds.Height / 4, bounds.Width, bounds.Height);
                using (PathGradientBrush b2 = new PathGradientBrush(p2))
                {
                    b2.CenterColor = Color.FromArgb(26, 0, 240, 255);
                    b2.SurroundColors = new Color[] { Color.FromArgb(0, 9, 4, 24) };
                    g.FillRectangle(b2, bounds);
                }
            }

            // Night-radar grid (#1E113A)
            using (Pen gridPen = new Pen(RadarGridLine, 1))
            {
                int step = 36;
                for (int x = bounds.X + step; x < bounds.Right; x += step)
                {
                    g.DrawLine(gridPen, x, bounds.Y, x, bounds.Bottom);
                }
                for (int y = bounds.Y + step; y < bounds.Bottom; y += step)
                {
                    g.DrawLine(gridPen, bounds.X, y, bounds.Right, y);
                }
            }
        }

        public static GraphicsPath CreateBeveledPath(RectangleF r, float bevel)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddLine(r.X + bevel, r.Y, r.Right - bevel, r.Y);
            path.AddLine(r.Right - bevel, r.Y, r.Right, r.Y + bevel);
            path.AddLine(r.Right, r.Y + bevel, r.Right, r.Bottom - bevel);
            path.AddLine(r.Right, r.Bottom - bevel, r.Right - bevel, r.Bottom);
            path.AddLine(r.Right - bevel, r.Bottom, r.X + bevel, r.Bottom);
            path.AddLine(r.X + bevel, r.Bottom, r.X, r.Bottom - bevel);
            path.AddLine(r.X, r.Bottom - bevel, r.X, r.Y + bevel);
            path.CloseFigure();
            return path;
        }

        private static GraphicsPath CreateRoundedRect(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void RenderDiagram(Graphics g, Rectangle bounds, string currentState, ActiveTransition activeTransition, string instantaneousDesc)
        {
            if (bounds.Width <= 10 || bounds.Height <= 10) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            DrawViceCityBackdrop(g, bounds);

            // Top Header Bar inside Diagram
            int headerHeight = 38;
            Rectangle headerRect = new Rectangle(bounds.X, bounds.Y, bounds.Width, headerHeight);
            using (SolidBrush hb = new SolidBrush(PanelGlassDark))
            {
                g.FillRectangle(hb, headerRect);
            }
            using (LinearGradientBrush lineGrad = new LinearGradientBrush(
                new Point(bounds.X, bounds.Y + headerHeight),
                new Point(bounds.Right, bounds.Y + headerHeight),
                VicePink, ElectricCyan))
            using (Pen sepPen = new Pen(lineGrad, 1.5f))
            {
                g.DrawLine(sepPen, bounds.X, bounds.Y + headerHeight, bounds.Right, bounds.Y + headerHeight);
            }

            // Neon Pink -> Orange vertical accent bar
            using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                new Point(bounds.X + 12, bounds.Y + 10),
                new Point(bounds.X + 16, bounds.Y + 28),
                VicePink, SunsetGold))
            {
                g.FillRectangle(accentBrush, bounds.X + 12, bounds.Y + 10, 4, 18);
            }

            using (Font titleFont = new Font("Bahnschrift", 10f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.White))
            {
                g.DrawString("AUTÓMATA DE PILA  M = (K, Σ, Γ, Δ, s, F)", titleFont, titleBrush, bounds.X + 24, bounds.Y + 10);
            }

            // Active State HUD Pill
            if (!string.IsNullOrEmpty(currentState))
            {
                bool isF = (currentState == "f");
                string stateBadge = "ESTADO ACTIVO: " + currentState.ToUpper();
                using (Font badgeFont = new Font("Consolas", 9f, FontStyle.Bold))
                {
                    SizeF bSz = g.MeasureString(stateBadge, badgeFont);
                    float bx = bounds.Right - bSz.Width - 24;
                    float by = bounds.Y + 8;
                    RectangleF pillR = new RectangleF(bx - 10, by, bSz.Width + 20, 22);

                    using (GraphicsPath pillPath = CreateBeveledPath(pillR, 6))
                    using (SolidBrush pillFill = new SolidBrush(Color.FromArgb(230, 18, 10, 36)))
                    using (Pen pillPen = new Pen(isF ? SunsetGold : VicePink, 1.5f))
                    using (SolidBrush bText = new SolidBrush(isF ? SunsetGold : VicePink))
                    {
                        g.FillPath(pillFill, pillPath);
                        g.DrawPath(pillPen, pillPath);
                        g.DrawString(stateBadge, badgeFont, bText, bx, by + 3);
                    }
                }
            }

            // Outer Card Neon Gradient Border (1.5px VicePink -> ElectricCyan)
            using (LinearGradientBrush cardGrad = new LinearGradientBrush(
                bounds, VicePink, ElectricCyan, 35f))
            using (Pen borderPen = new Pen(cardGrad, 1.5f))
            {
                g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            // ==========================================
            // LARGE AUTOMATON LAYOUT
            // ==========================================
            int footerHeight = 38;
            int contentTop = bounds.Y + headerHeight;
            int contentHeight = bounds.Height - headerHeight - footerHeight;
            int centerY = contentTop + (int)(contentHeight * 0.56f);

            int radius = Math.Max(42, Math.Min(56, Math.Min(bounds.Width / 10, contentHeight / 5)));
            int diameter = radius * 2;

            int marginX = Math.Max(110, (int)(bounds.Width * 0.24f));
            int stateSX = bounds.X + marginX;
            int stateFX = bounds.Right - marginX;

            Point centerS = new Point(stateSX, centerY);
            Point centerF = new Point(stateFX, centerY);

            Rectangle rectS = new Rectangle(centerS.X - radius, centerS.Y - radius, diameter, diameter);
            Rectangle rectF = new Rectangle(centerF.X - radius, centerF.Y - radius, diameter, diameter);

            // 1. Initial Arrow into State S (Sunset Gold / Cyan)
            using (Pen initPen = new Pen(SunsetGold, 2.8f))
            {
                initPen.CustomEndCap = new AdjustableArrowCap(6, 6);
                g.DrawLine(initPen, new Point(rectS.Left - 66, centerS.Y), new Point(rectS.Left, centerS.Y));
            }

            using (Font startFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            {
                string sText = "INICIO";
                SizeF sSz = g.MeasureString(sText, startFont);
                float sx = rectS.Left - 62;
                float sy = centerS.Y - sSz.Height - 9;
                RectangleF sRect = new RectangleF(sx - 6, sy - 2, sSz.Width + 12, sSz.Height + 4);
                using (GraphicsPath sp = CreateBeveledPath(sRect, 4))
                using (SolidBrush sfBg = new SolidBrush(Color.FromArgb(220, 18, 10, 36)))
                using (Pen sfPen = new Pen(SunsetGold, 1.2f))
                using (SolidBrush sfBrush = new SolidBrush(SunsetGold))
                {
                    g.FillPath(sfBg, sp);
                    g.DrawPath(sfPen, sp);
                    g.DrawString(sText, startFont, sfBrush, sx, sy);
                }
            }

            // 2. Loop Transitions on State S
            DrawNeonLoop(g, centerS, radius, -24, "1: a/ε/a", activeTransition == ActiveTransition.LoopS_A, VicePink);
            DrawNeonLoop(g, centerS, radius, +24, "2: b/ε/b", activeTransition == ActiveTransition.LoopS_B, ElectricCyan);

            // 3. Central Transition Arrow from S to F (3: ε/ε/ε)
            bool isEpsActive = (activeTransition == ActiveTransition.Transition_Eps);
            if (isEpsActive)
            {
                using (Pen glowLine = new Pen(Color.FromArgb(95, 0, 240, 255), 11f))
                {
                    g.DrawLine(glowLine, new Point(rectS.Right, centerS.Y), new Point(rectF.Left, centerF.Y));
                }
            }

            using (LinearGradientBrush arrowGrad = new LinearGradientBrush(
                new Point(rectS.Right, centerS.Y), new Point(rectF.Left, centerF.Y),
                isEpsActive ? ElectricCyan : VicePink,
                isEpsActive ? SunsetGold : ElectricCyan))
            using (Pen epsPen = new Pen(arrowGrad, isEpsActive ? 4.2f : 2.8f))
            {
                epsPen.CustomEndCap = new AdjustableArrowCap(6, 6);
                g.DrawLine(epsPen, new Point(rectS.Right, centerS.Y), new Point(rectF.Left, centerF.Y));
            }

            using (Font fontLabel = new Font("Consolas", 11.5f, isEpsActive ? FontStyle.Bold : FontStyle.Regular))
            {
                string epsText = "3: ε/ε/ε";
                SizeF textSize = g.MeasureString(epsText, fontLabel);
                float labelX = (rectS.Right + rectF.Left) / 2.0f - (textSize.Width / 2.0f);
                float labelY = centerS.Y - textSize.Height - 13;
                RectangleF pillR = new RectangleF(labelX - 9, labelY - 3, textSize.Width + 18, textSize.Height + 6);

                using (GraphicsPath pp = CreateRoundedRect(pillR, 9))
                using (SolidBrush pillFill = new SolidBrush(isEpsActive ? ElectricCyan : Color.FromArgb(230, 18, 10, 36)))
                using (Pen pillPen = new Pen(isEpsActive ? Color.White : SunsetGold, isEpsActive ? 2f : 1.2f))
                using (SolidBrush textBrush = new SolidBrush(isEpsActive ? BgMidnight : SunsetGold))
                {
                    g.FillPath(pillFill, pp);
                    g.DrawPath(pillPen, pp);
                    g.DrawString(epsText, fontLabel, textBrush, labelX, labelY);
                }
            }

            // 4. Loop Transitions on State F
            DrawNeonLoop(g, centerF, radius, -24, "4: b/b/ε", activeTransition == ActiveTransition.LoopF_B, ElectricCyan);
            DrawNeonLoop(g, centerF, radius, +24, "5: a/a/ε", activeTransition == ActiveTransition.LoopF_A, VicePink);

            // 5. Draw State S (Vice Pink Neon)
            bool isSActive = (currentState == "s");
            DrawNeonStateCircle(g, rectS, centerS, "s", isSActive, false, VicePink, ElectricCyan);

            // 6. Draw State F (Sunset Gold / Electric Cyan Double Circle)
            bool isFActive = (currentState == "f");
            DrawNeonStateCircle(g, rectF, centerF, "f", isFActive, true, SunsetGold, ElectricCyan);

            // ==========================================
            // FOOTER BAR: Telemetry
            // ==========================================
            int footerY = bounds.Bottom - footerHeight;
            using (SolidBrush fb = new SolidBrush(PanelGlassDark))
            {
                g.FillRectangle(fb, bounds.X + 1, footerY, bounds.Width - 2, footerHeight - 1);
            }
            using (Pen sepPen = new Pen(Color.FromArgb(90, 255, 42, 133), 1))
            {
                g.DrawLine(sepPen, bounds.X, footerY, bounds.Right, footerY);
            }

            string formalText = "K={s,f}  Σ={a,b}  Γ={a,b}  F={f}";
            using (Font fFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            using (SolidBrush fBrush = new SolidBrush(SunsetGold))
            {
                g.DrawString(formalText, fFont, fBrush, bounds.X + 14, footerY + 11);
            }

            string diText = string.IsNullOrEmpty(instantaneousDesc) ? "DI: [[s, ε, ε]]" : ("DI: " + instantaneousDesc);
            using (Font diFont = new Font("Consolas", 9.5f, FontStyle.Bold))
            using (SolidBrush diBrush = new SolidBrush(ElectricCyan))
            {
                SizeF diSz = g.MeasureString(diText, diFont);
                g.DrawString(diText, diFont, diBrush, bounds.Right - diSz.Width - 16, footerY + 10);
            }
        }

        private static void DrawNeonStateCircle(Graphics g, Rectangle rect, Point center, string label, bool isActive, bool isFinal, Color primaryNeon, Color secondaryNeon)
        {
            // Concentric double-stroke neon halo
            int outerAlpha = isActive ? 75 : 22;
            int innerAlpha = isActive ? 150 : 45;
            float outerWidth = isActive ? 16f : 8f;
            float innerWidth = isActive ? 7f : 3.5f;

            using (Pen glowOuter = new Pen(Color.FromArgb(outerAlpha, primaryNeon.R, primaryNeon.G, primaryNeon.B), outerWidth))
            {
                g.DrawEllipse(glowOuter, rect.X - 5, rect.Y - 5, rect.Width + 10, rect.Height + 10);
            }
            using (Pen glowInner = new Pen(Color.FromArgb(innerAlpha, primaryNeon.R, primaryNeon.G, primaryNeon.B), innerWidth))
            {
                g.DrawEllipse(glowInner, rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
            }

            Color fillTop = isActive ? Color.FromArgb(42, 16, 68) : Color.FromArgb(18, 10, 36);
            Color fillBot = isActive ? Color.FromArgb(20, 12, 48) : Color.FromArgb(9, 4, 24);

            using (LinearGradientBrush fillBrush = new LinearGradientBrush(rect, fillTop, fillBot, 45f))
            using (LinearGradientBrush strokeBrush = new LinearGradientBrush(rect, isActive ? primaryNeon : Color.FromArgb(180, primaryNeon), isActive ? secondaryNeon : Color.FromArgb(140, secondaryNeon), 45f))
            using (Pen strokePen = new Pen(strokeBrush, isActive ? 3.8f : 2.5f))
            {
                g.FillEllipse(fillBrush, rect);
                g.DrawEllipse(strokePen, rect);

                if (isFinal)
                {
                    int innerMargin = 8;
                    Rectangle rectInner = new Rectangle(rect.X + innerMargin, rect.Y + innerMargin, rect.Width - innerMargin * 2, rect.Height - innerMargin * 2);
                    using (Pen innerPen = new Pen(isActive ? SunsetGold : Color.FromArgb(180, SunsetGold), isActive ? 2.5f : 1.8f))
                    {
                        g.DrawEllipse(innerPen, rectInner);
                    }
                }
            }

            using (Font stateFont = new Font("Georgia", 22f, FontStyle.Italic | FontStyle.Bold))
            using (SolidBrush fontBrush = new SolidBrush(isActive ? Color.White : Color.FromArgb(230, 225, 255)))
            {
                SizeF sz = g.MeasureString(label, stateFont);
                g.DrawString(label, stateFont, fontBrush, center.X - sz.Width / 2f + 1, center.Y - sz.Height / 2f);
            }
        }

        private static void DrawNeonLoop(Graphics g, Point center, int radius, int xOffset, string label, bool isActive, Color neonColor)
        {
            float penWidth = isActive ? 3.8f : 2.3f;

            float baseAnchorX = center.X + xOffset;
            float dy = (float)Math.Sqrt(Math.Max(0, (radius * radius) - (xOffset * xOffset)));
            PointF pStart = new PointF(baseAnchorX - 10, center.Y - dy);
            PointF pEnd = new PointF(baseAnchorX + 10, center.Y - dy);

            int loopHeight = 76;
            PointF c1 = new PointF(baseAnchorX - 30, center.Y - dy - loopHeight);
            PointF c2 = new PointF(baseAnchorX + 30, center.Y - dy - loopHeight);

            if (isActive)
            {
                using (Pen glowLoop = new Pen(Color.FromArgb(90, neonColor.R, neonColor.G, neonColor.B), 10f))
                {
                    g.DrawBezier(glowLoop, pStart, c1, c2, pEnd);
                }
            }

            Color lineCol = isActive ? neonColor : Color.FromArgb(165, neonColor.R, neonColor.G, neonColor.B);
            using (Pen loopPen = new Pen(lineCol, penWidth))
            {
                loopPen.CustomEndCap = new AdjustableArrowCap(5.5f, 5.5f);
                g.DrawBezier(loopPen, pStart, c1, c2, pEnd);
            }

            using (Font font = new Font("Consolas", 10f, isActive ? FontStyle.Bold : FontStyle.Regular))
            {
                SizeF sz = g.MeasureString(label, font);
                float outwardShift = (xOffset < 0) ? -22f : 22f;
                float lx = baseAnchorX - (sz.Width / 2f) + outwardShift;
                float ly = center.Y - dy - loopHeight - sz.Height + 6;
                RectangleF pillR = new RectangleF(lx - 7, ly - 3, sz.Width + 14, sz.Height + 6);

                using (GraphicsPath pp = CreateRoundedRect(pillR, 8))
                using (SolidBrush pBg = new SolidBrush(isActive ? neonColor : Color.FromArgb(230, 18, 10, 36)))
                using (Pen pPen = new Pen(isActive ? Color.White : neonColor, isActive ? 1.8f : 1.2f))
                using (SolidBrush textBrush = new SolidBrush(isActive ? BgMidnight : neonColor))
                {
                    g.FillPath(pBg, pp);
                    g.DrawPath(pPen, pp);
                    g.DrawString(label, font, textBrush, lx, ly);
                }
            }
        }

        public static void RenderStack(Graphics g, Rectangle bounds, string stackString)
        {
            if (bounds.Width <= 10 || bounds.Height <= 10) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            DrawViceCityBackdrop(g, bounds);

            int headerHeight = 34;
            Rectangle headerRect = new Rectangle(bounds.X, bounds.Y, bounds.Width, headerHeight);
            using (SolidBrush hb = new SolidBrush(PanelGlassDark))
            {
                g.FillRectangle(hb, headerRect);
            }
            using (LinearGradientBrush lineGrad = new LinearGradientBrush(
                new Point(bounds.X, bounds.Y + headerHeight),
                new Point(bounds.Right, bounds.Y + headerHeight),
                ElectricCyan, VicePink))
            using (Pen sepPen = new Pen(lineGrad, 1.3f))
            {
                g.DrawLine(sepPen, bounds.X, bounds.Y + headerHeight, bounds.Right, bounds.Y + headerHeight);
            }

            using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                new Point(bounds.X + 12, bounds.Y + 8),
                new Point(bounds.X + 16, bounds.Y + 26),
                ElectricCyan, VicePink))
            {
                g.FillRectangle(accentBrush, bounds.X + 12, bounds.Y + 8, 4, 18);
            }

            string clean = (stackString ?? "").Replace("ε", "").Trim();
            int count = clean.Length;

            using (Font titleFont = new Font("Bahnschrift", 9.5f, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(Color.White))
            {
                g.DrawString("PILA AUXILIAR (LIFO)", titleFont, tb, bounds.X + 24, bounds.Y + 9);
            }

            // HUD Counter Badge: ELEMENTOS: X
            string countText = string.Format("ELEMENTOS: {0}", count);
            using (Font countFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            {
                SizeF cSz = g.MeasureString(countText, countFont);
                float cx = bounds.Right - cSz.Width - 22;
                float cy = bounds.Y + 7;
                RectangleF pillR = new RectangleF(cx - 8, cy, cSz.Width + 16, 20);
                using (GraphicsPath pp = CreateBeveledPath(pillR, 5))
                using (SolidBrush cBg = new SolidBrush(Color.FromArgb(230, 18, 10, 36)))
                using (Pen cPen = new Pen(ElectricCyan, 1.2f))
                using (SolidBrush cText = new SolidBrush(ElectricCyan))
                {
                    g.FillPath(cBg, pp);
                    g.DrawPath(cPen, pp);
                    g.DrawString(countText, countFont, cText, cx, cy + 2);
                }
            }

            // Card border (1.5px VicePink -> ElectricCyan)
            using (LinearGradientBrush cardGrad = new LinearGradientBrush(bounds, ElectricCyan, VicePink, 35f))
            using (Pen borderPen = new Pen(cardGrad, 1.5f))
            {
                g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            int stackBoxWidth = Math.Min(136, bounds.Width - 120);
            int stackBoxLeft = bounds.X + (bounds.Width - stackBoxWidth) / 2 - 10;
            int stackBottom = bounds.Bottom - 16;
            int stackTop = bounds.Y + headerHeight + 18;
            int cellHeight = 26;

            using (SolidBrush bucketFill = new SolidBrush(Color.FromArgb(185, 9, 4, 24)))
            {
                g.FillRectangle(bucketFill, stackBoxLeft + 2, stackTop, stackBoxWidth - 4, stackBottom - stackTop);
            }

            // Outer glow on U-shaped stack walls
            using (Pen glowBucket = new Pen(Color.FromArgb(55, 0, 240, 255), 8f))
            {
                g.DrawLine(glowBucket, stackBoxLeft, stackTop, stackBoxLeft, stackBottom);
                g.DrawLine(glowBucket, stackBoxLeft, stackBottom, stackBoxLeft + stackBoxWidth, stackBottom);
                g.DrawLine(glowBucket, stackBoxLeft + stackBoxWidth, stackTop, stackBoxLeft + stackBoxWidth, stackBottom);
            }

            // Thick Electric Cyan walls
            using (Pen bucketPen = new Pen(ElectricCyan, 2.8f))
            {
                g.DrawLine(bucketPen, stackBoxLeft, stackTop, stackBoxLeft, stackBottom);
                g.DrawLine(bucketPen, stackBoxLeft, stackBottom, stackBoxLeft + stackBoxWidth, stackBottom);
                g.DrawLine(bucketPen, stackBoxLeft + stackBoxWidth, stackTop, stackBoxLeft + stackBoxWidth, stackBottom);
            }

            if (count == 0)
            {
                using (Font emptyFont = new Font("Consolas", 9.5f, FontStyle.Italic))
                using (SolidBrush eb = new SolidBrush(Color.FromArgb(160, 140, 195)))
                {
                    string msg = "( Pila vacía / ε )";
                    SizeF sz = g.MeasureString(msg, emptyFont);
                    g.DrawString(msg, emptyFont, eb, stackBoxLeft + (stackBoxWidth - sz.Width) / 2f, stackBottom - 34);
                }
                return;
            }

            int maxVisible = Math.Max(1, (stackBottom - stackTop) / cellHeight);
            int displayCount = Math.Min(count, maxVisible);

            for (int i = 0; i < displayCount; i++)
            {
                int charIndex = clean.Length - 1 - i;
                char c = clean[charIndex];

                int cellY = stackBottom - ((i + 1) * cellHeight);
                RectangleF cellRect = new RectangleF(stackBoxLeft + 5, cellY + 2, stackBoxWidth - 10, cellHeight - 4);

                bool isTop = (charIndex == 0);

                // 'a' = Vice Pink gradient, 'b' = Electric Cyan gradient
                Color gStart = (c == 'a') ? VicePink : ElectricCyan;
                Color gEnd = (c == 'a') ? Color.FromArgb(160, 20, 90) : Color.FromArgb(0, 130, 175);
                Color bCol = (c == 'a') ? Color.FromArgb(255, 130, 190) : Color.FromArgb(150, 248, 255);

                using (GraphicsPath cp = CreateRoundedRect(cellRect, 5))
                using (LinearGradientBrush fill = new LinearGradientBrush(cellRect, gStart, gEnd, 0f))
                using (Pen cellPen = new Pen(isTop ? SunsetGold : bCol, isTop ? 2f : 1.2f))
                {
                    g.FillPath(fill, cp);
                    g.DrawPath(cellPen, cp);
                }

                using (Font cf = new Font("Consolas", 11.5f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush((c == 'b') ? BgMidnight : Color.White))
                {
                    SizeF sz = g.MeasureString(c.ToString(), cf);
                    g.DrawString(c.ToString(), cf, textBrush, cellRect.X + (cellRect.Width - sz.Width) / 2f, cellRect.Y + (cellRect.Height - sz.Height) / 2f);
                }

                // ◄ TOPE in Sunset Gold (#FFAE00) pointing to the top element
                if (isTop)
                {
                    using (Font topFont = new Font("Consolas", 8.5f, FontStyle.Bold))
                    using (SolidBrush topBrush = new SolidBrush(SunsetGold))
                    {
                        g.DrawString("◄ TOPE", topFont, topBrush, stackBoxLeft + stackBoxWidth + 8, cellY + cellHeight / 2 - 7);
                    }
                }
            }

            if (count > maxVisible)
            {
                using (Font moreFont = new Font("Consolas", 8f, FontStyle.Bold))
                using (SolidBrush mb = new SolidBrush(SunsetGold))
                {
                    g.DrawString(string.Format("+{0} más...", count - maxVisible), moreFont, mb, stackBoxLeft, stackTop - 16);
                }
            }
        }
    }
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AutomataPilaPalindromos
{
    public class AutomatonRenderer
    {
        // Ultra-Luxury Bioluminescent Palette (inspired by MEDICATION_DEMO_V1)
        private static readonly Color ColorBg = Color.FromArgb(3, 7, 18);             // #030712
        private static readonly Color ColorHeaderBg = Color.FromArgb(7, 15, 30);      // #070f1e
        private static readonly Color ColorCardBorder = Color.FromArgb(32, 68, 102);  // rgba(56,189,248,0.22)
        private static readonly Color ColorGridLine = Color.FromArgb(12, 56, 189, 248);

        // State Colors: s = Cyan/Indigo, f = Emerald/Teal
        private static readonly Color ColorCyanBright = Color.FromArgb(0, 242, 254);  // #00f2fe
        private static readonly Color ColorCyan = Color.FromArgb(56, 189, 248);       // #38bdf8
        private static readonly Color ColorEmerald = Color.FromArgb(52, 211, 153);    // #34d399
        private static readonly Color ColorTeal = Color.FromArgb(45, 212, 191);       // #2dd4bf
        private static readonly Color ColorPurple = Color.FromArgb(192, 132, 252);    // #c084fc
        private static readonly Color ColorIndigo = Color.FromArgb(99, 102, 241);     // #6366f1
        private static readonly Color ColorAmber = Color.FromArgb(251, 191, 36);      // #fbbf24
        private static readonly Color ColorRose = Color.FromArgb(251, 113, 133);      // #fb7185

        private static void DrawMultiColorAuroraBackdrop(Graphics g, Rectangle bounds)
        {
            using (SolidBrush bgBrush = new SolidBrush(ColorBg))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            // Aurora 1 (Top-Left: Cyan-Indigo)
            using (GraphicsPath p1 = new GraphicsPath())
            {
                p1.AddEllipse(bounds.X - bounds.Width / 4, bounds.Y - bounds.Height / 3, bounds.Width, bounds.Height);
                using (PathGradientBrush b1 = new PathGradientBrush(p1))
                {
                    b1.CenterColor = Color.FromArgb(32, 0, 242, 254);
                    b1.SurroundColors = new Color[] { Color.FromArgb(0, 3, 7, 18) };
                    g.FillRectangle(b1, bounds);
                }
            }

            // Aurora 2 (Bottom-Right: Emerald-Teal)
            using (GraphicsPath p2 = new GraphicsPath())
            {
                p2.AddEllipse(bounds.X + bounds.Width / 4, bounds.Y + bounds.Height / 5, bounds.Width, bounds.Height);
                using (PathGradientBrush b2 = new PathGradientBrush(p2))
                {
                    b2.CenterColor = Color.FromArgb(28, 52, 211, 153);
                    b2.SurroundColors = new Color[] { Color.FromArgb(0, 3, 7, 18) };
                    g.FillRectangle(b2, bounds);
                }
            }

            // Aurora 3 (Center-Top: Purple-Rose subtle tint)
            using (GraphicsPath p3 = new GraphicsPath())
            {
                p3.AddEllipse(bounds.X + bounds.Width / 6, bounds.Y - bounds.Height / 6, (int)(bounds.Width * 0.7), (int)(bounds.Height * 0.8));
                using (PathGradientBrush b3 = new PathGradientBrush(p3))
                {
                    b3.CenterColor = Color.FromArgb(20, 192, 132, 252);
                    b3.SurroundColors = new Color[] { Color.FromArgb(0, 3, 7, 18) };
                    g.FillRectangle(b3, bounds);
                }
            }

            // Faint technical grid
            using (Pen gridPen = new Pen(ColorGridLine, 1))
            {
                int step = 38;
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
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            DrawMultiColorAuroraBackdrop(g, bounds);

            // Top Header Bar inside Diagram
            int headerHeight = 38;
            Rectangle headerRect = new Rectangle(bounds.X, bounds.Y, bounds.Width, headerHeight);
            using (SolidBrush hb = new SolidBrush(Color.FromArgb(220, 7, 15, 30)))
            {
                g.FillRectangle(hb, headerRect);
            }
            using (Pen sepPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawLine(sepPen, bounds.X, bounds.Y + headerHeight, bounds.Right, bounds.Y + headerHeight);
            }

            // Colorful gradient accent bar
            using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                new Point(bounds.X + 12, bounds.Y + 10),
                new Point(bounds.X + 16, bounds.Y + 28),
                ColorCyanBright, ColorEmerald))
            {
                g.FillRectangle(accentBrush, bounds.X + 12, bounds.Y + 10, 4, 18);
            }

            using (Font titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
            {
                g.DrawString("AUTÓMATA DE PILA  M = (K, Σ, Γ, Δ, s, F)", titleFont, titleBrush, bounds.X + 24, bounds.Y + 10);
            }

            // Active State Gradient Pill in header
            if (!string.IsNullOrEmpty(currentState))
            {
                bool isF = (currentState == "f");
                string stateBadge = "ESTADO ACTIVO: " + currentState.ToUpper();
                using (Font badgeFont = new Font("Consolas", 9f, FontStyle.Bold))
                {
                    SizeF bSz = g.MeasureString(stateBadge, badgeFont);
                    float bx = bounds.Right - bSz.Width - 24;
                    float by = bounds.Y + 8;
                    RectangleF pillR = new RectangleF(bx - 8, by, bSz.Width + 16, 22);

                    using (GraphicsPath pillPath = CreateRoundedRect(pillR, 11))
                    using (LinearGradientBrush pillFill = new LinearGradientBrush(
                        pillR,
                        isF ? Color.FromArgb(6, 78, 59) : Color.FromArgb(12, 74, 110),
                        isF ? Color.FromArgb(17, 94, 89) : Color.FromArgb(49, 46, 129),
                        0f))
                    using (Pen pillPen = new Pen(isF ? ColorEmerald : ColorCyanBright, 1.3f))
                    using (SolidBrush bText = new SolidBrush(Color.White))
                    {
                        g.FillPath(pillFill, pillPath);
                        g.DrawPath(pillPen, pillPath);
                        g.DrawString(stateBadge, badgeFont, bText, bx, by + 3);
                    }
                }
            }

            // Outer Card Border
            using (Pen borderPen = new Pen(ColorCardBorder, 1))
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

            // 1. Initial Arrow into State S
            using (Pen initPen = new Pen(ColorCyan, 2.8f))
            {
                initPen.CustomEndCap = new AdjustableArrowCap(6, 6);
                Point pStart = new Point(rectS.Left - 66, centerS.Y);
                Point pEnd = new Point(rectS.Left, centerS.Y);
                g.DrawLine(initPen, pStart, pEnd);
            }

            using (Font startFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            {
                string sText = "INICIO";
                SizeF sSz = g.MeasureString(sText, startFont);
                float sx = rectS.Left - 62;
                float sy = centerS.Y - sSz.Height - 9;
                RectangleF sRect = new RectangleF(sx - 5, sy - 2, sSz.Width + 10, sSz.Height + 4);
                using (GraphicsPath sp = CreateRoundedRect(sRect, 6))
                using (SolidBrush sfBg = new SolidBrush(Color.FromArgb(15, 30, 54)))
                using (Pen sfPen = new Pen(ColorCyan, 1))
                using (SolidBrush sfBrush = new SolidBrush(ColorCyan))
                {
                    g.FillPath(sfBg, sp);
                    g.DrawPath(sfPen, sp);
                    g.DrawString(sText, startFont, sfBrush, sx, sy);
                }
            }

            // 2. Loop Transitions on State S (Colorful: 1=Cyan, 2=Purple)
            DrawColorfulLoop(g, centerS, radius, -24, "1: a/ε/a", activeTransition == ActiveTransition.LoopS_A, ColorCyanBright, ColorIndigo);
            DrawColorfulLoop(g, centerS, radius, +24, "2: b/ε/b", activeTransition == ActiveTransition.LoopS_B, ColorPurple, ColorIndigo);

            // 3. Central Transition Arrow from S to F (3: ε/ε/ε in Amber-Gold / Cyan gradient)
            bool isEpsActive = (activeTransition == ActiveTransition.Transition_Eps);
            if (isEpsActive)
            {
                using (Pen glowLine = new Pen(Color.FromArgb(80, 251, 191, 36), 11f))
                {
                    g.DrawLine(glowLine, new Point(rectS.Right, centerS.Y), new Point(rectF.Left, centerF.Y));
                }
            }

            using (LinearGradientBrush arrowGrad = new LinearGradientBrush(
                new Point(rectS.Right, centerS.Y), new Point(rectF.Left, centerF.Y),
                isEpsActive ? ColorAmber : ColorCyan,
                isEpsActive ? ColorEmerald : ColorTeal))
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
                using (LinearGradientBrush pillFill = new LinearGradientBrush(
                    pillR,
                    isEpsActive ? ColorAmber : Color.FromArgb(15, 28, 48),
                    isEpsActive ? Color.FromArgb(245, 158, 11) : Color.FromArgb(20, 40, 68),
                    0f))
                using (Pen pillPen = new Pen(isEpsActive ? Color.White : ColorAmber, isEpsActive ? 2f : 1.1f))
                using (SolidBrush textBrush = new SolidBrush(isEpsActive ? Color.FromArgb(3, 7, 18) : ColorAmber))
                {
                    g.FillPath(pillFill, pp);
                    g.DrawPath(pillPen, pp);
                    g.DrawString(epsText, fontLabel, textBrush, labelX, labelY);
                }
            }

            // 4. Loop Transitions on State F (Colorful: 4=Rose, 5=Emerald)
            DrawColorfulLoop(g, centerF, radius, -24, "4: b/b/ε", activeTransition == ActiveTransition.LoopF_B, ColorRose, ColorPurple);
            DrawColorfulLoop(g, centerF, radius, +24, "5: a/a/ε", activeTransition == ActiveTransition.LoopF_A, ColorEmerald, ColorTeal);

            // 5. Draw State S (Cyan / Indigo Gradient)
            bool isSActive = (currentState == "s");
            DrawGradientStateCircle(g, rectS, centerS, "s", isSActive, false, ColorCyanBright, ColorIndigo);

            // 6. Draw State F (Emerald / Teal Gradient - Double Circle)
            bool isFActive = (currentState == "f");
            DrawGradientStateCircle(g, rectF, centerF, "f", isFActive, true, ColorEmerald, ColorCyanBright);

            // ==========================================
            // FOOTER BAR: Formalization + Live DI
            // ==========================================
            int footerY = bounds.Bottom - footerHeight;
            using (SolidBrush fb = new SolidBrush(Color.FromArgb(230, 7, 15, 30)))
            {
                g.FillRectangle(fb, bounds.X + 1, footerY, bounds.Width - 2, footerHeight - 1);
            }
            using (Pen sepPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawLine(sepPen, bounds.X, footerY, bounds.Right, footerY);
            }

            string formalText = "K={s,f}  Σ={a,b}  Γ={a,b}  F={f}";
            using (Font fFont = new Font("Consolas", 8.5f, FontStyle.Regular))
            using (SolidBrush fBrush = new SolidBrush(Color.FromArgb(148, 163, 184)))
            {
                g.DrawString(formalText, fFont, fBrush, bounds.X + 14, footerY + 11);
            }

            string diText = string.IsNullOrEmpty(instantaneousDesc) ? "DI: [[s, ε, ε]]" : ("DI: " + instantaneousDesc);
            using (Font diFont = new Font("Consolas", 9.5f, FontStyle.Bold))
            using (SolidBrush diBrush = new SolidBrush(ColorCyanBright))
            {
                SizeF diSz = g.MeasureString(diText, diFont);
                g.DrawString(diText, diFont, diBrush, bounds.Right - diSz.Width - 16, footerY + 10);
            }
        }

        private static void DrawGradientStateCircle(Graphics g, Rectangle rect, Point center, string label, bool isActive, bool isFinal, Color c1, Color c2)
        {
            if (isActive)
            {
                using (Pen glowOuter = new Pen(Color.FromArgb(42, c1.R, c1.G, c1.B), 14f))
                {
                    g.DrawEllipse(glowOuter, rect.X - 6, rect.Y - 6, rect.Width + 12, rect.Height + 12);
                }
                using (Pen glowInner = new Pen(Color.FromArgb(110, c1.R, c1.G, c1.B), 5.5f))
                {
                    g.DrawEllipse(glowInner, rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
                }
            }

            Color fillTop = isActive ? Color.FromArgb(20, 56, 82) : Color.FromArgb(10, 20, 36);
            Color fillBot = isActive ? Color.FromArgb(14, 34, 64) : Color.FromArgb(7, 15, 30);

            using (LinearGradientBrush fillBrush = new LinearGradientBrush(rect, fillTop, fillBot, 45f))
            using (LinearGradientBrush strokeBrush = new LinearGradientBrush(rect, isActive ? c1 : Color.FromArgb(140, c1), isActive ? c2 : Color.FromArgb(120, c2), 45f))
            using (Pen strokePen = new Pen(strokeBrush, isActive ? 3.8f : 2.5f))
            {
                g.FillEllipse(fillBrush, rect);
                g.DrawEllipse(strokePen, rect);

                if (isFinal)
                {
                    int innerMargin = 8;
                    Rectangle rectInner = new Rectangle(rect.X + innerMargin, rect.Y + innerMargin, rect.Width - innerMargin * 2, rect.Height - innerMargin * 2);
                    g.DrawEllipse(strokePen, rectInner);
                }
            }

            using (Font stateFont = new Font("Georgia", 22f, FontStyle.Italic | FontStyle.Bold))
            using (SolidBrush fontBrush = new SolidBrush(isActive ? Color.White : Color.FromArgb(226, 232, 240)))
            {
                SizeF sz = g.MeasureString(label, stateFont);
                g.DrawString(label, stateFont, fontBrush, center.X - sz.Width / 2f + 1, center.Y - sz.Height / 2f);
            }
        }

        private static void DrawColorfulLoop(Graphics g, Point center, int radius, int xOffset, string label, bool isActive, Color accent1, Color accent2)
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
                using (Pen glowLoop = new Pen(Color.FromArgb(75, accent1.R, accent1.G, accent1.B), 9f))
                {
                    g.DrawBezier(glowLoop, pStart, c1, c2, pEnd);
                }
            }

            Color lineCol = isActive ? accent1 : Color.FromArgb(145, accent1.R, accent1.G, accent1.B);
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
                using (LinearGradientBrush pBg = new LinearGradientBrush(
                    pillR,
                    isActive ? accent1 : Color.FromArgb(12, 24, 44),
                    isActive ? accent2 : Color.FromArgb(15, 30, 54),
                    0f))
                using (Pen pPen = new Pen(isActive ? Color.White : Color.FromArgb(160, accent1), isActive ? 1.8f : 1.1f))
                using (SolidBrush textBrush = new SolidBrush(isActive ? Color.FromArgb(3, 7, 18) : accent1))
                {
                    g.FillPath(pBg, pp);
                    g.DrawPath(pPen, pp);
                    g.DrawString(label, font, textBrush, lx, ly);
                }
            }
        }

        public static void RenderStack(Graphics g, Rectangle bounds, string stackString)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            DrawMultiColorAuroraBackdrop(g, bounds);

            int headerHeight = 34;
            Rectangle headerRect = new Rectangle(bounds.X, bounds.Y, bounds.Width, headerHeight);
            using (SolidBrush hb = new SolidBrush(Color.FromArgb(220, 7, 15, 30)))
            {
                g.FillRectangle(hb, headerRect);
            }
            using (Pen sepPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawLine(sepPen, bounds.X, bounds.Y + headerHeight, bounds.Right, bounds.Y + headerHeight);
            }

            // Purple-to-Rose gradient accent bar
            using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                new Point(bounds.X + 12, bounds.Y + 8),
                new Point(bounds.X + 16, bounds.Y + 26),
                ColorPurple, ColorRose))
            {
                g.FillRectangle(accentBrush, bounds.X + 12, bounds.Y + 8, 4, 18);
            }

            string clean = (stackString ?? "").Replace("ε", "").Trim();
            int count = clean.Length;

            using (Font titleFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(Color.FromArgb(248, 250, 252)))
            {
                g.DrawString("PILA AUXILIAR (LIFO)", titleFont, tb, bounds.X + 24, bounds.Y + 9);
            }

            string countText = string.Format("ELEMENTOS: {0}", count);
            using (Font countFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            {
                SizeF cSz = g.MeasureString(countText, countFont);
                float cx = bounds.Right - cSz.Width - 22;
                float cy = bounds.Y + 7;
                RectangleF pillR = new RectangleF(cx - 7, cy, cSz.Width + 14, 20);
                using (GraphicsPath pp = CreateRoundedRect(pillR, 10))
                using (SolidBrush cBg = new SolidBrush(Color.FromArgb(15, 30, 54)))
                using (Pen cPen = new Pen(ColorPurple, 1))
                using (SolidBrush cText = new SolidBrush(ColorPurple))
                {
                    g.FillPath(cBg, pp);
                    g.DrawPath(cPen, pp);
                    g.DrawString(countText, countFont, cText, cx, cy + 2);
                }
            }

            using (Pen borderPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            int stackBoxWidth = Math.Min(132, bounds.Width - 110);
            int stackBoxLeft = bounds.X + (bounds.Width - stackBoxWidth) / 2 + 18;
            int stackBottom = bounds.Bottom - 16;
            int stackTop = bounds.Y + headerHeight + 18;
            int cellHeight = 26;

            using (SolidBrush bucketFill = new SolidBrush(Color.FromArgb(190, 7, 15, 30)))
            {
                g.FillRectangle(bucketFill, stackBoxLeft + 2, stackTop, stackBoxWidth - 4, stackBottom - stackTop);
            }

            // Gradient U-shape container
            using (LinearGradientBrush bucketGrad = new LinearGradientBrush(
                new Rectangle(stackBoxLeft, stackTop, stackBoxWidth, Math.Max(10, stackBottom - stackTop)),
                ColorCyan, ColorEmerald, 90f))
            using (Pen bucketPen = new Pen(bucketGrad, 2.8f))
            {
                g.DrawLine(bucketPen, stackBoxLeft, stackTop, stackBoxLeft, stackBottom);
                g.DrawLine(bucketPen, stackBoxLeft, stackBottom, stackBoxLeft + stackBoxWidth, stackBottom);
                g.DrawLine(bucketPen, stackBoxLeft + stackBoxWidth, stackTop, stackBoxLeft + stackBoxWidth, stackBottom);
            }

            if (count == 0)
            {
                using (Font emptyFont = new Font("Consolas", 9.5f, FontStyle.Italic))
                using (SolidBrush eb = new SolidBrush(Color.FromArgb(100, 116, 139)))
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
                RectangleF cellRect = new RectangleF(stackBoxLeft + 4, cellY + 2, stackBoxWidth - 8, cellHeight - 4);

                bool isTop = (charIndex == 0);

                // 'a' = Cyan-to-Indigo gradient, 'b' = Purple-to-Rose gradient
                Color gStart = (c == 'a') ? Color.FromArgb(14, 116, 144) : Color.FromArgb(126, 34, 206);
                Color gEnd = (c == 'a') ? Color.FromArgb(49, 46, 129) : Color.FromArgb(190, 18, 60);
                Color bCol = (c == 'a') ? ColorCyanBright : ColorRose;

                using (GraphicsPath cp = CreateRoundedRect(cellRect, 5))
                using (LinearGradientBrush fill = new LinearGradientBrush(cellRect, gStart, gEnd, 0f))
                using (Pen cellPen = new Pen(isTop ? Color.White : bCol, isTop ? 1.8f : 1.2f))
                {
                    g.FillPath(fill, cp);
                    g.DrawPath(cellPen, cp);
                }

                using (Font cf = new Font("Consolas", 11.5f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    SizeF sz = g.MeasureString(c.ToString(), cf);
                    g.DrawString(c.ToString(), cf, textBrush, cellRect.X + (cellRect.Width - sz.Width) / 2f, cellRect.Y + (cellRect.Height - sz.Height) / 2f);
                }

                if (isTop)
                {
                    using (Pen pointerPen = new Pen(ColorEmerald, 2.4f))
                    {
                        pointerPen.CustomEndCap = new AdjustableArrowCap(4.5f, 4.5f);
                        Point p1 = new Point(stackBoxLeft - 20, cellY + cellHeight / 2);
                        Point p2 = new Point(stackBoxLeft - 2, cellY + cellHeight / 2);
                        g.DrawLine(pointerPen, p1, p2);
                    }

                    using (Font topFont = new Font("Consolas", 8f, FontStyle.Bold))
                    using (SolidBrush topBrush = new SolidBrush(ColorEmerald))
                    {
                        g.DrawString("TOPE", topFont, topBrush, stackBoxLeft - 54, cellY + cellHeight / 2 - 6);
                    }
                }
            }

            if (count > maxVisible)
            {
                using (Font moreFont = new Font("Consolas", 8f, FontStyle.Bold))
                using (SolidBrush mb = new SolidBrush(ColorCyan))
                {
                    g.DrawString(string.Format("+{0} más...", count - maxVisible), moreFont, mb, stackBoxLeft, stackTop - 16);
                }
            }
        }
    }
}

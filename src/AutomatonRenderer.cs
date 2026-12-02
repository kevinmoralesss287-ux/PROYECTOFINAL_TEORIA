using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AutomataPilaPalindromos
{
    public class AutomatonRenderer
    {
        // Proyecto Nácar Theme Palette (Dark Abyssal & Bioluminescent Cyan)
        private static readonly Color ColorBgDeep = Color.FromArgb(5, 13, 20);        // #050D14
        private static readonly Color ColorHeaderBg = Color.FromArgb(9, 23, 36);      // #091724
        private static readonly Color ColorCardBorder = Color.FromArgb(26, 56, 76);   // #1A384C
        private static readonly Color ColorGridLine = Color.FromArgb(14, 184, 236, 255);

        private static readonly Color ColorNodeDefault = Color.FromArgb(12, 28, 42);  // #0C1C2A
        private static readonly Color ColorNodeBorder = Color.FromArgb(74, 122, 150);
        private static readonly Color ColorNodeText = Color.FromArgb(216, 236, 246);  // #D8ECF6

        private static readonly Color ColorNodeActive = Color.FromArgb(14, 52, 76);
        private static readonly Color ColorNodeActiveBorder = Color.FromArgb(124, 224, 244); // #7CE0F4
        private static readonly Color ColorNodeActiveText = Color.FromArgb(255, 255, 255);

        private static readonly Color ColorArrowDefault = Color.FromArgb(92, 140, 168);
        private static readonly Color ColorArrowActive = Color.FromArgb(124, 224, 244); // #7CE0F4

        private static void DrawAbyssalBackdrop(Graphics g, Rectangle bounds)
        {
            using (SolidBrush bgBrush = new SolidBrush(ColorBgDeep))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            // Subtle radial aurora glow in center
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(bounds.X - bounds.Width / 4, bounds.Y - bounds.Height / 4, (int)(bounds.Width * 1.5), (int)(bounds.Height * 1.5));
                using (PathGradientBrush pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(30, 86, 200, 224);
                    pgb.SurroundColors = new Color[] { Color.FromArgb(0, 5, 13, 20) };
                    g.FillRectangle(pgb, bounds);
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

        public static void RenderDiagram(Graphics g, Rectangle bounds, string currentState, ActiveTransition activeTransition, string instantaneousDesc)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            DrawAbyssalBackdrop(g, bounds);

            // Top Header Bar inside Diagram
            int headerHeight = 36;
            Rectangle headerRect = new Rectangle(bounds.X, bounds.Y, bounds.Width, headerHeight);
            using (SolidBrush hb = new SolidBrush(ColorHeaderBg))
            {
                g.FillRectangle(hb, headerRect);
            }
            using (Pen sepPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawLine(sepPen, bounds.X, bounds.Y + headerHeight, bounds.Right, bounds.Y + headerHeight);
            }

            // Nacre accent bar
            using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                new Point(bounds.X + 12, bounds.Y + 10),
                new Point(bounds.X + 15, bounds.Y + 26),
                Color.FromArgb(255, 255, 255),
                Color.FromArgb(86, 200, 224)))
            {
                g.FillRectangle(accentBrush, bounds.X + 12, bounds.Y + 10, 3, 16);
            }

            using (Font titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(216, 236, 246)))
            {
                g.DrawString("AUTÓMATA DE PILA  M = (K, Σ, Γ, Δ, s, F)", titleFont, titleBrush, bounds.X + 22, bounds.Y + 9);
            }

            // Status Indicator in header
            if (!string.IsNullOrEmpty(currentState))
            {
                string stateBadge = "ESTADO ACTIVO: " + currentState.ToUpper();
                using (Font badgeFont = new Font("Consolas", 9f, FontStyle.Bold))
                using (SolidBrush bBg = new SolidBrush(Color.FromArgb(14, 52, 74)))
                using (Pen bPen = new Pen(Color.FromArgb(124, 224, 244), 1))
                using (SolidBrush bText = new SolidBrush(Color.FromArgb(184, 236, 255)))
                {
                    SizeF bSz = g.MeasureString(stateBadge, badgeFont);
                    float bx = bounds.Right - bSz.Width - 20;
                    float by = bounds.Y + 7;
                    g.FillRectangle(bBg, bx - 6, by, bSz.Width + 12, 22);
                    g.DrawRectangle(bPen, bx - 6, by, bSz.Width + 12, 22);
                    g.DrawString(stateBadge, badgeFont, bText, bx, by + 3);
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
            int footerHeight = 36;
            int contentTop = bounds.Y + headerHeight;
            int contentHeight = bounds.Height - headerHeight - footerHeight;
            int centerY = contentTop + (int)(contentHeight * 0.56f);

            // Large responsive radius
            int radius = Math.Max(42, Math.Min(56, Math.Min(bounds.Width / 10, contentHeight / 5)));
            int diameter = radius * 2;

            int marginX = Math.Max(110, (int)(bounds.Width * 0.24f));
            int stateSX = bounds.X + marginX;
            int stateFX = bounds.Right - marginX;

            Point centerS = new Point(stateSX, centerY);
            Point centerF = new Point(stateFX, centerY);

            Rectangle rectS = new Rectangle(centerS.X - radius, centerS.Y - radius, diameter, diameter);
            Rectangle rectF = new Rectangle(centerF.X - radius, centerF.Y - radius, diameter, diameter);

            // 1. Initial Arrow into State S (V-style / arrow from slide)
            using (Pen initPen = new Pen(ColorArrowDefault, 2.8f))
            {
                initPen.CustomEndCap = new AdjustableArrowCap(6, 6);
                Point pStart = new Point(rectS.Left - 66, centerS.Y);
                Point pEnd = new Point(rectS.Left, centerS.Y);
                g.DrawLine(initPen, pStart, pEnd);
            }

            using (Font startFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            using (SolidBrush sfBrush = new SolidBrush(Color.FromArgb(184, 236, 255)))
            using (SolidBrush sfBg = new SolidBrush(Color.FromArgb(12, 28, 42)))
            using (Pen sfPen = new Pen(Color.FromArgb(46, 86, 112), 1))
            {
                string sText = "INICIO";
                SizeF sSz = g.MeasureString(sText, startFont);
                float sx = rectS.Left - 60;
                float sy = centerS.Y - sSz.Height - 8;
                g.FillRectangle(sfBg, sx - 4, sy - 2, sSz.Width + 8, sSz.Height + 4);
                g.DrawRectangle(sfPen, sx - 4, sy - 2, sSz.Width + 8, sSz.Height + 4);
                g.DrawString(sText, startFont, sfBrush, sx, sy);
            }

            // 2. Loop Transitions on State S (Numbered 1 and 2 per slide trace)
            DrawModernLoop(g, centerS, radius, -24, "1: a/ε/a", activeTransition == ActiveTransition.LoopS_A);
            DrawModernLoop(g, centerS, radius, +24, "2: b/ε/b", activeTransition == ActiveTransition.LoopS_B);

            // 3. Central Transition Arrow from S to F (3: ε/ε/ε)
            bool isEpsActive = (activeTransition == ActiveTransition.Transition_Eps);
            Color epsColor = isEpsActive ? ColorArrowActive : ColorArrowDefault;
            float epsPenWidth = isEpsActive ? 4.0f : 2.8f;

            if (isEpsActive)
            {
                using (Pen glowLine = new Pen(Color.FromArgb(75, 124, 224, 244), 10f))
                {
                    g.DrawLine(glowLine, new Point(rectS.Right, centerS.Y), new Point(rectF.Left, centerF.Y));
                }
            }

            using (Pen epsPen = new Pen(epsColor, epsPenWidth))
            {
                epsPen.CustomEndCap = new AdjustableArrowCap(6, 6);
                Point p1 = new Point(rectS.Right, centerS.Y);
                Point p2 = new Point(rectF.Left, centerF.Y);
                g.DrawLine(epsPen, p1, p2);
            }

            using (Font fontLabel = new Font("Consolas", 11.5f, isEpsActive ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(isEpsActive ? Color.White : Color.FromArgb(184, 236, 255)))
            {
                string epsText = "3: ε/ε/ε";
                SizeF textSize = g.MeasureString(epsText, fontLabel);
                float labelX = (rectS.Right + rectF.Left) / 2.0f - (textSize.Width / 2.0f);
                float labelY = centerS.Y - textSize.Height - 12;

                using (SolidBrush pillBrush = new SolidBrush(isEpsActive ? Color.FromArgb(16, 62, 88) : Color.FromArgb(10, 25, 38)))
                using (Pen pillPen = new Pen(isEpsActive ? ColorArrowActive : Color.FromArgb(46, 86, 112), isEpsActive ? 2f : 1.2f))
                {
                    g.FillRectangle(pillBrush, labelX - 8, labelY - 3, textSize.Width + 16, textSize.Height + 6);
                    g.DrawRectangle(pillPen, labelX - 8, labelY - 3, textSize.Width + 16, textSize.Height + 6);
                }

                g.DrawString(epsText, fontLabel, textBrush, labelX, labelY);
            }

            // 4. Loop Transitions on State F (Numbered 4 and 5 per slide trace)
            DrawModernLoop(g, centerF, radius, -24, "4: b/b/ε", activeTransition == ActiveTransition.LoopF_B);
            DrawModernLoop(g, centerF, radius, +24, "5: a/a/ε", activeTransition == ActiveTransition.LoopF_A);

            // 5. Draw State S (Large Circle)
            bool isSActive = (currentState == "s");
            DrawStateCircle(g, rectS, centerS, "s", isSActive, false);

            // 6. Draw State F (Large Double Circle - Final State)
            bool isFActive = (currentState == "f");
            DrawStateCircle(g, rectF, centerF, "f", isFActive, true);

            // ==========================================
            // FOOTER BAR: Formalization + Live DI [[estado, por_leer, pila]]
            // ==========================================
            int footerY = bounds.Bottom - footerHeight;
            using (SolidBrush fb = new SolidBrush(ColorHeaderBg))
            {
                g.FillRectangle(fb, bounds.X + 1, footerY, bounds.Width - 2, footerHeight - 1);
            }
            using (Pen sepPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawLine(sepPen, bounds.X, footerY, bounds.Right, footerY);
            }

            string formalText = "K={s,f}  Σ={a,b}  Γ={a,b}  F={f}";
            using (Font fFont = new Font("Consolas", 8.5f, FontStyle.Regular))
            using (SolidBrush fBrush = new SolidBrush(Color.FromArgb(130, 175, 200)))
            {
                g.DrawString(formalText, fFont, fBrush, bounds.X + 14, footerY + 10);
            }

            string diText = string.IsNullOrEmpty(instantaneousDesc) ? "DI: [[s, ε, ε]]" : ("DI: " + instantaneousDesc);
            using (Font diFont = new Font("Consolas", 9.5f, FontStyle.Bold))
            using (SolidBrush diBrush = new SolidBrush(Color.FromArgb(124, 224, 244)))
            {
                SizeF diSz = g.MeasureString(diText, diFont);
                g.DrawString(diText, diFont, diBrush, bounds.Right - diSz.Width - 16, footerY + 9);
            }
        }

        private static void DrawStateCircle(Graphics g, Rectangle rect, Point center, string label, bool isActive, bool isFinal)
        {
            if (isActive)
            {
                using (Pen glowOuter = new Pen(Color.FromArgb(35, 124, 224, 244), 12f))
                {
                    g.DrawEllipse(glowOuter, rect.X - 5, rect.Y - 5, rect.Width + 10, rect.Height + 10);
                }
                using (Pen glowInner = new Pen(Color.FromArgb(95, 124, 224, 244), 5f))
                {
                    g.DrawEllipse(glowInner, rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
                }
            }

            using (SolidBrush fillBrush = new SolidBrush(isActive ? ColorNodeActive : ColorNodeDefault))
            using (Pen strokePen = new Pen(isActive ? ColorNodeActiveBorder : ColorNodeBorder, isActive ? 3.5f : 2.5f))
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
            using (SolidBrush fontBrush = new SolidBrush(isActive ? ColorNodeActiveText : ColorNodeText))
            {
                SizeF sz = g.MeasureString(label, stateFont);
                g.DrawString(label, stateFont, fontBrush, center.X - sz.Width / 2f + 1, center.Y - sz.Height / 2f);
            }
        }

        private static void DrawModernLoop(Graphics g, Point center, int radius, int xOffset, string label, bool isActive)
        {
            Color loopColor = isActive ? ColorArrowActive : ColorArrowDefault;
            float penWidth = isActive ? 3.6f : 2.3f;

            float baseAnchorX = center.X + xOffset;
            float dy = (float)Math.Sqrt(Math.Max(0, (radius * radius) - (xOffset * xOffset)));
            PointF pStart = new PointF(baseAnchorX - 10, center.Y - dy);
            PointF pEnd = new PointF(baseAnchorX + 10, center.Y - dy);

            int loopHeight = 76;
            PointF c1 = new PointF(baseAnchorX - 30, center.Y - dy - loopHeight);
            PointF c2 = new PointF(baseAnchorX + 30, center.Y - dy - loopHeight);

            if (isActive)
            {
                using (Pen glowLoop = new Pen(Color.FromArgb(70, 124, 224, 244), 8f))
                {
                    g.DrawBezier(glowLoop, pStart, c1, c2, pEnd);
                }
            }

            using (Pen loopPen = new Pen(loopColor, penWidth))
            {
                loopPen.CustomEndCap = new AdjustableArrowCap(5.5f, 5.5f);
                g.DrawBezier(loopPen, pStart, c1, c2, pEnd);
            }

            // Label pill above loop, shifted outward so left/right pills never overlap
            using (Font font = new Font("Consolas", 10f, isActive ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(isActive ? Color.White : Color.FromArgb(184, 236, 255)))
            {
                SizeF sz = g.MeasureString(label, font);
                float outwardShift = (xOffset < 0) ? -22f : 22f;
                float lx = baseAnchorX - (sz.Width / 2f) + outwardShift;
                float ly = center.Y - dy - loopHeight - sz.Height + 6;

                using (SolidBrush pBg = new SolidBrush(isActive ? Color.FromArgb(16, 62, 88) : Color.FromArgb(10, 25, 38)))
                using (Pen pPen = new Pen(isActive ? ColorArrowActive : Color.FromArgb(46, 86, 112), isActive ? 2f : 1.1f))
                {
                    g.FillRectangle(pBg, lx - 6, ly - 3, sz.Width + 12, sz.Height + 6);
                    g.DrawRectangle(pPen, lx - 6, ly - 3, sz.Width + 12, sz.Height + 6);
                }

                g.DrawString(label, font, textBrush, lx, ly);
            }
        }

        public static void RenderStack(Graphics g, Rectangle bounds, string stackString)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            DrawAbyssalBackdrop(g, bounds);

            // Header Bar inside Stack card
            int headerHeight = 32;
            Rectangle headerRect = new Rectangle(bounds.X, bounds.Y, bounds.Width, headerHeight);
            using (SolidBrush hb = new SolidBrush(ColorHeaderBg))
            {
                g.FillRectangle(hb, headerRect);
            }
            using (Pen sepPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawLine(sepPen, bounds.X, bounds.Y + headerHeight, bounds.Right, bounds.Y + headerHeight);
            }

            using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                new Point(bounds.X + 12, bounds.Y + 8),
                new Point(bounds.X + 15, bounds.Y + 24),
                Color.FromArgb(255, 255, 255),
                Color.FromArgb(86, 200, 224)))
            {
                g.FillRectangle(accentBrush, bounds.X + 12, bounds.Y + 8, 3, 16);
            }

            string clean = (stackString ?? "").Replace("ε", "").Trim();
            int count = clean.Length;

            using (Font titleFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(Color.FromArgb(216, 236, 246)))
            {
                g.DrawString("PILA AUXILIAR (LIFO)", titleFont, tb, bounds.X + 22, bounds.Y + 8);
            }

            // Count badge in header
            string countText = string.Format("ELEMENTOS: {0}", count);
            using (Font countFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            using (SolidBrush cBg = new SolidBrush(Color.FromArgb(12, 28, 42)))
            using (Pen cPen = new Pen(Color.FromArgb(46, 86, 112), 1))
            using (SolidBrush cText = new SolidBrush(Color.FromArgb(124, 224, 244)))
            {
                SizeF cSz = g.MeasureString(countText, countFont);
                float cx = bounds.Right - cSz.Width - 18;
                float cy = bounds.Y + 6;
                g.FillRectangle(cBg, cx - 6, cy, cSz.Width + 12, 20);
                g.DrawRectangle(cPen, cx - 6, cy, cSz.Width + 12, 20);
                g.DrawString(countText, countFont, cText, cx, cy + 2);
            }

            using (Pen borderPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            // Container bounds
            int stackBoxWidth = Math.Min(126, bounds.Width - 110);
            int stackBoxLeft = bounds.X + (bounds.Width - stackBoxWidth) / 2 + 18;
            int stackBottom = bounds.Bottom - 16;
            int stackTop = bounds.Y + headerHeight + 18;
            int cellHeight = 26;

            using (SolidBrush bucketFill = new SolidBrush(Color.FromArgb(180, 8, 20, 30)))
            {
                g.FillRectangle(bucketFill, stackBoxLeft + 2, stackTop, stackBoxWidth - 4, stackBottom - stackTop);
            }

            using (Pen bucketPen = new Pen(Color.FromArgb(86, 200, 224), 2.5f))
            {
                g.DrawLine(bucketPen, stackBoxLeft, stackTop, stackBoxLeft, stackBottom);
                g.DrawLine(bucketPen, stackBoxLeft, stackBottom, stackBoxLeft + stackBoxWidth, stackBottom);
                g.DrawLine(bucketPen, stackBoxLeft + stackBoxWidth, stackTop, stackBoxLeft + stackBoxWidth, stackBottom);
            }

            if (count == 0)
            {
                using (Font emptyFont = new Font("Consolas", 9.5f, FontStyle.Italic))
                using (SolidBrush eb = new SolidBrush(Color.FromArgb(95, 138, 163)))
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
                Rectangle cellRect = new Rectangle(stackBoxLeft + 4, cellY + 2, stackBoxWidth - 8, cellHeight - 4);

                bool isTop = (charIndex == 0);

                Color fillClr = (c == 'a') ? Color.FromArgb(14, 58, 82) : Color.FromArgb(46, 36, 16);
                Color borderClr = (c == 'a') ? Color.FromArgb(124, 224, 244) : Color.FromArgb(251, 191, 36);
                Color txtClr = (c == 'a') ? Color.FromArgb(224, 247, 255) : Color.FromArgb(254, 243, 199);

                using (SolidBrush fill = new SolidBrush(fillClr))
                using (Pen cellPen = new Pen(borderClr, isTop ? 2f : 1.3f))
                {
                    g.FillRectangle(fill, cellRect);
                    g.DrawRectangle(cellPen, cellRect);
                }

                using (Font cf = new Font("Consolas", 11.5f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(txtClr))
                {
                    SizeF sz = g.MeasureString(c.ToString(), cf);
                    g.DrawString(c.ToString(), cf, textBrush, cellRect.X + (cellRect.Width - sz.Width) / 2f, cellRect.Y + (cellRect.Height - sz.Height) / 2f);
                }

                if (isTop)
                {
                    using (Pen pointerPen = new Pen(Color.FromArgb(124, 224, 244), 2.2f))
                    {
                        pointerPen.CustomEndCap = new AdjustableArrowCap(4.5f, 4.5f);
                        Point p1 = new Point(stackBoxLeft - 20, cellY + cellHeight / 2);
                        Point p2 = new Point(stackBoxLeft - 2, cellY + cellHeight / 2);
                        g.DrawLine(pointerPen, p1, p2);
                    }

                    using (Font topFont = new Font("Consolas", 8f, FontStyle.Bold))
                    using (SolidBrush topBrush = new SolidBrush(Color.FromArgb(124, 224, 244)))
                    {
                        g.DrawString("TOPE", topFont, topBrush, stackBoxLeft - 54, cellY + cellHeight / 2 - 6);
                    }
                }
            }

            if (count > maxVisible)
            {
                using (Font moreFont = new Font("Consolas", 8f, FontStyle.Bold))
                using (SolidBrush mb = new SolidBrush(Color.FromArgb(184, 236, 255)))
                {
                    g.DrawString(string.Format("+{0} más...", count - maxVisible), moreFont, mb, stackBoxLeft, stackTop - 16);
                }
            }
        }
    }
}

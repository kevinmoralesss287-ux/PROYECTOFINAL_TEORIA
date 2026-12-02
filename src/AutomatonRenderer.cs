using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AutomataPilaPalindromos
{
    public class AutomatonRenderer
    {
        // =====================================================================
        // PALETA "LABORATORIO DE AUTÓMATAS" (Mockup Design)
        // =====================================================================
        public static readonly Color BgWindow = Color.FromArgb(11, 14, 23);         // #0B0E17
        public static readonly Color BgCard = Color.FromArgb(18, 21, 36);           // #121524
        public static readonly Color BgSurface = Color.FromArgb(23, 27, 46);        // #171B2E
        public static readonly Color BgInput = Color.FromArgb(14, 17, 29);          // #0E111D
        public static readonly Color BorderCard = Color.FromArgb(35, 40, 66);       // #232842

        public static readonly Color TextWhite = Color.FromArgb(248, 250, 252);     // #F8FAFC
        public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);     // #94A3B8
        public static readonly Color TextDim = Color.FromArgb(100, 116, 139);       // #64748B

        public static readonly Color AccentCyan = Color.FromArgb(34, 211, 238);     // #22D3EE
        public static readonly Color AccentPink = Color.FromArgb(236, 38, 122);     // #EC267A
        public static readonly Color AccentGold = Color.FromArgb(245, 158, 11);     // #F59E0B
        public static readonly Color AccentEmerald = Color.FromArgb(16, 185, 129);  // #10B981
        public static readonly Color AccentRose = Color.FromArgb(239, 68, 68);      // #EF4444

        public static GraphicsPath CreateRoundedRect(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawRoundedCard(Graphics g, Rectangle bounds, Color fill, Color border, float radius)
        {
            RectangleF r = new RectangleF(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using (GraphicsPath p = CreateRoundedRect(r, radius))
            using (SolidBrush fb = new SolidBrush(fill))
            using (Pen bp = new Pen(border, 1.2f))
            {
                g.FillPath(fb, p);
                g.DrawPath(bp, p);
            }
        }

        public static void RenderDiagram(Graphics g, Rectangle bounds, string currentState, ActiveTransition activeTransition)
        {
            if (bounds.Width <= 20 || bounds.Height <= 20) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Window bg + Rounded Card
            using (SolidBrush wBg = new SolidBrush(BgWindow))
            {
                g.FillRectangle(wBg, bounds);
            }
            DrawRoundedCard(g, bounds, BgCard, BorderCard, 12f);

            // Header bar inside card
            // Cyan vertical bar + "3. Visualiza el autómata"
            using (SolidBrush barBrush = new SolidBrush(AccentCyan))
            {
                g.FillRectangle(barBrush, bounds.X + 16, bounds.Y + 15, 3, 15);
            }
            using (Font titleFont = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(TextWhite))
            {
                g.DrawString("3. Visualiza el autómata", titleFont, titleBrush, bounds.X + 26, bounds.Y + 12);
            }

            // Right pill: ESTADO: s / f
            string stateLabel = string.IsNullOrEmpty(currentState) ? "ESTADO: -" : ("ESTADO: " + currentState);
            using (Font badgeFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            {
                SizeF bSz = g.MeasureString(stateLabel, badgeFont);
                float bx = bounds.Right - bSz.Width - 26;
                float by = bounds.Y + 12;
                RectangleF pillR = new RectangleF(bx - 10, by, bSz.Width + 20, 22);
                Color pillCol = (currentState == "f") ? AccentGold : (currentState == "s" ? AccentPink : AccentCyan);

                using (GraphicsPath pp = CreateRoundedRect(pillR, 11))
                using (SolidBrush pBg = new SolidBrush(Color.FromArgb(20, 28, 48)))
                using (Pen pPen = new Pen(Color.FromArgb(90, pillCol), 1f))
                using (SolidBrush pTxt = new SolidBrush(AccentCyan))
                {
                    g.FillPath(pBg, pp);
                    g.DrawPath(pPen, pp);
                    g.DrawString(stateLabel, badgeFont, pTxt, bx, by + 3);
                }
            }

            // ==========================================
            // AUTOMATON DIAGRAM AREA
            // ==========================================
            int contentTop = bounds.Y + 46;
            int legendHeight = 34;
            int contentHeight = bounds.Height - 46 - legendHeight;
            int centerY = contentTop + (int)(contentHeight * 0.56f);

            int radius = Math.Max(34, Math.Min(46, Math.Min(bounds.Width / 12, contentHeight / 4)));
            int diameter = radius * 2;

            int marginX = Math.Max(105, (int)(bounds.Width * 0.25f));
            int stateSX = bounds.X + marginX;
            int stateFX = bounds.Right - marginX;

            Point centerS = new Point(stateSX, centerY);
            Point centerF = new Point(stateFX, centerY);

            Rectangle rectS = new Rectangle(centerS.X - radius, centerS.Y - radius, diameter, diameter);
            Rectangle rectF = new Rectangle(centerF.X - radius, centerF.Y - radius, diameter, diameter);

            // 1. INICIO arrow (Gold)
            using (Pen initPen = new Pen(AccentGold, 2.2f))
            {
                initPen.CustomEndCap = new AdjustableArrowCap(5, 5);
                g.DrawLine(initPen, new Point(rectS.Left - 52, centerS.Y), new Point(rectS.Left - 4, centerS.Y));
            }
            using (Font startFont = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (SolidBrush sfBrush = new SolidBrush(AccentGold))
            {
                g.DrawString("INICIO", startFont, sfBrush, rectS.Left - 54, centerS.Y - 22);
            }

            // 2. Loops on State S (Clean arched loops with pill labels)
            DrawCleanLoop(g, centerS, radius, -22, "1: a / ε → a", activeTransition == ActiveTransition.LoopS_A, AccentPink);
            DrawCleanLoop(g, centerS, radius, +22, "2: b / ε → b", activeTransition == ActiveTransition.LoopS_B, AccentCyan);

            // 3. Central Arrow S -> F (3: ε / ε → ε)
            bool isEpsActive = (activeTransition == ActiveTransition.Transition_Eps);
            Color epsLineCol = isEpsActive ? AccentGold : Color.FromArgb(90, 102, 138);
            using (Pen epsPen = new Pen(epsLineCol, isEpsActive ? 3f : 2f))
            {
                epsPen.CustomEndCap = new AdjustableArrowCap(5, 5);
                g.DrawLine(epsPen, new Point(rectS.Right + 4, centerS.Y), new Point(rectF.Left - 6, centerF.Y));
            }

            using (Font fontLabel = new Font("Consolas", 9.5f, isEpsActive ? FontStyle.Bold : FontStyle.Regular))
            {
                string epsText = "3: ε / ε → ε";
                SizeF textSize = g.MeasureString(epsText, fontLabel);
                float labelX = (rectS.Right + rectF.Left) / 2.0f - (textSize.Width / 2.0f);
                float labelY = centerS.Y - textSize.Height - 10;
                RectangleF pillR = new RectangleF(labelX - 10, labelY - 3, textSize.Width + 20, textSize.Height + 6);

                using (GraphicsPath pp = CreateRoundedRect(pillR, 12))
                using (SolidBrush pillFill = new SolidBrush(isEpsActive ? Color.FromArgb(48, 34, 12) : BgSurface))
                using (Pen pillPen = new Pen(isEpsActive ? AccentGold : Color.FromArgb(65, 76, 110), isEpsActive ? 1.6f : 1f))
                using (SolidBrush textBrush = new SolidBrush(isEpsActive ? AccentGold : TextMuted))
                {
                    g.FillPath(pillFill, pp);
                    g.DrawPath(pillPen, pp);
                    g.DrawString(epsText, fontLabel, textBrush, labelX, labelY);
                }
            }

            // 4. Loops on State F
            DrawCleanLoop(g, centerF, radius, -22, "4: b / b → ε", activeTransition == ActiveTransition.LoopF_B, AccentCyan);
            DrawCleanLoop(g, centerF, radius, +22, "5: a / a → ε", activeTransition == ActiveTransition.LoopF_A, AccentPink);

            // 5. State S (Pink Ring)
            DrawCleanStateCircle(g, rectS, centerS, "s", currentState == "s", false, AccentPink);

            // 6. State F (Double Gold Ring)
            DrawCleanStateCircle(g, rectF, centerF, "f", currentState == "f", true, AccentGold);

            // ==========================================
            // BOTTOM LEGEND ROW
            // ==========================================
            int legY = bounds.Bottom - 26;
            int lx = bounds.X + 20;
            lx = DrawLegendDot(g, lx, legY, AccentPink, "Estado de carga");
            lx = DrawLegendDot(g, lx + 28, legY, AccentGold, "Cambio de fase");
            DrawLegendDot(g, lx + 28, legY, AccentEmerald, "Estado final");
        }

        private static int DrawLegendDot(Graphics g, int x, int y, Color col, string label)
        {
            using (SolidBrush b = new SolidBrush(col))
            {
                g.FillEllipse(b, x, y + 4, 8, 8);
            }
            using (Font f = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            using (SolidBrush tb = new SolidBrush(TextMuted))
            {
                SizeF sz = g.MeasureString(label, f);
                g.DrawString(label, f, tb, x + 13, y);
                return x + 13 + (int)sz.Width;
            }
        }

        private static void DrawCleanStateCircle(Graphics g, Rectangle rect, Point center, string label, bool isActive, bool isFinal, Color ringCol)
        {
            if (isActive)
            {
                using (Pen glowPen = new Pen(Color.FromArgb(60, ringCol.R, ringCol.G, ringCol.B), 10f))
                {
                    g.DrawEllipse(glowPen, rect.X - 3, rect.Y - 3, rect.Width + 6, rect.Height + 6);
                }
            }

            using (SolidBrush fillBrush = new SolidBrush(isActive ? Color.FromArgb(30, 24, 48) : Color.FromArgb(16, 19, 32)))
            using (Pen strokePen = new Pen(isActive ? ringCol : Color.FromArgb(170, ringCol), isActive ? 2.8f : 1.8f))
            {
                g.FillEllipse(fillBrush, rect);
                g.DrawEllipse(strokePen, rect);

                if (isFinal)
                {
                    int m = 6;
                    Rectangle inner = new Rectangle(rect.X + m, rect.Y + m, rect.Width - m * 2, rect.Height - m * 2);
                    g.DrawEllipse(strokePen, inner);
                }
            }

            using (Font stateFont = new Font("Georgia", 20f, FontStyle.Italic | FontStyle.Bold))
            using (SolidBrush fontBrush = new SolidBrush(isActive ? Color.White : TextWhite))
            {
                SizeF sz = g.MeasureString(label, stateFont);
                g.DrawString(label, stateFont, fontBrush, center.X - sz.Width / 2f + 1, center.Y - sz.Height / 2f);
            }
        }

        private static void DrawCleanLoop(Graphics g, Point center, int radius, int xOffset, string label, bool isActive, Color pillColor)
        {
            float baseAnchorX = center.X + xOffset;
            float dy = (float)Math.Sqrt(Math.Max(0, (radius * radius) - (xOffset * xOffset)));
            PointF pStart = new PointF(baseAnchorX - 8, center.Y - dy);
            PointF pEnd = new PointF(baseAnchorX + 8, center.Y - dy);

            int loopHeight = 58;
            PointF c1 = new PointF(baseAnchorX - 24, center.Y - dy - loopHeight);
            PointF c2 = new PointF(baseAnchorX + 24, center.Y - dy - loopHeight);

            if (isActive)
            {
                using (Pen glowLoop = new Pen(Color.FromArgb(70, pillColor.R, pillColor.G, pillColor.B), 7f))
                {
                    g.DrawBezier(glowLoop, pStart, c1, c2, pEnd);
                }
            }

            using (Pen loopPen = new Pen(isActive ? pillColor : Color.FromArgb(110, pillColor.R, pillColor.G, pillColor.B), isActive ? 2.5f : 1.6f))
            {
                loopPen.CustomEndCap = new AdjustableArrowCap(4.5f, 4.5f);
                g.DrawBezier(loopPen, pStart, c1, c2, pEnd);
            }

            using (Font font = new Font("Consolas", 8.5f, isActive ? FontStyle.Bold : FontStyle.Regular))
            {
                SizeF sz = g.MeasureString(label, font);
                float outwardShift = (xOffset < 0) ? -28f : 28f;
                float lx = baseAnchorX - (sz.Width / 2f) + outwardShift;
                float ly = center.Y - dy - loopHeight - sz.Height + 6;
                RectangleF pillR = new RectangleF(lx - 8, ly - 3, sz.Width + 16, sz.Height + 6);

                using (GraphicsPath pp = CreateRoundedRect(pillR, 11))
                using (SolidBrush pBg = new SolidBrush(isActive ? Color.FromArgb(40, 24, 52) : BgSurface))
                using (Pen pPen = new Pen(isActive ? pillColor : Color.FromArgb(130, pillColor), isActive ? 1.6f : 1f))
                using (SolidBrush textBrush = new SolidBrush(isActive ? Color.White : TextMuted))
                {
                    g.FillPath(pBg, pp);
                    g.DrawPath(pPen, pp);
                    g.DrawString(label, font, textBrush, lx, ly);
                }
            }
        }

        public static void RenderStack(Graphics g, Rectangle bounds, string stackString)
        {
            if (bounds.Width <= 20 || bounds.Height <= 20) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush wBg = new SolidBrush(BgWindow))
            {
                g.FillRectangle(wBg, bounds);
            }
            DrawRoundedCard(g, bounds, BgCard, BorderCard, 12f);

            // Header: | 4. Mira la pila
            using (SolidBrush barBrush = new SolidBrush(AccentCyan))
            {
                g.FillRectangle(barBrush, bounds.X + 16, bounds.Y + 15, 3, 15);
            }
            using (Font titleFont = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(TextWhite))
            {
                g.DrawString("4. Mira la pila", titleFont, titleBrush, bounds.X + 26, bounds.Y + 12);
            }

            string clean = (stackString ?? "").Replace("ε", "").Trim();
            int count = clean.Length;

            // Right pill: X ELEMENTOS
            string countText = string.Format("{0} ELEMENTO{1}", count, count == 1 ? "" : "S");
            using (Font countFont = new Font("Consolas", 8.5f, FontStyle.Bold))
            {
                SizeF cSz = g.MeasureString(countText, countFont);
                float cx = bounds.Right - cSz.Width - 26;
                float cy = bounds.Y + 12;
                RectangleF pillR = new RectangleF(cx - 10, cy, cSz.Width + 20, 22);

                using (GraphicsPath pp = CreateRoundedRect(pillR, 11))
                using (SolidBrush pBg = new SolidBrush(Color.FromArgb(20, 28, 48)))
                using (Pen pPen = new Pen(Color.FromArgb(80, AccentCyan), 1f))
                using (SolidBrush pTxt = new SolidBrush(AccentCyan))
                {
                    g.FillPath(pBg, pp);
                    g.DrawPath(pPen, pp);
                    g.DrawString(countText, countFont, pTxt, cx, cy + 3);
                }
            }

            // Left LIFO helper text
            using (Font lifoFont = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            using (SolidBrush lifoBrush = new SolidBrush(TextMuted))
            {
                g.DrawString("Último en entrar\nes el primero en salir", lifoFont, lifoBrush, bounds.X + 24, bounds.Y + (bounds.Height / 2) - 4);
            }

            // U-shaped Cyan Stack Container
            int stackBoxWidth = Math.Min(195, bounds.Width - 270);
            if (stackBoxWidth < 110) stackBoxWidth = 110;
            int stackBoxLeft = bounds.X + (bounds.Width / 2) - (stackBoxWidth / 2) + 25;
            int stackBottom = bounds.Bottom - 20;
            int stackTop = bounds.Y + 48;
            int cellHeight = 25;

            // Rounded bottom U-shape path
            using (Pen bucketPen = new Pen(AccentCyan, 2.2f))
            {
                int r = 10;
                GraphicsPath uPath = new GraphicsPath();
                uPath.AddLine(stackBoxLeft, stackTop, stackBoxLeft, stackBottom - r);
                uPath.AddArc(stackBoxLeft, stackBottom - r * 2, r * 2, r * 2, 180, -90);
                uPath.AddLine(stackBoxLeft + r, stackBottom, stackBoxLeft + stackBoxWidth - r, stackBottom);
                uPath.AddArc(stackBoxLeft + stackBoxWidth - r * 2, stackBottom - r * 2, r * 2, r * 2, 90, -90);
                uPath.AddLine(stackBoxLeft + stackBoxWidth, stackBottom - r, stackBoxLeft + stackBoxWidth, stackTop);
                g.DrawPath(bucketPen, uPath);
                uPath.Dispose();
            }

            if (count == 0)
            {
                using (Font emptyFont = new Font("Consolas", 9f, FontStyle.Italic))
                using (SolidBrush eb = new SolidBrush(TextDim))
                {
                    string msg = "( vacía / ε )";
                    SizeF sz = g.MeasureString(msg, emptyFont);
                    g.DrawString(msg, emptyFont, eb, stackBoxLeft + (stackBoxWidth - sz.Width) / 2f, stackBottom - 32);
                }
                return;
            }

            int maxVisible = Math.Max(1, (stackBottom - stackTop - 6) / cellHeight);
            int displayCount = Math.Min(count, maxVisible);

            for (int i = 0; i < displayCount; i++)
            {
                int charIndex = clean.Length - 1 - i;
                char c = clean[charIndex];

                int cellY = stackBottom - 6 - ((i + 1) * cellHeight);
                RectangleF cellRect = new RectangleF(stackBoxLeft + 10, cellY + 2, stackBoxWidth - 20, cellHeight - 4);

                bool isTop = (charIndex == 0);
                Color itemCol = (c == 'a') ? AccentPink : AccentCyan;
                Color itemFill = (c == 'a') ? Color.FromArgb(40, 20, 42) : Color.FromArgb(16, 36, 52);

                using (GraphicsPath cp = CreateRoundedRect(cellRect, 6))
                using (SolidBrush fill = new SolidBrush(itemFill))
                using (Pen cellPen = new Pen(itemCol, isTop ? 1.5f : 1f))
                {
                    g.FillPath(fill, cp);
                    g.DrawPath(cellPen, cp);
                }

                using (Font cf = new Font("Consolas", 10f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(TextWhite))
                {
                    SizeF sz = g.MeasureString(c.ToString(), cf);
                    g.DrawString(c.ToString(), cf, textBrush, cellRect.X + (cellRect.Width - sz.Width) / 2f, cellRect.Y + (cellRect.Height - sz.Height) / 2f);
                }

                if (isTop)
                {
                    // Pill "↑ Cima de pila" to the right of the stack
                    string cimaText = "↑ Cima de pila";
                    using (Font cimaFont = new Font("Segoe UI", 8.5f, FontStyle.Regular))
                    {
                        SizeF cSz = g.MeasureString(cimaText, cimaFont);
                        float cx = stackBoxLeft + stackBoxWidth + 14;
                        float cy = cellY + (cellHeight / 2) - 11;
                        RectangleF cRect = new RectangleF(cx, cy, cSz.Width + 16, 22);
                        if (cRect.Right < bounds.Right - 8)
                        {
                            using (GraphicsPath cp = CreateRoundedRect(cRect, 6))
                            using (SolidBrush cBg = new SolidBrush(BgSurface))
                            using (Pen cPen = new Pen(BorderCard, 1f))
                            using (SolidBrush cTxt = new SolidBrush(TextMuted))
                            {
                                g.FillPath(cBg, cp);
                                g.DrawPath(cPen, cp);
                                g.DrawString(cimaText, cimaFont, cTxt, cx + 8, cy + 3);
                            }
                        }
                    }
                }
            }

            if (count > maxVisible)
            {
                using (Font moreFont = new Font("Consolas", 8f, FontStyle.Bold))
                using (SolidBrush mb = new SolidBrush(AccentCyan))
                {
                    g.DrawString(string.Format("+{0} más...", count - maxVisible), moreFont, mb, stackBoxLeft + 10, stackTop - 14);
                }
            }
        }
    }
}

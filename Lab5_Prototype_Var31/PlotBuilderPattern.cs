using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Lab4_Builder_Var31
{
    // ==================== ПРОТОТИП (ІНТЕРФЕЙС КЛОНУВАННЯ) ====================
    public interface IPrototype
    {
        FunctionPlot Clone();
    }

    // ==================== 1. ПРОДУКТ + КОНКРЕТНИЙ ПРОТОТИП ====================
    public class FunctionPlot : IPrototype
    {
        public string Title { get; set; }
        public string Formula { get; set; }
        public Func<double, double> MathFunction { get; set; }
        public double XMin { get; set; } = -10;
        public double XMax { get; set; } = 10;
        public double YMin { get; set; } = -10;
        public double YMax { get; set; } = 10;

        public bool HasAxes { get; set; }
        public bool HasGrid { get; set; }
        public bool HasCurve { get; set; }
        public bool HasLegend { get; set; }

        public Color CurveColor { get; set; } = Color.Blue;
        public DashStyle CurveDashStyle { get; set; } = DashStyle.Solid;
        public string LegendText { get; set; }

        // Звичайний конструктор
        public FunctionPlot() { }

        // Конструктор копіювання (як у прикладі патерну Prototype)
        public FunctionPlot(FunctionPlot source)
        {
            this.Title = source.Title;
            this.Formula = source.Formula;
            this.MathFunction = source.MathFunction;
            this.XMin = source.XMin;
            this.XMax = source.XMax;
            this.YMin = source.YMin;
            this.YMax = source.YMax;
            this.HasAxes = source.HasAxes;
            this.HasGrid = source.HasGrid;
            this.HasCurve = source.HasCurve;
            this.HasLegend = source.HasLegend;
            this.CurveColor = source.CurveColor;
            this.CurveDashStyle = source.CurveDashStyle;
            this.LegendText = source.LegendText;
        }

        // Метод клонування, що повертає незалежну копію об'єкта
        public FunctionPlot Clone()
        {
            return new FunctionPlot(this);
        }

        // Метод малювання графіка на полотні
        public void Render(Graphics g, int width, int height)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int pad = 45;
            int plotW = width - 2 * pad;
            int plotH = height - 2 * pad;
            if (plotW <= 0 || plotH <= 0) return;

            Func<double, float> toScreenX = x => pad + (float)((x - XMin) / (XMax - XMin) * plotW);
            Func<double, float> toScreenY = y => pad + plotH - (float)((y - YMin) / (YMax - YMin) * plotH);

            if (HasGrid)
            {
                using (Pen gridPen = new Pen(Color.FromArgb(230, 230, 230), 1))
                {
                    for (double x = Math.Ceiling(XMin); x <= XMax; x += 1)
                    {
                        float sx = toScreenX(x);
                        g.DrawLine(gridPen, sx, pad, sx, pad + plotH);
                    }
                    for (double y = Math.Ceiling(YMin); y <= YMax; y += 1)
                    {
                        float sy = toScreenY(y);
                        g.DrawLine(gridPen, pad, sy, pad + plotW, sy);
                    }
                }
            }

            if (HasAxes)
            {
                using (Pen axisPen = new Pen(Color.Black, 2))
                using (Font font = new Font("Segoe UI", 8))
                {
                    float zeroY = Math.Max(pad, Math.Min(pad + plotH, toScreenY(0)));
                    float zeroX = Math.Max(pad, Math.Min(pad + plotW, toScreenX(0)));

                    g.DrawLine(axisPen, pad, zeroY, pad + plotW, zeroY);
                    g.DrawLine(axisPen, zeroX, pad, zeroX, pad + plotH);
                    g.DrawString("X", font, Brushes.Black, pad + plotW + 5, zeroY - 8);
                    g.DrawString("Y", font, Brushes.Black, zeroX - 15, pad - 18);
                }
            }

            if (HasCurve && MathFunction != null)
            {
                using (Pen curvePen = new Pen(CurveColor, 2.5f) { DashStyle = CurveDashStyle })
                {
                    PointF? prev = null;
                    int steps = 400;
                    for (int i = 0; i <= steps; i++)
                    {
                        double x = XMin + (XMax - XMin) * i / steps;
                        double y = MathFunction(x);

                        if (y >= YMin && y <= YMax && !double.IsNaN(y) && !double.IsInfinity(y))
                        {
                            PointF curr = new PointF(toScreenX(x), toScreenY(y));
                            if (prev.HasValue)
                                g.DrawLine(curvePen, prev.Value, curr);
                            prev = curr;
                        }
                        else
                        {
                            prev = null;
                        }
                    }
                }
            }

            if (HasLegend)
            {
                using (Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold))
                using (Font legFont = new Font("Segoe UI", 9))
                using (SolidBrush brush = new SolidBrush(CurveColor))
                {
                    g.DrawString($"{Title} ({Formula})", titleFont, Brushes.Black, pad, 10);
                    g.DrawString($"Легенда: {LegendText}", legFont, brush, pad, height - 25);
                }
            }
        }
    }

    // ==================== 2. АБСТРАКТНИЙ БУДІВЕЛЬНИК ====================
    public abstract class PlotBuilder
    {
        protected FunctionPlot plot;

        public void CreateNewPlot() => plot = new FunctionPlot();
        public FunctionPlot GetPlot() => plot;

        public abstract string BuildTitleAndFormula();
        public abstract string BuildAxes();
        public abstract string BuildGrid();
        public abstract string BuildCurve();
        public abstract string BuildLegend();
    }

    // ==================== 3. КОНКРЕТНІ БУДІВЕЛЬНИКИ ====================
    public class LinearPlotBuilder : PlotBuilder
    {
        public override string BuildTitleAndFormula()
        {
            plot.Title = "Лінійна функція";
            plot.Formula = "y = 2x + 1";
            return "Крок 1: Задано заголовок та формулу y = 2x + 1";
        }

        public override string BuildAxes()
        {
            plot.XMin = -8; plot.XMax = 8;
            plot.YMin = -15; plot.YMax = 15;
            plot.HasAxes = true;
            return "Крок 2: Побудовано координатні осі X ∈ [-8; 8], Y ∈ [-15; 15]";
        }

        public override string BuildGrid()
        {
            plot.HasGrid = true;
            return "Крок 3: Нанесено координатну сітку";
        }

        public override string BuildCurve()
        {
            plot.MathFunction = x => 2 * x + 1;
            plot.CurveColor = Color.RoyalBlue;
            plot.CurveDashStyle = DashStyle.Solid;
            plot.HasCurve = true;
            return "Крок 4: Побудовано пряму лінію синього кольору";
        }

        public override string BuildLegend()
        {
            plot.LegendText = "Лінійна залежність (оригінал)";
            plot.HasLegend = true;
            return "Крок 5: Додано заголовок та легенду графіка";
        }
    }

    public class ParabolaPlotBuilder : PlotBuilder
    {
        public override string BuildTitleAndFormula()
        {
            plot.Title = "Квадратична функція";
            plot.Formula = "y = x² - 4";
            return "Крок 1: Задано заголовок та формулу y = x² - 4";
        }

        public override string BuildAxes()
        {
            plot.XMin = -5; plot.XMax = 5;
            plot.YMin = -6; plot.YMax = 20;
            plot.HasAxes = true;
            return "Крок 2: Побудовано координатні осі X ∈ [-5; 5], Y ∈ [-6; 20]";
        }

        public override string BuildGrid()
        {
            plot.HasGrid = true;
            return "Крок 3: Нанесено координатну сітку";
        }

        public override string BuildCurve()
        {
            plot.MathFunction = x => x * x - 4;
            plot.CurveColor = Color.Crimson;
            plot.CurveDashStyle = DashStyle.Solid;
            plot.HasCurve = true;
            return "Крок 4: Побудовано криву параболи червоного кольору";
        }

        public override string BuildLegend()
        {
            plot.LegendText = "Парабола, вершина у точці (0; -4)";
            plot.HasLegend = true;
            return "Крок 5: Додано заголовок та легенду графіка";
        }
    }

    public class TrigPlotBuilder : PlotBuilder
    {
        public override string BuildTitleAndFormula()
        {
            plot.Title = "Тригонометрична функція";
            plot.Formula = "y = sin(x)";
            return "Крок 1: Задано заголовок та формулу y = sin(x)";
        }

        public override string BuildAxes()
        {
            plot.XMin = -6.5; plot.XMax = 6.5;
            plot.YMin = -2; plot.YMax = 2;
            plot.HasAxes = true;
            return "Крок 2: Побудовано координатні осі X ∈ [-2π; 2π], Y ∈ [-2; 2]";
        }

        public override string BuildGrid()
        {
            plot.HasGrid = true;
            return "Крок 3: Нанесено координатну сітку";
        }

        public override string BuildCurve()
        {
            plot.MathFunction = x => Math.Sin(x);
            plot.CurveColor = Color.ForestGreen;
            plot.CurveDashStyle = DashStyle.Dash;
            plot.HasCurve = true;
            return "Крок 4: Побудовано пунктирну зелену синусоїду";
        }

        public override string BuildLegend()
        {
            plot.LegendText = "Синусоїда (період T = 2π)";
            plot.HasLegend = true;
            return "Крок 5: Додано заголовок та легенду графіка";
        }
    }

    // ==================== 4. РОЗПОРЯДНИК ====================
    public class PlotDirector
    {
        private PlotBuilder builder;

        public void SetBuilder(PlotBuilder plotBuilder)
        {
            builder = plotBuilder;
        }

        public FunctionPlot ConstructFullPlot()
        {
            builder.CreateNewPlot();
            builder.BuildTitleAndFormula();
            builder.BuildAxes();
            builder.BuildGrid();
            builder.BuildCurve();
            builder.BuildLegend();
            return builder.GetPlot();
        }
    }
}
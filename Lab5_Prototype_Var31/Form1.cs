using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4_Builder_Var31
{
    public partial class Form1 : Form
    {
        private PlotBuilder currentBuilder;
        private PlotDirector director = new PlotDirector();
        private int currentStep = 0;

        // Колекція створених оригіналів і клон-копій графіків
        private List<FunctionPlot> savedPlots = new List<FunctionPlot>();
        private Color[] cloneColors = { Color.DarkViolet, Color.DarkOrange, Color.Teal, Color.DeepPink, Color.Brown };

        public Form1()
        {
            InitializeComponent();
            this.Text = "Лаб 5 — Патерни Будівельник + Прототип (Варіант 31)";

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.AddRange(new string[]
            {
                "Лінійна функція (y = 2x + 1)",
                "Парабола (y = x² - 4)",
                "Синусоїда (y = sin(x))"
            });
            comboBox1.SelectedIndex = 0;

            InitBuilder();
        }

        private void InitBuilder()
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0: currentBuilder = new LinearPlotBuilder(); break;
                case 1: currentBuilder = new ParabolaPlotBuilder(); break;
                case 2: currentBuilder = new TrigPlotBuilder(); break;
            }
            currentBuilder.CreateNewPlot();
            currentStep = 0;
            DrawPlot(currentBuilder.GetPlot());
        }

        private void DrawPlot(FunctionPlot plotToDraw)
        {
            if (plotToDraw == null || pictureBox1.Width <= 0 || pictureBox1.Height <= 0) return;
            Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                plotToDraw.Render(g, pictureBox1.Width, pictureBox1.Height);
            }
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = bmp;
        }

        // Кнопка 1: Покрокова побудова (Builder)
        private void button1_Click(object sender, EventArgs e)
        {
            if (currentStep >= 5)
            {
                MessageBox.Show("Усі 5 кроків побудови виконано! Збережено як оригінал у списку.");
                return;
            }

            currentStep++;
            switch (currentStep)
            {
                case 1: currentBuilder.BuildTitleAndFormula(); break;
                case 2: currentBuilder.BuildAxes(); break;
                case 3: currentBuilder.BuildGrid(); break;
                case 4: currentBuilder.BuildCurve(); break;
                case 5:
                    currentBuilder.BuildLegend();
                    AddPlotToCollection(currentBuilder.GetPlot(), "[Оригінал]");
                    break;
            }

            DrawPlot(currentBuilder.GetPlot());
        }

        // Кнопка 2: Повна побудова через Director (Builder)
        private void button2_Click(object sender, EventArgs e)
        {
            InitBuilder();
            director.SetBuilder(currentBuilder);
            FunctionPlot plot = director.ConstructFullPlot();
            currentStep = 5;

            AddPlotToCollection(plot, "[Оригінал]");
            DrawPlot(plot);
        }

        // Кнопка 3: Скинути поточне полотно для нового графіка
        private void button3_Click(object sender, EventArgs e)
        {
            InitBuilder();
        }

        // Кнопка 4: Клонувати обраний об'єкт (Prototype)
        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < 0 || listBox1.SelectedIndex >= savedPlots.Count)
            {
                MessageBox.Show("Спочатку побудуйте графік та виберіть його у списку для клонування!");
                return;
            }

            FunctionPlot original = savedPlots[listBox1.SelectedIndex];

            // Створюємо незалежну копію через патерн Prototype
            FunctionPlot clone = original.Clone();

            int cloneNumber = savedPlots.Count;
            clone.Title = original.Title + $" (Копія #{cloneNumber})";
            clone.CurveColor = cloneColors[cloneNumber % cloneColors.Length];
            clone.LegendText = $"Клон графіка '{original.Formula}' (незалежний екземпляр)";

            // Перевірка, що це дійсно новий об'єкт у пам'яті (ReferenceEquals == false)
            bool isDifferentObject = !ReferenceEquals(original, clone);

            AddPlotToCollection(clone, $"[Клон, RefEq={!isDifferentObject}]");
            DrawPlot(clone);
        }

        private void AddPlotToCollection(FunctionPlot plot, string tag)
        {
            savedPlots.Add(plot);
            listBox1.Items.Add($"{savedPlots.Count}. {tag} {plot.Title} | {plot.Formula}");
            listBox1.SelectedIndex = listBox1.Items.Count - 1;
        }

        // Відображення обраного оригіналу або копії при кліку в списку
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0 && listBox1.SelectedIndex < savedPlots.Count)
            {
                DrawPlot(savedPlots[listBox1.SelectedIndex]);
            }
        }
    }
}
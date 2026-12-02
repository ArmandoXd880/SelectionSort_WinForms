using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SelectionSort.Core;

namespace SelectionSortDemo
{
    public sealed class MainForm : Form
    {
        private readonly ComboBox mode = new ComboBox();
        private readonly ComboBox direction = new ComboBox();
        private readonly TextBox originalView = ResultBox("Arreglo original");
        private readonly TextBox sortedView = ResultBox("Arreglo ordenado");
        private readonly Label measured = new Label();
        private readonly TextBox input = new TextBox();
        private readonly Label status = new Label();
        private readonly Label explanation = new Label();
        private readonly Label indices = new Label();
        private readonly Label pending = new Label();
        private readonly FlowLayoutPanel array = new FlowLayoutPanel();
        private readonly ListBox code = new ListBox();
        private readonly Button previous = new Button(), next = new Button(), play = new Button();
        private readonly Timer timer = new Timer();
        private readonly NumericUpDown delay = new NumericUpDown();
        private List<Step> steps = new List<Step>();
        private int cursor;
        private bool loading;

        public MainForm()
        {
            Text = "Selection Sort · Paso a paso";
            Font = new Font("Segoe UI", 11F);
            BackColor = Color.FromArgb(246, 248, 252);
            ClientSize = new Size(1280, 860);
            MinimumSize = new Size(1050, 790);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill; root.Padding = new Padding(20); root.ColumnCount = 1; root.RowCount = 10;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            Controls.Add(root);

            Label heading = new Label { Text = "SELECTION SORT   /   Ordenamiento por selección", AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(24, 43, 72) };
            root.Controls.Add(heading, 0, 0);

            FlowLayoutPanel toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            mode.DropDownStyle = ComboBoxStyle.DropDownList; mode.Width = 135;
            mode.AccessibleName = "Tipo de datos";
            mode.Items.AddRange(new object[] { "Enteros", "Decimales", "Letras", "Palabras" });
            direction.DropDownStyle = ComboBoxStyle.DropDownList; direction.Width = 130;
            direction.AccessibleName = "Dirección del ordenamiento";
            direction.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            direction.SelectedIndex = 0;
            input.Width = 330; input.AccessibleName = "Elementos del arreglo";
            Button generate = MakeButton("Cargar / reiniciar", 157);
            Button example = MakeButton("Ejemplo", 100);
            toolbar.Controls.Add(mode); toolbar.Controls.Add(direction); toolbar.Controls.Add(input); toolbar.Controls.Add(generate); toolbar.Controls.Add(example);
            root.Controls.Add(toolbar, 0, 1);
            pending.Dock = DockStyle.Fill; pending.ForeColor = Color.FromArgb(120, 70, 10);
            root.Controls.Add(pending, 0, 2);
            Label hint = new Label { Text = "De 1 a 12 elementos. Separa con comas o espacios. Usa punto decimal. Texto en orden español, sin distinguir mayúsculas.", Dock = DockStyle.Fill };
            root.Controls.Add(hint, 0, 3);

            TableLayoutPanel results = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            for (int row = 0; row < 3; row++)
                results.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            measured.Dock = DockStyle.Fill;
            measured.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            results.Controls.Add(originalView, 0, 0);
            results.Controls.Add(sortedView, 0, 1);
            results.Controls.Add(measured, 0, 2);
            root.Controls.Add(results, 0, 4);

            array.Dock = DockStyle.Fill; array.AutoScroll = true; array.WrapContents = false; array.BackColor = Color.White;
            ResizeEnd += delegate { if (steps.Count > 0) ShowStep(); };
            root.Controls.Add(array, 0, 5);
            FlowLayoutPanel legend = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
            Legend(legend, "ORD: posición definitiva", Color.FromArgb(220, 252, 231));
            Legend(legend, "Candidato provisional", Color.FromArgb(254, 240, 138));
            Legend(legend, "J: se compara", Color.FromArgb(224, 242, 254));
            Legend(legend, "CAMBIO: intercambio", Color.FromArgb(252, 231, 243));
            root.Controls.Add(legend, 0, 6);

            TableLayoutPanel textArea = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            textArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 25)); textArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            indices.Dock = DockStyle.Fill; indices.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            explanation.Dock = DockStyle.Fill; explanation.Font = new Font("Segoe UI", 12F);
            textArea.Controls.Add(indices, 0, 0); textArea.Controls.Add(explanation, 0, 1); root.Controls.Add(textArea, 0, 7);

            FlowLayoutPanel navigation = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            ConfigureButton(previous, "Anterior", 108); ConfigureButton(next, "Siguiente", 108); ConfigureButton(play, "Automático", 115);
            delay.Minimum = 300; delay.Maximum = 5000; delay.Increment = 100; delay.Value = 1400; delay.Width = 76;
            navigation.Controls.Add(previous); navigation.Controls.Add(next); navigation.Controls.Add(play);
            navigation.Controls.Add(new Label { Text = "Pausa (ms):", AutoSize = true, Margin = new Padding(12, 8, 0, 0) });
            navigation.Controls.Add(delay);
            status.AutoSize = true; status.Margin = new Padding(15, 8, 0, 0); navigation.Controls.Add(status);
            root.Controls.Add(navigation, 0, 8);

            code.Dock = DockStyle.Fill; code.Font = new Font("Consolas", 10F); code.IntegralHeight = false;
            code.Items.AddRange(new object[] {
                "0  Inicio: arreglo sin ordenar",
                "1  for i = 0 hasta n - 2: candidato = i",
                "2      for j = i + 1 hasta n - 1",
                "3          if a[j] mejora al candidato según la dirección",
                "4              candidato = j",
                "5      if candidato != i",
                "6          intercambiar a[i] y a[candidato]",
                "7      a[i] queda definitivo",
                "8  Fin: el último elemento también queda ordenado" });
            root.Controls.Add(code, 0, 9);

            generate.Click += delegate { LoadSteps(); };
            example.Click += delegate { SetExample(); };
            previous.Click += delegate { Stop(); if (cursor > 0) cursor--; ShowStep(); };
            next.Click += delegate { Stop(); Advance(); };
            play.Click += delegate {
                if (timer.Enabled) { Stop(); return; }
                if (cursor >= steps.Count - 1) cursor = 0;
                timer.Interval = (int)delay.Value; timer.Start(); ShowStep();
            };
            timer.Tick += delegate { Advance(); };
            delay.ValueChanged += delegate { timer.Interval = (int)delay.Value; };
            mode.SelectedIndexChanged += delegate { if (!loading) SetExample(); };
            direction.SelectedIndexChanged += delegate { if (!loading) LoadSteps(); };
            input.TextChanged += delegate {
                if (loading) return;
                Stop(); steps.Clear(); cursor = 0; ClearCards();
                explanation.Text = "Pulsa Cargar / reiniciar para ordenar estos datos.";
                pending.Text = "Datos modificados: falta cargar."; indices.Text = ""; status.Text = ""; ClearResult();
                previous.Enabled = next.Enabled = play.Enabled = false; code.ClearSelected();
            };
            FormClosed += delegate { timer.Dispose(); };
            mode.SelectedIndex = 0;
        }

        private static TextBox ResultBox(string name) => new TextBox
        {
            Dock = DockStyle.Fill, ReadOnly = true, AccessibleName = name, BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 2)
        };

        private void ClearResult()
        {
            originalView.Clear(); sortedView.Clear(); measured.Text = "";
        }

        private static Button MakeButton(string text, int width)
        { Button b = new Button(); ConfigureButton(b, text, width); return b; }
        private static void ConfigureButton(Button b, string text, int width)
        { b.Text = text; b.Width = width; b.Height = 34; b.UseVisualStyleBackColor = true; }
        private static void Legend(FlowLayoutPanel host, string text, Color color)
        { host.Controls.Add(new Label { Text = text, AutoSize = true, BackColor = color, Padding = new Padding(5), Margin = new Padding(3) }); }

        private void SetExample()
        {
            Stop(); loading = true;
            input.Text = (DataKind)mode.SelectedIndex switch
            {
                DataKind.Integer => SelectionEngine.NumberExample,
                DataKind.Decimal => "2.75, -1.5, 0.25",
                DataKind.Letter => "C, A, B",
                _ => "sol, ave, luna"
            };
            loading = false; LoadSteps();
        }
        private void LoadSteps()
        {
            Stop();
            try {
                DemoRun run = SelectionEngine.Run(input.Text, (DataKind)mode.SelectedIndex, direction.SelectedIndex == 1);
                steps = run.Steps;
                originalView.Text = "Original   " + string.Join("   ·   ", run.Original);
                sortedView.Text = "Ordenado   " + string.Join("   ·   ", run.Sorted);
                measured.Text = $"Ordenamiento: {run.Elapsed.TotalMilliseconds:F4} ms ({run.ElapsedTicks:N0} ticks)   "
                    + $"|   Comparaciones: {run.Metrics.Comparisons:N0}   |   Intercambios: {run.Metrics.Swaps:N0}";
                cursor = 0; pending.Text = "Datos cargados. Cada clic muestra una sola acción."; ShowStep();
            }
            catch (ArgumentException ex) {
                steps.Clear(); ClearResult(); ClearCards(); previous.Enabled = next.Enabled = play.Enabled = false;
                pending.Text = "Datos inválidos."; indices.Text = ""; status.Text = ""; code.ClearSelected();
                explanation.Text = "Corrige los datos y vuelve a cargar el arreglo.";
                MessageBox.Show(this, ex.Message, "Revisa los datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void Stop() { timer.Stop(); play.Text = "Automático"; }
        private void Advance()
        {
            if (cursor < steps.Count - 1) cursor++;
            if (cursor >= steps.Count - 1) Stop();
            ShowStep();
        }
        private void ShowStep()
        {
            if (steps.Count == 0) return;
            Step s = steps[cursor];
            SortStep state = s.State;
            array.SuspendLayout();
            ClearCards();
            for (int k = 0; k < s.Values.Length; k++)
            {
                string roles = k < state.Sorted ? "ORD" : "PENDIENTE";
                Color fill = k < state.Sorted ? Color.FromArgb(220, 252, 231) : Color.FromArgb(248, 250, 252);
                if (state.Stage == SortStage.Swap && (k == state.I || k == state.J)) { roles = "CAMBIO"; fill = Color.FromArgb(252, 231, 243); }
                else {
                    if (k == state.Candidate) { roles = direction.SelectedIndex == 1 ? "MÁX" : "MÍN"; fill = Color.FromArgb(254, 240, 138); }
                    if (k == state.J && state.Stage == SortStage.Compare) { roles = "J"; fill = Color.FromArgb(224, 242, 254); }
                }
                if (k == state.I) roles += " / i";
                if (k == state.J && state.Stage == SortStage.NewCandidate) roles += " / j";
                int fittedWidth = Math.Max(70, Math.Min(112, (array.ClientSize.Width - 24) / s.Values.Length - 12));
                int cardWidth = Math.Max(fittedWidth, s.Values[k].Length * 13 + 24);
                Panel card = new Panel { Width = cardWidth, Height = 140,
                    BackColor = fill, Margin = new Padding(6), BorderStyle = BorderStyle.FixedSingle };
                Label pos = new Label { Text = "a[" + k + "] · pos. " + (k + 1), Dock = DockStyle.Top, Height = 27, Font = new Font("Segoe UI", 9F), TextAlign = ContentAlignment.MiddleCenter };
                Label value = new Label { Text = s.Values[k], Dock = DockStyle.Fill, Font = new Font("Segoe UI", 22F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
                Label role = new Label { Text = roles, Dock = DockStyle.Bottom, Height = 26, Font = new Font("Segoe UI", 9F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
                card.Controls.Add(value); card.Controls.Add(pos); card.Controls.Add(role); array.Controls.Add(card);
            }
            array.ResumeLayout();
            indices.Text = s.Title + "     i = " + ValueOrDash(state.I) + "     j = " + ValueOrDash(state.J) + "     candidato = " + ValueOrDash(state.Candidate) + "     (índices desde 0)";
            if (state.Stage == SortStage.Swap) indices.Text = s.Title + "     Se muestran los dos destinos del intercambio.";
            explanation.Text = s.Message;
            status.Text = "Paso " + (cursor + 1) + "/" + steps.Count + "   C: " + state.Metrics.Comparisons + "   I: " + state.Metrics.Swaps;
            code.SelectedIndex = s.Line;
            previous.Enabled = cursor > 0; next.Enabled = cursor < steps.Count - 1; play.Enabled = steps.Count > 1;
            play.Text = timer.Enabled ? "Pausar" : "Automático";
        }
        private void ClearCards()
        {
            while (array.Controls.Count > 0)
            {
                Control card = array.Controls[0];
                array.Controls.RemoveAt(0);
                card.Dispose();
            }
        }

        private static string ValueOrDash(int value) { return value < 0 ? "—" : value.ToString(); }
    }
}

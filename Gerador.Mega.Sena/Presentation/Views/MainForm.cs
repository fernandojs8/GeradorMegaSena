using System.Drawing;
using System.Drawing.Drawing2D;
using Gerador.Mega.Sena.Presentation.Controllers;

namespace Gerador.Mega.Sena.Presentation.Views;

/// <summary>
/// WinForms implementation of the main view.
/// </summary>
internal sealed class MainForm : Form, IMainView
{
    private MainController? _controller;
    private bool _isBindingLanguages;
    private readonly Dictionary<string, GameOptionViewModel> _gamesById = new(StringComparer.Ordinal);
    private readonly Dictionary<string, LanguageOptionViewModel> _languagesByCode = new(StringComparer.OrdinalIgnoreCase);
    private UiTextViewModel _texts = new()
    {
        FormTitle = "Gerador de Loterias CAIXA",
        HeaderTitle = "Gerador de Jogos das Loterias",
        HeaderSubtitle = "Escolha o jogo, informe os numeros e gere jogadas unicas em segundos.",
        LanguageLabel = "🌐 Idioma",
        GameLabel = "Modalidade",
        PicksLabel = "Quantidade de numeros",
        PlayCountLabel = "Quantidade de jogadas:",
        GenerateButton = "Gerar Jogadas",
        ResultsTitle = "Jogadas Geradas",
        ReadyStatus = "Pronto para gerar.",
        FixedPickStatusTemplate = "Para {0}, a quantidade de numeros e fixa em {1}.",
        OutputGameLabel = "Jogo",
        OutputConfigLabel = "Configuracao",
        WarningLabel = "Aviso",
        SuccessStatusTemplate = "Geradas {0} jogadas com sucesso.",
        SuccessStatusWithWarningTemplate = "Geradas {0} jogadas com aviso.",
        DescriptionRangeTemplate = "Escolha de {0} a {1} numeros entre {2} e {3}.",
        DescriptionFixedTemplate = "Escolha fixa de {0} numeros entre {1} e {2}.",
        ExportButton = "Exportar",
        SpecialPickRandomLabel = "Aleatório",
        ThemeButtonToDark = "Tema escuro",
        ThemeButtonToLight = "Tema claro"
    };

    private readonly ComboBox _comboIdiomas;
    private readonly ComboBox _comboJogos;
    private readonly NumericUpDown _inputQuantidadeNumeros;
    private readonly NumericUpDown _inputQuantidadeJogadas;
    private readonly RichTextBox _painelResultados;
    private readonly Label _labelStatus;
    private readonly Label _labelRegras;
    private readonly Label _labelIdioma;
    private readonly Label _titulo;
    private readonly Label _subtitulo;
    private readonly Label _labelJogo;
    private readonly Label _labelNumeros;
    private readonly Label _labelJogadas;
    private readonly Label _tituloResultados;
    private readonly Button _botaoGerar;
    private readonly Label _labelEspecial;
    private readonly ComboBox _comboEspecial;
    private readonly Button _botaoExportar;
    private readonly Button _botaoTema;
    private readonly GradientPanel _faixaTopo;
    private readonly Panel _cardEntrada;
    private readonly Panel _cardResultados;

    public event EventHandler? GenerateRequested;

    public event EventHandler? LanguageChanged;

    public event EventHandler? ExportRequested;

    public event EventHandler? SessionEnding;

    public event EventHandler? ThemeChanged;

    private string _selectedTheme = "light";

    public string SelectedGameId
    {
        get
        {
            if (_comboJogos.SelectedItem is ComboItem item)
            {
                return item.Id;
            }

            return string.Empty;
        }
    }

    public string SelectedLanguageCode
    {
        get
        {
            if (_comboIdiomas.SelectedItem is ComboItem item)
            {
                return item.Id;
            }

            return string.Empty;
        }
    }

    public int PicksPerPlay => (int)_inputQuantidadeNumeros.Value;

    public int PlayCount => (int)_inputQuantidadeJogadas.Value;

    public string? SelectedSpecialPick
    {
        get
        {
            if (!_comboEspecial.Visible || _comboEspecial.SelectedItem is not ComboItem item || item.Id == string.Empty)
            {
                return null;
            }

            return item.Id;
        }
    }

    public string SelectedTheme => _selectedTheme;

    public MainForm()
    {
        Text = _texts.FormTitle;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 660);
        BackColor = Color.FromArgb(240, 244, 247);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        DoubleBuffered = true;
        FormClosing += (_, _) => SessionEnding?.Invoke(this, EventArgs.Empty);

        _faixaTopo = new GradientPanel
        {
            Dock = DockStyle.Top,
            Height = 138,
            CorInicial = Color.FromArgb(13, 52, 78),
            CorFinal = Color.FromArgb(10, 124, 138)
        };

        _titulo = new Label
        {
            Text = _texts.HeaderTitle,
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point),
            AutoSize = true,
            ForeColor = Color.White,
            Location = new Point(22, 18),
            BackColor = Color.Transparent
        };

        _subtitulo = new Label
        {
            Text = _texts.HeaderSubtitle,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
            AutoSize = false,
            ForeColor = Color.FromArgb(220, 241, 246),
            Location = new Point(24, 62),
            Size = new Size(560, 48),
            BackColor = Color.Transparent
        };

        _labelIdioma = new Label
        {
            Text = _texts.LanguageLabel,
            AutoSize = true,
            ForeColor = Color.FromArgb(230, 245, 250),
            Location = new Point(730, 18),
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point)
        };

        _comboIdiomas = new ComboBox
        {
            Location = new Point(732, 42),
            Size = new Size(210, 31),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White
        };
        _comboIdiomas.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBindingLanguages)
            {
                LanguageChanged?.Invoke(this, EventArgs.Empty);
            }
        };

        _botaoTema = new Button
        {
            Text = _texts.ThemeButtonToDark,
            Location = new Point(732, 82),
            Size = new Size(210, 30),
            BackColor = Color.FromArgb(20, 70, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        };
        _botaoTema.FlatAppearance.BorderSize = 0;
        _botaoTema.Click += (_, _) =>
        {
            SetTheme(_selectedTheme == "dark" ? "light" : "dark");
            ThemeChanged?.Invoke(this, EventArgs.Empty);
        };

        _faixaTopo.Controls.Add(_titulo);
        _faixaTopo.Controls.Add(_subtitulo);
        _faixaTopo.Controls.Add(_labelIdioma);
        _faixaTopo.Controls.Add(_comboIdiomas);
        _faixaTopo.Controls.Add(_botaoTema);

        _cardEntrada = new Panel
        {
            Location = new Point(24, 154),
            Size = new Size(804, 218),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        _labelJogo = new Label
        {
            Text = _texts.GameLabel,
            AutoSize = true,
            Location = new Point(22, 20),
            ForeColor = Color.FromArgb(34, 52, 70)
        };

        _comboJogos = new ComboBox
        {
            Location = new Point(24, 44),
            Size = new Size(320, 31),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat
        };
        _comboJogos.SelectedIndexChanged += OnGameSelectionChanged;

        _labelNumeros = new Label
        {
            Text = _texts.PicksLabel,
            AutoSize = true,
            Location = new Point(364, 20),
            ForeColor = Color.FromArgb(34, 52, 70)
        };

        _inputQuantidadeNumeros = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 100,
            Value = 6,
            Location = new Point(366, 44),
            Size = new Size(180, 30),
            BorderStyle = BorderStyle.FixedSingle
        };

        _labelJogadas = new Label
        {
            Text = _texts.PlayCountLabel,
            AutoSize = true,
            Location = new Point(566, 20),
            ForeColor = Color.FromArgb(34, 52, 70)
        };

        _inputQuantidadeJogadas = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 100000,
            Value = 5,
            Location = new Point(568, 44),
            Size = new Size(212, 30),
            BorderStyle = BorderStyle.FixedSingle
        };

        _labelRegras = new Label
        {
            Text = string.Empty,
            AutoSize = false,
            Location = new Point(22, 88),
            Size = new Size(758, 28),
            ForeColor = Color.FromArgb(56, 88, 109),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        };

        _botaoGerar = new Button
        {
            Text = _texts.GenerateButton,
            Location = new Point(568, 128),
            Size = new Size(212, 42),
            BackColor = Color.FromArgb(14, 140, 93),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point)
        };
        _botaoGerar.FlatAppearance.BorderSize = 0;
        _botaoGerar.Click += (_, _) => GenerateRequested?.Invoke(this, EventArgs.Empty);

        _labelEspecial = new Label
        {
            Text = string.Empty,
            AutoSize = true,
            Location = new Point(22, 120),
            ForeColor = Color.FromArgb(34, 52, 70),
            Visible = false
        };

        _comboEspecial = new ComboBox
        {
            Location = new Point(165, 116),
            Size = new Size(380, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Visible = false
        };

        _labelStatus = new Label
        {
            Text = _texts.ReadyStatus,
            AutoSize = true,
            Location = new Point(22, 175),
            ForeColor = Color.FromArgb(74, 95, 113),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point)
        };

        _cardResultados = new Panel
        {
            Location = new Point(24, 392),
            Size = new Size(804, 214),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };

        _tituloResultados = new Label
        {
            Text = _texts.ResultsTitle,
            AutoSize = true,
            Location = new Point(16, 14),
            ForeColor = Color.FromArgb(31, 49, 70),
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold, GraphicsUnit.Point)
        };

        _botaoExportar = new Button
        {
            Text = _texts.ExportButton,
            Location = new Point(644, 10),
            Size = new Size(148, 28),
            BackColor = Color.FromArgb(0, 90, 156),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point),
            Enabled = false
        };
        _botaoExportar.FlatAppearance.BorderSize = 0;
        _botaoExportar.Click += (_, _) => ExportRequested?.Invoke(this, EventArgs.Empty);

        _cardEntrada.Controls.Add(_labelNumeros);
        _cardEntrada.Controls.Add(_inputQuantidadeNumeros);
        _cardEntrada.Controls.Add(_labelJogo);
        _cardEntrada.Controls.Add(_comboJogos);
        _cardEntrada.Controls.Add(_labelJogadas);
        _cardEntrada.Controls.Add(_inputQuantidadeJogadas);
        _cardEntrada.Controls.Add(_labelRegras);
        _cardEntrada.Controls.Add(_labelEspecial);
        _cardEntrada.Controls.Add(_comboEspecial);
        _cardEntrada.Controls.Add(_botaoGerar);
        _cardEntrada.Controls.Add(_labelStatus);

        _painelResultados = new RichTextBox
        {
            Location = new Point(16, 44),
            Size = new Size(770, 150),
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(248, 252, 255),
            ForeColor = Color.FromArgb(29, 46, 64),
            Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };

        _cardResultados.Controls.Add(_tituloResultados);
        _cardResultados.Controls.Add(_botaoExportar);
        _cardResultados.Controls.Add(_painelResultados);

        Controls.Add(_faixaTopo);
        Controls.Add(_cardEntrada);
        Controls.Add(_cardResultados);
    }

    public void AttachController(MainController controller)
    {
        _controller = controller;
        _controller.Initialize();
    }

    public void BindLanguages(IReadOnlyList<LanguageOptionViewModel> languages, string selectedLanguageCode)
    {
        _isBindingLanguages = true;

        _languagesByCode.Clear();
        _comboIdiomas.Items.Clear();

        foreach (LanguageOptionViewModel language in languages)
        {
            _languagesByCode[language.Code] = language;
            _comboIdiomas.Items.Add(new ComboItem(language.Code, language.DisplayName));
        }

        int index = _comboIdiomas.Items
            .Cast<ComboItem>()
            .ToList()
            .FindIndex(x => string.Equals(x.Id, selectedLanguageCode, StringComparison.OrdinalIgnoreCase));

        _comboIdiomas.SelectedIndex = index >= 0 ? index : 0;
        _isBindingLanguages = false;
    }

    public void BindGames(IReadOnlyList<GameOptionViewModel> games, string? selectedGameId)
    {
        _gamesById.Clear();
        _comboJogos.Items.Clear();

        foreach (GameOptionViewModel game in games)
        {
            _gamesById[game.Id] = game;
            _comboJogos.Items.Add(new ComboItem(game.Id, game.Name));
        }

        if (_comboJogos.Items.Count > 0)
        {
            int selectedIndex = _comboJogos.Items
                .Cast<ComboItem>()
                .ToList()
                .FindIndex(x => string.Equals(x.Id, selectedGameId, StringComparison.Ordinal));

            _comboJogos.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
        }
    }

    public void ApplyTexts(UiTextViewModel texts)
    {
        _texts = texts;
        Text = texts.FormTitle;
        _titulo.Text = texts.HeaderTitle;
        _subtitulo.Text = texts.HeaderSubtitle;
        _labelIdioma.Text = texts.LanguageLabel;
        _labelJogo.Text = texts.GameLabel;
        _labelNumeros.Text = texts.PicksLabel;
        _labelJogadas.Text = texts.PlayCountLabel;
        _botaoGerar.Text = texts.GenerateButton;
        _tituloResultados.Text = texts.ResultsTitle;
        _labelStatus.Text = texts.ReadyStatus;
        _botaoExportar.Text = texts.ExportButton;
        UpdateThemeButtonText();
    }

    public void ApplySpecialPickOptions(SpecialPickOptionsViewModel? model)
    {
        if (model is null)
        {
            _labelEspecial.Visible = false;
            _comboEspecial.Visible = false;
            return;
        }

        _labelEspecial.Text = model.Label + ":";
        _labelEspecial.Visible = true;

        _comboEspecial.Items.Clear();
        _comboEspecial.Items.Add(new ComboItem(string.Empty, model.RandomLabel));
        foreach (string option in model.Options)
        {
            _comboEspecial.Items.Add(new ComboItem(option, option));
        }

        _comboEspecial.SelectedIndex = 0;
        _comboEspecial.Visible = true;
    }

    public void ApplyGameRules(GameRulesViewModel rules)
    {
        _labelRegras.Text = rules.Description;
        _inputQuantidadeNumeros.Minimum = rules.MinPicks;
        _inputQuantidadeNumeros.Maximum = rules.MaxPicks;
        _inputQuantidadeNumeros.Value = rules.MinPicks;
        _inputQuantidadeNumeros.Enabled = !rules.HasFixedPickCount;
    }

    public void ShowError(string message)
    {
        _labelStatus.ForeColor = Color.FromArgb(168, 34, 34);
        _labelStatus.Text = message;
        _painelResultados.Clear();
        _botaoExportar.Enabled = false;
    }

    public void ShowSuccess(GenerateOutputViewModel output)
    {
        _painelResultados.Clear();
        _painelResultados.AppendText($"{_texts.OutputGameLabel}: {output.GameName}\n");
        _painelResultados.AppendText($"{_texts.OutputConfigLabel}: {output.PicksPerPlay}\n");
        _painelResultados.AppendText("------------------------------------------------------------\n");

        for (int i = 0; i < output.Plays.Count; i++)
        {
            _painelResultados.AppendText($"{i + 1:00}) {output.Plays[i]}\n");
        }

        _labelStatus.ForeColor = Color.FromArgb(14, 140, 93);
        _labelStatus.Text = output.Warning is null
            ? string.Format(_texts.SuccessStatusTemplate, output.Plays.Count)
            : string.Format(_texts.SuccessStatusWithWarningTemplate, output.Plays.Count);

        if (output.Warning is not null)
        {
            _painelResultados.AppendText($"\n{_texts.WarningLabel}: {output.Warning}");
        }

        _botaoExportar.Enabled = true;
    }

    public string? PromptExportFilePath()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Exportar jogadas",
            Filter = "Arquivo de texto (*.txt)|*.txt|CSV (*.csv)|*.csv",
            DefaultExt = "txt",
            FileName = "jogadas"
        };

        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    public void ShowInfo(string message)
    {
        _labelStatus.ForeColor = Color.FromArgb(74, 95, 113);
        _labelStatus.Text = message;
    }

    public void SetGenerateEnabled(bool enabled)
    {
        _botaoGerar.Enabled = enabled;
    }

    public void RestoreNumericPreferences(int? picksPerPlay, int playCount)
    {
        if (playCount >= _inputQuantidadeJogadas.Minimum && playCount <= _inputQuantidadeJogadas.Maximum)
        {
            _inputQuantidadeJogadas.Value = playCount;
        }

        if (picksPerPlay is int picks
            && picks >= _inputQuantidadeNumeros.Minimum
            && picks <= _inputQuantidadeNumeros.Maximum
            && _inputQuantidadeNumeros.Enabled)
        {
            _inputQuantidadeNumeros.Value = picks;
        }
    }

    public void RestoreSpecialPick(string? specialPickId)
    {
        if (!_comboEspecial.Visible || _comboEspecial.Items.Count == 0)
        {
            return;
        }

        int index = _comboEspecial.Items
            .Cast<ComboItem>()
            .ToList()
            .FindIndex(x => string.Equals(x.Id, specialPickId ?? string.Empty, StringComparison.Ordinal));

        _comboEspecial.SelectedIndex = index >= 0 ? index : 0;
    }

    public void SetTheme(string theme)
    {
        _selectedTheme = string.Equals(theme, "dark", StringComparison.OrdinalIgnoreCase) ? "dark" : "light";
        ApplyThemeColors();
        UpdateThemeButtonText();
    }

    private void UpdateThemeButtonText()
    {
        _botaoTema.Text = _selectedTheme == "dark"
            ? _texts.ThemeButtonToLight
            : _texts.ThemeButtonToDark;
    }

    private void ApplyThemeColors()
    {
        bool dark = _selectedTheme == "dark";

        Color window = dark ? Color.FromArgb(24, 28, 36) : Color.FromArgb(240, 244, 247);
        Color card = dark ? Color.FromArgb(36, 42, 54) : Color.White;
        Color text = dark ? Color.FromArgb(230, 236, 245) : Color.FromArgb(34, 52, 70);
        Color muted = dark ? Color.FromArgb(160, 176, 196) : Color.FromArgb(56, 88, 109);
        Color status = dark ? Color.FromArgb(170, 186, 204) : Color.FromArgb(74, 95, 113);
        Color inputBack = dark ? Color.FromArgb(28, 33, 44) : Color.White;
        Color resultsBack = dark ? Color.FromArgb(28, 33, 44) : Color.FromArgb(248, 252, 255);
        Color resultsFore = dark ? Color.FromArgb(220, 230, 242) : Color.FromArgb(29, 46, 64);

        BackColor = window;
        _cardEntrada.BackColor = card;
        _cardResultados.BackColor = card;

        _faixaTopo.CorInicial = dark ? Color.FromArgb(8, 18, 32) : Color.FromArgb(13, 52, 78);
        _faixaTopo.CorFinal = dark ? Color.FromArgb(16, 70, 88) : Color.FromArgb(10, 124, 138);
        _faixaTopo.Invalidate();

        foreach (Label label in new[] { _labelJogo, _labelNumeros, _labelJogadas, _labelEspecial, _tituloResultados })
        {
            label.ForeColor = text;
        }

        _labelRegras.ForeColor = muted;
        if (_labelStatus.ForeColor == Color.FromArgb(74, 95, 113) || _labelStatus.ForeColor == Color.FromArgb(170, 186, 204))
        {
            _labelStatus.ForeColor = status;
        }

        _comboJogos.BackColor = inputBack;
        _comboJogos.ForeColor = text;
        _comboEspecial.BackColor = inputBack;
        _comboEspecial.ForeColor = text;
        _comboIdiomas.BackColor = dark ? Color.FromArgb(28, 33, 44) : Color.White;
        _comboIdiomas.ForeColor = dark ? Color.FromArgb(230, 236, 245) : Color.Black;
        _inputQuantidadeNumeros.BackColor = inputBack;
        _inputQuantidadeNumeros.ForeColor = text;
        _inputQuantidadeJogadas.BackColor = inputBack;
        _inputQuantidadeJogadas.ForeColor = text;
        _painelResultados.BackColor = resultsBack;
        _painelResultados.ForeColor = resultsFore;
        _botaoTema.BackColor = dark ? Color.FromArgb(40, 90, 120) : Color.FromArgb(20, 70, 95);
    }

    private void OnGameSelectionChanged(object? sender, EventArgs e)
    {
        if (_comboJogos.SelectedItem is not ComboItem item)
        {
            return;
        }

        _controller?.ApplySelectedGameRules(item.Id);
    }
}

/// <summary>
/// Decorative panel used to paint a diagonal gradient header.
/// </summary>
internal sealed class GradientPanel : Panel
{
    public Color CorInicial { get; set; } = Color.Black;

    public Color CorFinal { get; set; } = Color.DimGray;

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var brush = new LinearGradientBrush(ClientRectangle, CorInicial, CorFinal, LinearGradientMode.ForwardDiagonal);
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }
}

/// <summary>
/// Simple combo model for id-name binding without exposing domain objects to WinForms controls.
/// </summary>
internal sealed class ComboItem
{
    public ComboItem(string id, string text)
    {
        Id = id;
        Text = text;
    }

    public string Id { get; }

    public string Text { get; }

    public override string ToString()
    {
        return Text;
    }
}

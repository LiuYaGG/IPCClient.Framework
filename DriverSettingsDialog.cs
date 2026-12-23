using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using IPC.Plc.Communication.Core;
using Parameter = IPC.Plc.Communication.Core.PlcConnectionParameterDefinition;

namespace IPCClient
{
    public partial class DriverSettingsDialog : Form
    {
        private static readonly Color Blue = Color.FromArgb(37, 99, 235);
        private readonly PlcDriverPluginInfo? _driver;
        private readonly Dictionary<Parameter, Control> _editors = [];

        internal PlcConnectionOptions Result { get; private set; } = new();

        public DriverSettingsDialog()
        {
            InitializeComponent();
        }

        internal DriverSettingsDialog(PlcDriverPluginInfo driver, PlcConnectionOptions connection) : this()
        {
            _driver = driver;
            Result = connection.Copy();
            _driverName.Text = driver.DisplayName;
            AddParameterRows(driver, new Settings(connection));
        }

        internal static PlcConnectionOptions CreateDefaults(PlcDriverPluginInfo driver)
        {
            var settings = new Settings(new PlcConnectionOptions
            {
                Protocol = Enum.TryParse<PlcProtocol>(driver.Protocol, true, out var protocol)
                    ? protocol : PlcProtocol.Plugin,
                DriverId = driver.DriverId,
                Host = "127.0.0.1",
                Port = 0
            });
            foreach (var field in driver.ConnectionParameters)
            {
                if (!string.IsNullOrEmpty(field.DefaultValue))
                    settings.Set(field, field.DefaultValue);
            }
            var connection = settings.ToConnection();
            if (connection.Transport == NetworkTransport.Udp && PortParameter(driver)?.UdpDefaultPort is int udp)
                connection.Port = udp;
            return connection;
        }

        internal static string? GetValidationError(PlcDriverPluginInfo driver, PlcConnectionOptions connection)
        {
            var settings = new Settings(connection);
            var values = Fields(driver).ToDictionary(p => p.Key, settings.Get);
            foreach (var field in Fields(driver))
                if (ValidateField(field, values) is string error)
                    return error;
            return null;
        }

        private static IEnumerable<Parameter> Fields(PlcDriverPluginInfo driver) =>
            driver.ConnectionParameters.Where(p => p.Key is not ("host" or "port"));

        private static Parameter? PortParameter(PlcDriverPluginInfo driver) =>
            driver.ConnectionParameters.FirstOrDefault(p => p.Key == "port");

        // 设计器负责表格和列标题。运行时仅追加当前协议的分组、参数和说明。
        private void AddParameterRows(PlcDriverPluginInfo driver, Settings settings)
        {
            var table = _parameters;
            table.SuspendLayout();
            foreach (var group in Fields(driver).GroupBy(p => string.IsNullOrEmpty(p.Group) ? "常规" : p.Group))
            {
                AddNote(table, group.Key, true);
                foreach (var field in group)
                {
                    var editor = CreateEditor(field, settings.Get(field));
                    _editors.Add(field, editor);
                    var caption = field.Label;
                    if (field.Unit.Length != 0) caption += $" ({field.Unit})";
                    if (field.Advanced) caption += "（高级）";
                    if (field.Required) caption += " *";
                    int row = table.RowCount++;
                    table.Controls.Add(new Label
                    {
                        AutoSize = true, Text = caption, UseMnemonic = false,
                        Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 6, 12, 6)
                    }, 0, row);
                    table.Controls.Add(editor, 1, row);
                    if (editor is TextBox { Multiline: true } && !string.IsNullOrEmpty(field.Placeholder))
                        AddNote(table, field.Placeholder, false);
                    if (!string.IsNullOrWhiteSpace(field.HelpText))
                        AddNote(table, field.HelpText, false);
                }
            }
            table.ResumeLayout();
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (_driver != null)
                SaveSettings(_driver);
        }

        private static void AddNote(TableLayoutPanel table, string text, bool heading)
        {
            var label = new Label
            {
                Text = text, AutoSize = true, UseMnemonic = false, Dock = DockStyle.Fill,
                ForeColor = heading ? Blue : Color.FromArgb(100, 116, 139),
                Margin = heading ? new Padding(0, 12, 0, 6) : new Padding(0, 0, 0, 8)
            };
            table.Controls.Add(label, 0, table.RowCount++);
            table.SetColumnSpan(label, 2);
        }

        private static Control CreateEditor(Parameter field, string value)
        {
            Control editor;
            if (field.ParameterType == "switch")
            {
                editor = new CheckBox { AutoSize = true, Text = "启用", Checked = IsTrue(value) };
            }
            else if (field.ParameterType == "select")
            {
                var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                combo.Items.AddRange(field.Options.ToArray());
                combo.SelectedIndex = combo.FindStringExact(value);
                editor = combo;
            }
            else
            {
                bool secret = field.Secret || field.ParameterType == "password";
                bool multiline = !secret && field.ParameterType == "textarea";
                var input = new TextBox
                {
                    Text = value, UseSystemPasswordChar = secret,
                    Multiline = multiline, Height = multiline ? 66 : 28,
                    ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None
                };
                if (!multiline && !string.IsNullOrEmpty(field.Placeholder))
                    input.HandleCreated += (_, _) => MonitorUi.SetPlaceholder(input, field.Placeholder);
                editor = input;
            }
            editor.Enabled = !field.ReadOnly;
            editor.Name = field.Key;
            editor.AccessibleName = field.Label;
            editor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            editor.Margin = new Padding(0, 6, 0, 6);
            return editor;
        }

        private static bool IsTrue(string value) =>
            value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

        internal static string? ValidateField(Parameter field, Dictionary<string, string> values)
        {
            var value = values[field.Key];
            if (field.Required && string.IsNullOrWhiteSpace(value))
                return $"请填写“{field.Label}”。";
            if (field.ParameterType == "number")
            {
                if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
                    return $"“{field.Label}”需要填写整数。";
                if (n < field.Min || n > field.Max)
                    return $"“{field.Label}”的有效范围为 {field.Min} 至 {field.Max}。";
            }
            if (field.ParameterType == "select" && !field.Options.Contains(value, StringComparer.OrdinalIgnoreCase))
                return $"请选择“{field.Label}”。";
            if (field.Key == "driverOptions.cipRoutePath" && values.TryGetValue("driverOptions.cipRouteMode", out var mode) && mode == "Custom"
                && string.IsNullOrWhiteSpace(value))
                return "自定义路由模式需要填写 Route Path。";
            if (field.Key is "driverOptions.s7LocalTsap" or "driverOptions.s7RemoteTsap")
            {
                var hex = value.Trim().Replace(" ", "").Replace("-", "");
                if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) hex = hex.Substring(2);
                if (hex.Length != 4 || !hex.All(Uri.IsHexDigit))
                    return $"“{field.Label}”需要 4 位十六进制数，例如 0101。";
            }
            if (field.Key == "opcUaMessageSecurityMode" && (value == "None") != (values["opcUaSecurityPolicy"] == "None"))
                return "OPC UA 安全策略和消息安全模式需同时启用或同时设为 None。";
            return null;
        }

        private void SaveSettings(PlcDriverPluginInfo driver)
        {
            var values = _editors.ToDictionary(pair => pair.Key.Key, pair =>
                pair.Value is CheckBox check ? check.Checked.ToString() : pair.Value.Text);
            var settings = new Settings(Result);
            foreach (var pair in _editors)
            {
                var field = pair.Key;
                var editor = pair.Value;
                if (ValidateField(field, values) is string error)
                {
                    _scroll.ScrollControlIntoView(editor);
                    editor.Focus();
                    MessageBox.Show(this, error, "检查协议参数", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                settings.Set(field, values[field.Key]);
            }

            var updated = settings.ToConnection();
            var port = PortParameter(driver);
            if (updated.Transport != Result.Transport && port?.UdpDefaultPort is int udp &&
                int.TryParse(port.DefaultValue, out int tcp) && Result.Port == (Result.Transport == NetworkTransport.Udp ? udp : tcp))
                updated.Port = updated.Transport == NetworkTransport.Udp ? udp : tcp;
            Result = updated;
            DialogResult = DialogResult.OK;
        }

        // The catalog uses camelCase connection properties and a separate driverOptions.* namespace.
        internal sealed class Settings(PlcConnectionOptions source)
        {
            private const string Prefix = "driverOptions.";
            private static readonly JsonSerializerOptions Format = new()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter() }
            };
            private readonly JsonObject _connection = JsonSerializer.SerializeToNode(source, Format)!.AsObject();
            private readonly JsonObject _options = string.IsNullOrWhiteSpace(source.DriverOptionsJson)
                ? new JsonObject() : JsonNode.Parse(source.DriverOptionsJson)!.AsObject();

            internal string Get(Parameter field)
            {
                if (!field.Key.StartsWith(Prefix, StringComparison.Ordinal))
                    return _connection[field.Key]?.ToString() ?? field.DefaultValue;
                return _options[field.Key.Substring(Prefix.Length)]?.ToString() ?? field.DefaultValue;
            }

            internal void Set(Parameter field, string value)
            {
                // MQTT QoS is a numeric choice. Other lists may contain significant leading zeroes.
                JsonNode typed = field.ParameterType switch
                {
                    "number" => int.Parse(value, CultureInfo.InvariantCulture),
                    "select" when field.Key == "driverOptions.mqttQos" => int.Parse(value, CultureInfo.InvariantCulture),
                    "switch" => IsTrue(value),
                    _ => value
                };
                if (field.Key.StartsWith(Prefix, StringComparison.Ordinal))
                {
                    string key = field.Key.Substring(Prefix.Length);
                    if (value.Length == 0) _options.Remove(key);
                    else _options[key] = typed;
                }
                else _connection[field.Key] = typed;
            }

            internal PlcConnectionOptions ToConnection()
            {
                var result = _connection.Deserialize<PlcConnectionOptions>(Format)!;
                result.DriverOptionsJson = _options.ToJsonString();
                if (_options["modbusUnitId"] is JsonNode unit)
                    result.Rack = unit.GetValue<int>();
                return result;
            }
        }
    }
}

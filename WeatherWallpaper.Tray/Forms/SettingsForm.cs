using System.Drawing;
using System.Windows.Forms;
using WeatherWallpaper.Core;
using WeatherWallpaper.Infrastructure;

namespace WeatherWallpaper.Tray.Forms;

public sealed class SettingsForm : Form
{
    private readonly AppSettings _config;
    private readonly Func<Task>? _onSettingsSaved;
    
    private readonly NumericUpDown _updateIntervalInput;
    private readonly CheckBox _automaticLocationInput;
    private readonly NumericUpDown _latitudeInput;
    private readonly NumericUpDown _longitudeInput;

    public SettingsForm(
        AppSettings config,
        Func<Task>? onSettingsSaved = null)
    {
        _config = config;
        _onSettingsSaved = onSettingsSaved;
         
        _updateIntervalInput = new NumericUpDown();
        _automaticLocationInput = new CheckBox();
        _latitudeInput = new NumericUpDown();
        _longitudeInput = new NumericUpDown();
        
        InitializeWindow();
        InitializeControls();
    }

    private void InitializeWindow()
    {
        Text = "Weather Wallpaper Settings";

        StartPosition = FormStartPosition.CenterScreen;

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MaximizeBox = false;
        MinimizeBox = false;

        ClientSize = new Size(520, 420);

        Font = new Font("Segoe UI", 10);
    }

    private void InitializeControls()
    {
        var updateIntervalLabel = new Label
        {
            Text = "Update interval",
            AutoSize = true,
            Location = new Point(30, 30)
        };

        _updateIntervalInput.Minimum = 1;
        _updateIntervalInput.Maximum = 1440;
        _updateIntervalInput.Value = Math.Clamp(
                _config.Wallpaper.UpdateIntervalMinutes,
                (int)_updateIntervalInput.Minimum,
                (int)_updateIntervalInput.Maximum);
        _updateIntervalInput.Location = new Point(30, 60);
        _updateIntervalInput.Width = 100;
        
        var minutesLabel = new Label
        {
            Text="minutes",
            AutoSize = true,
            Location = new Point(140, 63)
        };

        var automaticLocationLabel = new Label
        {
            Text = "Location",
            AutoSize = true,
            Location = new Point(30, 105)
        };

        _automaticLocationInput.Text = "Use automatic location";
        _automaticLocationInput.AutoSize = true;
        _automaticLocationInput.Location = new Point(30, 135);
        _automaticLocationInput.Checked =
            _config.Weather.AutomaticLocation;

        _automaticLocationInput.CheckedChanged +=
            AutomaticLocationInput_CheckedChanged;

        var latitudeLabel = new Label
        {
            Text = "Latitude",
            AutoSize = true,
            Location = new Point(30, 180)
        };

        ConfigureCoordinateInput(
            _latitudeInput,
            _config.Weather.Latitude,
            -90,
            90,
            new Point(30, 210)
        );

        var LongitudeLabel = new Label
        {
            Text = "Longitude",
            AutoSize = true,
            Location = new Point(200, 180)
        };

        ConfigureCoordinateInput(
            _longitudeInput,
            _config.Weather.Longitude,
            -180,
            180,
            new Point(200, 210)
        );
            
        var saveButton = new Button
        {
            Text = "Save",
            Width = 100,
            Location = new Point(290, 350)
        };

        saveButton.Click += SaveButton_Click;

        var cancelButton = new Button
        {
            Text = "Cancel",
            Width = 100,
            Location = new Point(400, 350)
        };

        cancelButton.Click += (_, _) => Close();

        Controls.Add(updateIntervalLabel);
        Controls.Add(_updateIntervalInput);
        Controls.Add(minutesLabel);

        Controls.Add(automaticLocationLabel);
        Controls.Add(_automaticLocationInput);

        Controls.Add(latitudeLabel);
        Controls.Add(_latitudeInput);

        Controls.Add(LongitudeLabel);
        Controls.Add(_longitudeInput);
        
        Controls.Add(saveButton);
        Controls.Add(cancelButton);

        UpdateManualLocationState();
    }

    private static void ConfigureCoordinateInput(
        NumericUpDown input,
        double value,
        decimal minimum,
        decimal maximum,
        Point location)
    {
        input.Minimum = minimum;
        input.Maximum = maximum;
        input.DecimalPlaces = 6;
        input.Increment = 0.000001M;

        input.Value = Math.Clamp(
            (decimal)value,
            minimum,
            maximum);

        input.Location = location;
        input.Width = 140;
    }

    private void AutomaticLocationInput_CheckedChanged(
        object? sender,
        EventArgs e)
    {
        UpdateManualLocationState();
    }

    private void UpdateManualLocationState()
    {
        bool manualLocationEnabled = !_automaticLocationInput.Checked;

        _latitudeInput.Enabled = manualLocationEnabled;
        _longitudeInput.Enabled = manualLocationEnabled;
    }

    private async void SaveButton_Click(
        object? sender, 
        EventArgs e)
    {
        try 
        {
            _config.Wallpaper.UpdateIntervalMinutes =
                (int)_updateIntervalInput.Value;
        
            _config.Weather.AutomaticLocation =
                _automaticLocationInput.Checked;
        
            _config.Weather.Latitude =
                (double)_latitudeInput.Value;

            _config.Weather.Longitude =
                (double)_longitudeInput.Value;

            ConfigLoader.Save(_config);
        
            if (_onSettingsSaved is not null)
            {
                await _onSettingsSaved();
            }
        
            Close();
        }
          catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Failed to save settings:\n\n{ex.Message}",
                "Settings Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
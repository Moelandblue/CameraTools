using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Lumina.Excel.Sheets;

namespace CameraTools.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Plugin plugin;

    public MainWindow(Plugin plugin)
        : base("CameraTools##MainWindow", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(375, 330),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        this.plugin = plugin;

        TitleBarButtons.Add(new TitleBarButton
        {
            Icon = FontAwesomeIcon.Cog,
            IconOffset = new Vector2(1.5f, 1f),
            Click = _ => plugin.ToggleConfigUi(),
            ShowTooltip = () => ImGui.SetTooltip("Settings"),
        });
    }

    public void Dispose() { }

    public override void Draw()
    {
        ImGui.Spacing();

        var statusBarHeight = (ImGui.GetFrameHeightWithSpacing() * 2) + ImGui.GetStyle().ItemSpacing.Y;
        using (var child = ImRaii.Child("SomeChildWithAScrollbar", new Vector2(0, ImGui.GetContentRegionAvail().Y - statusBarHeight), true))
        {
            if (child.Success)
            {
                if (ImGui.CollapsingHeader("Camera Settings"))
                {
                }
            }
        }

        ImGui.Separator();
        var pos = Camera.GetPosition();
        ImGui.Text($"x: {pos.X:F2}  y: {pos.Y:F2}  z: {pos.Z:F2}  h: {Camera.GetHorizontalAngle():F2}  v: {Camera.GetVerticalAngle():F2}");
        ImGui.Text($"zoom: {Camera.GetZoom():F2}  fov: {Camera.GetFoV():F2}  tilt: {Camera.GetTilt():F2}");
    }
}

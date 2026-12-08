using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitFamilyPlacement.Updaters;
using System.Reflection;

namespace RevitFamilyPlacement;

/// <summary>
/// Revit external application entry point.
/// Registers the custom Ribbon tab, automation commands, and real-time element updater.
/// </summary>
public class App : IExternalApplication
{
    private const string TabName = "BIM Automation";
    private const string PanelName = "3D Placement";

    public Result OnStartup(UIControlledApplication application)
    {
        try
        {
            application.CreateRibbonTab(TabName);
        }
        catch
        {
            // Tab already exists.
        }

        RibbonPanel panel = application.CreateRibbonPanel(TabName, PanelName);
        string assemblyPath = Assembly.GetExecutingAssembly().Location;

        var autoPlaceBtn = new PushButtonData(
            "CMD_AUTO_PLACE",
            "Auto Place\nFamilies",
            assemblyPath,
            "RevitFamilyPlacement.Commands.AutoPlaceCommand")
        {
            ToolTip = "Evaluate surrounding 3D geometry via raycasting and place matching parametric families."
        };

        var liveSyncBtn = new PushButtonData(
            "CMD_LIVE_SYNC",
            "Live Sync\nOptions",
            assemblyPath,
            "RevitFamilyPlacement.Commands.OpenLiveSyncCommand")
        {
            ToolTip = "Open non-blocking WPF controls to adjust rules and sync model parameters live."
        };

        panel.AddItem(autoPlaceBtn);
        panel.AddItem(liveSyncBtn);

        var updater = new ElementParameterUpdater(application.ActiveAddInId);
        UpdaterRegistry.RegisterUpdater(updater, true);

        var categoryFilter = new ElementCategoryFilter(BuiltInCategory.OST_GenericModel);
        UpdaterRegistry.AddTrigger(updater.GetUpdaterId(), categoryFilter, Element.GetChangeTypeElementAddition());
        UpdaterRegistry.AddTrigger(updater.GetUpdaterId(), categoryFilter, Element.GetChangeTypeAny());

        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        var updater = new ElementParameterUpdater(application.ActiveAddInId);
        if (UpdaterRegistry.IsUpdaterRegistered(updater.GetUpdaterId()))
        {
            UpdaterRegistry.UnregisterUpdater(updater.GetUpdaterId());
        }

        return Result.Succeeded;
    }
}

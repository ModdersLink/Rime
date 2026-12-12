using System.Windows.Input;

namespace RimeLib.UI.ViewModels;

/// <summary>An item of a menu built at run time (Window → Game Explorers, Open Recent...).</summary>
public sealed record MenuEntry(string Header, ICommand Command, object? Parameter = null);

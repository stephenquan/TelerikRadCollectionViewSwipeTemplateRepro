// ProduceModel.cs

using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace TelerikRadCollectionViewSwipeTemplateRepro;

sealed partial class ProduceModel : ObservableObject
{
	public ObservableCollection<InstanceItem> Items { get; } =
	[
		new("Honeycrisp apple", 1.49m),
		new("Broccoli crown", 2.29m),
		new("Yellow bell pepper", 1.79m),
		new("Market sample", 0.00m, canRemove: false),
	];

	[ObservableProperty]
	public partial string LastAction { get; set; } = "No item action yet.";

	[RelayCommand(CanExecute = nameof(HasItem))]
	void Open(InstanceItem item) => LastAction = $"Opened {item.Name}.";

	[RelayCommand(CanExecute = nameof(HasItem))]
	void ShowDetails(InstanceItem item) => LastAction = $"{item.Name}: {item.UsdPrice} USD.";

	[RelayCommand(CanExecute = nameof(CanRemove))]
	void Remove(InstanceItem item)
	{
		Items.Remove(item);
		LastAction = $"Removed {item.Name}.";
	}

	static bool HasItem(InstanceItem? item) => item is not null;

	static bool CanRemove(InstanceItem? item) => item is { CanRemove: true };
}

sealed class InstanceItem(string name, decimal price, bool canRemove = true)
{
	public string Name { get; } = name;

	public string UsdPrice { get; } = price.ToString("C", CultureInfo.GetCultureInfo("en-US"));

	public bool CanRemove { get; } = canRemove;
}

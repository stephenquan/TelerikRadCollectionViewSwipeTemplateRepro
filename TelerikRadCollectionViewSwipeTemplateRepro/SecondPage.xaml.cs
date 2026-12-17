// SecondPage.xaml.cs

namespace TelerikRadCollectionViewSwipeTemplateRepro;

/// <summary>
/// Hosts the collection view repro with or without the template workaround.
/// </summary>
public partial class SecondPage : ContentPage, IQueryAttributable
{
	internal const string UseWorkaroundParameter = "useWorkaround";

	/// <summary>
	/// Initializes the repro page.
	/// </summary>
	public SecondPage()
	{
		InitializeComponent();
	}

	/// <inheritdoc />
	void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (BindingContext is ProduceModel)
		{
			return;
		}

		var useWorkaround = query.TryGetValue(UseWorkaroundParameter, out var value) && value is true;
		Title = useWorkaround ? "Produce (with workaround)" : "Produce (without workaround)";
		if (useWorkaround)
		{
			ProduceList.ItemTemplate = BindTemplateToItem(ProduceList.ItemTemplate);
			ProduceList.EndSwipeTemplate = BindTemplateToItem(ProduceList.EndSwipeTemplate);
		}

		BindingContext = new ProduceModel();
	}

	void OnItemContextChanged(object? sender, EventArgs e) =>
		VerifyItemContext(sender, nameof(ProduceList.ItemTemplate));

	void OnSwipeContextChanged(object? sender, EventArgs e) =>
		VerifyItemContext(sender, nameof(ProduceList.EndSwipeTemplate));

	static void VerifyItemContext(object? sender, string template)
	{
		if (sender is BindableObject { BindingContext: ProduceModel })
		{
			throw new InvalidOperationException(
				$"Intentional repro exception: {template} received {nameof(ProduceModel)} as its binding context; expected {nameof(InstanceItem)}.");
		}
	}

	static DataTemplate BindTemplateToItem(DataTemplate template) => new(() =>
	{
		if (template.CreateContent() is not View view)
		{
			throw new InvalidOperationException("The produce template must create a view.");
		}

		// Avoid inheriting the folder model before Telerik supplies the row context.
		view.SetBinding(BindingContextProperty,
			BindingBase.Create(static (InstanceItem item) => item,
				source: new RelativeBindingSource(RelativeBindingSourceMode.FindAncestorBindingContext, typeof(InstanceItem))));
		return view;
	});
}

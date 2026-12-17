# Telerik RadCollectionView swipe-template binding context repro

This repository contains a standalone .NET MAUI app for reporting a suspected Telerik `RadCollectionView` issue on Windows. The same collection view can be opened with or without a binding-context workaround. It uses in-memory produce and USD prices rather than any Survey123 data or dependencies.

## Bug report

**Summary:** When item swiping is enabled, the roots of `RadCollectionView.ItemTemplate` and `RadCollectionView.EndSwipeTemplate` can temporarily receive the surrounding view model as their `BindingContext` during initial rendering. Both templates are typed to the row item. The mismatch can occur before any user swipe.

**Affected components:** Telerik UI for .NET MAUI `RadCollectionView`, specifically `ItemTemplate` and `EndSwipeTemplate` with `IsItemSwipeEnabled="True"`. In the sample, the page model is `ProduceModel` and every row is an `InstanceItem`. The row's **Open** button and the swipe template's **Details** and **Remove** buttons bind to CommunityToolkit.Mvvm-generated commands that expect an `InstanceItem` as their parameter.

**Expected:** Once a template has a non-null binding context for a row, it receives the corresponding `InstanceItem`, not the containing `ProduceModel`.

**Actual:** Without the workaround, the app has observed `ProduceModel` on both template roots before they receive an `InstanceItem`. The repro deliberately throws an `InvalidOperationException` as soon as either template receives `ProduceModel`. The exception names the affected template and both types. It demonstrates the context mismatch, not that Telerik itself throws or that an invalid value reaches `CanExecute`. The original Survey123 crash was not reproduced without this assertion.

## Environment and steps to reproduce

- Windows (x64), .NET MAUI 11.0.10, .NET SDK 11.0.101
- Telerik UI for .NET MAUI 16.0.0, CommunityToolkit.Mvvm 8.4.2
- The project selects the `XamlC` inflator to match the original app's configuration. .NET MAUI 11 may report a deprecation warning for this setting.

1. Make Telerik's NuGet feed and a valid Telerik license available to your development environment.
2. Open `TelerikRadCollectionViewSwipeTemplateRepro.slnx` in Visual Studio, select **Windows Machine**, and start the app.
3. Select **Open without workaround**. The app stops on navigation with the intentional exception, before a swipe is needed.
4. Restart the app and select **Open with workaround**. The page renders without the exception. Select **Open** on a row or swipe left to reveal **Details** and **Remove**. **Remove** is intentionally disabled for the Market sample.

## Workaround

In [`SecondPage.xaml.cs`](TelerikRadCollectionViewSwipeTemplateRepro/SecondPage.xaml.cs), wrap both `ItemTemplate` and `EndSwipeTemplate` before assigning the page model that supplies the rows. The wrapper creates the original template's root view and explicitly binds that view's `BindingContext` to the nearest ancestor binding context of type `InstanceItem`:

```csharp
view.SetBinding(BindingContextProperty,
    BindingBase.Create(static (InstanceItem item) => item,
        source: new RelativeBindingSource(
            RelativeBindingSourceMode.FindAncestorBindingContext,
            typeof(InstanceItem))));
```

This prevents the roots from inheriting `ProduceModel` while the row context is being established. Item swiping and the original command bindings stay enabled.

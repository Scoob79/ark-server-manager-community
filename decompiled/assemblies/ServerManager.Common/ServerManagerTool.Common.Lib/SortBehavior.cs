using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace ServerManagerTool.Common.Lib;

public static class SortBehavior
{
	public static readonly DependencyProperty CanUserSortColumnsProperty = DependencyProperty.RegisterAttached("CanUserSortColumns", typeof(bool), typeof(SortBehavior), new FrameworkPropertyMetadata(OnCanUserSortColumnsChanged));

	public static readonly DependencyProperty CanUseSortProperty = DependencyProperty.RegisterAttached("CanUseSort", typeof(bool), typeof(SortBehavior), new FrameworkPropertyMetadata(true));

	public static readonly DependencyProperty SortDirectionProperty = DependencyProperty.RegisterAttached("SortDirection", typeof(ListSortDirection?), typeof(SortBehavior));

	public static readonly DependencyProperty SortExpressionProperty = DependencyProperty.RegisterAttached("SortExpression", typeof(string), typeof(SortBehavior));

	public static readonly DependencyProperty IsDefaultSortProperty = DependencyProperty.RegisterAttached("IsDefaultSort", typeof(bool), typeof(SortBehavior), new FrameworkPropertyMetadata(false));

	[AttachedPropertyBrowsableForType(typeof(ListView))]
	public static bool GetCanUserSortColumns(ListView element)
	{
		return (bool)(element?.GetValue(CanUserSortColumnsProperty) ?? ((object)false));
	}

	[AttachedPropertyBrowsableForType(typeof(ListView))]
	public static void SetCanUserSortColumns(ListView element, bool value)
	{
		element?.SetValue(CanUserSortColumnsProperty, value);
	}

	[AttachedPropertyBrowsableForType(typeof(GridViewColumn))]
	public static bool GetCanUseSort(GridViewColumn element)
	{
		return (bool)(element?.GetValue(CanUseSortProperty) ?? ((object)false));
	}

	[AttachedPropertyBrowsableForType(typeof(GridViewColumn))]
	public static void SetCanUseSort(GridViewColumn element, bool value)
	{
		element?.SetValue(CanUseSortProperty, value);
	}

	[AttachedPropertyBrowsableForType(typeof(GridViewColumn))]
	public static ListSortDirection? GetSortDirection(GridViewColumn element)
	{
		return (ListSortDirection?)element.GetValue(SortDirectionProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(GridViewColumn))]
	public static void SetSortDirection(GridViewColumn element, ListSortDirection? value)
	{
		element?.SetValue(SortDirectionProperty, value);
	}

	[AttachedPropertyBrowsableForType(typeof(GridViewColumn))]
	public static string GetSortExpression(GridViewColumn element)
	{
		return (string)element?.GetValue(SortExpressionProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(GridViewColumn))]
	public static void SetSortExpression(GridViewColumn element, string value)
	{
		element?.SetValue(SortExpressionProperty, value);
	}

	[AttachedPropertyBrowsableForType(typeof(GridViewColumn))]
	public static bool GetIsDefaultSort(GridViewColumn element)
	{
		return (bool)(element?.GetValue(IsDefaultSortProperty) ?? ((object)false));
	}

	[AttachedPropertyBrowsableForType(typeof(GridViewColumn))]
	public static void SetIsDefaultSort(GridViewColumn element, bool value)
	{
		element?.SetValue(IsDefaultSortProperty, value);
	}

	private static void OnCanUserSortColumnsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ListView listView = (ListView)d;
		if ((bool)e.NewValue)
		{
			listView.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnColumnHeaderClick));
			if (listView.IsLoaded)
			{
				DoInitialSort(listView);
			}
			else
			{
				listView.Loaded += OnLoaded;
			}
		}
		else
		{
			listView.RemoveHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnColumnHeaderClick));
		}
	}

	private static void OnLoaded(object sender, RoutedEventArgs e)
	{
		ListView obj = (ListView)e.Source;
		obj.Loaded -= OnLoaded;
		DoInitialSort(obj);
	}

	private static void DoInitialSort(ListView listView)
	{
		GridViewColumn gridViewColumn = ((GridView)listView.View).Columns.FirstOrDefault((GridViewColumn c) => GetIsDefaultSort(c));
		if (gridViewColumn != null)
		{
			DoSort(listView, gridViewColumn);
		}
	}

	private static void OnColumnHeaderClick(object sender, RoutedEventArgs e)
	{
		if (e.OriginalSource is GridViewColumnHeader gridViewColumnHeader && GetCanUseSort(gridViewColumnHeader.Column))
		{
			DoSort((ListView)e.Source, gridViewColumnHeader.Column);
		}
	}

	private static void DoSort(ListView listView, GridViewColumn newColumn)
	{
		GridView gridView = (GridView)listView.View;
		SortDescriptionCollection sortDescriptions = listView.Items.SortDescriptions;
		ListSortDirection listSortDirection = ListSortDirection.Ascending;
		string text = ResolveSortExpression(newColumn);
		if (text == null)
		{
			return;
		}
		if (sortDescriptions.Count > 0)
		{
			if (sortDescriptions[0].PropertyName == text)
			{
				listSortDirection = ((GetSortDirection(newColumn) == ListSortDirection.Ascending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
			}
			else
			{
				foreach (GridViewColumn item in gridView.Columns.Where((GridViewColumn c) => GetSortDirection(c).HasValue))
				{
					SetSortDirection(item, null);
				}
			}
			sortDescriptions.Clear();
		}
		sortDescriptions.Add(new SortDescription(text, listSortDirection));
		SetSortDirection(newColumn, listSortDirection);
		GridViewColumn gridViewColumn = gridView.Columns.FirstOrDefault((GridViewColumn c) => GetIsDefaultSort(c));
		if (gridViewColumn != null)
		{
			string text2 = ResolveSortExpression(gridViewColumn);
			if (text2 != null && !text2.Equals(text))
			{
				sortDescriptions.Add(new SortDescription(text2, ListSortDirection.Ascending));
			}
		}
	}

	private static string ResolveSortExpression(GridViewColumn column)
	{
		string sortExpression = GetSortExpression(column);
		if (sortExpression == null)
		{
			if (!(column.DisplayMemberBinding is Binding binding))
			{
				return null;
			}
			return binding.Path.Path;
		}
		return sortExpression;
	}
}

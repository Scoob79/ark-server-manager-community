using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using ServerManagerTool.Common.Controls;

namespace ServerManagerTool.Common.Utils;

public static class WindowUtils
{
	private static Dictionary<string, DependencyProperty> BindingProperties = new Dictionary<string, DependencyProperty>
	{
		{
			"System.Windows.Controls.CheckBox",
			ToggleButton.IsCheckedProperty
		},
		{
			"System.Windows.Controls.ComboBox",
			ItemsControl.ItemsSourceProperty
		},
		{
			"System.Windows.Controls.TextBox",
			TextBox.TextProperty
		},
		{
			"System.Windows.Controls.Slider",
			RangeBase.ValueProperty
		},
		{
			"System.Windows.Controls.DataGrid",
			ItemsControl.ItemsSourceProperty
		},
		{
			"ServerManagerTool.Common.Controls.AnnotatedSlider",
			AnnotatedSlider.ValueProperty
		},
		{
			"ServerManagerTool.Common.Controls.AnnotatedCheckBoxAndFloatSlider",
			AnnotatedCheckBoxAndFloatSlider.ValueProperty
		},
		{
			"ServerManagerTool.Common.Controls.AnnotatedCheckBoxAndIntegerSlider",
			AnnotatedCheckBoxAndIntegerSlider.ValueProperty
		},
		{
			"ServerManagerTool.Common.Controls.AnnotatedCheckBoxAndLongSlider",
			AnnotatedCheckBoxAndLongSlider.ValueProperty
		},
		{
			"ServerManagerTool.Common.Controls.CheckBoxAndTextBlock",
			CheckBoxAndTextBlock.IsCheckedProperty
		}
	};

	public static void RemoveDefaultResourceDictionary(Window window, string defaultDictionary)
	{
		if (window != null)
		{
			ResourceDictionary resourceDictionary = window.Resources.MergedDictionaries.FirstOrDefault((ResourceDictionary d) => d.Source.OriginalString.Contains(defaultDictionary));
			if (resourceDictionary != null)
			{
				window.Resources.MergedDictionaries.Remove(resourceDictionary);
			}
		}
	}

	public static void RemoveDefaultResourceDictionary(UserControl control, string defaultDictionary)
	{
		if (control != null)
		{
			ResourceDictionary resourceDictionary = control.Resources.MergedDictionaries.FirstOrDefault((ResourceDictionary d) => d.Source.OriginalString.Contains(defaultDictionary));
			if (resourceDictionary != null)
			{
				control.Resources.MergedDictionaries.Remove(resourceDictionary);
			}
		}
	}

	public static T TryFindParent<T>(DependencyObject child) where T : DependencyObject
	{
		DependencyObject parentObject = GetParentObject(child);
		if (parentObject == null)
		{
			return null;
		}
		if (parentObject is T result)
		{
			return result;
		}
		return TryFindParent<T>(parentObject);
	}

	public static DependencyObject GetParentObject(DependencyObject child)
	{
		if (child == null)
		{
			return null;
		}
		ContentElement contentElement = child as ContentElement;
		DependencyObject dependencyObject = null;
		if (contentElement != null)
		{
			dependencyObject = ContentOperations.GetParent(contentElement);
			if (dependencyObject != null)
			{
				return dependencyObject;
			}
			return (contentElement as FrameworkContentElement)?.Parent;
		}
		dependencyObject = VisualTreeHelper.GetParent(child);
		if (dependencyObject == null)
		{
			dependencyObject = LogicalTreeHelper.GetParent(child);
		}
		return dependencyObject;
	}

	public static void UpdateBindingSources(DependencyObject obj, params DependencyProperty[] properties)
	{
		foreach (DependencyProperty dp in properties)
		{
			BindingOperations.GetBindingExpression(obj, dp)?.UpdateSource();
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(obj);
		for (int j = 0; j < childrenCount; j++)
		{
			UpdateBindingSources(VisualTreeHelper.GetChild(obj, j), properties);
		}
	}

	public static T TryFindFromPoint<T>(UIElement reference, Point point) where T : DependencyObject
	{
		if (!(reference.InputHitTest(point) is DependencyObject dependencyObject))
		{
			return null;
		}
		if (dependencyObject is T)
		{
			return (T)dependencyObject;
		}
		return TryFindParent<T>(dependencyObject);
	}

	public static List<(string setting, Control control)> GetLogicalTreeControls(DependencyObject parent)
	{
		List<(string, Control)> list = new List<(string, Control)>();
		foreach (DependencyObject item in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
		{
			bool flag = true;
			Visual childControl = item as Visual;
			if (childControl != null)
			{
				DependencyProperty value = BindingProperties.FirstOrDefault((KeyValuePair<string, DependencyProperty> b) => b.Key.Equals(childControl.GetType().FullName)).Value;
				if (value != null)
				{
					Binding binding = BindingOperations.GetBinding(childControl, value);
					if (binding != null)
					{
						list.Add((binding.Path.Path, item as Control));
						flag = false;
					}
				}
			}
			if (flag)
			{
				list.AddRange(GetLogicalTreeControls(item));
			}
		}
		return list;
	}
}

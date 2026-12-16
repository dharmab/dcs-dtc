using System.Diagnostics.CodeAnalysis;

namespace DTC.Utilities.Extensions;

public static class ToolStripExtensions
{
    /// <summary>
    /// Shows or hides the separators of a menu or toolbar. A separator is hidden if it would be
    /// the first or last visible item, or if it would follow another separator. Other
    /// separators are shown.
    /// </summary>
    /// <param name="items">The items of the menu or toolbar.</param>
    /// <param name="includeSubmenus">If true, also cleans up the separators of submenus.</param>
    public static void CleanUpSeparators(
        this ToolStripItemCollection items,
        bool includeSubmenus = true
    )
    {
        // True after a visible item that is not a separator, until the next kept separator.
        bool canInsertSeparator = false;

        List<ToolStripSeparator> keepers = new List<ToolStripSeparator>();
        List<ToolStripSeparator> gonners = new List<ToolStripSeparator>();

        ToolStripSeparator? lastSeparator = null;

        for (int i = 0; i < items.Count; i++)
        {
            ToolStripItem item = items[i];

            if (item is ToolStripSeparator separator)
            {
                if (canInsertSeparator)
                {
                    keepers.Add(separator);
                    lastSeparator = separator;
                    canInsertSeparator = false;
                }
                else
                {
                    gonners.Add(separator);
                }
            }
            else
            {
                if (item.Available)
                {
                    canInsertSeparator = true;
                }
            }

            if (includeSubmenus && item is ToolStripDropDownItem dropDownItem)
            {
                dropDownItem.DropDownItems.CleanUpSeparators(true);
            }
        }

        if (!canInsertSeparator && lastSeparator != null)
        {
            // No visible item follows the last kept separator.
            gonners.Add(lastSeparator);
        }

        // Shows before it hides, because the last separator can be in both lists, and it must
        // end up hidden.
        foreach (var separator in keepers)
        {
            separator.Visible = true;
        }
        foreach (var separator in gonners)
        {
            separator.Visible = false;
        }
    }
}

public static class Extension
{
    public static void Deconstruct<T>(
        this IList<T> list,
        [MaybeNull] out T first,
        out IList<T> rest
    )
    {
        first = list.Count > 0 ? list[0] : default(T);
        rest = list.Skip(1).ToList();
    }

    public static void Deconstruct<T>(
        this IList<T> list,
        [MaybeNull] out T first,
        [MaybeNull] out T second,
        out IList<T> rest
    )
    {
        first = list.Count > 0 ? list[0] : default(T);
        second = list.Count > 1 ? list[1] : default(T);
        rest = list.Skip(2).ToList();
    }

    public static bool InBounds<T>(this IList<T> list, int index)
    {
        return index >= 0 && index < list.Count;
    }

    public static void InsertBefore<T>(this IList<T> list, T itemToInsert, T itemBefore)
    {
        var idx = list.IndexOf(itemBefore);
        if (idx == -1)
        {
            throw new ArgumentException("Item not found in list");
        }
        list.Insert(idx, itemToInsert);
    }

    public static void InsertAfter<T>(this IList<T> list, T itemToInsert, T itemBefore)
    {
        var idx = list.IndexOf(itemBefore);
        if (idx == -1)
        {
            throw new ArgumentException("Item not found in list");
        }
        list.Insert(idx + 1, itemToInsert);
    }
}

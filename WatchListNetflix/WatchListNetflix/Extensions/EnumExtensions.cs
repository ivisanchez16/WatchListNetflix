using System.ComponentModel;

namespace WatchListNetflix.Extensions;

public static class EnumExtensions
{
    public static string ToText(this Enum e) => e.GetType().GetMember(e.ToString()).FirstOrDefault()?.GetCustomAttributes(typeof(DescriptionAttribute), false).Cast<DescriptionAttribute>().FirstOrDefault()?.Description ?? e.ToString();
}

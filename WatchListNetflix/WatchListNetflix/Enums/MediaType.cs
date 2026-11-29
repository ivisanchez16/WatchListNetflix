using System.ComponentModel;

namespace WatchListNetflix.Enums;

public enum MediaType
{
    [Description("Film")] Film = 1,
    [Description("Series")] Series = 2
}

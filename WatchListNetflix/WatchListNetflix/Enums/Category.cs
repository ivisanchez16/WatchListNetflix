using System.ComponentModel;

namespace WatchListNetflix.Enums;

public enum Category
{
    Comedy = 1,
    Action = 2,
    Romance = 3,
    Thriller = 4,
    Fantasy = 5,
    Horror = 6,
    [Description("Science Fiction")] ScienceFiction = 7,
    Drama = 8
}

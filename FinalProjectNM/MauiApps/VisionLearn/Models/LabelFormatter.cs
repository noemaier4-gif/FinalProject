using System.Globalization;

namespace Models
{
    public static class LabelFormatter
    {
        public static string Pretty(string label)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                return string.Empty;
            }

            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(label.Trim());
        }

        public static string Percent(double confidence) => $"{confidence * 100:0.#}%";
    }
}

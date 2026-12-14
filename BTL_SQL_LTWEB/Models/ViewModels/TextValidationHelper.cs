using System.Text.RegularExpressions;

namespace BTL_SQL_LTWEB.Models.ViewModels
{
    public static class TextValidationHelper
    {
        private static readonly Regex HasLetterRegex = new(@"\p{L}", RegexOptions.Compiled);
        private static readonly Regex RepeatedCharRegex = new(@"(.)\1{3,}", RegexOptions.Compiled);
        private static readonly Regex VietnameseVowelRegex = new(@"[aàáảãạăằắẳẵặâầấẩẫậeèéẻẽẹêềếểễệiìíỉĩịoòóỏõọôồốổỗộơờớởỡợuùúủũụưừứửữựyỳýỷỹỵ]", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ConsonantClusterRegex = new(@"[bcdfghjklmnpqrstvwxzđ]{5,}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex PhoneRegex = new(@"(0|\+84)[35789]\d{8}", RegexOptions.Compiled);
        private static readonly Regex EmailRegex = new(@"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}", RegexOptions.Compiled);
        private static readonly Regex UrlRegex = new(@"https?://\S+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static bool IsMeaningfulPhrase(string? input, int minWords = 2)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            string text = input.Trim();
            if (!HasLetterRegex.IsMatch(text)) return false;
            if (RepeatedCharRegex.IsMatch(text)) return false;

            var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            int validWords = 0;
            foreach (var word in words)
            {
                if (!HasLetterRegex.IsMatch(word)) continue;
                if (ConsonantClusterRegex.IsMatch(word)) return false;
                if (VietnameseVowelRegex.IsMatch(word))
                {
                    validWords++;
                }
            }

            return validWords >= minWords;
        }

        public static bool IsValidLocation(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            string text = input.Trim();
            if (text.Length < 4 || !HasLetterRegex.IsMatch(text)) return false;
            if (RepeatedCharRegex.IsMatch(text)) return false;
            if (ConsonantClusterRegex.IsMatch(text)) return false;
            return true;
        }

        public static bool IsValidContact(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            string text = input.Trim();
            if (text.Length < 8 || text.Length > 300) return false;
            return PhoneRegex.IsMatch(text) || EmailRegex.IsMatch(text) || UrlRegex.IsMatch(text);
        }

        public static bool ValidateEmbeddedDateAndWeekday(string? input, bool checkNotPast, out string? errorMessage)
        {
            errorMessage = null;
            if (string.IsNullOrWhiteSpace(input)) return true;

            var dateMatches = Regex.Matches(input, @"\b(\d{1,2})[/\-](\d{1,2})(?:[/\-](\d{2,4}))?\b");
            if (dateMatches.Count == 0) return true;

            var m = dateMatches[0];
            int day = int.Parse(m.Groups[1].Value);
            int month = int.Parse(m.Groups[2].Value);
            int year = m.Groups[3].Success ? int.Parse(m.Groups[3].Value) : DateTime.Today.Year;
            if (year < 100) year += 2000;

            if (!DateTime.TryParseExact($"{day:D2}/{month:D2}/{year:D4}", "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
            {
                errorMessage = $"Ngày {day:D2}/{month:D2}/{year:D4} không tồn tại trên lịch.";
                return false;
            }

            if (checkNotPast && parsedDate.Date < DateTime.Today)
            {
                errorMessage = "Ngày diễn ra trong thông báo không được nằm trong quá khứ.";
                return false;
            }

            var weekdayMatch = Regex.Match(input, @"\b(thứ\s*(hai|ba|tư|năm|sáu|bảy|[2-7])|chủ\s*nhật|cn)\b", RegexOptions.IgnoreCase);
            if (weekdayMatch.Success)
            {
                string w = weekdayMatch.Value.ToLowerInvariant().Replace(" ", "");
                DayOfWeek? expectedDow = w switch
                {
                    "thứ2" or "thứhai" => DayOfWeek.Monday,
                    "thứ3" or "thứba" => DayOfWeek.Tuesday,
                    "thứ4" or "thứtư" => DayOfWeek.Wednesday,
                    "thứ5" or "thứnăm" => DayOfWeek.Thursday,
                    "thứ6" or "thứsáu" => DayOfWeek.Friday,
                    "thứ7" or "thứbảy" => DayOfWeek.Saturday,
                    "chủnhật" or "cn" => DayOfWeek.Sunday,
                    _ => null
                };

                if (expectedDow.HasValue && parsedDate.DayOfWeek != expectedDow.Value)
                {
                    string actualVi = parsedDate.DayOfWeek switch
                    {
                        DayOfWeek.Monday => "Thứ Hai",
                        DayOfWeek.Tuesday => "Thứ Ba",
                        DayOfWeek.Wednesday => "Thứ Tư",
                        DayOfWeek.Thursday => "Thứ Năm",
                        DayOfWeek.Friday => "Thứ Sáu",
                        DayOfWeek.Saturday => "Thứ Bảy",
                        DayOfWeek.Sunday => "Chủ Nhật",
                        _ => ""
                    };
                    errorMessage = $"Thứ trong tuần không khớp với ngày {parsedDate:dd/MM/yyyy} (ngày này là {actualVi}).";
                    return false;
                }
            }

            return true;
        }
    }
}

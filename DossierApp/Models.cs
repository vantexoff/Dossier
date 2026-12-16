namespace DossierApp
{
    public class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string WarCrimes { get; set; } = "";
        public string PhotoUrl { get; set; } = "";

        public string DossierNumber => "ДЕЛО № " + Id.ToString("D4");

        // Список в БД хранится одной строкой: записи разделяются ; или переносом строки
        public List<CrimeItem> CrimesList
        {
            get
            {
                var result = new List<CrimeItem>();
                if (string.IsNullOrWhiteSpace(WarCrimes)) return result;

                var parts = WarCrimes.Split(new[] { ';', '\n', '\r' },
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                for (int i = 0; i < parts.Length; i++)
                    result.Add(new CrimeItem { Number = i + 1, Text = parts[i] });

                return result;
            }
        }
    }

    public class CrimeItem
    {
        public int Number { get; set; }
        public string Text { get; set; } = "";
    }
}

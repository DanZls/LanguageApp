using System.Text;

namespace LanguageApp.Infrastructure.Resources;

/// <summary>Minimal RFC 4180 reader: comma separated, double-quoted fields may contain commas, quotes ("") and line breaks.</summary>
internal static class CsvReader {
	public static List<string[]> Read(string text) {
		List<string[]> rows = [];
		List<string> row = [];
		StringBuilder field = new();
		bool inQuotes = false;
		bool fieldStarted = false;

		for (int i = 0; i < text.Length; i++) {
			char c = text[i];
			if (inQuotes) {
				if (c == '"') {
					if (i + 1 < text.Length && text[i + 1] == '"') {
						field.Append('"');
						i++;
					} else {
						inQuotes = false;
					}
				} else {
					field.Append(c);
				}
				continue;
			}

			switch (c) {
				case '"':
					inQuotes = true;
					fieldStarted = true;
					break;
				case ',':
					row.Add(field.ToString());
					field.Clear();
					fieldStarted = true;
					break;
				case '\r':
					break;
				case '\n':
					EndRow();
					break;
				default:
					field.Append(c);
					fieldStarted = true;
					break;
			}
		}
		EndRow();
		return rows;

		void EndRow() {
			if (fieldStarted || field.Length > 0 || row.Count > 0) {
				row.Add(field.ToString());
				rows.Add(row.ToArray());
			}
			row.Clear();
			field.Clear();
			fieldStarted = false;
		}
	}
}

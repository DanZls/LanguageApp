using LanguageApp.Application.Tools;

namespace LanguageApp.Infrastructure.Tools;

internal sealed class DictionaryCombiner : IDictionaryCombiner {
	public async Task CombineDictionaryPagesAsync(CancellationToken cancellationToken = default) {
		const int startPage = 0;
		const int endPage = 901;
		await File.WriteAllTextAsync(ResourcePaths.OzhegovCombined, "", cancellationToken);
		await using StreamWriter writer = File.AppendText(ResourcePaths.OzhegovCombined);
		for (int pageNumber = startPage; pageNumber <= endPage; pageNumber++) {
			string pageFilePath = ResourcePaths.OzhegovPagesTemplate.Replace("{pageNumber}", pageNumber.ToString());
			string[] pageLines = await File.ReadAllLinesAsync(pageFilePath, cancellationToken);
			foreach (string pageLine in pageLines) {
				if (pageLine.Trim() == "")
					continue;
				await writer.WriteLineAsync(pageLine.Trim().Replace("ё", "е"));
			}
		}
	}
}

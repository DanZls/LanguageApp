using LanguageApp.Application.Abstractions;

namespace LanguageApp.Application.Translations;

/// <summary>Picks which of the due translations make up the "current bucket" served to the client.</summary>
public static class LearningBatchSelector {
	/// <param name="candidates">Due candidates ordered by ascending frequency index.</param>
	public static List<LearningCandidate> Select(IReadOnlyList<LearningCandidate> candidates, int batchMaxSize) {
		if (candidates.Count == 0)
			return [];

		// Already-learned translations (learned at least once) take priority: if there are any,
		// the first batchMaxSize of them are used. Otherwise fall back to the frequency bucket.
		List<LearningCandidate> learned = candidates
			.Where(c => c.LastLearnAt != null)
			.Take(batchMaxSize)
			.ToList();

		List<LearningCandidate> selected;
		if (learned.Count != 0) {
			selected = learned;
		} else {
			int firstBucket = BucketOf(candidates[0].TranslationId, batchMaxSize);
			selected = candidates.Where(c => BucketOf(c.TranslationId, batchMaxSize) == firstBucket).ToList();
		}

		return selected
			.OrderBy(c => c.LastViewAt)
			.ThenBy(c => c.TranslationId)
			.ToList();
	}

	// TranslationId starts at 1, so with a batch size of 50 the buckets are 1-50, 51-100, ...
	private static int BucketOf(int translationId, int batchMaxSize) =>
		(translationId - 1) / batchMaxSize;
}

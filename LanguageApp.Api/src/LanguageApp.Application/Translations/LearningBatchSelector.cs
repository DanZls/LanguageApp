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
			int firstBucket = BucketOf(candidates[0].FrequencyIndex, batchMaxSize);
			selected = candidates.Where(c => BucketOf(c.FrequencyIndex, batchMaxSize) == firstBucket).ToList();
		}

		return selected
			.OrderBy(c => c.LastViewAt)
			.ThenBy(c => c.FrequencyIndex)
			.ToList();
	}

	private static int BucketOf(int frequencyIndex, int batchMaxSize) =>
		(int)Math.Floor((double)frequencyIndex / batchMaxSize);
}

using LanguageApp.Application.Abstractions;
using LanguageApp.Domain.Entities;

namespace LanguageApp.Application.Users;

public interface IUserService {
	Task AddUserAsync(string userEmail, CancellationToken cancellationToken = default);
	Task AddLearningInfosAsync(string userEmail, string language1Tag, string language2Tag, CancellationToken cancellationToken = default);
}

internal sealed class UserService(
	IUserRepository users,
	ITranslationRepository translations,
	ILearningInfoRepository learningInfos,
	IUnitOfWork unitOfWork,
	TimeProvider timeProvider
) : IUserService {

	public async Task AddUserAsync(string userEmail, CancellationToken cancellationToken = default) {
		users.Add(new User { Email = userEmail });
		await unitOfWork.SaveChangesAsync(cancellationToken);
	}

	public async Task AddLearningInfosAsync(
		string userEmail,
		string language1Tag,
		string language2Tag,
		CancellationToken cancellationToken = default
	) {
		int userId = await users.GetIdByEmailAsync(userEmail, cancellationToken);
		List<int> translationIds = await translations.GetIdsByLanguagePairAsync(language1Tag, language2Tag, cancellationToken);
		DateTimeOffset now = timeProvider.GetLocalNow();
		learningInfos.AddRange(translationIds.Select(translationId => new TranslationLearningInfo {
			UserId = userId,
			TranslationId = translationId,
			LastViewAt = now,
		}));
		await unitOfWork.SaveChangesAsync(cancellationToken);
	}
}

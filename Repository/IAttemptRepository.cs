using Microsoft.EntityFrameworkCore;


namespace pw091225_kbe2c;

public interface IAttemptRepository
{
    public Task CreateNewAttempt(AttemptEntity attempt);
    public Task<AttemptEntity> GetAttemptById(Guid id);
    public Task<List<AttemptEntity>> GetAttemptsByUser(Guid userId);
    public Task<List<AttemptEntity>> GetAttemptsByTest(Guid testId);
    public Task UpdateAttemptByProperties(Guid id, params KeyValuePair<string, object>[] properties);
}
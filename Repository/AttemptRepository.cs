using Microsoft.EntityFrameworkCore;

namespace pw091225_kbe2c;

public class AttemptRepository(PwDbContext pwDbContext) : IAttemptRepository
{
    PwDbContext _dbContext = pwDbContext;

    public async Task CreateNewAttempt(AttemptEntity attempt)
    {
        await _dbContext.Attempts.AddAsync(attempt);
    }

    public async Task<AttemptEntity> GetAttemptById(Guid id)
    {
        return await _dbContext.Attempts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<AttemptEntity>> GetAttemptsByTest(Guid testId)
    {
        TestEntity test = await _dbContext.Tests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == testId);
        return await _dbContext.Attempts.Where(x => x.TestId == testId).ToListAsync();
    }

    public async Task<List<AttemptEntity>> GetAttemptsByUser(Guid userId)
    {
        UserEntity user = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
        return await _dbContext.Attempts.Where(x => x.UserId == userId).ToListAsync();
    }

    public async Task UpdateAttemptByProperties(Guid id, params KeyValuePair<string, object>[] properties)
    {
        AttemptEntity attempt = await _dbContext.Attempts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        Dictionary<string, object> propertiesDict = properties.ToDictionary(k => k.Key, v => v.Value);
        foreach (KeyValuePair<string, object> property in propertiesDict)
        {
            attempt.GetType().GetProperty(property.Key).SetValue(attempt, property.Value);
        }
        await _dbContext.SaveChangesAsync();
    }
}
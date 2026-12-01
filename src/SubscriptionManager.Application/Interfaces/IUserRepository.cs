using SubscriptionManager.Domain.Entities;
using SubscriptionManager.Domain.ValueObjects;

namespace SubscriptionManager.Application.Interfaces;

public interface IUserRepository 
{
 Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default);
  Task<User?> GetUserByEmailAsync(Email email,CancellationToken cancellationToken = default);
  Task<User?> GetUserByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken = default);
  Task<User?> GetUserByIdAsync(Guid id,CancellationToken cancellationToken = default);
  Task<bool> ExistsByEmailAsync(Email email, CancellationToken ct = default);
  Task AddAsync(User user, CancellationToken cancellationToken = default);
  Task UpdateAsync(User user, CancellationToken cancellationToken = default);
  Task DeleteAsync(User user, CancellationToken cancellationToken = default);
  
}

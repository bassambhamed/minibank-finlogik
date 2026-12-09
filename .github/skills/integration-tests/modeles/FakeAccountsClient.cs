using MiniBank.Transfers.Clients;

namespace MiniBank.Transfers.Tests.Support;

/// <summary>Doublure du service Accounts : des comptes déclarés par le test, des soldes en mémoire.</summary>
public sealed class FakeAccountsClient : IAccountsClient
{
    private readonly Dictionary<string, AccountInfo> _accounts = new(StringComparer.OrdinalIgnoreCase);

    public FakeAccountsClient WithAccount(string id, string currency, decimal balance)
    {
        _accounts[id] = new AccountInfo(id, "CUS-001", currency, balance);
        return this;
    }

    public decimal BalanceOf(string id) => _accounts[id].Balance;

    public Task<AccountInfo?> GetAsync(string accountId, CancellationToken cancellationToken) =>
        Task.FromResult(_accounts.GetValueOrDefault(accountId));

    public Task<AccountOperationStatus> DebitAsync(string accountId, decimal amount, string label, string reference, CancellationToken cancellationToken)
    {
        if (!_accounts.TryGetValue(accountId, out var account))
        {
            return Task.FromResult(AccountOperationStatus.NotFound);
        }

        if (account.Balance < amount)
        {
            return Task.FromResult(AccountOperationStatus.InsufficientFunds);
        }

        _accounts[accountId] = account with { Balance = account.Balance - amount };
        return Task.FromResult(AccountOperationStatus.Done);
    }

    public Task<AccountOperationStatus> CreditAsync(string accountId, decimal amount, string label, string reference, CancellationToken cancellationToken)
    {
        if (!_accounts.TryGetValue(accountId, out var account))
        {
            return Task.FromResult(AccountOperationStatus.NotFound);
        }

        _accounts[accountId] = account with { Balance = account.Balance + amount };
        return Task.FromResult(AccountOperationStatus.Done);
    }
}

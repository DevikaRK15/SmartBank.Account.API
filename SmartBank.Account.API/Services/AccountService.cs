using SmartBank.Account.API.Models;
using SmartBank.Account.API.Repositories;

namespace SmartBank.Account.API.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _repository;

    public AccountService(IAccountRepository repository)
    {
        _repository = repository;
    }

    public List<BankAccount> GetAllAccounts()
    {
        return _repository.GetAllAccounts();
    }

    public BankAccount? GetAccountById(int id)
    {
        return _repository.GetAccountById(id);
    }

   
    
    public bool DeleteAccount(int id)
    {
        return _repository.DeleteAccount(id);
    }


    public BankAccount CreateAccount(BankAccount account)
    {
        var existing = _repository
            .GetAllAccounts()
            .FirstOrDefault(a => a.AccountNumber == account.AccountNumber);

        if (existing != null)
        {
            throw new InvalidOperationException(
                "Account Number already exists");
        }

        return _repository.CreateAccount(account);
    }

    public void UpdateAccount(BankAccount account)
    {
        _repository.UpdateAccount(account);
    }

}
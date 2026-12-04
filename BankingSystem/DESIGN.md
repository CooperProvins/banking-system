class Bank
String BankName
HashSet<User> Users
class User
String Username
String/int PIN

    CheckingAccount
    SavingsAccount
abstract class BankAccount
decimal balance
decimal overdraftLimit
decimal overdraftFee
decimal minimumBalance

    // Bank account will never go below overdraftLimit, if it goes below minimumBalance, overdraft fee occurs.
    
    

class Bank
- String BankName
- HashSet<User> Users

class User
- String Username
- String/int PIN 
- CheckingAccount checking
- SavingsAccount savings

abstract class BankAccount
- decimal balance

- abstract decimal overdraftFee

* void deposit()
* void transfer()

* abstract void withdraw()

  *Bank account will never go below overdraftLimit, if it goes below minimumBalance, overdraft fee occurs.*

class CheckingAccount extends BankAccount

* void withdraw()

class SavingsAccount extends BankAccount

* void withdraw()


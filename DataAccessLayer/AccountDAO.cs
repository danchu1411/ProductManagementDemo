using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;

namespace DataAccessLayer
{
    public class AccountDAO
    {
        public static AccountMember GetAccountById(string accountId)
        {
            AccountMember account = new AccountMember();
            if (accountId == "PS001")
            {
                account.MemberId = accountId;
                account.MemberPassword = "@1";
                account.MemberRole = 1;
            }
            return account;
        }
    }
}

using System;
using System.Linq;
using UnityEngine;

namespace DragonU3DSDK.Account
{
    public enum LoginStatus
    {
        LOGOUT,
        LOGIN_LOCKING,
        LOGIN,
        TOKEN_EXPIRED,
    }

    public class AccountManager : Manager<AccountManager>
    {
        public bool HasBindEmail()
        {
            
            return true;
        }

        public bool HasBindFacebook()
        {
            return false;
        }
    }
}

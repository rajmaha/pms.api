using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Infrastructure
{
    public enum MenuName
    {
        SETUP_USER = 1,
        SETUP_ROLE = 2,
        MAINTAIN_PRIVILEGE = 3,
        ASSIGN_ROLES = 4,
        SETUP_BROKER = 5,
        SETUP_CHARGE = 6,
        SETUP_PRODUCT = 7,
        SETUP_CHARGE_RATE = 8,
        SETUP_TRANSACTION_TYPE = 9,
        CLIENT_AND_BROKER_MAPPING = 10,
        IMPORT_ORDER = 11,
        UPLOAD = 12,
        PORTFOLIO_CREATION = 13,
        PORTFOLIO_TRANSACTION = 14,
        APPROVAL_PENDING = 15,
        APPROVED_ORDER = 16,
        PORTFOLIO_SUMMARY_REPORT = 17,
        GENERATE_BILL = 18,
        LEDGER = 19,
        MEROSHARE_APPLICATION_LIST = 20,
        IPO_RIGHTSHARE_APPLICATION_LIST = 21,
        CLIENT_MANAGEMENT = 26,
        CREATE_BILL_PAYMENT = 1026,
        CREATE_BILL_RECEIPT = 1025,
        VIEW_PAYMENT = 1024,
        VIEW_RECEIPT = 1023,
        CLIENT_DASHBOARD=34,
        BILL_MAPPING=17
    }
}

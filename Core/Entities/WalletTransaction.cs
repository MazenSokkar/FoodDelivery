using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{

    public enum WalletTransactionType
    {
        Credit,
        Debit
    }

    public enum WalletTransactionRefType
    {
        Order,
        Refund,
        Withdrawal
    }

    public class WalletTransaction : BaseEntity
    {
        public int WalletId { get; set; }

        public required Wallet Wallet { get; set; }

        public required WalletTransactionType Type { get; set; }

        public decimal Amount { get; set; }

        public required WalletTransactionRefType RefType { get; set; }

        public long RefId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

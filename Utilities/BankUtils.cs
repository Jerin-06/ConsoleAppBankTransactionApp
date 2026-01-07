using System;

namespace BankTransactionApp.Utilities
{
    // Utility class for common methods
    public static class BankUtils
    {
        private static Random random = new Random();

        // Generate 9-digit account number
        public static long GenerateAccountNumber()
        {
            return random.Next(100000000, 999999999);
        }

        // Generate 4-digit ATM PIN
        public static int GenerateAtmPin()
        {
            return random.Next(1000, 9999);
        }
    }
}

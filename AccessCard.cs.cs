using System;
using System.Linq;

namespace RejestracjaKart
{
    public class AccessCard
    {
        public string FullName { get; set; }
        public string Role { get; set; }
        public int Days { get; set; }
        public bool HasAdminRights { get; set; }
        public bool HasLabNetwork { get; set; }
        public string AccessCode { get; private set; }

        public AccessCard(
            string fullName,
            string role,
            int days,
            bool admin,
            bool network)
        {
            FullName = fullName;
            Role = role;
            Days = days;
            HasAdminRights = admin;
            HasLabNetwork = network;

            AccessCode = GenerateAccessCode(fullName);
        }

        private string GenerateAccessCode(string name)
        {
            string[] parts = name.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string first = parts.Length > 0 ? parts[0] : "";
            string last = parts.Length > 1 ? parts[1] : "";

            string codePart =
                (first.Length >= 2 ? first.Substring(0, 2) :
                first.PadRight(2, 'X')) +
                (last.Length >= 2 ? last.Substring(0, 2) :
                last.PadRight(2, 'X'));

            codePart = codePart.ToUpper();

            Random random = new Random();

            int number = random.Next(1000, 10000);

            return codePart + "-" + number;
        }

        public override string ToString()
        {
            return $"[{AccessCode}] {FullName} — {Role} ({Days} dni)";
        }
    }
}

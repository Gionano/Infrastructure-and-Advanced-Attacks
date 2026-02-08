using System;
using System.DirectoryServices;
using System.Runtime.Versioning;

namespace Infrastructure_and_Advanced_Attacks
{
    [SupportedOSPlatform("windows")]
    public static class ADEnumerator
    {
        public static void Run()
        {
            Console.WriteLine("Running Active Directory Enumeration...");
            
            try
            {
                // This check is now in Program.cs, but keeping it here is good practice for a library-like class.
                if (!OperatingSystem.IsWindows())
                {
                    Console.WriteLine("[!] This tool is designed for Windows environments.");
                    return;
                }

                Console.WriteLine("[*] Attempting to connect to the domain...");

                using (DirectoryEntry rootDSE = new DirectoryEntry("LDAP://RootDSE"))
                {
                    var defaultNamingContextValue = rootDSE.Properties["defaultNamingContext"].Value;
                    if (defaultNamingContextValue != null)
                    {
                        string defaultNamingContext = defaultNamingContextValue.ToString() ?? string.Empty;
                        Console.WriteLine($"[+] Connected to Domain: {defaultNamingContext}");

                        string ldapPath = $"LDAP://{defaultNamingContext}";
                        
                        EnumerateUsers(ldapPath);
                        EnumerateGroups(ldapPath);
                        EnumerateComputers(ldapPath);
                    }
                    else
                    {
                        Console.WriteLine("[!] Could not retrieve defaultNamingContext. Are you connected to a domain?");
                    }
                }
            }
            catch (System.Runtime.InteropServices.COMException comEx)
            {
                Console.WriteLine($"[!] LDAP Connection Error: {comEx.Message}");
                Console.WriteLine("[!] Ensure the machine is connected to a domain or VPN.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Error: {ex.Message}");
            }
        }

        private static void EnumerateUsers(string ldapPath)
        {
            Console.WriteLine("\n[*] Enumerating Users...");
            using (DirectoryEntry entry = new DirectoryEntry(ldapPath))
            using (DirectorySearcher searcher = new DirectorySearcher(entry))
            {
                searcher.Filter = "(&(objectClass=user)(objectCategory=person))";
                searcher.PageSize = 1000;

                try
                {
                    foreach (SearchResult result in searcher.FindAll())
                    {
                        string name = result.Properties["cn"].Count > 0 ? result.Properties["cn"][0]?.ToString() ?? "N/A" : "N/A";
                        string samAccountName = result.Properties["sAMAccountName"].Count > 0 ? result.Properties["sAMAccountName"][0]?.ToString() ?? "N/A" : "N/A";
                        Console.WriteLine($"    - User: {name} ({samAccountName})");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"    [!] Error enumerating users: {e.Message}");
                }
            }
        }

        private static void EnumerateGroups(string ldapPath)
        {
            Console.WriteLine("\n[*] Enumerating Groups...");
            using (DirectoryEntry entry = new DirectoryEntry(ldapPath))
            using (DirectorySearcher searcher = new DirectorySearcher(entry))
            {
                searcher.Filter = "(objectClass=group)";
                searcher.PageSize = 1000;

                try
                {
                    foreach (SearchResult result in searcher.FindAll())
                    {
                        string name = result.Properties["cn"].Count > 0 ? result.Properties["cn"][0]?.ToString() ?? "N/A" : "N/A";
                        Console.WriteLine($"    - Group: {name}");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"    [!] Error enumerating groups: {e.Message}");
                }
            }
        }

        private static void EnumerateComputers(string ldapPath)
        {
            Console.WriteLine("\n[*] Enumerating Computers...");
            using (DirectoryEntry entry = new DirectoryEntry(ldapPath))
            using (DirectorySearcher searcher = new DirectorySearcher(entry))
            {
                searcher.Filter = "(objectClass=computer)";
                searcher.PageSize = 1000;

                try
                {
                    foreach (SearchResult result in searcher.FindAll())
                    {
                        string name = result.Properties["cn"].Count > 0 ? result.Properties["cn"][0]?.ToString() ?? "N/A" : "N/A";
                        string os = result.Properties["operatingSystem"].Count > 0 ? result.Properties["operatingSystem"][0]?.ToString() ?? "N/A" : "N/A";
                        Console.WriteLine($"    - Computer: {name} [{os}]");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"    [!] Error enumerating computers: {e.Message}");
                }
            }
        }
    }
}

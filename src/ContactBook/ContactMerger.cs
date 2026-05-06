using System.Security.Cryptography;

namespace ContactBook;

public class ContactMerger
{

    public static List<List<Contact>> FindDuplicates(List<Contact> contacts, ContactComparer.SortType sortType)
    {
        var phoneIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var emailIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var ds = new DuplicateSets(contacts.Count);
        
        for(int i = 0; i < contacts.Count; i++)
        {
            Contact c = contacts[i];
            string phone = c.GetPhone();
            string email = c.GetEmail();

            if (!string.IsNullOrEmpty(phone))
            {
                if (phoneIndex.TryGetValue(phone, out var existing))
                {
                   ds.Union(existing, i);
                }
                else
                {
                    phoneIndex[phone] = i;
                }
            }

            if (!string.IsNullOrEmpty(email))
            {
                if (emailIndex.TryGetValue(email, out var existing))
                {
                   ds.Union(existing, i);
                }
                else
                {
                    emailIndex[email] = i;
                }
            }
        }
            var goups = new Dictionary<int, List<Contact>>();

            for(int i = 0; i < contacts.Count; i++)
            {
                int root = ds.FindRoot(i);
                if (!goups.TryGetValue(root, out var list))
                {
                    list= new List<Contact>();
                    goups[root] = list;
                }
                list.Add(contacts[i]);
            }
            return new List<List<Contact>>(goups.Values);
    }
    private class DuplicateSets
    {
        private int [] parents;

        public DuplicateSets(int n)
        {
            parents = new int[n];
            for (int i = 0; i < n; i++)
            {
                parents[i] = i;
            }
        }

        public int FindRoot(int i)
        {
            if (parents[i] != i)
            {
                parents[i] = FindRoot(parents[i]);
            }
            return parents[i];
        }

        public void Union(int a, int b)
        {
            int rootA = FindRoot(a);
            int rootB = FindRoot(b);
            if (rootA != rootB)
            {
                parents[rootB] = rootA;
            }
        }
    }
}
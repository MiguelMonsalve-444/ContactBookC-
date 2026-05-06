
using System.Data;
using System.Drawing;
using System.Formats.Asn1;
using System.Runtime.InteropServices;
using System.Threading.Tasks.Dataflow;

namespace ContactBook;
using  static ContactComparer;
public class ContactBook
{
    public const string YES = "Y";
    public const string NO = "N";


    public readonly string[] YES_NO = new string[] { YES, NO };
    public const string NEXT_PAGE = "+";
    public const string PREV_PAGE = "-";
    public const string GOTO_PAGE = "G";
    public const string PAGE_SIZE = "S";
    public const string CREATE_CONTACT = "C";
    public const string REVIEW_CONTACT = "R";
    public const string UPDATE_CONTACT = "U";
    public const string DELETE_CONTACT = "D";
    public const string FIND_CONTACT = "F";
    public const string ORDER_CONTACT = "O";
    public const string DUPLICATE_CONTACT = "M";
    public const string EXIT = "E";

    public readonly string[]  COMMANDS = new string []
    {
        NEXT_PAGE,
        PREV_PAGE,
        GOTO_PAGE,
        PAGE_SIZE,
        CREATE_CONTACT,
        REVIEW_CONTACT,
        UPDATE_CONTACT,
        DELETE_CONTACT,
        FIND_CONTACT,
        ORDER_CONTACT,
        DUPLICATE_CONTACT,
        EXIT
    };
    
    
    private List<Contact> allContacts;
    private List<Contact> FilteredContacts;
    private int page;
    private int size;
    private bool IsExit = false;
    public ContactBook(List<Contact> contacts = null!)
  {
    allContacts = (contacts == null) ? new List<Contact>() : contacts;
    FilteredContacts = allContacts;
    page = 1;
    size = 10;

  }

  public void start()
    {
        ShowWelcomeScreen();
        string input;
        do
        {
            ShowContacts();

            do
            {
                ShowInputOptions();
                input = GetInput().ToString() ?? " ";
            }
            while (!IsValidInput(input));
            proccesInput(input);
        }
        while (!confirmExit());
        ShowExitScreen();
    }

    private void ShowWelcomeScreen()
    {
        Console.WriteLine("Welcome to Miguel's Contact Book!");
        PressEnterToContinue();
    }

    private void ShowContacts()
    {
        Console.Clear();
        ShowContacts(allContacts, page, size);
    }

    private void ShowContacts(List<Contact> contacts, int page, int size)
    {
       
        Console.Clear();
    
        if(contacts.Count <= 0)
        {
            Console.WriteLine("No contacts found.");
        }
        else
        {
            int indexCol = Math.Max("Index".Length, allContacts.Count.ToString().Length);
            int fnameCol = Math.Max("First Name".Length, allContacts.Max(c => c.GetFname()?.Length ?? 0));
            int lnameCol = Math.Max("Last Name".Length, allContacts.Max(c => c.GetLname()?.Length ?? 0));
            int phoneCol = Math.Max("Last Name".Length, allContacts.Max(c => c.GetLname()?.Length ?? 0));
            int emailCol = Math.Max("Last Name".Length, allContacts.Max(c => c.GetLname()?.Length ?? 0));


            Console.WriteLine("" +
                "{0, " + -indexCol + "}  " +
                "{1, " + -fnameCol + "}  " +
                "{2, " + -lnameCol + "}  " +
                "{3, " + -phoneCol + "}  " +
                "{4, " + -emailCol + "}  ",
                "#", "First Name", "Last Name", "Phone", "Email");
            Console.WriteLine(new string('-', (indexCol + 2 + fnameCol + 2 + lnameCol + 2 + phoneCol + 2 + emailCol)));

            int n = allContacts.Count;
            int pageCount = PageCount(contacts,size);
            int s = Math.Clamp((page - 1) * size, 0, n);
            int e = Math.Clamp(s + size, 0, n);

            for (int i = s; i < e; i++)
            {
                Contact c = allContacts[i];

                Console.WriteLine("" +
                "{0, " + -indexCol + "}  " +
                "{1, " + -fnameCol + "}  " +
                "{2, " + -lnameCol + "}  " +
                "{3, " + -phoneCol + "}  " +
                "{4, " + -emailCol + "}  ",
                (i + 1), c.GetFname(), c.GetLname(), c.GetPhone(), c.GetEmail());

             

            }
            for(int i = e; i < size - e + s; i++)
            {
                Console.WriteLine();
            }
               Console.WriteLine();
               Console.WriteLine($"Page {page} of {pageCount} ({size + 1}-{e} of {n})");
        }
    }

    

    private void ShowInputOptions()
    {
        string  inputOptions = " "
    + $"[{NEXT_PAGE}] Next Page |[{CREATE_CONTACT}] Create Contact | [{DELETE_CONTACT}] Delete Contact | \n"
    + $"[{PREV_PAGE}] Prev Page |[{REVIEW_CONTACT}] Review Contact | [{FIND_CONTACT}] Find Contact | [{PAGE_SIZE}] | Change Page Size | \n"
    + $"[{GOTO_PAGE}] Go To Page|[{UPDATE_CONTACT}] Update Contact |[{ORDER_CONTACT}] Order Contacts | [{DUPLICATE_CONTACT}] Duplicate Contact | [{EXIT}] Exit  \n"
    + $" \n "; 
    Console.WriteLine(); 
    Console.WriteLine(inputOptions);
    }

    private object GetInput()
    {
        return Console.ReadLine()!.ToUpper();
    }

    private bool IsValidInput(string input)
    {

        if(!COMMANDS.Contains(input))
        {
            Console.WriteLine("Error: Invalid input. Please try again.");
            PressEnterToContinue();
            return false;
        }
        return true;
    }

 private void proccesInput(string input)
    {
        switch (input)
        {
            case NEXT_PAGE:
             NextPage();
             break;
            case PREV_PAGE:
             PrevPage();
             break;
            case GOTO_PAGE:
             GoToPage();
            break;
            case PAGE_SIZE: 
            PageSize();
            break;
            case CREATE_CONTACT: 
            CreateContact();
            break;
            case REVIEW_CONTACT: 
            ReviewContact();
            break;
            case UPDATE_CONTACT: 
            UpdateContact();
            break;   
            case DELETE_CONTACT: 
            DeleteContact();
            break;
            case FIND_CONTACT: 
            FindContact();
            break;
            case ORDER_CONTACT: 
            OderContect
            ();
            break;
            case DUPLICATE_CONTACT:
             DeduplicateContacts();
             break;
            case EXIT:
              Exit();
                break;
                default:
                Console.WriteLine("Error: Invalid input. Please try again.");
                break;
        }
    }

    private void NextPage()
    {
        NextPage(allContacts,ref page, size);
        
    }
    private void NextPage(List<Contact> contacts, ref int Page, int size)
    {
      
        Page = Math.Clamp(Page + 1, 1, PageCount(contacts, size));
    }


    private void PrevPage()
    {
        PrevPage(allContacts, ref page, size);
    }

     private void PrevPage( List<Contact> contacts, ref int page, int size)
    {
        page = Math.Clamp(page - 1, 1, PageCount(allContacts, size));
    }
    private void GoToPage( )
    {
        GoToPage(allContacts, ref page, size);
    }
    private void GoToPage(List<Contact> contacts, ref int page, int size)
    {
        page  = Getint("Enter page", 1, PageCount(contacts, size));
    }
    private void PageSize()
    {
        PageSize(ref page, ref size);
    }
    private void PageSize(ref int page, ref int size)
    {
        int max = Console.WindowHeight - 10;
        size = Getint("Enter page size", 1, allContacts.Count);
         page = 1;
    }

    private void CreateContact()
    {
        Console.Clear();
        Console.WriteLine("Create Contact");
        Console.WriteLine(new string('#', 80));
        Console.WriteLine();
        Console.Write("Enter First Name: ");
          string fname = Console.ReadLine() !;
        Console.Write("Enter Last Name: ");
          string lname = Console.ReadLine() !;
        Console.Write("Enter Phone: ");
          string phone = Console.ReadLine() !;
        Console.Write("Enter Email: ");
          string email = Console.ReadLine() !;

        Console.Clear();

        if(Confirm("Do yo want to create this contact?", YES))
        {
              Contact c = new Contact(fname, lname, phone, email);
           allContacts.Add(c);
           page = PageCount(allContacts, size);
           Console.WriteLine("Operation successful: Contact created.");
        }else
        {
            Console.WriteLine("Operation cancelled: Contact not created.");
        }
            PressEnterToContinue();
       

    }
    private void ReviewContact()
    {
          int index = Getint("Enter index ", 1, allContacts.Count) - 1;
            ReviewContact(FilteredContacts,index);
            PressEnterToContinue();
    }
    private void ReviewContact(List<Contact> contacts, int index)
    {
        Contact c = allContacts[index];

        Console.Clear();
        Console.WriteLine("Review Contact");
        Console.WriteLine(new string('#', 80));
        Console.WriteLine();
        
        Console.WriteLine($"First Name: {c.GetFname()}");
        Console.WriteLine($"Last Name: {c.GetLname()}");        
        Console.WriteLine($"Phone: {c.GetPhone()}");
        Console.WriteLine($"Email: {c.GetEmail()}");

        Console.WriteLine();
        PressEnterToContinue();
    }

    private void UpdateContact()
    {
        int index = Getint("Enter Index ", 1, allContacts.Count) - 1;
        
        Console.Clear();

        Console.WriteLine("Update Contact");
        Console.WriteLine(new string('#', 80));
        Console.WriteLine();
        UpdateContact(index);
        PressEnterToContinue();
    }
    private void UpdateContact(int index)
    {
        Contact c = allContacts[index];

        Console.Clear();

        ReviewContact(FilteredContacts,index);

         string fname = GetOption($"First Name: {c.GetFname()} | Change?", YES_NO, NO) == YES ? Console.ReadLine()! : c.GetFname()!;
        string lname = GetOption($"Last Name: {c.GetLname()} | Change?", YES_NO, NO) == YES ? Console.ReadLine()! : c.GetLname()!;
        string phone = GetOption($"Phone: {c.GetPhone()} | Change?", YES_NO, NO) == YES ? Console.ReadLine()! : c.GetPhone()!;
        string email = GetOption($"Email: {c.GetEmail()} | Change?", YES_NO, NO) == YES ? Console.ReadLine()! : c.GetEmail()!;
       
      
        

        if(Confirm("Do you want to update the first name?", YES))
        {   
            Console.Write("Enter new first name: ");
            fname = Console.ReadLine()!;
            
        }
        if(Confirm("Do you want to update the last name?", YES))
        {   
            Console.Write("Enter new last name: ");
            lname = Console.ReadLine()!;
           
        }

        if(Confirm("Do you want to update the phone?", YES))
        {   
            Console.Write("Enter new phone: ");
            phone = Console.ReadLine()!;
            
        }

        if(Confirm("Do you want to update the email?", YES))
        {   
            Console.Write("Enter new email: ");
            email = Console.ReadLine()!;
            
        }
        Console.Clear();

        if(Confirm("Do you want to update this contact?", YES))
        {
            c.SetFname(fname);
            c.SetLname(lname);
            c.SetPhone(phone);
            c.SetEmail(email);
            Console.WriteLine("Operation successful: Contact updated.");
        }
        else
        {
            Console.WriteLine("Operation cancelled: Contact not updated.");
        }

        Console.WriteLine();
        PressEnterToContinue();
    }
    
    private void DeleteContact()
    {
        int index = Getint("Enter index ", 1, allContacts.Count) - 1;
        
        Console.Clear();
        Console.WriteLine("Delete Contact");
        Console.WriteLine(new string('#', 80));
        Console.WriteLine();
        
        DeleteContact(index);

        Console.Clear();
        PressEnterToContinue();
    }
    private void DeleteContact(int index)
    {
        Contact c = allContacts[index];
        
        ReviewContact(FilteredContacts,index);
        if(Confirm("Do you want to delete this contact?", NO))
        {
            allContacts.Remove(c);
            Console.WriteLine("Operation successful: Contact deleted.");
        }
        else
        {
            Console.WriteLine("Operation cancelled: Contact not deleted.");
        }
         PressEnterToContinue();
    }

    private void FindContact()
    {
        Console.Write("Enter search term(clear): ");
        string searchTerm = Console.ReadLine()!.ToLower();

        if(Confirm("DO you want to search contacts?", YES))
         {  FilteredContacts = allContacts.FindAll(c => 
             (c.GetFname()+c.GetLname()+c.GetPhone()+c.GetEmail()).ToLower().Contains(searchTerm));

            page = 1;
            Console.WriteLine("Operation successful: Contact searched.");
        } else
        {
            Console.WriteLine("Operation cancelled: Contact not searched.");
        }
    }
    private void OderContect()
    {
        SortType[] sortTypes = new SortType[] 
        { SortType.FName, 
          SortType.LName,
          SortType.Phone,
          SortType.Email 
        };
        int index = Getint("Sort Contact by [0] First Name | [1] Last Name | [2] Phone | [3] Email", 0,3);
        ContactComparer ccp = new ContactComparer(sortTypes[index]);
        allContacts.Sort(ccp);
        FilteredContacts.Sort(ccp);
    }

    private void DeduplicateContacts()
    {
        List<List<Contact>> duplicategroups = ContactMerger.FindDuplicates(allContacts, new ContactComparer(ContactComparer.SortType.Phone).GetSortType());
        List<Contact> temp = new List<Contact>();
        foreach(var group in  duplicategroups)
        {
         
          
          if(group.Count > 1)
          {
             Console.Clear();
             Console.WriteLine("Duplicate Contacts Found:");
             Console.WriteLine(new string('#', 80));    
             ShowContacts(group, 1, group.Count);
             int fnameIndex = Getint("Enter First Name index", 1, group.Count) - 1;
             int lnameIndex = Getint("Enter Last Name index", 1, group.Count) - 1;
             int phoneIndex = Getint("Enter Phone index", 1, group.Count) - 1;
             int emailIndex = Getint("Enter Email index", 1, group.Count) - 1;

                ShowContacts(group, 1, group.Count);

                Contact merged = new Contact();
                merged.SetFname(group[fnameIndex].GetFname());
                merged.SetLname(group[lnameIndex].GetLname());
                merged.SetPhone(group[phoneIndex].GetPhone());
                merged.SetEmail(group[emailIndex].GetEmail());

                Console.WriteLine();
                Console.WriteLine("Merged Contact:");
                Console.WriteLine(new string('#', 80));
                Console.WriteLine();


               List<Contact> mergedLS = new List<Contact>() { merged };
                ShowContacts(mergedLS, 1, 1);
                Console.WriteLine();

             if(Confirm("Do you want to merge these contacts?", NO))
             {

                   temp.Add(merged);
                   Console.WriteLine("Operation successful: Contacts merged.");
             }
             else 
             {
                temp.AddRange(group);
                 Console.WriteLine("Operation cancelled: Contacts not merged.");
             }

             PressEnterToContinue();
            
            } 
            else 
            {
                temp.AddRange(group);
            }

        }

        if(Confirm("Do you want to apply all merges to the contact list?", NO))
        {
            allContacts = FilteredContacts = temp;
            page = 1;
            Console.WriteLine("Operation successful: Contacts deduplicated.");
        }
        else
        {
            Console.WriteLine("Operation cancelled: Contacts not deduplicated.");

        }

        Console.WriteLine();
        PressEnterToContinue();
 }

   

    private void Exit()
    {
        IsExit = true;
    }

    private int Getint(string prompt, int min, int max )
    {
        string options = $"{min}-{max}";
        Console.WriteLine(prompt + $" [{options}]");
        string answer = Console.ReadLine()!;
        int value;

       

         while(!int.TryParse(answer, out value) || value < min || value > max)
        {
                Console.WriteLine("Error: Invalid input. Please try again.");
                Console.WriteLine(prompt + $" [{options}]");
                answer = Console.ReadLine()!.ToUpper();

                
        }
        return value;
    }
    private string GetOption(string prompt, string[] validOptions, string defaultOption )
    {
        string options = string.Join(" | ", validOptions);
        Console.WriteLine(prompt + $" [{options}] (default: {defaultOption})");
        string option = Console.ReadLine()!.ToUpper();

        if(string.IsNullOrWhiteSpace(option)) {option = defaultOption;}

         while(!validOptions.Contains(option))
        {
                Console.WriteLine("Error: Invalid input. Please try again.");
                Console.WriteLine(prompt);
                option = Console.ReadLine()!.ToUpper();
                if(string.IsNullOrWhiteSpace(option)) {option = defaultOption;}
        }
        return option;
    }

   

    private void ShowExitScreen()
    {
        Console.Clear();
        Console.WriteLine("Thank you for using Miguel's Contact Book. Goodbye!");
    }
    private bool confirmExit()
    {
        return (IsExit) ? IsExit = Confirm("Are you sure you want to exit?", NO) : false;
    }

    private void PressEnterToContinue()
    {
        Console.WriteLine("Press enter to continue...");
        while(Console.ReadKey(true).Key != ConsoleKey.Enter);
    } 
    private bool Confirm(string prompt, string defaultOption = NO)
    {
        return GetOption(prompt, YES_NO, defaultOption) == YES;
    }
    private static int PageCount(List<Contact> contacts, int size)
    {
        return (int) Math.Max(1, Math.Ceiling(contacts.Count/(double)size));
    }
}

using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks.Dataflow;

namespace ContactBook;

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
    public ContactBook(List<Contact> contacts = null!)
  {
    allContacts = (contacts == null) ? new List<Contact>() : contacts;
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
    
        if(allContacts.Count <= 0)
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
                "{0, "+ -indexCol + "}  " +
                "{1, "+ -fnameCol + "}  " +
                "{2, "+ -lnameCol + "}  " +
                "{3, "+ -phoneCol + "}  " +
                "{4, "+ -emailCol + "}  ",
                "#", "First Name", "Last Name", "Phone", "Email");
                Console.WriteLine(new string('-', (indexCol+2+fnameCol+2+lnameCol+2+phoneCol+2+emailCol)));
           
            int n = allContacts.Count;
            int page = 1;
            int size = 10;
            int pageCount = (int) Math.Max(1, Math.Ceiling(n/(double)size));
            int s = Math.Clamp((page - 1) * size, 0, n);
            int e = Math.Clamp(s + size, 0, n);

            for(int i = s; i < e; i++)
            {
                Contact c = allContacts[i];
                Console.WriteLine("" + 
                "{0, "+ -indexCol + "}  " +
                "{1, "+ -fnameCol + "}  " +
                "{2, "+ -lnameCol + "}  " +
                "{3, "+ -phoneCol + "}  " +
                "{4, "+ -emailCol + "}  ",
                (i + 1) , c.GetFname(), c.GetLname(), c.GetPhone(), c.GetEmail());
                
                Console.WriteLine();
                
            }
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
             DuplicateContact();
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
        Console.WriteLine("Next Page");
    }

    private void PrevPage()
    {
        Console.WriteLine("Prev Page");
    }

    private void GoToPage()
    {
        Console.WriteLine("Go To Page");
    }

    private void PageSize()
    {
        Console.WriteLine("Change Page Size");
    }

    private void CreateContact()
    {
        Console.WriteLine("Create Contact");
    }

    private void ReviewContact()
    {
        Console.WriteLine("Review Contact");
    }

    private void UpdateContact()
    {
        Console.WriteLine("Update Contact");
    }

    private void DeleteContact()
    {
        Console.WriteLine("Delete Contact");
    }

    private void FindContact()
    {
        Console.WriteLine("Find Contact");
    }

    private void OderContect()
    {
        Console.WriteLine("Order Contact");
    }

    private void DuplicateContact()
    {
        Console.WriteLine("Duplicate Contact");
    }

    private void Exit()
    {
        Console.WriteLine("Exit");
    }

    private string GetOptions(string prompt, string[] validOptions, string defaultOption )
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

    private bool Confirm(string prompt, string defaultOption = NO)
    {
        return GetOptions(prompt, YES_NO, defaultOption) == YES;
    }

    private void ShowExitScreen()
    {
        
    }
    private bool confirmExit()
    {
        return Confirm("Are you sure you want to exit?", NO);
    }

    private void PressEnterToContinue()
    {
        Console.WriteLine("Press enter to continue...");
        while(Console.ReadKey(true).Key != ConsoleKey.Enter);
    }
}
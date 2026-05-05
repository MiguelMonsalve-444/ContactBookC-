
using System.Runtime.InteropServices;

namespace ContactBook;

public class ContactBook
{
    
    public const string NEXT_PAGE = "+";
    
    public const string PREVIEW_PAGE = "-";

    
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
        PREVIEW_PAGE,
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
    
    
    
    public ContactBook()
  {
    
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
        
    }

    private void ShowInputOptions()
    {
        
    }

    private object GetInput()
    {
        return " ";

    }

    private bool IsValidInput(string input)
    {
        return true;
    }

 private void proccesInput(string input)
    {
        
    }
    private void ShowExitScreen()
    {
        
    }
    private bool confirmExit()
    {
        return true;
    }

    private void PressEnterToContinue()
    {
        Console.WriteLine("Press enter to continue...");
        while(Console.ReadKey(true).Key != ConsoleKey.Enter);
    }
}
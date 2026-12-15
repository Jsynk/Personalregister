namespace Personalregister
{
    internal class Program
    {
        static string title = "";
        static string[] options = [""];

        static int selectedOption = 0;

        static bool running = true;

        static string[] personals = [];

        enum ActionState { StartMenu, AddPersonal, AddPersonalName, AddPersonalSalary, ShowPersonal, Exit }

        static ActionState state = ActionState.StartMenu;

        static void Main(string[] args)
        {
            string startTitle = "Welcome to the Personal Register!\nChoose an action with up and down arrow and press enter to select:\n";
            string[] startOptions = ["Add personal", "Show personal", "Exit"];

            do {
                switch (state)
                {
                    case ActionState.StartMenu:
                        title = startTitle;
                        options = startOptions;
                        Console.Clear();
                        Console.WriteLine(title);
                        for (int i = 0; i < options.Length; i++)
                        {
                            if (selectedOption == i)
                            {
                                Console.Write("--> ");
                            }
                            Console.WriteLine(options[i]);
                        }
                        ConsoleKeyInfo key = Console.ReadKey();
                        if (key.Key.ToString() == "DownArrow")
                        {
                            selectedOption = Math.Clamp(selectedOption + 1, 0, Math.Max(0, options.Length - 1));
                        }
                        else if (key.Key.ToString() == "UpArrow")
                        {
                            selectedOption = Math.Clamp(selectedOption - 1, 0, Math.Max(0, options.Length - 1));
                        }
                        else if (key.Key.ToString() == "Enter")
                        {
                            var selectedOptionText = options[selectedOption];
                            if (selectedOptionText == startOptions[0])
                            {
                                state = ActionState.AddPersonal;
                            }
                            else if (selectedOptionText == startOptions[1])
                            {
                                state = ActionState.ShowPersonal;
                            }
                            else if (selectedOptionText == startOptions[2])
                            {
                                state = ActionState.Exit;
                            }
                        }
                        break;
                    case ActionState.AddPersonal:
                        break;
                    case ActionState.AddPersonalName:
                        break;
                    case ActionState.AddPersonalSalary:
                        break;
                    case ActionState.ShowPersonal:
                        break;
                    case ActionState.Exit:
                        running = false;
                        break;
                    default:
                        break;
                }
            }
            while (running);
        }
    }

    partial class Personal
    {
        string name = "";
        float salary = 0.0f;

        public Personal(string _name, float _salary)
        {
            this.name = _name;
            this.salary = _salary;
        }
    }
}

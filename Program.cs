// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

namespace PortfolioConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("        PORTFOLIO CONSOLE - ABDEL      ");
            Console.WriteLine("═══════════════════════════════════════\n");
            
            bool running = true;
            
            while (running)
            {
                Console.ResetColor();
                Console.WriteLine("\nMENU PRINCIPAL:");
                Console.WriteLine("1. Voir mon profil");
                Console.WriteLine("2. Voir mes projets");
                Console.WriteLine("3. Voir mes compétences");
                Console.WriteLine("4. Todo List intégrée");
                Console.WriteLine("5. Quitter");
                Console.Write("\nChoisissez une option: ");
                
                string choice = Console.ReadLine() ?? "";
                
                switch (choice)
                {
                    case "1":
                        ShowProfile();
                        break;
                    case "2":
                        ShowProjects();
                        break;
                    case "3":
                        ShowSkills();
                        break;
                    case "4":
                        RunTodoList();
                        break;
                    case "5":
                        running = false;
                        Console.WriteLine("\nAu revoir!");
                        break;
                    default:
                        Console.WriteLine("Option invalide!");
                        break;
                }
            }
        }
        
        static void ShowProfile()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("              MON PROFIL               ");
            Console.WriteLine("═══════════════════════════════════════\n");
            Console.ResetColor();
            
            Console.WriteLine("Nom: Abdel");
            Console.WriteLine("Statut: Étudiant en Informatique");
            Console.WriteLine("Localisation: Maroc");
            Console.WriteLine("\nÀ propos:");
            Console.WriteLine("Passionné par le développement logiciel et web.");
            Console.WriteLine("J'aime créer des applications utiles et élégantes.");
            
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
        
        static void ShowProjects()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("             MES PROJETS               ");
            Console.WriteLine("═══════════════════════════════════════\n");
            Console.ResetColor();
            
            var projects = new List<string>
            {
                "1. Todo List Web App - HTML/CSS/JavaScript",
                "2. Portfolio Personnel - C# Console",
                "3. Gestionnaire de Contacts - En développement",
                "4. Jeu du Pendu - C# Windows Forms"
            };
            
            foreach (var project in projects)
            {
                Console.WriteLine($"• {project}");
            }
            
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
        
        static void ShowSkills()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("            MES COMPÉTENCES            ");
            Console.WriteLine("═══════════════════════════════════════\n");
            Console.ResetColor();
            
            var skills = new Dictionary<string, int>
            {
                {"C#", 75},
                {"HTML/CSS", 90},
                {"JavaScript", 80},
                {"Git/GitHub", 85},
                {"SQL", 70},
                {"Python", 65}
            };
            
            foreach (var skill in skills)
            {
                Console.Write($"{skill.Key}: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                for (int i = 0; i < 10; i++)
                {
                    if (i < skill.Value / 10)
                        Console.Write("█");
                    else
                        Console.Write("░");
                }
                Console.ResetColor();
                Console.WriteLine($" {skill.Value}%");
            }
            
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
        
        static void RunTodoList()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("            TODO LIST C#               ");
            Console.WriteLine("═══════════════════════════════════════\n");
            Console.ResetColor();
            
            List<string> tasks = new List<string>();
            bool todoRunning = true;
            
            while (todoRunning)
            {
                Console.WriteLine("\nTodo List Menu:");
                Console.WriteLine("1. Ajouter une tâche");
                Console.WriteLine("2. Voir toutes les tâches");
                Console.WriteLine("3. Supprimer une tâche");
                Console.WriteLine("4. Retour au menu principal");
                Console.Write("\nChoisissez: ");
                
                string choice = Console.ReadLine() ?? "";
                
                switch (choice)
                {
                    case "1":
                        Console.Write("Entrez la tâche: ");
                        string task = Console.ReadLine() ?? "";
                        if (!string.IsNullOrEmpty(task))
                        {
                            tasks.Add(task);
                            Console.WriteLine("Tâche ajoutée!");
                        }
                        break;
                        
                    case "2":
                        if (tasks.Count == 0)
                        {
                            Console.WriteLine("Aucune tâche!");
                        }
                        else
                        {
                            Console.WriteLine("\nVos tâches:");
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {tasks[i]}");
                            }
                        }
                        break;
                        
                    case "3":
                        if (tasks.Count == 0)
                        {
                            Console.WriteLine("Aucune tâche à supprimer!");
                        }
                        else
                        {
                            Console.Write("Numéro de la tâche à supprimer: ");
                            string input = Console.ReadLine() ?? "";
                            if (int.TryParse(input, out int index) && index > 0 && index <= tasks.Count)
                            {
                                tasks.RemoveAt(index - 1);
                                Console.WriteLine("Tâche supprimée!");
                            }
                            else
                            {
                                Console.WriteLine("Numéro invalide!");
                            }
                        }
                        break;
                        
                    case "4":
                        todoRunning = false;
                        break;
                        
                    default:
                        Console.WriteLine("Option invalide!");
                        break;
                }
            }
        }
    }
}
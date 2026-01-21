using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_QuizGame_MasonSeale
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            int _points = 0;
            List<Question> _questionList = new List<Question>();
            _questionList.Add(new MultipleChoiceQuestion(questionText: "Which of these guns don't count as a ranged weapon?", correctAnswer: 2, answerOptions: new string[] {"Megashark", "Laser Rifle", "Piranha gun", "Super Star Shooter" } ));
            _questionList.Add(new MultipleChoiceQuestion(questionText: "The Zenith was a replacement for a different weapon in development, what was its name?", correctAnswer: 3, answerOptions: new string[] { "The Worlds End", "The Starwrath", "The First Fractal", "Judgments Blade" }));
            _questionList.Add(new MultipleChoiceQuestion(questionText: "Which boss does not have an enraged state?", correctAnswer: 4, answerOptions: new string[] { "Duke Fishron", "Skeletron prime", "Plantera", "The Destroyer" }));
            _questionList.Add(new Question(questionText: "What message is displayed when the Eye of Cthulhu is about to spawn naturally?", answerText: "You feel an evil presence watching you..."));
            _questionList.Add(new Question(questionText: "What do you get when combining the PDA and the magic mirror", answerText: "Cell Phone"));
            _questionList.Add(new Question(questionText: "How can you get an enchanted sword if real sword shrine didn't generate?", answerText: "Fishing"));
            _questionList.Add(new TrueOrFalseQuestion(questionText: "True or false: The Star cannon has more then one type of ammo", answerAsBool: false));
            _questionList.Add(new TrueOrFalseQuestion(questionText: "True or false: unlike other coins, platinum coins can Stack higher then 100", answerAsBool: true));
            _questionList.Add(new TrueOrFalseQuestion(questionText: "True or false: You can make furniture out of spider fangs", answerAsBool: true));
            Console.WriteLine("Welcome To the Terrific Terraria Quiz (good luck)");
            Console.WriteLine("Press any key to begin");
            Console.ReadKey(true);
            for(int i = 0; i < _questionList.Count; i++)
            {
                Console.Clear();
                Console.WriteLine($"Question {i + 1}:");
                _questionList[i].Ask();
                if(_questionList[i].CheckAnswer())
                {
                    _points += 1;
                    Console.WriteLine();
                    Console.WriteLine("Correct");
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Incorrect");
                }

                Console.WriteLine("press any key to continue");
                Console.ReadKey(true);


            }
            Console.Clear();
            Console.WriteLine("Congratulations on making it to the end");
            Console.WriteLine($"Your Final Score is {_points} out of {_questionList.Count}");
            Console.WriteLine("press any key to close");
            Console.ReadKey(true);
        }
    }
    public class Question
    {
        protected string _questionText;
        protected string _answerText;
        public Question(string questionText, string answerText)
        {
            _questionText = questionText;
            _answerText = answerText;
        }

        public virtual void Ask()
        {
            Console.WriteLine(_questionText);
        }
        public virtual bool CheckAnswer()
        {
            string _playerGuess = Console.ReadLine();
            if (_playerGuess == _questionText)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public class MultipleChoiceQuestion : Question
    {
        int _correctAnswer;
        string[] _answerOptions;
        public MultipleChoiceQuestion(string questionText,  int correctAnswer, string[]answerOptions) : base(questionText, correctAnswer.ToString())
        {
            _correctAnswer = correctAnswer;
            _answerOptions = answerOptions;

        }
        public override void Ask()
        {
            
            base.Ask();
            for(int i = 0; i < _answerOptions.GetLength(0); i++)
            {
                Console.WriteLine(_answerOptions[i]);

            }
        }
        public override bool CheckAnswer()
        {
            Console.WriteLine("Press 1,2,3,or 4 to submit an answer");
            int _holder;
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey();
                if(key.Key == ConsoleKey.D1)
                {
                    _holder = 1;
                    break;
                }
                if(key.Key == ConsoleKey.D2)
                {
                    _holder = 2;
                    break;
                }
                if(key.Key == ConsoleKey.D3)
                {
                    _holder = 3;
                    break;
                }
                if (key.Key == ConsoleKey.D4)
                {
                    _holder = 4;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid");
                }

            }
            if(_holder == _correctAnswer)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
    public class TrueOrFalseQuestion : Question
    {
        bool _answerAsBool;
        public TrueOrFalseQuestion(string questionText, bool answerAsBool) : base(questionText, answerAsBool.ToString())
        {
            _answerAsBool = answerAsBool;
        }

        public override bool CheckAnswer()
        {
            bool _holder;
            Console.WriteLine("Press T or F to submit an answer");
            while (true) 
            {
                ConsoleKeyInfo key = Console.ReadKey();
                if (key.Key == ConsoleKey.T)
                {
                    _holder = true;
                    break;
                }
                if (key.Key == ConsoleKey.F)
                {
                    _holder = false;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid");
                }
            }
            if(_holder == _answerAsBool)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

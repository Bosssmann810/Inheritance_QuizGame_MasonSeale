using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_QuizGame_MasonSeale
{
    internal class Program
    {
        static void Main(string[] args)
        {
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
        public MultipleChoiceQuestion(string questionText, string answerText, int correctAnswer, string[]answerOptions) : base(questionText, answerText)
        {
            _correctAnswer = correctAnswer;
            _answerOptions = answerOptions;

        }
        public override void Ask()
        {
            base.Ask();
            Console.WriteLine(_answerOptions);
        }
        public override bool CheckAnswer()
        {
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
}

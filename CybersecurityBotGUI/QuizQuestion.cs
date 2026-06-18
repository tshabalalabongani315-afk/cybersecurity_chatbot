using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityBotGUI
{
    public class QuizQuestion
    {
        public string QuestionText { get; set; }
        public List<string> Options { get; set; }  // For multiple choice
        public int CorrectAnswerIndex { get; set; } // 0-based index
        public string Explanation { get; set; }    
        public bool IsTrueFalse { get; set; }       // True/False questions are handled separately
    }
}

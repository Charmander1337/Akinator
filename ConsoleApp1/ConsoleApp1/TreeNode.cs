using System;
using System.Text.Json.Serialization;

namespace GuessPolitician
{
    [Serializable]
    public class TreeNode
    {
        public string Question { get; set; }
        public TreeNode YesNode { get; set; }
        public TreeNode NoNode { get; set; }
        public string Politician { get; set; }

        [JsonIgnore]
        public bool IsPolitician => Politician != null;

        public TreeNode() { }

        public TreeNode(string question)
        {
            Question = question;
        }

        public TreeNode(string politician, bool isPolitician)
        {
            Politician = politician;
        }

        public override string ToString()
        {
            return IsPolitician ? $"Политик: {Politician}" : $"Вопрос: {Question}";
        }
    }
}
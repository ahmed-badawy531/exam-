using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class Question
    {
        public String Header
        {
            get;
        }
        public String Body
        {
            get;
        }

        public int Mark
        {
            get;
            set;
        }

        public Question(String header, String body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public override string ToString()
        {
            return $"Header: {Header}, Body: {Body}, Mark: {Mark}";
        }
    }
}

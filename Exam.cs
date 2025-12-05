namespace Exam_251205
{
    public class Exam
    {
        internal List<int> ponts = new List<int>();

        public Exam()
        {
            
        }

        public List<int> Ponts { get => ponts; set => ponts = value; }

        public void AddPoint(int x)
        {
            if(x < -1 || x > 100)
            {
                throw new ArgumentException("Invalid Value");
            }
            ponts.Add(x);
        }

        public bool IsEveryone()
        {
            bool logic = false;
            foreach(int item in ponts)
            {
                if (item >= 1)
                {
                    logic = true;
                }
            }
            return logic;
        }

        public int Fail() 
        {
            return ponts.Where(x => x < 50).ToList().Count();
        }

        public int NarrowPass()
        {
            return ponts.Where(x => x >= 50 && x <= 60 ).ToList().Count();
        }

        public int Medium()
        {
            return ponts.Where(x => x >= 61 && x <= 70).ToList().Count();
        }

        public int Good()
        {
            return ponts.Where(x => x >= 71 && x <= 80).ToList().Count();
        }

        public int Expceptional()
        {
            return ponts.Where(x => x >= 81).ToList().Count();
        }

        public bool Sus(int Nerds)
        {
            bool logic = false;
            if (Nerds < 0 || Nerds.GetType() != typeof(int))
            {
                throw new ArgumentException("Invalid Value!");
            }

            if(Nerds < Expceptional())
            {
                logic = true;
            }

            return logic;
        }

        public bool InvalidExams()
        {
            bool logic = false;

            if(ponts.Where(x => x == -1).ToList().Count() >= ponts.Count()/2.0)
            {
               logic = true;
            }

            return logic;
        }
    }
}

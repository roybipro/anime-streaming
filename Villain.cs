using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeStreaming
{
   internal class Villain : Character
    {
        private int evilScore;
        private string finalBattleOutcome;

        public Villain() { }

        public Villain(string characterID, string characterName, string animeName,
                       int evilScore, string finalBattleOutcome)
            : base(characterID, characterName, animeName)
        {
            this.evilScore = evilScore;
            this.finalBattleOutcome = finalBattleOutcome;
        }

        public int EvilScore
        {
            get { return evilScore; }
            set { evilScore = value; }
        }

        public string FinalBattleOutcome
        {
            get { return finalBattleOutcome; }
            set { finalBattleOutcome = value; }
        }
<<<<<<< HEAD
        public override bool CheckPopularity()
        {
            return EvilScore > 80 && finalBattleOutcome.Equals("Won", StringComparison.OrdinalIgnoreCase);
        }
=======
>>>>>>> 40c7c4d9cb43fb4ad11664a71781f626a4058865

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine("Evil Score: " + EvilScore);
            Console.WriteLine("Final Battle Outcome: " + FinalBattleOutcome);
        }
    }

}


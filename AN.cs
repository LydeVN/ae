using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace AssembleeNClass
{
    public class AssembleeNationale
    {
        private List<string> deputee;
        private Dictionary<string, bool> deputeeEtVote;

        public AssembleeNationale(List<string> desDeputee, Dictionary<string, bool> lesDeputeeEtVote)
        {
            this.deputee = desDeputee;
            this.deputeeEtVote = lesDeputeeEtVote;

        }

        public List<string> GetDeputee() 
        { 
            return deputee; 
        }

        public void SetDeputee(List<string> desDeputee)
        {
            this.deputee = desDeputee;
        }

        public Dictionary<string, bool> GetDeputeeEtVote()
        {
            return deputeeEtVote;
        }

        //Setter du dictionary
        public void SetDeputeeEtVote(Dictionary<string, bool> deputeeEtVote)
        {
            this.deputeeEtVote = deputeeEtVote;
        }

        public bool VoterLoi(Dictionary<string, bool> voterLoi)
        {
            int nbVoteYes = 0;
            int totalVote = 0;
            bool voteLoiResult = false;

            foreach (var (nom, vote) in voterLoi)
            {
                totalVote++;
                if (vote == true) nbVoteYes++;
            }
            
            if (nbVoteYes > totalVote / 2) voteLoiResult = true;
            Console.WriteLine(voterLoi.ToString());
            return voteLoiResult;

            //if (nbVoteYes > voterLoi.count) {
        }




    }
}

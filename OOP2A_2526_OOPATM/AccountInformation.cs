using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2A_2526_OOPATM
{
    internal class AccountInformation
    {
        private string _AccountID = "";
        private string _Name = "";
        private float _Balance = 0.0f;

        private void GenerateID()
        {
            Random _rnd = new Random();
            while (_AccountID.Length < 16)
                _AccountID = _AccountID + _rnd.Next(0, 10);
        }

        public void CreateAccount(string name, float initBalance)
        {
            GenerateID();
            _Name = name;
            _Balance = initBalance;
        }

        public void ReadAccount(string info)
        {
            string[] things = info.Split(',');
            _AccountID = things[0];
            _Name = things[1];
            _Balance = float.Parse(things[2]);
        }

        public void ChangeBalance(float newBal)
        {
            _Balance = newBal;
            FileManager.ReciptWrite(_AccountID, _Name, _Balance.ToString(), "Balance changed");
        }

        public string GetAccID() { return _AccountID; }

        public string GetName() { return _Name; }

        public float GetBalance() { return _Balance; }

        public string GetFlatFile()
        {
            return $"{_AccountID},{_Name},{_Balance}";
        }

    }
}

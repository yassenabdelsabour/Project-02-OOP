using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_02_OOP
{
    internal struct ParsonOldAge
    {
        #region
        public string Name;
        public int Age;

        public ParsonOldAge(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public static ParsonOldAge GetOldestPerson(ParsonOldAge[] persons)
        {
            ParsonOldAge oldest = persons[0];
            foreach (var person in persons)
            {
                if (person.Age > oldest.Age)
                {
                    oldest = person;
                }
            }
            return oldest;
        }
    }
    #endregion
}

using System;

namespace PesProjekt
{

    class Pes
    {
namespace PesProjekt
    {

        class Pes
        {
            //sem přijde váš kód
            private string Name;
            private int legsNumber;
            private bool isVaccinated;



            public Pes(string name, int legsNumber, bool isVaccinated)
            {
                setName(name);
                setLegsNumber(legsNumber);
                setIsVaccinated(isVaccinated);
            }
            public void setName(string name)
            {
                this.Name = name;
            }
            public string getName()
            {
                return this.Name;
            }
            public int getLegsNumber()
            {
                return this.legsNumber;
            }
            public void setLegsNumber(int LegsNumber)
            {
                this.legsNumber = LegsNumber;
            }
            public bool getIsVaccinated()
            {
                return this.isVaccinated;
            }
            public void setIsVaccinated(bool IsVaccinated)
            {
                this.isVaccinated = IsVaccinated;
            }
            public void IntroduceYourself()
            {
                if (this.isVaccinated)
                    Console.WriteLine("I am a dog, my name is " + getName() + ", I have " + getLegsNumber() + " legs and i am vaccinated.");
                else
                    Console.WriteLine("I am a dog, my name is " + getName() + ", I have " + getLegsNumber() + " legs and i am not vaccinated.");
            }
        }

    }
}

}
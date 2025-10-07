namespace Aula24
{
    internal class Person
    {

        // 1.Atributos
        public string Name;
        public int Age;

        //2. Métodos
        public bool IfLegalPerson(int age)
        {
            if (age >= 18) {
                return true;
            }
            else
            {
                return false;
            }
        }

        //3. Refatorar Método
        public string IfLegalPersonRefactor(int age)
        {
            string result = string.Empty;

            if (age >= 18)
            {
                result = "\nVocê é maior de idade " + age;
                return result;
            }
            else
            {
                result = "\nVocê é menor de idade " + age;
                return result;
            }
        }

    }

        

}

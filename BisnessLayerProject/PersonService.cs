using DataProject;
using ModelProject;
using System;
using System.Collections.Generic;

namespace BisnessLayerProject
{
    public class PersonService
    {
        public static List<Person> FindAllPeople()
        {
            return PersonRepo.FindAllPeople();
        }

        public static Person FindByID(int id)
        {
            return PersonRepo.FindByID(id);
        }

        public static Person FindByDetainLicenseID(int detainID)
        {
            return PersonRepo.FindByDetainLicenseID(detainID);
        }

        public static int AddPerson(Person person)
        {
            return PersonRepo.AddPerson(person);
        }

        public static bool UpdatePerson(int id ,Person person)
        {
            return PersonRepo.UpdatePerson(id , person);
        }

        public static bool DeletePerson(int personID)
        {
            return PersonRepo.DeletePerson(personID);
        }

        public static bool IsPersonExiste(int personID)
        {
            return PersonRepo.IsPersonExiste(personID);
        }

        public static bool IsNationalNoExist(string NationalNo)
        {
            return PersonRepo.IsNationalNoExist(NationalNo);
        }

    }
}
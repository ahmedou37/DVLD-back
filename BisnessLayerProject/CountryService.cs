using DataProject;
using ModelProject;
using System;
using System.Collections.Generic;

namespace BisnessLayerProject
{
    public class CountryService
    {
        public static List<Country> getAllCountries()
        {
            return CountriesRepo.getAllCountries();
        }

        public static Country getPersonCountry(int PersonID)
        {
            return CountriesRepo.getPersonCountry(PersonID);
        }

    }
}

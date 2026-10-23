using DataProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BisnessLayerProject
{
    public class TestTypesService
    {
        public static List<testType> FindAllTestTypes()
        {
            return TestTypesRepo.FindAllTestTypes();
        }

        public static testType FindByID(int id)
        {
            return TestTypesRepo.FindByID(id);
        }

        public static bool UpdateTestType(int id, testType testType)
        {
            return TestTypesRepo.UpdateTestType(id, testType);
        }

        public static decimal GetTestTypeFees(int id)
        {
            return TestTypesRepo.GetTestTypeFees(id);
        }
    }
}

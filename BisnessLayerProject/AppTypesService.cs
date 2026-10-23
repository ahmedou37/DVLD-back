using DataProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BisnessLayerProject
{
    public class AppTypesService
    {
        public static List<AppType> FindAllAppTypes()
        {
            return AppTypesRepo.FindAllApplicationTypes();
        }

        public static AppType FindByID(int id)
        {
            return AppTypesRepo.FindByID(id);
        }

        public static bool UpdateAppType(int id , AppType appType)
        {
            return AppTypesRepo.UpdateAppType(id , appType);
        }

        public static string GetAppTypeTitle(int id)
        {
            return AppTypesRepo.GetAppTypeTitle(id);
        }

        public static decimal GetAppTypeFees(int id)
        {
            return AppTypesRepo.GetAppTypeFees(id);
        }
    }
}

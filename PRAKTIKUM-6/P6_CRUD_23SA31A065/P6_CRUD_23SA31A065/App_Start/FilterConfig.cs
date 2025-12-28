using System.Web;
using System.Web.Mvc;

namespace P6_CRUD_23SA31A065
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

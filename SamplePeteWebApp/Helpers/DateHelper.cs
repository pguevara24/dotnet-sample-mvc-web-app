using System;
using SamplePeteService.EntityModels;

namespace SamplePeteWeb.Helpers
{
    public static class DateHelper
    {
        public static void NormalizeProjectDates(TblProject tblProject)
        {
            tblProject.StartDate = DateTime.SpecifyKind(tblProject.StartDate.Date, DateTimeKind.Unspecified);
            tblProject.EndDate = DateTime.SpecifyKind(tblProject.EndDate.Date, DateTimeKind.Unspecified);
        }
    }
}

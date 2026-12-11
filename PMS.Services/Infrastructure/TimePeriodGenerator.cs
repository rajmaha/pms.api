using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Infrastructure
{
    public static class TimePeriodGenerator
    {
        public static string GetTimePeriod(DateTime date1, DateTime date2)
        {
            int[] monthDay = new int[12] { 31, -1, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            DateTime fromDate;
            DateTime toDate;
            int year;
            int month;
            int day;

            //switching date
            if (date1 > date2)
            {
                fromDate = date2;
                toDate = date1;
            }
            else
            {
                fromDate = date1;
                toDate = date2;
            }


            //day calcuation
            var increment = 0;
            if (fromDate.Day > toDate.Day)
            {
                increment = monthDay[fromDate.Month - 1];
            }

            if (increment == -1)
            {
                if (DateTime.IsLeapYear(fromDate.Year))
                {
                    increment = 29;
                }
                else
                {
                    increment = 28;
                }
            }
            if (increment != 0)
            {
                day = (toDate.Day + increment) - fromDate.Day;
                increment = 1;
            }
            else
            {
                day = toDate.Day - fromDate.Day;
            }

            //months calculation

            if ((fromDate.Month + increment) > toDate.Month)
            {
                month = (toDate.Month + 12) - (fromDate.Month + increment);
                increment = 1;
            }
            else
            {
                month = (toDate.Month) - (fromDate.Month + increment);
                increment = 0;
            }
            //Year Calculation
            year = toDate.Year - (fromDate.Year + increment);
            string result="";
            if (year > 0)
            {
                result = year + " Year";
                if (month > 0)
                    result = result + " " + month + " Months";
                if (day > 0)
                    result = result + " " + day + " Days";
            }
            else
            {
                if (month > 0)
                    result = month + " Months";
                if (day > 0)
                    result = result + " " + day + " Days";
            }
            return result;
        }
    }

}

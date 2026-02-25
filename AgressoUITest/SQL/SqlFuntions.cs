using AgressoUITest.Config;
using System;
using System.Collections.Generic;
using WebUIFramework.DataBase;
using WebUIFramework.Utils;

namespace AgressoUITest.SQLQuery
{
    public class SqlFuntions
    {
        private readonly Sql _sql;

        public SqlFuntions()
        {
            _sql = new Sql();
        }

        public void UpdatePurshaseOrderReportTimeIntervalAndNextTime(string datetime, string interval, string jobid, string scheduleId)
        {
            _sql.ExecuteSQL("update acrschedjob Set next_time='" + datetime + "' where job_id='" + jobid + "' and schedule_id='" + scheduleId + "'", ApplicationConfiguration.SqlConnectionString);
            _sql.ExecuteSQL("update acrschedparam Set param_value=" + interval + " where param_name='interval' and schedule_id='" + scheduleId + "'", ApplicationConfiguration.SqlConnectionString);
        }

        public void UpdatePurshaseOrderReportLastTimeRun(string datetime)
        {
            _sql.ExecuteSQL("update acrschedjob Set next_time='" + datetime + "' where job_id=4 and schedule_id=9", ApplicationConfiguration.SqlConnectionString);
        }

        public string ExecuteAndReturnScalarObject(string jobid, string scheduleId)
        {
            return _sql.ExecuteAndReturnScalarObject("select last_run from acrschedjob  where job_id='" + jobid + "' and schedule_id='" + scheduleId + "'", ApplicationConfiguration.SqlConnectionString);
        }

        public void ActivateAutomationJobAndDeactivateOriginalJobPO(string jobid = "", string scheduleId = "")
        {
            var datetime = DateTime.Now.ToDateFormat(DateUtility.DateFormat.yyyy_MM_dd_HH_mm_ss);

            List<string> listSqlQuery = new List<string>
            {
                "update ainevent set  status = 'P' , user_id = 'ANSHUT' , last_update = '" + datetime + "' where event_id = 128 and status = 'N'",
                "update acrschedjob  set status = 'P' where job_id = 4 and status = 'N'",
                "update ainevent set  status = 'N' , user_id = 'ANSHUT' , last_update = '" + datetime + "' where event_id = 377 and status = 'P'",
                "update ainevent set  status = 'N' , user_id = 'ANSHUT' , last_update = '" + datetime + "' where event_id = 378 and status = 'P'"
            };
            _sql.ExecuteSQL(listSqlQuery, ApplicationConfiguration.SqlConnectionString);
        }

        public void ActivateOriginalJobAndDeactivateAutomationJobPO(string jobid = "", string scheduleId = "")
        {
            var datetime = DateTime.Now.ToDateFormat(DateUtility.DateFormat.yyyy_MM_dd_HH_mm_ss);
            List<string> listSqlQuery = new List<string>
            {
                "update ainevent set  status = 'N' , user_id = 'ANSHUT' , last_update = '" + datetime + "' where event_id = 128 and status = 'P'",
                "update ainevent set  status = 'P' , user_id = 'ANSHUT' , last_update = '" + datetime + "' where event_id in ( 377 ,378) and status = 'N'",
                "update acrschedjob  set status = 'N' where job_id = 4 and status = 'P'",
                "update acrrepschedule set last_update = '" + datetime + "' , user_id = 'ANSHUT' where job_id  = 4"
            };
            _sql.ExecuteSQL(listSqlQuery, ApplicationConfiguration.SqlConnectionString);
        }
    }
}
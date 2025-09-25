using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using OETWebApp.Models;

namespace OETWebApp.DbContext
{
    public class QueryAccess
    {

        //public OperationRef CheckPaid(string drcId, string serStatus, string salary_month, UserObject userOjbect)
        //{
        //    SqlContextConnection sqlContextConnection = new SqlContextConnection();
        //    string query = "select com_id from DEB_RECV_COMMISSION_SUMMERY where drc_id = '" + drcId + "'" + " and month = '" + salary_month + "' and service_status like '" + serStatus + "'";
        //    return sqlContextConnection.RunQuery(query);
        //}

        public OperationRef CheckAuthentication(string userName, string password)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM SYSTEM_USERS SU, SYSTEM_ROLL SR where SU.USERNAME = '" + userName + "'" + " and SU.PASSWORD = '" + password + "' AND SU.ROLL_ID=SR.ROLL_ID AND SR.END_DTM IS NULL AND SU.END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef InsertUserData(Dictionary<string, string> insertDic,string password)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "INSERT INTO SYSTEM_USERS(USERNAME,CALLING_NAME,GENDER,NAME_WITH_INITIALS,NAME_REPRESENTED_BY_INITIALS,ROLL_ID,DATE_OF_BIRTH,NIC,PERMANENT_ADDRESS,MOBILE_NUMBER,EMAIL_ADDRESS,PASSWORD) " +
                "VALUES('" + insertDic["USERNAME"] + "','" + insertDic["CALLING_NAME"] + "','" + insertDic["GENDER"] + "','" + insertDic["NAME_WITH_INITIALS"] + "','" + insertDic["NAME_REPRESENTED_BY_INITIALS"] + "','" + insertDic["ROLL_ID"] + "','" + insertDic["DATE_OF_BIRTH"] + "','" + insertDic["NIC"] + "','" + insertDic["PERMANENT_ADDRESS"] + "','" + insertDic["MOBILE_NUMBER"] + "','" + insertDic["EMAIL_ADDRESS"] + "','" + password + "') ";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }
 
        public OperationRef GetAllUsers()
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM SYSTEM_USERS SU WHERE SU.END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef TerminateUser(string userId, string username, string callingName, string endDtm)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "UPDATE SYSTEM_USERS SET ENDED_BY = '" + username + "', ENDED_BY_NAME = '" + callingName + "', END_DTM = '" + endDtm + "' WHERE ID = '" + userId + "' AND END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef GetDataUserUpdated(string userId)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM SYSTEM_USERS WHERE ID = '" + userId + "' AND END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }
        public OperationRef UpdateUserPassword(string oldPassword, string newPassword, string username)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = " UPDATE SYSTEM_USERS SET PASSWORD = '"+newPassword+"' WHERE USERNAME = '"+username+"' AND END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }
        

        public OperationRef GetAllEventData()
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM SYSTEM_EVENT_CONFIGURATION SEC WHERE SEC.END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef GetSearchingEventData(string startDate, string endDate, string eventLocationId, string subEventId)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM SYSTEM_EVENT_CONFIGURATION SEC WHERE SEC.EVENT_START_DATE between CAST('" + startDate + " 00:00:01' AS DATETIME) AND CAST('" + endDate + @" 23:59:59' AS DATETIME) AND SEC.LOCATION_ID IN ('"+ eventLocationId + "')  AND SEC.EVENT_SUB_ID IN ('"+ subEventId + "') AND SEC.END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }


        public OperationRef GetEventLocations()
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM LOCATION_CORE_DATA LCD WHERE LCD.END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef GetEventTypes()
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM EVENT_CORE_DATA ECD WHERE ECD.END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }
        
        public OperationRef GetSubEventTypes(string subEventId)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM EVENT_SUB_CORE_DATA ESCD WHERE ESCD.EVENT_TYPE_ID IN ('" + subEventId + "') AND ESCD.END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef InsertEventData(Dictionary<string, string> insertDic, string createdBy, string callingName)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "INSERT INTO SYSTEM_EVENT_CONFIGURATION(" +
                "EVEN_ORAGINSER_NAME,EVENT_NAME,EVENT_DESCRIPTION,EVENT_ADDRESS,EVENT_TICKET_SIZE,EVENT_TICKET_PRICE,EVENT_START_DATE,EVENT_END_DATE,EVENT_HELD_DATE,LOCATION_ID,EVENT_TYPE_ID,EVENT_SUB_ID,CREATED_BY,CREATED_BY_NAME) " +
                "VALUES(" +
                "'" + insertDic["EVEN_ORAGINSER_NAME"] + "'," +
                "'" + insertDic["EVENT_NAME"] + "'," +
                "'" + insertDic["EVENT_DESCRIPTION"] + "'," +
                "'" + insertDic["EVENT_ADDRESS"] + "'," +
                "'" + insertDic["EVENT_TICKET_SIZE"] + "'," +
                "'" + insertDic["EVENT_TICKET_PRICE"] + "'," +
                "'" + insertDic["EVENT_START_DATE"] + "'," +
                "'" + insertDic["EVENT_END_DATE"] + "'," +
                "'" + insertDic["EVENT_HELD_DATE"] + "'," +
                "'" + insertDic["LOCATION_ID"] + "'," +
                "'" + insertDic["EVENT_TYPE_ID"] + "'," +
                "'" + insertDic["EVENT_SUB_ID"] + "'," +
                "'"+ createdBy + "'," +
                "'"+callingName+"') ";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        

        public OperationRef TerminateEvent(string eventId, string username, string callingName, string endDtm)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "UPDATE SYSTEM_EVENT_CONFIGURATION SET ENDED_BY = '"+ username + "', ENDED_BY_NAME = '"+ callingName + "', END_DTM = '"+endDtm+ "' WHERE EVENT_ID = '" + eventId+"' AND END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef GetDataEventUpdated(string eventId)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM SYSTEM_EVENT_CONFIGURATION WHERE EVENT_ID = '" + eventId + "' AND END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }


        public OperationRef InsertBuyingTicketData(string eventId,string price, string quantity, string createdBy, string callingName)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "INSERT INTO EVENT_TICKET_SOLD(" +
                "EVENT_ID,SOLED_TICKET_SIZE,UNIT_PRICE,CREATED_BY,CREATED_BY_NAME) " +
                "VALUES(" +
                "'" + eventId + "'," +
                "'" + price + "'," +
                "'" + quantity + "'," +
                "'" + createdBy + "'," +
                "'" + callingName + "') SELECT SCOPE_IDENTITY();";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef UpdateBuyingTicketCountData(string eventId, string price, string quantity, string createdBy, string callingName)
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "UPDATE SYSTEM_EVENT_CONFIGURATION SET EVENT_TICKET_SIZE = EVENT_TICKET_SIZE - '" + quantity+ "' WHERE EVENT_ID = '"+ eventId + "'";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef LoadAllSoledTicketData()
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT * FROM EVENT_TICKET_SOLD ETC, SYSTEM_EVENT_CONFIGURATION SEC WHERE ETC.EVENT_ID =SEC.EVENT_ID AND SEC.END_DTM IS NULL AND  ETC.END_DTM IS NULL";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }

        public OperationRef LoadAllSoledTicketDataLastSelled()
        {
            SqlContextConnection sqlContextConnection = new SqlContextConnection();
            string query = "SELECT TOP 1 * FROM EVENT_TICKET_SOLD ETC ORDER BY ETC.SOLD_ID DESC";
            return sqlContextConnection.GetDirectDataFromTable(query);
        }


    }
}

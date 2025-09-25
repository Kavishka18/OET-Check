using OETWebApp.Models;
using System.Data;
using System.Data.SqlClient;

namespace OETWebApp.DbContext
{
    public class SqlContextConnection
    {
        
        public IConfigurationRoot GetConfiguration()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            return builder.Build();
        }
        public OperationRef RunQuery(string commandString)
        {
            var configuation = GetConfiguration();

            SqlConnection connection = null;
            OperationRef operationRef = new OperationRef();

            SqlCommand commandA = null;
            operationRef.isOperated = true;
            try
            {
                connection = new SqlConnection(configuation.GetSection("Data").GetSection("ConnectionString").Value);
                commandA = new SqlCommand(commandString, connection);
                commandA.Connection.Open();
                commandA.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                operationRef.isOperated = false;
                operationRef.errorMessage = "Error in entering records to table " + commandString;
                operationRef.errorShow = "Application Internal Error";
                operationRef.exceptionDetail = ex.ToString();
            }
            finally
            {
                if (connection != null)
                {
                    try
                    {
                        connection.Close();
                        connection.Dispose();
                    }
                    catch (Exception ex)
                    {
                    }

                }
                if (commandA != null)
                {
                    try
                    {
                        commandA.Dispose();
                    }
                    catch (Exception ex)
                    {
                    }

                }

            }
            return operationRef;
        }

        public OperationRef GetDirectDataFromTable(string commandString)
        {
            var configuation = GetConfiguration();
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            List<Dictionary<string, string>> dataList = new List<Dictionary<string, string>>();
            operationRef.dataStack = dataList;

            SqlConnection connection = null;
            SqlDataAdapter oracleDataAdapter = null;
            DataTable dataTable = null;

            try
            {
                connection = new SqlConnection(configuation.GetSection("Data").GetSection("ConnectionString").Value);
                connection.Open();
                SqlCommand cmd = new SqlCommand(commandString, connection);
                cmd.Connection = connection;
                cmd.CommandType = CommandType.Text;
                oracleDataAdapter = new SqlDataAdapter(cmd);
                dataTable = new DataTable();
                oracleDataAdapter.Fill(dataTable);
                if (dataTable.Rows.Count > 0)
                {
                    foreach (DataRow row in dataTable.Rows)
                    {
                        Dictionary<string, string> dataDic = new Dictionary<string, string>();
                        foreach (DataColumn dataColumn in row.Table.Columns)
                        {
                            dataDic.Add(dataColumn.ColumnName.ToString(), row[dataColumn].ToString());
                        }
                        dataList.Add(dataDic);
                    }
                }
                else
                {
                    operationRef.errorShow = "System Info";
                    operationRef.errorMessage = "Data count is zero";
                }
            }
            catch (Exception m)
            {
                operationRef.isOperated = false;
                operationRef.errorShow = "System Error";
                operationRef.errorMessage = m.ToString();
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                    connection.Dispose();
                }
                if (dataTable != null)
                {
                    dataTable.Dispose();
                }
                if (oracleDataAdapter != null)
                {
                    oracleDataAdapter.Dispose();
                }
            }
            operationRef.dataStack = dataList;
            return operationRef;
        }
    }
}

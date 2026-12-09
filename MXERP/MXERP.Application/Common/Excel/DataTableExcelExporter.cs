using System.Collections;
using System.Data;
using System.Data.OleDb;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// DataTable 导出 Microsoft Excel(.xls) 文件
/// <para>对齐旧系统 <c>DataTable2MicrosoftExcel(DataTable, string)</c> 的列类型规则:
/// 数字列(System.Decimal/Double/Int16/Int32/Int64/Single)写成 double, 空值写 0;
/// System.DateTime 写成日期(date), 其余写成文本(varchar)。表名为空或为 "table" 时工作表名用 DLDC。</para>
/// <para>实现走 OleDb + <c>Microsoft.ACE.OLEDB.12.0</c>(依赖本机 Office 数据组件)。</para>
/// </summary>
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public static class DataTableExcelExporter
{
    /// <summary>
    /// DataTable2MicrosoftExcel 文件
    /// </summary>
    /// <param name="table">DataTable 对象</param>
    /// <param name="excelFilePath">Excel 文件路径</param>
    public static void DataTable2MicrosoftExcel(DataTable table, string excelFilePath)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentException.ThrowIfNullOrWhiteSpace(excelFilePath);

        if (File.Exists(excelFilePath))
        {
            File.Delete(excelFilePath);
            //throw new Exception("该文件已经存在！");
        }

        WriteExcel(table, excelFilePath);
    }

    /// <summary>
    /// DataTable2MicrosoftExcel 内存流
    /// </summary>
    /// <param name="table">DataTable 对象</param>
    /// <returns>xls 文件字节</returns>
    public static byte[] ToXlsBytes(DataTable table)
    {
        ArgumentNullException.ThrowIfNull(table);

        string tempPath = Path.Combine(Path.GetTempPath(), $"DLDC_{Guid.NewGuid():N}.xls");
        try
        {
            WriteExcel(table, tempPath);
            return File.ReadAllBytes(tempPath);
        }
        finally
        {
            try
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
            catch
            {
                // 清理临时文件失败不影响导出结果
            }
        }
    }

    /// <summary>
    /// OleDb + Microsoft.ACE.OLEDB.12.0 写 BIFF8 .xls(对齐旧系统实现)
    /// </summary>
    private static void WriteExcel(DataTable table, string excelFilePath)
    {
        if (
            (table.TableName.Trim().Length == 0)
            || (table.TableName.Equals("table", StringComparison.CurrentCultureIgnoreCase))
        )
        {
            table.TableName = "DLDC";
        }

        //数据表的列数
        int colCount = table.Columns.Count;

        //用于记数，实例化参数时的序号
        int i = 0;

        //创建参数
        OleDbParameter[] para = new OleDbParameter[colCount];

        //创建表结构的SQL语句
        string tableStructStr = @"Create Table " + table.TableName + "(";

        //连接字符串
        string connString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excelFilePath + ";Extended Properties=Excel 8.0;";
        var objConn = new OleDbConnection(connString);

        //创建表结构
        var objCmd = new OleDbCommand();

        //数据类型集合
        var dataTypeList = new ArrayList
        {
            "System.Decimal",
            "System.Double",
            "System.Int16",
            "System.Int32",
            "System.Int64",
            "System.Single",
        };

        //遍历数据表的所有列，用于创建表结构
        foreach (DataColumn col in table.Columns)
        {
            //如果列属于数字列，则设置该列的数据类型为double
            if (dataTypeList.IndexOf(col.DataType.ToString()) >= 0)
            {
                para[i] = new OleDbParameter("@" + col.ColumnName, OleDbType.Double);
                objCmd.Parameters.Add(para[i]);

                //如果是最后一列
                if (i + 1 == colCount)
                {
                    tableStructStr += col.ColumnName + " double)";
                }
                else
                {
                    tableStructStr += col.ColumnName + " double,";
                }
            }
            else
            {
                para[i] = new OleDbParameter(
                    "@" + col.ColumnName,
                    col.DataType.ToString() == "System.DateTime" ? OleDbType.Date : OleDbType.VarChar
                );
                objCmd.Parameters.Add(para[i]);

                //如果是最后一列
                if (i + 1 == colCount)
                {
                    tableStructStr +=
                        col.ColumnName + $" {(col.DataType.ToString() == "System.DateTime" ? "date" : "varchar")})";
                }
                else
                {
                    tableStructStr +=
                        col.ColumnName + $" {(col.DataType.ToString() == "System.DateTime" ? "date" : "varchar")},";
                }
            }
            i++;
        }

        //创建Excel文件及文件结构
        try
        {
            objCmd.Connection = objConn;
            objCmd.CommandText = tableStructStr;

            if (objConn.State == ConnectionState.Closed)
            {
                objConn.Open();
            }
            objCmd.ExecuteNonQuery();
        }
        catch (Exception)
        {
            throw;
        }

        //插入记录的SQL语句
        string InsertSql_1 = "Insert into " + table.TableName + " (";
        string InsertSql_2 = " Values (";
        string InsertSql = "";

        //遍历所有列，用于插入记录，在此创建插入记录的SQL语句
        for (int colID = 0; colID < colCount; colID++)
        {
            if (colID + 1 == colCount) //最后一列
            {
                InsertSql_1 += table.Columns[colID].ColumnName + ")";
                InsertSql_2 += "@" + table.Columns[colID].ColumnName + ")";
            }
            else
            {
                InsertSql_1 += table.Columns[colID].ColumnName + ",";
                InsertSql_2 += "@" + table.Columns[colID].ColumnName + ",";
            }
        }

        InsertSql = InsertSql_1 + InsertSql_2;

        //遍历数据表的所有数据行
        for (int rowID = 0; rowID < table.Rows.Count; rowID++)
        {
            for (int colID = 0; colID < colCount; colID++)
            {
                if (para[colID].DbType == DbType.Double && table.Rows[rowID][colID].ToString()?.Trim() == "")
                {
                    para[colID].Value = 0;
                }
                else
                {
                    para[colID].Value =
                        para[colID].DbType == DbType.DateTime
                            ? table.Rows[rowID][colID]
                            : table.Rows[rowID][colID].ToString()?.Trim();
                }
            }
            try
            {
                objCmd.CommandText = InsertSql;
                objCmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
        }
        try
        {
            if (objConn.State == ConnectionState.Open)
            {
                objConn.Close();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }
}

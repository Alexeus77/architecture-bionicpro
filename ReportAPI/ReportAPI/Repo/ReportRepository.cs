using ClickHouse.Client.ADO;
using Dapper;

public class ReportRepository
{
    private readonly string _connectionString;

    public ReportRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private ClickHouseConnection GetConnection() => new (_connectionString);

    public async Task<IEnumerable<ReportData>> GetReportDataAsync(long userSub, int userSubType)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();

        var sql = $@"
            SELECT first_name, last_name, sub, sub_type, product_guid, product_name,
            sensor_id, ts, value
            FROM user_data ud inner join sensor_data_local s on ud.sub = s.user_sub and ud.sub_type = s.user_sub_type 
            WHERE sub = {userSub} AND sub_type = {userSubType}
            ORDER BY sub
            LIMIT 100
        ";

        return await connection.QueryAsync<ReportData>(sql);
    }
}

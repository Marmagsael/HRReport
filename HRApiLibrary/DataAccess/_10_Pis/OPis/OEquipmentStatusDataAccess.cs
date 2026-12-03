using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis.OPis;

namespace HRApiLibrary.DataAccess._10_Pis.OPis
{
    public class OEquipmentStatusDataAccess : IOEquipmentStatusDataAccess
    {
        private readonly I_90_001_MySqlDataAccess _sql;

        public OEquipmentStatusDataAccess(I_90_001_MySqlDataAccess sql)
        {
            _sql = sql;
        }

        public Task _01(OEquipmentStatusModel m, string? schema, string? conn) =>
            _sql.ExecuteLegacyCmd<dynamic>($"insert into {schema}.equipment_status (Code, Name) values (trim(@Code), trim(@Name))", m, conn);

        public async Task<List<OEquipmentStatusModel>> _02(string? schema, string? conn)
        {
            var data = await _sql.FetchLegacy<OEquipmentStatusModel, dynamic>($"select trim(Code) Code, Name from {schema}.equipment_status order by Name", new { }, conn);
            return data ?? new List<OEquipmentStatusModel>();
        }

        public async Task<bool> _02Exists(string? code, string? schema, string? conn)
        {
            var data = await _sql.FetchLegacy<long, dynamic>($"select count(*) from {schema}.equipment_status where trim(upper(Code)) = trim(upper(@Code))", new { Code = code }, conn);
            return data.FirstOrDefault() > 0;
        }

        public async Task<List<OEquipmentStatusModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
        {
            var data = await _sql.FetchLegacy<OEquipmentStatusModel, dynamic>($"select trim(Code) Code, Name from {schema}.equipment_status where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))", new { Code = code, Name = name }, conn);
            return data ?? new List<OEquipmentStatusModel>();
        }

        public Task _03(OEquipmentStatusModel m, string? schema, string? conn) =>
            _sql.ExecuteLegacyCmd<dynamic>($"update {schema}.equipment_status set Name = trim(@Name) where trim(upper(Code)) = trim(upper(@Code))", m, conn);

        public Task _04(string? code, string? schema, string? conn) =>
            _sql.ExecuteLegacyCmd<dynamic>($"delete from {schema}.equipment_status where trim(upper(Code)) = trim(upper(@Code))", new { Code = code }, conn);
    }

    public interface IOEquipmentStatusDataAccess
    {
        Task _01(OEquipmentStatusModel m, string? schema, string? conn);
        Task<List<OEquipmentStatusModel>> _02(string? schema, string? conn);
        Task<bool> _02Exists(string? code, string? schema, string? conn);
        Task<List<OEquipmentStatusModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
        Task _03(OEquipmentStatusModel m, string? schema, string? conn);
        Task _04(string? code, string? schema, string? conn);
    }
}

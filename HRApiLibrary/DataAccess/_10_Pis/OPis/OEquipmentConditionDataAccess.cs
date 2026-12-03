using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis.OPis;

namespace HRApiLibrary.DataAccess._10_Pis.OPis
{
    public class OEquipmentConditionDataAccess : IOEquipmentConditionDataAccess
    {
        private readonly I_90_001_MySqlDataAccess _sql;

        public OEquipmentConditionDataAccess(I_90_001_MySqlDataAccess sql)
        {
            _sql = sql;
        }

        public Task _01(OEquipmentConditionModel m, string? schema, string? conn) =>
            _sql.ExecuteLegacyCmd<dynamic>($"insert into {schema}.equipment_condition (Code, Name) values (trim(@Code), trim(@Name))", m, conn);

        public async Task<List<OEquipmentConditionModel>> _02(string? schema, string? conn)
        {
            var data = await _sql.FetchLegacy<OEquipmentConditionModel, dynamic>($"select trim(Code) Code, Name from {schema}.equipment_condition order by Name", new { }, conn);
            return data ?? new List<OEquipmentConditionModel>();
        }

        public async Task<bool> _02Exists(string? code, string? schema, string? conn)
        {
            var data = await _sql.FetchLegacy<long, dynamic>($"select count(*) from {schema}.equipment_condition where trim(upper(Code)) = trim(upper(@Code))", new { Code = code }, conn);
            return data.FirstOrDefault() > 0;
        }

        public async Task<List<OEquipmentConditionModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn)
        {
            var data = await _sql.FetchLegacy<OEquipmentConditionModel, dynamic>($"select trim(Code) Code, Name from {schema}.equipment_condition where trim(upper(Code)) = trim(upper(@Code)) or trim(upper(Name)) = trim(upper(@Name))", new { Code = code, Name = name }, conn);
            return data ?? new List<OEquipmentConditionModel>();
        }

        public Task _03(OEquipmentConditionModel m, string? schema, string? conn) =>
            _sql.ExecuteLegacyCmd<dynamic>($"update {schema}.equipment_condition set Name = trim(@Name) where trim(upper(Code)) = trim(upper(@Code))", m, conn);

        public Task _04(string? code, string? schema, string? conn) =>
            _sql.ExecuteLegacyCmd<dynamic>($"delete from {schema}.equipment_condition where trim(upper(Code)) = trim(upper(@Code))", new { Code = code }, conn);
    }

    public interface IOEquipmentConditionDataAccess
    {
        Task _01(OEquipmentConditionModel m, string? schema, string? conn);
        Task<List<OEquipmentConditionModel>> _02(string? schema, string? conn);
        Task<bool> _02Exists(string? code, string? schema, string? conn);
        Task<List<OEquipmentConditionModel>> _02ByCodeOrName(string? code, string? name, string? schema, string? conn);
        Task _03(OEquipmentConditionModel m, string? schema, string? conn);
        Task _04(string? code, string? schema, string? conn);
    }
}

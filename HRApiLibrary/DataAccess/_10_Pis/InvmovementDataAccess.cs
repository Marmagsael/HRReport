using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Models._10_Pis;

namespace HRApiLibrary.DataAccess._10_Pis;

public class InvmovementDataAccess : IInvmovementDataAccess
{
    private readonly I_90_001_MySqlDataAccess _sql;

    public InvmovementDataAccess(I_90_001_MySqlDataAccess sql)
    {
        _sql = sql;
    }

    public async Task<List<InvmovementModel>> _02Movement(DateTime from, DateTime to, string? schema, string? conn)
    {
        string? sql = $@"select i.Id, i.itemcode ItemCode, i.itemname ItemName, c.Name Category, t.Name Type, i.uom Uom, coalesce(i.stock, 0) OnHand,
                                coalesce(sum(case when e.dt < @From then e.q else 0 end), 0) Beginning,
                                coalesce(sum(case when e.dt >= @From and e.dt < @ToNext and e.k = 'RCV' then e.q else 0 end), 0) Received,
                                coalesce(sum(case when e.dt >= @From and e.dt < @ToNext and e.k = 'RET' then e.q else 0 end), 0) Returned,
                                coalesce(sum(case when e.dt >= @From and e.dt < @ToNext and e.k = 'ADJ' and e.q > 0 then e.q else 0 end), 0) AdjIn,
                                coalesce(-sum(case when e.dt >= @From and e.dt < @ToNext and e.k = 'ISS' then e.q else 0 end), 0) Issued,
                                coalesce(-sum(case when e.dt >= @From and e.dt < @ToNext and e.k = 'ADJ' and e.q < 0 then e.q else 0 end), 0) AdjOut
                         from {schema}.InvItems i
                         left join {schema}.InvCategory c on c.Id = i.InvCategoryId
                         left join {schema}.InvType t on t.Id = i.InvTypeId
                         left join (
                             select d.InvItemId ItemId, h.PostedDate dt, 'RCV' k, d.qtyRcvd q
                               from {schema}.InvReceivingDtl d join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId
                              where h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select d.InvItemId, h.VoidDate, 'RCV', -d.qtyRcvd
                               from {schema}.InvReceivingDtl d join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId
                              where h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                             union all
                             select d.InvItemId, h.PostedDate, 'ISS', -d.Qty
                               from {schema}.InvIssuanceDtl d join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId
                              where h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select d.InvItemId, h.VoidDate, 'ISS', d.Qty
                               from {schema}.InvIssuanceDtl d join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId
                              where h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                             union all
                             select d.InvItemId, r.DocDate, 'RET', r.Qty
                               from {schema}.InvReturn r join {schema}.InvIssuanceDtl d on d.Id = r.IssuanceDtlId
                              where r.Status <> 'Void'
                             union all
                             select d.InvItemId, h.PostedDate, 'ADJ', d.Qty
                               from {schema}.InvAdjustmentDtl d join {schema}.InvAdjustmentHdr h on h.Id = d.AdjustmentHdrId
                              where h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select d.InvItemId, h.VoidDate, 'ADJ', -d.Qty
                               from {schema}.InvAdjustmentDtl d join {schema}.InvAdjustmentHdr h on h.Id = d.AdjustmentHdrId
                              where h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                         ) e on e.ItemId = i.Id
                         where i.MonitorInv = 1
                         group by i.Id, i.itemcode, i.itemname, c.Name, t.Name, i.uom, i.stock
                         order by i.itemname";
        var data = await _sql.FetchData<InvmovementModel, dynamic>(sql, new { From = from.Date, ToNext = to.Date.AddDays(1) }, conn);
        return (data ?? new List<InvmovementModel>())
            .Where(x => x.Beginning != 0 || x.Received != 0 || x.Returned != 0 || x.AdjIn != 0 || x.Issued != 0 || x.AdjOut != 0 || x.OnHand != 0)
            .ToList();
    }


    public async Task<List<InvmoverowModel>> _02Movements(DateTime from, DateTime to, string? schema, string? conn)
    {
        string? sql = $@"select e.dt `Date`, e.doc DocType, e.ref RefNo, i.itemcode ItemCode, i.itemname ItemName, i.uom Uom, e.party Party, if(e.q > 0, e.q, 0) `In`, if(e.q < 0, -e.q, 0) `Out`
                         from (
                             select d.InvItemId item, h.PostedDate dt, 'Receiving' doc, h.TransNo ref, s.Name party, d.qtyRcvd q
                               from {schema}.InvReceivingDtl d join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId left join {schema}.InvSupplier s on s.Id = h.InvSupplierId
                              where h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select d.InvItemId, h.VoidDate, 'Receiving (Void)', h.TransNo, s.Name, -d.qtyRcvd
                               from {schema}.InvReceivingDtl d join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId left join {schema}.InvSupplier s on s.Id = h.InvSupplierId
                              where h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                             union all
                             select d.InvItemId, h.PostedDate, if(coalesce(h.DocType, 'I') = 'A', 'Accountability', 'Issuance'), h.TransNo, coalesce(nullif(trim(concat_ws(' ', trim(m.EMPFIRSTNM), trim(m.EMPLASTNM))), ''), h.ClNumber), -d.Qty
                               from {schema}.InvIssuanceDtl d join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId left join {schema}.empmas m on m.EMPNUMBER = h.EmpNumber
                              where h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select d.InvItemId, h.VoidDate, if(coalesce(h.DocType, 'I') = 'A', 'Accountability (Void)', 'Issuance (Void)'), h.TransNo, coalesce(nullif(trim(concat_ws(' ', trim(m.EMPFIRSTNM), trim(m.EMPLASTNM))), ''), h.ClNumber), d.Qty
                               from {schema}.InvIssuanceDtl d join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId left join {schema}.empmas m on m.EMPNUMBER = h.EmpNumber
                              where h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                             union all
                             select d.InvItemId, r.DocDate, 'Return', h.TransNo, coalesce(nullif(trim(concat_ws(' ', trim(m.EMPFIRSTNM), trim(m.EMPLASTNM))), ''), h.ClNumber), r.Qty
                               from {schema}.InvReturn r join {schema}.InvIssuanceDtl d on d.Id = r.IssuanceDtlId join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId left join {schema}.empmas m on m.EMPNUMBER = h.EmpNumber
                              where r.Status <> 'Void'
                             union all
                             select d.InvItemId, h.PostedDate, 'Adjustment', h.TransNo, h.Reason, d.Qty
                               from {schema}.InvAdjustmentDtl d join {schema}.InvAdjustmentHdr h on h.Id = d.AdjustmentHdrId
                              where h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select d.InvItemId, h.VoidDate, 'Adjustment (Void)', h.TransNo, h.Reason, -d.Qty
                               from {schema}.InvAdjustmentDtl d join {schema}.InvAdjustmentHdr h on h.Id = d.AdjustmentHdrId
                              where h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                         ) e join {schema}.InvItems i on i.Id = e.item
                         where e.dt >= @From and e.dt < @ToNext and i.MonitorInv = 1
                         order by e.dt, i.itemname, e.doc";
        var data = await _sql.FetchData<InvmoverowModel, dynamic>(sql, new { From = from.Date, ToNext = to.Date.AddDays(1) }, conn);
        return data ?? new List<InvmoverowModel>();
    }

    public async Task<List<InvmovementModel>> _02ItemList(string? schema, string? conn)
    {
        var data = await _sql.FetchData<InvmovementModel, dynamic>($"select Id, itemcode ItemCode, itemname ItemName, uom Uom from {schema}.InvItems where MonitorInv = 1 order by itemname", new { }, conn);
        return data ?? new List<InvmovementModel>();
    }

    public async Task<(decimal Beginning, List<InvcardModel> Rows)> _02Card(int itemId, DateTime from, DateTime to, string? schema, string? conn)
    {
        string? sql = $@"select e.dt `Date`, e.doc DocType, e.ref RefNo, e.party Party, e.q
                         from (
                             select h.PostedDate dt, 'Receiving' doc, h.TransNo ref, s.Name party, d.qtyRcvd q
                               from {schema}.InvReceivingDtl d join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId left join {schema}.InvSupplier s on s.Id = h.InvSupplierId
                              where d.InvItemId = @Item and h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select h.VoidDate, 'Receiving (Void)', h.TransNo, s.Name, -d.qtyRcvd
                               from {schema}.InvReceivingDtl d join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId left join {schema}.InvSupplier s on s.Id = h.InvSupplierId
                              where d.InvItemId = @Item and h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                             union all
                             select h.PostedDate, if(coalesce(h.DocType, 'I') = 'A', 'Accountability', 'Issuance'), h.TransNo, coalesce(nullif(trim(concat_ws(' ', trim(m.EMPFIRSTNM), trim(m.EMPLASTNM))), ''), h.ClNumber), -d.Qty
                               from {schema}.InvIssuanceDtl d join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId left join {schema}.empmas m on m.EMPNUMBER = h.EmpNumber
                              where d.InvItemId = @Item and h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select h.VoidDate, if(coalesce(h.DocType, 'I') = 'A', 'Accountability (Void)', 'Issuance (Void)'), h.TransNo, coalesce(nullif(trim(concat_ws(' ', trim(m.EMPFIRSTNM), trim(m.EMPLASTNM))), ''), h.ClNumber), d.Qty
                               from {schema}.InvIssuanceDtl d join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId left join {schema}.empmas m on m.EMPNUMBER = h.EmpNumber
                              where d.InvItemId = @Item and h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                             union all
                             select r.DocDate, 'Return', h.TransNo, coalesce(nullif(trim(concat_ws(' ', trim(m.EMPFIRSTNM), trim(m.EMPLASTNM))), ''), h.ClNumber), r.Qty
                               from {schema}.InvReturn r join {schema}.InvIssuanceDtl d on d.Id = r.IssuanceDtlId join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId left join {schema}.empmas m on m.EMPNUMBER = h.EmpNumber
                              where d.InvItemId = @Item and r.Status <> 'Void'
                             union all
                             select h.PostedDate, 'Adjustment', h.TransNo, h.Reason, d.Qty
                               from {schema}.InvAdjustmentDtl d join {schema}.InvAdjustmentHdr h on h.Id = d.AdjustmentHdrId
                              where d.InvItemId = @Item and h.PostedDate is not null and h.Status in ('Posted', 'Void')
                             union all
                             select h.VoidDate, 'Adjustment (Void)', h.TransNo, h.Reason, -d.Qty
                               from {schema}.InvAdjustmentDtl d join {schema}.InvAdjustmentHdr h on h.Id = d.AdjustmentHdrId
                              where d.InvItemId = @Item and h.VoidDate is not null and h.PostedDate is not null and h.Status = 'Void'
                         ) e
                         order by e.dt, e.doc";
        var raw = await _sql.FetchData<CardRaw, dynamic>(sql, new { Item = itemId }, conn) ?? new List<CardRaw>();
        var begin = raw.Where(x => x.Date < from.Date).Sum(x => x.q);
        var bal = begin;
        var rows = new List<InvcardModel>();
        foreach (var x in raw.Where(x => x.Date >= from.Date && x.Date < to.Date.AddDays(1)))
        {
            bal += x.q;
            rows.Add(new InvcardModel { Date = x.Date, DocType = x.DocType, RefNo = x.RefNo, Party = x.Party?.Trim(), In = x.q > 0 ? x.q : 0, Out = x.q < 0 ? -x.q : 0, Balance = bal });
        }
        return (begin, rows);
    }

    private class CardRaw
    {
        public DateTime? Date { get; set; }
        public string? DocType { get; set; }
        public int? RefNo { get; set; }
        public string? Party { get; set; }
        public decimal q { get; set; }
    }

    public async Task<List<InvonhandModel>> _02OnHand(string? schema, string? conn)
    {
        string? sql = $@"select i.Id, i.itemcode ItemCode, i.itemname ItemName, c.Name Category, t.Name Type, i.uom Uom, coalesce(i.stock, 0) OnHand,
                                coalesce(i.ReorderLvl, 0) ReorderLvl, coalesce(i.minStock, 0) MinStock,
                                coalesce((select sum((coalesce(d.qtyRcvd, 0) - coalesce(d.QtyIssued, 0)) * coalesce(d.up, 0))
                                            from {schema}.InvReceivingDtl d left join {schema}.InvReceivingHdr h on h.Id = d.ReceivingHdrId
                                           where d.InvItemId = i.Id and (d.ReceivingHdrId = 0 or h.Status = 'Posted')), 0) Value
                         from {schema}.InvItems i left join {schema}.InvCategory c on c.Id = i.InvCategoryId left join {schema}.InvType t on t.Id = i.InvTypeId
                         where i.MonitorInv = 1
                         order by i.itemname";
        var data = await _sql.FetchData<InvonhandModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvonhandModel>();
    }

    public async Task<List<InvaccountrepModel>> _02Accountability(string? schema, string? conn)
    {
        string? sql = $@"select h.DocDate, h.TransNo, h.EmpNumber, trim(concat_ws(' ', trim(m.EMPFIRSTNM), trim(m.EMPLASTNM))) Holder, h.ClNumber,
                                i.itemcode ItemCode, i.itemname ItemName, i.uom Uom, d.SerialNo, d.TagNo,
                                coalesce(d.Qty, 0) Qty, coalesce(d.QtyReturned, 0) Returned
                         from {schema}.InvIssuanceDtl d
                         join {schema}.InvIssuanceHdr h on h.Id = d.IssuanceHdrId
                         join {schema}.InvItems i on i.Id = d.InvItemId
                         left join {schema}.empmas m on m.EMPNUMBER = h.EmpNumber
                         where h.DocType = 'A' and h.Status = 'Posted'
                         order by h.DocDate, h.TransNo, i.itemname";
        var data = await _sql.FetchData<InvaccountrepModel, dynamic>(sql, new { }, conn);
        return data ?? new List<InvaccountrepModel>();
    }
}

public interface IInvmovementDataAccess
{
    Task<List<InvmovementModel>> _02Movement(DateTime from, DateTime to, string? schema, string? conn);
    Task<List<InvmoverowModel>> _02Movements(DateTime from, DateTime to, string? schema, string? conn);
    Task<List<InvmovementModel>> _02ItemList(string? schema, string? conn);
    Task<(decimal Beginning, List<InvcardModel> Rows)> _02Card(int itemId, DateTime from, DateTime to, string? schema, string? conn);
    Task<List<InvonhandModel>> _02OnHand(string? schema, string? conn);
    Task<List<InvaccountrepModel>> _02Accountability(string? schema, string? conn);
}

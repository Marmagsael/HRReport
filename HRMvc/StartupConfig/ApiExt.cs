using HRApiLibrary.DataAccess._00_CT;
using HRApiLibrary.DataAccess._00_CT.Interfaces;
using HRApiLibrary.DataAccess._00_Login;
using HRApiLibrary.DataAccess._00_Login.Interface;
using HRApiLibrary.DataAccess._00_Main;
using HRApiLibrary.DataAccess._00_Main.Interface;
using HRApiLibrary.DataAccess._00_MainTrans;
using HRApiLibrary.DataAccess._00_MainTrans.Interfaces;
using HRApiLibrary.DataAccess._10_Pis;
using HRApiLibrary.DataAccess._10_Pis.Attendance;
using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.DataAccess._10_Pis.OPis;
using HRApiLibrary.DataAccess._11_AMS;
using HRApiLibrary.DataAccess._20_Pay;
using HRApiLibrary.DataAccess._20_Pay.DA0605;
using HRApiLibrary.DataAccess._20_Pay.Interface;
using HRApiLibrary.DataAccess._20_Pay.OPay;
using HRApiLibrary.DataAccess._20_Pay.Report;
using HRApiLibrary.DataAccess._20_Pay_Report;
using HRApiLibrary.DataAccess._90_Utils;
using HRApiLibrary.DataAccess._90_Utils.Interface;
using HRApiLibrary.Modules._11003AME;
using HRApiLibrary.Modules._11003O;
using HRApiLibrary.Modules._12006O;
using HRMvc.Applications._02HR._02Library;
using HRMvc.Applications.PisModules.Vars;
using HRMvc.Applications.PisModules.Vars.NonExclusive;
using static HRApiLibrary.DataAccess._10_Pis.OPis.OPenaltyDataAccess;

namespace HRMvc.StartupConfig;

public static class ApiExt
{
    public static void AddApiServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddSwaggerGen();
    }

    public static void AddApiInjectionServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<I_90_001_MySqlDataAccess, _90_001_MySqlDataAccess>();
        builder.Services.AddScoped<I_00_001_LoginAccess, _00_001_LoginAccess>();

        builder.Services.AddScoped<I_00MainTblMakerAccess, _00MainTblMakerAccess>();
        builder.Services.AddScoped<I_00MainDataMakerAccess, _00MainDataMakerAccess>();

        builder.Services.AddScoped<I_00MainPisTblMakerAccess, _00MainPisTblMakerAccess>();
        builder.Services.AddScoped<IOldPis_TblMakerDataAccess, OldPis_TblMakerDataAccess>();
        builder.Services.AddScoped<IOldPay_TblMakerDataAccess, OldPay_TblMakerDataAccess>();
        builder.Services.AddScoped<I_00MainPisMasterfileMaker, _00MainPisMasterfileMaker>();
        builder.Services.AddScoped<I_00RegisterDataAccess, _00RegisterDataAccess>();
        builder.Services.AddScoped<I_00EngagementDataAccess, _00EngagementDataAccess>();
        builder.Services.AddScoped<I_00_CTDataAccess, _00_CTDataAccess>();
        builder.Services.AddScoped<IMsdsDataAccess, MsdsDataAccess>();

        //-- Main ---------------------------------------------------------------------
        builder.Services.AddScoped<I_00UsersAccess, _00UsersAccess>();
        builder.Services.AddScoped<I_00MainDA, _00MainDA>();
        builder.Services.AddScoped<ISystemuserDataAccess, SystemuserDataAccess>();
        builder.Services.AddScoped<IMenuDataAccess, MenuDataAccess>();


        //-- MainPis ---------------------------------------------------------------------
        builder.Services.AddScoped<I_10_EmpmasDataAccess, _10_EmpmasDataAccess>();
        builder.Services.AddScoped<IEngagementDataAccess, EngagementDataAccess>();
        builder.Services.AddScoped<IDevdataDataAccess, RdevdataDataAccess>();


        //-- Pis ------------------------------------------------------------------------
        builder.Services.AddScoped<IAtttemplateDataAccess, AtttemplateDataAccess>();
        builder.Services.AddScoped<IAttdailyDataAccess, AttdailyDataAccess>();
        builder.Services.AddScoped<IAttpunchesDataAccess, AttpunchesDataAccess>();
        builder.Services.AddScoped<IAttpunches1DataAccess, Attpunches1DataAccess>();
        builder.Services.AddScoped<IEmpDtrHdrDataAccess, EmpDtrHdrDataAccess>();
        builder.Services.AddScoped<IAttPeriodDataAccess, AttPeriodDataAccess>();
        builder.Services.AddScoped<IEmpmasInternalDataAccess, EmpmasInternalDataAccess>();
        builder.Services.AddScoped<IPissettingsDataAccess, PissettingsDataAccess>();
        builder.Services.AddScoped<ILeavedaytypeDataAccess, LeavedaytypeDataAccess>();
        builder.Services.AddScoped<ILeavetypeDataAccess, LeavetypeDataAccess>();
        builder.Services.AddScoped<ILeavegrpDataAccess, LeavegrpDataAccess>();
        builder.Services.AddScoped<ILeavedefaultapproverDataAccess, LeavedefaultapproverDataAccess>();
        builder.Services.AddScoped<ILeaveapproverDataAccess, LeaveapproverDataAccess>();
        builder.Services.AddScoped<ILeavegrpapproverDataAccess, LeavegrpapproverDataAccess>();
        //builder.Services.AddScoped<ILvcreditDataAccess, LvcreditDataAccess>();
        builder.Services.AddScoped<IDeprecDataAccess, DeprecDataAccess>();
        builder.Services.AddScoped<IEmpblockpostDataAccess, EmpblockpostDataAccess>();
        builder.Services.AddScoped<IEmploymenttypeDataAccess, EmploymenttypeDataAccess>();
        builder.Services.AddScoped<IRdivisionDataAccess, HRApiLibrary.DataAccess._10_Pis.RdivisionDataAccess>();
        builder.Services.AddScoped<IRdepartmentDataAccess, HRApiLibrary.DataAccess._10_Pis.RdepartmentDataAccess>();
        builder.Services.AddScoped<IRsectionDataAccess, HRApiLibrary.DataAccess._10_Pis.RsectionDataAccess>();
        builder.Services.AddScoped<IPositionDataAccess, PositionDataAccess>();
        builder.Services.AddScoped<IRempstatDataAccess, RempstatDataAccess>();
        builder.Services.AddScoped<IRcivstatDataAccess, RcivstatDataAccess>();
        builder.Services.AddScoped<IDeviationDataAccess, DeviationDataAccess>();
        builder.Services.AddScoped<IPisEmpmasDataAccess, PisEmpmasDataAccess>();
        builder.Services.AddScoped<IDeploymodeDataAccess, DeploymodeDataAccess>();
        builder.Services.AddScoped<IEmploytypeDataAccess, EmploytypeDataAccess>();
        builder.Services.AddScoped<IRdepDataAccess, RdepDataAccess>();
        builder.Services.AddScoped<IRdepapproverDataAccess, RdepapproverDataAccess>();
        builder.Services.AddScoped<IRdeploymentDataAccess, RdeploymentDataAccess>();
        builder.Services.AddScoped<ITrandeploymentDataAccess, TrandeploymentDataAccess>();
        builder.Services.AddScoped<ITrandeploymentapprovalDataAccess, TrandeploymentapprovalDataAccess>();
        builder.Services.AddScoped<ITrandeploymentapprovalhistoryDataAccess, TrandeploymentapprovalhistoryDataAccess>();
        builder.Services.AddScoped<ITrandeviationDataAccess, TrandeviationDataAccess>();
        builder.Services.AddScoped<ITrandeviationapprovalDataAccess, TrandeviationapprovalDataAccess>();
        builder.Services.AddScoped<ITrandeviationotherDataAccess, TrandeviationotherDataAccess>();
        builder.Services.AddScoped<ITrandeviationapprovalhistoryDataAccess, TrandeviationapprovalhistoryDataAccess>();
        builder.Services.AddScoped<ITrandisciplinaryDataAccess, TrandisciplinaryDataAccess>();
        builder.Services.AddScoped<ITraninvestigateDataAccess, TraninvestigateDataAccess>();
        builder.Services.AddScoped<ITranexonerateDataAccess, TranexonerateDataAccess>();
        builder.Services.AddScoped<ITrandisciplinaryapprovalDataAccess, TrandisciplinaryapprovalDataAccess>();
        builder.Services.AddScoped<ITraninvestigateapprovalDataAccess, TraninvestigateapprovalDataAccess>();
        builder.Services.AddScoped<ITranexonerateapprovalDataAccess, TranexonerateapprovalDataAccess>();
        builder.Services.AddScoped<ITrandisciplinaryapprovalhistoryDataAccess, TrandisciplinaryapprovalhistoryDataAccess>();
        builder.Services.AddScoped<ITraninvestigateapprovalhistoryDataAccess, TraninvestigateapprovalhistoryDataAccess>();
        builder.Services.AddScoped<ITranexonerateapprovalhistoryDataAccess, TranexonerateapprovalhistoryDataAccess>();
        builder.Services.AddScoped<ITranreinstatementDataAccess, TranreinstatementDataAccess>();
        builder.Services.AddScoped<ITranreinstatementapprovalDataAccess, TranreinstatementapprovalDataAccess>();
        builder.Services.AddScoped<ITranreinstatementapprovalhistoryDataAccess, TranreinstatementapprovalhistoryDataAccess>();
        builder.Services.AddScoped<ITranrecallDataAccess, TranrecallDataAccess>();

        builder.Services.AddScoped<IEmptranmovementDataAccess, EmptranmovementDataAccess>();
        builder.Services.AddScoped<IParaDataAccess, ParaDataAccess>();
        builder.Services.AddScoped<IDesignationDataAccess, DesignationDataAccess>();
        builder.Services.AddScoped<IPenaltyDataAccess, RpenaltyDataAccess>();
        builder.Services.AddScoped<IAttreqtypeDataAccess, AttreqtypeDataAccess>();
        builder.Services.AddScoped<IAttreqhistDataAccess, AttreqhistDataAccess>();
        builder.Services.AddScoped<IAttreqhdrDataAccess, AttreqhdrDataAccess>();
        builder.Services.AddScoped<IAttreqdtlDataAccess, AttreqdtlDataAccess>();
        builder.Services.AddScoped<IAttdutytypeDataAccess, AttdutytypeDataAccess>();
        builder.Services.AddScoped<ILeaveapplicationDataAccess, LeaveapplicationDataAccess>();
        builder.Services.AddScoped<ILeaveapplicationdtlDataAccess, LeaveapplicationdtlDataAccess>();
        builder.Services.AddScoped<IObapplicationDataAccess, ObapplicationDataAccess>();
        builder.Services.AddScoped<IObapplicationdtlDataAccess, ObapplicationdtlDataAccess>();
        builder.Services.AddScoped<IObapplicationhistDataAccess, ObapplicationhistDataAccess>();
        builder.Services.AddScoped<IObdurationDataAccess, ObdurationDataAccess>();
        builder.Services.AddScoped<IEmpmasgrpDataAccess, EmpmasgrpDataAccess>();

        builder.Services.AddScoped<IAtttemplatereqdtlDataAccess, AtttemplatereqdtlDataAccess>();
        builder.Services.AddScoped<IAtttemplatereqhdrDataAccess, AtttemplatereqhdrDataAccess>();
        builder.Services.AddScoped<IAtttemplatereqhistDataAccess, AtttemplatereqhistDataAccess>();
        
        builder.Services.AddScoped<IOtdaytypeDataAccess, OtdaytypeDataAccess>();
        builder.Services.AddScoped<IOtdutytypeDataAccess, OtdutytypeDataAccess>();
        builder.Services.AddScoped<IOtreqdtlDataAccess, OtreqdtlDataAccess>();
        builder.Services.AddScoped<IOtreqhdrDataAccess, OtreqhdrDataAccess>();
        builder.Services.AddScoped<IOtreqhistDataAccess, OtreqhistDataAccess>();

        builder.Services.AddScoped<IRempstat_baseDataAccess, Rempstat_baseDataAccess>();
        builder.Services.AddScoped<NEDA2052>();
        builder.Services.AddScoped<DA2052>();
        /*builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<SessionService>();*/
        
        //-- Accountability ------------------------------------------------------------
        builder.Services.AddScoped<IInvDataAccess, InvDataAccess>();
        builder.Services.AddScoped<IInvdtlDataAccess, InvdtlDataAccess>();
        builder.Services.AddScoped<IInv_typeDataAccess, Inv_typeDataAccess>();
        builder.Services.AddScoped<IInv_brandDataAccess, Inv_brandDataAccess>();
        builder.Services.AddScoped<IInv_categoryDataAccess, Inv_categoryDataAccess>();
        builder.Services.AddScoped<IInv_makeDataAccess, Inv_makeDataAccess>();
        builder.Services.AddScoped<IInv_statusDataAccess, Inv_statusDataAccess>();
        


        //-- PIS Personal ------------------------------------------------------------
        builder.Services.AddScoped<IEmpmovementDataAccess, EmpmovementDataAccess>();
        builder.Services.AddScoped<IMymovementDataAccess, MymovementDataAccess>();
        builder.Services.AddScoped<IOEmpmasDataAccess, OEmpmasDataAccess>();
        builder.Services.AddScoped<IOGenderDataAccess, OGenderDataAccess>();
        builder.Services.AddScoped<IOCivstatDataAccess, OCivstatDataAccess>();
        builder.Services.AddScoped<IOEducateDataAccess, OEducateDataAccess>();
        builder.Services.AddScoped<IOFamilyDataAccess, OFamilyDataAccess>();
        builder.Services.AddScoped<IOParentDataAccess, OParentDataAccess>();
        builder.Services.AddScoped<IOChildrenDataAccess, OChildrenDataAccess>();
        builder.Services.AddScoped<IOEmergencDataAccess, OEmergencDataAccess>();

        builder.Services.AddScoped<IOEmployDataAccess, OEmployDataAccess>();
        builder.Services.AddScoped<IOReferDataAccess, OReferDataAccess>();
        builder.Services.AddScoped<IOTrainDataAccess, OTrainDataAccess>();

        builder.Services.AddScoped<IOProcodeDataAccess, OProcodeDataAccess>();
        builder.Services.AddScoped<IOMlacodeDataAccess, OMlacodeDataAccess>();
        builder.Services.AddScoped<IOPositionDataAccess, OPositionDataAccess>();
        builder.Services.AddScoped<IODesignationDataAccess, ODesignationDataAccess>();
        builder.Services.AddScoped<IOLeaveTypeSyncDataAccess, OLeaveTypeSyncDataAccess>();
        builder.Services.AddScoped<IOInsuranceaccidentDataAccess, OInsuranceaccidentDataAccess>();
        builder.Services.AddScoped<ILvcreditDataAccess, LvcreditDataAccess>();

        //-- Pay Transaction ------------------------------------------------------------
        builder.Services.AddScoped<I_20_001_PayDataAccess, _20_001_PayDataAccess>();
        
        builder.Services.AddScoped<ITbltranDataAccess, TbltranDataAccess>();
        builder.Services.AddScoped<IEmprateshistDataAccess, EmprateshistDataAccess>();
        builder.Services.AddScoped<ILoanhdrDataAccess, LoanhdrDataAccess>();
        builder.Services.AddScoped<ILoansDataAccess, LoansDataAccess>();
        builder.Services.AddScoped<IUserpayinprocessDataAccess, UserpayinprocessDataAccess>();
        builder.Services.AddScoped<IPaymainhistoryDataAccess, PaymainhistoryDataAccess>();
        builder.Services.AddScoped<IFixedearnings_grpDataAccess, Fixedearnings_grpDataAccess>();
        builder.Services.AddScoped<IDedmandatoryDataAccess, DedmandatoryDataAccess>();
        builder.Services.AddScoped<ISettingsDataAccess, SettingsDataAccess>();
        builder.Services.AddScoped<IPayrollprdDataAccess, PayrollprdDataAccess>();

        
        //-- Pay ------------------------------------------------------------------------
        builder.Services.AddScoped<I_20_002_PayTblMaker, _20_002_PayTblMaker>();
        builder.Services.AddScoped<IEmpratesDataAccess, EmpratesDataAccess>();
        builder.Services.AddScoped<IEmprateshistDataAccess, EmprateshistDataAccess>();
        builder.Services.AddScoped<ICoaDataAccess, CoaDataAccess>();
        builder.Services.AddScoped<IPaymaindtlDataAccess, PaymaindtlDataAccess>();
        builder.Services.AddScoped<IPaymainhdrDataAccess, PaymainhdrDataAccess>();
        builder.Services.AddScoped<IPayrollgrpDataAccess, PayrollgrpDataAccess>();
        builder.Services.AddScoped<IPayrollgrpratesDataAccess, PayrollgrpratesDataAccess>();
        builder.Services.AddScoped<IPayrateDataAccess, PayrateDataAccess>();
        builder.Services.AddScoped<IEmpratesdtlDataAccess, EmpratesdtlDataAccess>();
        builder.Services.AddScoped<IFixedearningsDataAccess, FixedearningsDataAccess>();
        builder.Services.AddScoped<IFixedearnings_grp_empDataAccess, Fixedearnings_grp_empDataAccess>();
        //builder.Services.AddScoped<IPaymainvisacctDataAccess1, PaymainvisacctDataAccess>();
        builder.Services.AddScoped<IPaytranDataAccess, PaytranDataAccess>();
        builder.Services.AddScoped<IDa605DataAccess, Da605DataAccess>();
        builder.Services.AddScoped<IDutyrenderedDataAccess, DutyrenderedDataAccess>();
        builder.Services.AddScoped<IMatrixpagibigDataAccess, MatrixpagibigDataAccess>();
        builder.Services.AddScoped<IMatrixphicDataAccess, MatrixphicDataAccess>();
        builder.Services.AddScoped<IMatrixsssDataAccess, MatrixsssDataAccess>();
        builder.Services.AddScoped<IMatrixwtaxDataAccess, MatrixwtaxDataAccess>();
        builder.Services.AddScoped<IAttendanceDataAccess, AttendanceDataAccess>();
        
        //-- Old Pis -----------------------------------------------------------------------
        builder.Services.AddScoped<IOCoinfoDataAccess, OCoinfoDataAccess>();
        builder.Services.AddScoped<IRCoInfoDataAccess, RCoInfoDataAccess>();
        builder.Services.AddScoped<IOClientDataAccess, OClientDataAccess>();
        builder.Services.AddScoped<IClientstatusDataAccess, ClientstatusDataAccess>();
        builder.Services.AddScoped<IOEmpstatDataAccess, OEmpstatDataAccess>();
        builder.Services.AddScoped<IOEmpstatMgtDataAccess, OEmpstatMgtDataAccess>();
        builder.Services.AddScoped<IODeprecDataAccess, ODeprecDataAccess>();
        builder.Services.AddScoped<IOPisReportDataAccess, OPisReportDataAccess>();
        builder.Services.AddScoped<IOPisDomainaccessDataAccess, OPisDomainaccessDataAccess>();
        builder.Services.AddScoped<IOPisDomainusrDataAccess, OPisDomainusrDataAccess>();
        builder.Services.AddScoped<IOPisUsrDataAccess, OPisUsrDataAccess>();
        builder.Services.AddScoped<IOInsuranceDataAccess, OInsuranceDataAccess>();
        builder.Services.AddScoped<IOAreaDataAccess, OAreaDataAccess>();
        builder.Services.AddScoped<IInvcategoryDataAccess, InvcategoryDataAccess>();
        builder.Services.AddScoped<IInvtypeDataAccess, InvtypeDataAccess>();
        builder.Services.AddScoped<IInvusageDataAccess, InvusageDataAccess>();
        builder.Services.AddScoped<IInvmakeDataAccess, InvmakeDataAccess>();
        builder.Services.AddScoped<IInvmodelDataAccess, InvmodelDataAccess>();
        builder.Services.AddScoped<IInvtagsDataAccess, InvtagsDataAccess>();
        builder.Services.AddScoped<IInvuomDataAccess, InvuomDataAccess>();
        builder.Services.AddScoped<IInvsupplierDataAccess, InvsupplierDataAccess>();
        builder.Services.AddScoped<IInvitemsDataAccess, InvitemsDataAccess>();
        builder.Services.AddScoped<IInvitemstagsDataAccess, InvitemstagsDataAccess>();
        builder.Services.AddScoped<IInvreceivinghdrDataAccess, InvreceivinghdrDataAccess>();
        builder.Services.AddScoped<IInvissuancehdrDataAccess, InvissuancehdrDataAccess>();
        builder.Services.AddScoped<IInvissuancedtlDataAccess, InvissuancedtlDataAccess>();
        builder.Services.AddScoped<IInvreturnDataAccess, InvreturnDataAccess>();
        builder.Services.AddScoped<IInvlookupDataAccess, InvlookupDataAccess>();
        builder.Services.AddScoped<IInvrequesthdrDataAccess, InvrequesthdrDataAccess>();
        builder.Services.AddScoped<IInvadjustmentDataAccess, InvadjustmentDataAccess>();
        builder.Services.AddScoped<IInvmovementDataAccess, InvmovementDataAccess>();
        builder.Services.AddScoped<IAsghistDataAccess, AsghistDataAccess>();
        builder.Services.AddScoped<IInvrequestdtlDataAccess, InvrequestdtlDataAccess>();
        builder.Services.AddScoped<IInvapproverDataAccess, InvapproverDataAccess>();
        builder.Services.AddScoped<IInvreceivingdtlDataAccess, InvreceivingdtlDataAccess>();
        builder.Services.AddScoped<IInvaccountabilityhdrDataAccess, InvaccountabilityhdrDataAccess>();
        builder.Services.AddScoped<IInvaccountabilitydtlDataAccess, InvaccountabilitydtlDataAccess>();
        builder.Services.AddScoped<IOLevtblDataAccess, OLevtblDataAccess>();
        builder.Services.AddScoped<IODevdataDataAccess, ODevdataDataAccess>();
        builder.Services.AddScoped<IOPenaltyDataAccess, OPenaltyDataAccess>();
        builder.Services.AddScoped<IORegionsDataAccess, ORegionsDataAccess>();
        builder.Services.AddScoped<IOOfstaffDataAccess, OOfstaffDataAccess>();
        builder.Services.AddScoped<IOOfstaff2DataAccess, OOfstaff2DataAccess>();
        builder.Services.AddScoped<IOEmpmas_visible_statusDataAccess, OEmpmas_visible_statusDataAccess>();
        builder.Services.AddScoped<IOSeclicDataAccess, OSeclicDataAccess>();
        builder.Services.AddScoped<IOLicverstatusDataAccess, OLicverstatusDataAccess>();
        builder.Services.AddScoped<IOSecliclogsDataAccess, OSecliclogsDataAccess>();


        //-- Old Pay -----------------------------------------------------------------------
        builder.Services.AddScoped<IOtbltranDataAccess, OtbltranDataAccess>();
        builder.Services.AddScoped<IOTbltrandtlDataAccess, OTbltrandtlDataAccess>();
        builder.Services.AddScoped<IOPaymainhdrDataAccess, OPaymainhdrDataAccess>();
        builder.Services.AddScoped<IOLoansDataAccess, OLoansDataAccess>();
        builder.Services.AddScoped<IOChartofacctDataAccess, OChartofacctDataAccess>();
        builder.Services.AddScoped<IOChartAccountDataAccess, OChartAccountDataAccess>();
        builder.Services.AddScoped<IOEmpportalDataAccess, OEmpportalDataAccess>();
        builder.Services.AddScoped<IOPayrollgrpDataAccess, OPayrollgrpDataAccess>();
        builder.Services.AddScoped<IOHolidayDataAccess, OHolidayDataAccess>();
        builder.Services.AddScoped<IOManhourPushDataAccess, OManhourPushDataAccess>();
        builder.Services.AddScoped<IOSalgradeDataAccess, OSalgradeDataAccess>();
        builder.Services.AddScoped<IOAcctMappingDataAccess, OAcctMappingDataAccess>();
        builder.Services.AddScoped<IORateSetupDataAccess, ORateSetupDataAccess>();
        builder.Services.AddScoped<IOVisibleAccountDataAccess, OVisibleAccountDataAccess>();
        builder.Services.AddScoped<IOEmpStatusDataAccess, OEmpStatusDataAccess>();
        builder.Services.AddScoped<IOPayrollDataAccess, OPayrollDataAccess>();
        builder.Services.AddScoped<IODomainaccessDataAccess, ODomainaccessDataAccess>();
        builder.Services.AddScoped<IODomainusrDataAccess, ODomainusrDataAccess>();
        builder.Services.AddScoped<IOUsrDataAccess, OUsrDataAccess>();
        


        //-- Pay Report --------------------------------------------------------------------
        builder.Services.AddScoped<IReportDataAccess, ReportDataAccess>();
        builder.Services.AddScoped<IMainmenuDataAccess, MainmenuDataAccess>();
        builder.Services.AddScoped<IGPayrollReportDataAccess, GPayrollReportDataAccess>();


        //--- Accounting -------------------------------------------------------------------
        builder.Services.AddScoped<I_AcctgTableMaker, _AcctgTableMaker>();
        // builder.Services.AddScoped<IMainmenuDataAccess, IMainmenuDataAccess>();


       
    }
}

using HRApiLibrary.DataAccess._10_Pis.Interface;
using HRApiLibrary.DataAccess._10_Pis.OPis;
using HRApiLibrary.Models._00_Main;
using HRApiLibrary.Models._00_MainPis;
using HRApiLibrary.Models._10_Pis;
using HRApiLibrary.Models._10_Pis.OPis;
using HRApiLibrary.Models._20_Pay;
using OfficeOpenXml.FormulaParsing.Utilities;
using Radzen;
using Radzen.Blazor;
using System;
using System.Reflection;
using Telerik.SvgIcons;

namespace HRMvc.Applications.PisModules.Vars;




public class V2052
{

    public string?  Action              { get; set; } = string.Empty;
    public bool     IsLoading           { get; set; } = false;
    public bool     IsViewOnly          { get; set; } = false;        // -- 12/103 : the employee's own record, nothing editable --
    public bool     IsSelf              { get; set; } = false;        // -- 12/103 : opened for one employee, no employee list --
    public int      EmpListTab          { get; set; } = 1;            // -- employee list : 1-4 letter ranges, 5 search (kept when the search window closes) --
    public string?  ModalCaption        { get; set; } = string.Empty;
    public bool?    IsNewEntry          { get; set; } = false;



    public bool                          ShowDataEntry                          { get; set; } = false;
    public bool                          ShowStatusModal                        { get; set; } = false;
    public bool                          ShowLicenseVerficationLogsModal        { get; set; } = false;

   
    public int?                          TabNo                      { get; set; } = 1;
    public int?                          SelectedId                 { get; set; } = 0;
    public string?                       SelectedEmpnumber          { get; set; } = string.Empty;
    public string?                       LastEmpNumber              { get; set; } = string.Empty;



    public bool?                         IsEmpNoValid               { get; set; } = true;
    public bool?                         IsEmailValid               { get; set; } = true;

    public bool?                         IsEmailLinked              { get; set; } = false;
    public bool?                         IsEmailRegistered          { get; set; } = false;

    public string?                       EmailRegisteredToUser      { get; set; } = string.Empty;
    public List<string>?                 EmailLinkedToUsers         { get; set; } = new();


    public string?                       EmpNoErrMsg                { get; set; } = string.Empty;
    public string?                       LastNameErrMsg             { get; set; } = string.Empty;
    public string?                       FirstNameErrMsg            { get; set; } = string.Empty;



    public string?                       SearchValue                { get; set; } = string.Empty;





    
    public OEmpmasModel?                   Empmas               { get; set; } = new();  
    public EmpmasAddressModel              Empmasaddress        { get; set; } = new();
    public string?                         EmpmasaddressFor     { get; set; }      // -- EmpNumber the PIS address above was loaded for --
    public DeprecModel?                    Deprec               { get; set; } = new();
    public OEducateModel?                  Education            { get; set; } = new();
    public OSeclicModel?                   SecLicense           { get; set; } = new();
    public OSeclicModel?                   PrevSecLicense       { get; set; } = new();
    public List<OLicverstatusModel?>?      LicverStatuses       { get; set; } = new();
    public OSecliclogsModel?               SecLicenseLog        { get; set; } = new ();


    public List<OEmployModel?>?             Employments         { get; set; } = new();
    public List<OEducateModel?>?            Educations          { get; set; } = new();
    public List<EmpmasEducateRefModel?>?    EducationRefs       { get; set; } = new();
    public List<OFamilyModel?>?             Familys             { get; set; } = new();
    public List<OParentModel?>?             Parents             { get; set; } = new();
    public List<OChildrenModel?>?           Children            { get; set; } = new();
    public List<OEmergencModel?>?           EmergencyContacts   { get; set; } = new();
    public List<EmpmasRelativesRefModel?>?  RelativesRef        { get; set; } = new();
    public List<OTrainModel?>?              Trainings           { get; set; } = new();
    public List<OReferModel?>?              CharRefs            { get; set; } = new();
    public OInsuranceaccidentModel?         InsuranceAccident   { get; set; } = new();

    public List<OCivstatModel?>?            OCivStats           { get; set; } = new();
    public List<OGenderModel?>?             OGenders            { get; set; } = new();
    public List<CountryModel?>?             Countrys            { get; set; } = new();
    public List<OMlacodeModel?>?            MlaList             { get; set; } = new();
    public List<OProcodeModel?>?            ProList             { get; set; } = new();
    public List<OSecliclogsModel?>?         SecLicenseLogs      { get; set; } = new();

    public OEmpmasModel?                    EmpmasToEdit        { get; set; } = new();

    public List<PisEmpmasModel?>?           Empmass             { get; set; } = new();
    public List<OEmpstatModel?>?            OEmpstats           { get; set; } = new();


    public List<OEmpstatModel?>?            PreviousSelectedStatus          { get; set; } = new();
    public IEnumerable<OEmpstatModel?>      SelectedStatus                  { get; set; } = new List<OEmpstatModel>();


    public List<OEmpmas_visible_statusModel?>   OEmpstatVisibleStatus       { get; set; } = new();

    public List<OEmpmasModel?>?                 EmpmasInitialList           { get; set; } = new();
    public List<OEmpmasModel?>?                 EmpmasList                  { get; set; } = new();


    public List<RdivisionModel?>?           Rdivisions          { get; set; } = new();
    public List<RdepartmentModel?>?         Rdepartments        { get; set; } = new();
    public List<RsectionModel?>?            Rsections           { get; set; } = new();
    public List<LeavegrpModel?>?            Leavegrps           { get; set; } = new();
    public List<PayrollgrpModel?>?          Payrollgprs         { get; set; } = new();
    public List<OPositionModel?>?           OPositions          { get; set; } = new();
    public List<EmploymenttypeModel?>?      Employmenttypes     { get; set; } = new();
    public bool                             DeploymentListsLoaded { get; set; } = false;

    public List<EmpmovementModel?>?         EmpmovementList     { get; set; } = new();

    public IEnumerable<dynamic> RepDtls { get; set; } = new List<dynamic>();





public RadzenDataGrid<OEmployModel>?             EmploymentGrid         = new();
public RadzenDataGrid<EmpmasEducateModel>?       EducationGrid          = new();
public RadzenDataGrid<OFamilyModel>?             FamilyGrid             = new();
public RadzenDataGrid<OParentModel>?             ParentGrid             = new();
public RadzenDataGrid<OChildrenModel>?           ChildrenGrid           = new();
public RadzenDataGrid<OEmergencModel>?           EmergencyContactGrid   = new();
public RadzenDataGrid<EmpmasRelativesModel>?     RelativesGrid          = new();
public RadzenDataGrid<OTrainModel>?              TrainingGrid           = new();
public RadzenDataGrid<OReferModel>?              ReferenceGrid          = new();
public RadzenDataGrid<EmpmasInsuranceModel>?     InsuranceGrid          = new();


    public OEmpmasModel EmpmasToEditMapper(OEmpmasModel source, OEmpmasModel destination)
    {
        var d = destination;
        var e = source; 
        if (source != null)
        {
            d = new()
                {
                    UserId          = e.UserId,
                    EmpmasId        = e.EmpmasId,
                    EmpNumber       = e.EmpNumber,
                    EmpLastNm       = e.EmpLastNm,
                    EmpFirstNm      = e.EmpFirstNm,
                    EmpMidNm        = e.EmpMidNm,
                    Suffix          = e.Suffix,
                    EmpAlias        = e.EmpAlias,
                    Fullname        = e.Fullname,
                    Email           = e.Email,
                };
        }

        return d; 

    }

    public EmpmasModel OldEmpmasToNewEmpmasMapper(OEmpmasModel source, EmpmasModel destination)
    {
        var d = destination;
        var e = source;
        if (source != null)
        {
            d = new()
            {
                SystemId    = e.UserId,
                EmpNumber   = e.EmpNumber,
                EmpLastNm   = e.EmpLastNm,
                EmpFirstNm  = e.EmpFirstNm,
                EmpMidNm    = e.EmpMidNm,
                Suffix      = e.Suffix,
                EmpAlias    = e.EmpAlias,
            };
        }

        return d;

    }


    public EmpmasModel NewEmpmasToOldEmpmasMapper(OEmpmasModel source, EmpmasModel destination)
    {
        var d = destination;
        var e = source;
        if (source != null)
        {
            d = new()
            {
                EmpNumber   = e.EmpNumber,
                EmpLastNm   = e.EmpLastNm,
                EmpFirstNm  = e.EmpFirstNm,
                EmpMidNm    = e.EmpMidNm,
                Suffix      = e.Suffix,
                EmpAlias    = e.EmpAlias,
            };
        }

        return d;

    }

    public DeprecModel      DeprecToEditMapper(DeprecModel source, DeprecModel dest)
    {
        var deprec = dest; 
        if(source != null )
        {
            deprec = new()
            {
                EmpmasId                = source.EmpmasId, 
                Divid                   = source.Divid, 
                Depid                   = source.Depid, 
                Secid                   = source.Secid, 
                Leavegrpid              = source.Leavegrpid, 
                Payrollgrpid            = source.Payrollgrpid, 
                Positionid              = source.Positionid, 
                Employmenttypeid        = source.Employmenttypeid, 
                Empstatusid             = source.Empstatusid, 
                Dhired                  = source.Dhired, 
                Dregularization         = source.Dregularization, 
                Dtraineestart           = source.Dtraineestart, 
                Dtraineeend             = source.Dtraineeend, 
                Dcontractualstart       = source.Dcontractualstart, 
                Dcontractualend         = source.Dcontractualend, 
                Dprobationarystart      = source.Dprobationarystart, 
                Dprobationaryend        = source.Dprobationaryend, 
                Dregularizationstart    = source.Dregularizationstart, 
                Dregularizationend      = source.Dregularizationend, 
                Dpermanentstart         = source.Dpermanentstart, 
                Dresigned               = source.Dresigned, 
                Dterminated             = source.Dterminated, 
                Dseparated              = source.Dseparated, 
                Remarks                 = source.Remarks, 

                Divname                 = source.Divname, 
                Depname                 = source.Depname, 
                Secname                 = source.Secname, 
                Leavegrpname            = source.Leavegrpname, 
                Payrollgrpname          = source.Payrollgrpname, 
                Positionname            = source.Positionname, 
                Employmenttypename      = source.Employmenttypename, 
                Empstatusname           = source.Empstatusname 

            }; 
        }
        return dest; 
    }

    public Object ObjectMapper(Object src, Object des)
    {
        
        Type typeScr                    = src.GetType();
        PropertyInfo[] propertiesScr    = typeScr.GetProperties();
        
        Type typeDes                    = des.GetType();
        PropertyInfo[] propertiesDes    = typeDes.GetProperties();


        for (int i = 0; i < propertiesScr.Count(); i++)
        {                
            for (int j = 0; j < propertiesDes.Count(); j++)
            {
                if(propertiesScr[i].Name.Equals(propertiesDes[j].Name) ) 
                {
                    var valScr = propertiesScr[i].GetValue(src,null);
                    propertiesDes[j].SetValue(des, valScr, null);
                }
            }
        }


        return des;
    }

    public void PrintProperties(Object obj)
    {
        Type type = obj.GetType();
        PropertyInfo[] properties = type.GetProperties();
        
        foreach (PropertyInfo property in properties)
        {
            var value = property.GetValue(obj, null);
        }
    }

}




Option Strict Off
Imports Microsoft.VisualBasic
Imports System
Imports System.Diagnostics
Imports System.Collections
Imports System.Collections.Generic
Imports System.Data
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Net.Mime
Imports System.Text.RegularExpressions
Imports IONBaseV262
Imports System.Globalization
Imports System.Web
imports System.XML
Imports System.Linq
Imports System.Xml.Linq
Imports System.Threading



Public Class SO_API_DELETE_IDM_REPORT

    Inherits FcProcFuncSetEvent

    '======================================================================================================================
    ' Properties
    '======================================================================================================================
    Private co As FcProcFuncSetEvent
    
    Private _AcctEntity As String = String.Empty
	Protected Property AccountingEntity As String
		' retrieve accounting entity from @DFLT profile attribute 'ION.ACCTINGENTITY'.
		Get
			If String.IsNullOrEmpty(_AcctEntity) Then
				Dim profileAcctEntity() As String = co.GetProfileValue("ION.ACCTINGENTITY")
				If Not profileAcctEntity Is Nothing AndAlso profileAcctEntity(0).ToString().Trim().Length > 0 Then
					' use the accounting entity  value from the profile attribute
					_AcctEntity = profileAcctEntity(0).ToString().Trim()
				End If
			End If
			Return _AcctEntity
		End Get
		Set(value As String)
			_AcctEntity = value
		End Set
	End Property
	
	Private _Company As String = String.Empty
	Protected Property Company As String
		Get
			If String.IsNullOrEmpty(_Company) Then
				If Not AccountingEntity Is Nothing AndAlso AccountingEntity.Length > 0 Then
					_Company = AccountingEntity.Substring(0,3)
				End If
			End If
			Return _Company
		End Get
		Set(value As String)
			_Company = value
		End Set
	End Property
	
	Private _Division As String = String.Empty
	Protected Property Division As String
		Get
			If String.IsNullOrEmpty(_Division) Then
				If Not AccountingEntity Is Nothing AndAlso AccountingEntity.Length > 0 Then
					_Division = AccountingEntity.Substring(4,3)
				End If
			End If
			Return _Division
		End Get
		Set(value As String)
			_Division = value
		End Set
	End Property
    
    '======================================================================================================================
    ' Constructors
    '======================================================================================================================
    
    Public Sub New(ByRef context As FcProcFuncSetEvent)
    	co = context
    End Sub
    
    '======================================================================================================================
    ' Methods
    '======================================================================================================================
 
    Function GetAuthToken() as String
        
        co.PublishDebuggingInfo("SO_API_DELETE_IDM_REPORT.GetAuthToken begin")
        
        Dim SO_gf as SO_GENERALFUNCTIONS = NEW SO_GENERALFUNCTIONS(co)
        
        Dim token as String = ""

        'Read values from profile
        Dim p_authTokenEnpoint()   As String   =   co.GetProfileValue("IDM.TOKENSERVER")
        Dim p_client_id()          As String   =   co.GetProfileValue("IDM.CLIENT_ID")
        Dim p_client_secret()      As String   =   co.GetProfileValue("IDM.CLIENT_SECRET")
        Dim p_grant_type()         As String   =   co.GetProfileValue("IDM.GRANT_TYPE")
        Dim p_username()           As String   =   co.GetProfileValue("IDM.USERNAME")
        Dim p_password()           As String   =   co.GetProfileValue("IDM.PASSWORD")
        

        
        'Api URL
        Dim authTokenEnpoint       As String   =   p_authTokenEnpoint(0)
        
    	'Authorization parameters
        Dim client_id as String     =   p_client_id(0)
        Dim client_secret as String =   p_client_secret(0)
        Dim grant_type as String    =   p_grant_type(0)
        Dim username as String      =   p_username(0)
        Dim password as String      =   p_password(0)
        
        
        Dim formContent as FormUrlEncodedContent
        Dim response as HttpResponseMessage
        Dim responseContent as HttpContent
        Dim responseString as String
        
        Using client As HttpClient = New HttpClient()
                        
            client.DefaultRequestHeaders.Add("Accept", "application/json;charset=utf-8")

            co.PublishDebuggingInfo("Get access token")
            'co.MessageList("Get access token")
            
            'Create "application/x-www-form-urlencoded" request content
            Dim params = New Dictionary(Of String, String)
            params.Add("client_id", client_id)
            params.Add("client_secret", client_secret)
            params.Add("grant_type", grant_type)
            params.Add("username", username)
            params.Add("password", password)
            formContent = new FormUrlEncodedContent(params)
            
            'Call API
            response = client.PostAsync(authTokenEnpoint, formContent).GetAwaiter().GetResult()
            responseContent = response.Content
            responseString = responseContent.ReadAsStringAsync().Result
            
            if response.IsSuccessStatusCode then
                
                co.PublishDebuggingInfo("Authenticated")
                'co.MessageList("Authenticated")
                token = SO_gf.getValueJSON("access_token", responseString)
                
            else
                
                co.PublishDebuggingInfo("Get access token failed: " + responseString)
            end if
            
            if co.IsBlank(token) = 1 then
                Throw new exception("Unable to get access token for IDM API")
            end if
         
        End Using
        
        co.PublishDebuggingInfo("Get Token End")
        
        return token
        
    End Function



Function Delete_IDM_Report(ByVal reportName as String ) As Integer
    
    co.PublishDebuggingInfo("Deleting Function begin")
    'co.MessageList("Deleting Function begin")
    
    Dim retval As Integer = 0
    Dim token As String = GetAuthToken()
    
    Dim SO_gf as SO_GENERALFUNCTIONS = NEW SO_GENERALFUNCTIONS(co)
    
    Dim p_searchUrl() As String = co.GetProfileValue("SO.IDM.API.URL.GETITEMPID")
    Dim p_deleteUrl() As String = co.GetProfileValue("SO.IDM.API.URL.DELETEREPORT")

    Dim searchUrl As String = p_searchUrl(0)
    Dim deleteUrl As String = p_deleteUrl(0)
    
    'co.MessageList("ReportName:",reportName )
    
    Dim xQuery As String = "/OPTIVA_REPORT_OUTPUT[@RESOURCENAME = """ & reportName & """] SORTBY(@LASTCHANGEDTS DESCENDING)"
    
    'Search endpoint read from the profile, e.g. https://<ion-api-host>/<tenant>/IDM/api/items/search/item
    Dim finalSearchUrl As String = searchUrl & "?%24query=" & Uri.EscapeDataString(xQuery)

    'co.MessageList("Calling IDM search API by query: " & finalSearchUrl)
    
    'Thread.Sleep(10000)
    
    Using client As New HttpClient()

        client.DefaultRequestHeaders.Authorization = New AuthenticationHeaderValue("Bearer", token)
        client.DefaultRequestHeaders.Add("Accept", "application/xml")
        
        '=============================
        ' 1. SEARCH
        '=============================
        Dim response As HttpResponseMessage = client.GetAsync(finalSearchUrl).GetAwaiter().GetResult()
        Dim responseString As String = response.Content.ReadAsStringAsync().Result

        If Not response.IsSuccessStatusCode Then
            Throw New Exception("IDM search failed: " & responseString)
        End If

        '=============================
        ' 2. EXTRACT PID
        '=============================
        'co.MessageList("response:",responseString)
        
        Dim pid As String = GetPidFromXml(responseString)

        If String.IsNullOrEmpty(pid) Then
            Throw New Exception("No PID found for requested report")
        End If

        co.PublishDebuggingInfo("PID found: " & pid)
        'co.MessageList("PID found: " & pid)

        '=============================
        ' 3. DELETE
        '=============================
        Dim finalDeleteUrl As String = deleteUrl & "/" & pid
        co.PublishDebuggingInfo("Calling IDM delete API: " & finalDeleteUrl)
        'co.MessageList("Calling IDM delete API: " & finalDeleteUrl)
        
        'Thread.Sleep(10000)
        
        Dim deleteResponse As HttpResponseMessage = client.DeleteAsync(finalDeleteUrl).GetAwaiter().GetResult()
        Dim deleteResponseString As String = deleteResponse.Content.ReadAsStringAsync().Result

        If deleteResponse.IsSuccessStatusCode Then
            co.PublishDebuggingInfo("Report deleted successfully")
            'co.MessageList("Report deleted successfully")
            retval = 1
        Else
            Throw New Exception("IDM delete failed: " & deleteResponseString)
        End If

    End Using

    co.PublishDebuggingInfo("Delete_IDM_Report end")
    'co.MessageList("Delete_IDM_Report end")
    
    Return retval

End Function


Function GetPidFromXml(ByVal xml As String) As String

    Dim pid As String = ""

    Try
        Dim doc As New System.Xml.XmlDocument()
        doc.LoadXml(xml)

        ' Handle default namespace
        Dim nsmgr As New System.Xml.XmlNamespaceManager(doc.NameTable)
        nsmgr.AddNamespace("daf", "http://infor.com/daf")

        Dim node As System.Xml.XmlNode = doc.SelectSingleNode("//daf:pid", nsmgr)

        If Not node Is Nothing Then
            pid = node.InnerText.Trim()
        End If

    Catch ex As Exception
        Throw New Exception("Unable to parse PID from IDM response: " & ex.Message)
    End Try

    Return pid

End Function


End Class
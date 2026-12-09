<?xml version="1.0" encoding="UTF-8"?>
<?PowerDesigner AppLocale="UTF16" ID="{E19291B8-6D11-4443-9EFB-1B2DB66FB9F5}" Label="" LastModificationDate="1796204385" Name="TransGest_CasUtilisation" Objects="64" Symbols="66" Target="Analyse" TargetLink="Reference" Type="{18112060-1A4B-11D1-83D9-444553540000}" signature="CLD_OBJECT_MODEL" version="15.1.0.2850"?>
<!-- Veuillez ne pas modifier ce fichier -->

<Model xmlns:a="attribute" xmlns:c="collection" xmlns:o="object">

<o:RootObject Id="o1">
<c:Children>
<o:Model Id="o2">
<a:ObjectID>E19291B8-6D11-4443-9EFB-1B2DB66FB9F5</a:ObjectID>
<a:Name>TransGest_CasUtilisation</a:Name>
<a:Code>TransGest_CasUtilisation</a:Code>
<a:CreationDate>1795986758</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796030375</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:PackageOptionsText>[FolderOptions]

[FolderOptions\Class Diagram Objects]
GenerationCheckModel=Yes
GenerationPath=
GenerationOptions=
GenerationTasks=
GenerationTargets=
GenerationSelections=</a:PackageOptionsText>
<a:ModelOptionsText>[ModelOptions]

[ModelOptions\Cld]
CaseSensitive=No
DisplayName=Yes
EnableTrans=No
EnableRequirements=No
ShowClss=No
DeftAttr=int
DeftMthd=
DeftParm=int
DeftCont=
DomnDttp=Yes
DomnChck=No
DomnRule=No
SupportDelay=No
PreviewEditable=Yes
AutoRealize=No
DttpFullName=Yes
DeftClssAttrVisi=private
VBNetPreprocessingSymbols=
CSharpPreprocessingSymbols=

[ModelOptions\Cld\NamingOptionsTemplates]

[ModelOptions\Cld\ClssNamingOptions]

[ModelOptions\Cld\ClssNamingOptions\CLDPCKG]

[ModelOptions\Cld\ClssNamingOptions\CLDPCKG\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDPCKG\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDDOMN]

[ModelOptions\Cld\ClssNamingOptions\CLDDOMN\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDDOMN\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDCLASS]

[ModelOptions\Cld\ClssNamingOptions\CLDCLASS\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDCLASS\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDINTF]

[ModelOptions\Cld\ClssNamingOptions\CLDINTF\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDINTF\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\UCDACTR]

[ModelOptions\Cld\ClssNamingOptions\UCDACTR\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\UCDACTR\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\UCDUCAS]

[ModelOptions\Cld\ClssNamingOptions\UCDUCAS\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\UCDUCAS\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\SQDOBJT]

[ModelOptions\Cld\ClssNamingOptions\SQDOBJT\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\SQDOBJT\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\SQDMSSG]

[ModelOptions\Cld\ClssNamingOptions\SQDMSSG\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\SQDMSSG\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CPDCOMP]

[ModelOptions\Cld\ClssNamingOptions\CPDCOMP\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CPDCOMP\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDATTR]

[ModelOptions\Cld\ClssNamingOptions\CLDATTR\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDATTR\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDMETHOD]

[ModelOptions\Cld\ClssNamingOptions\CLDMETHOD\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDMETHOD\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDPARM]

[ModelOptions\Cld\ClssNamingOptions\CLDPARM\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDPARM\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\OOMPORT]

[ModelOptions\Cld\ClssNamingOptions\OOMPORT\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\OOMPORT\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\OOMPART]

[ModelOptions\Cld\ClssNamingOptions\OOMPART\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\OOMPART\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDASSC]

[ModelOptions\Cld\ClssNamingOptions\CLDASSC\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\CLDASSC\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\UCDASSC]

[ModelOptions\Cld\ClssNamingOptions\UCDASSC\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\UCDASSC\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\GNRLLINK]

[ModelOptions\Cld\ClssNamingOptions\GNRLLINK\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\GNRLLINK\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\RQLINK]

[ModelOptions\Cld\ClssNamingOptions\RQLINK\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\RQLINK\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\RLZSLINK]

[ModelOptions\Cld\ClssNamingOptions\RLZSLINK\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\RLZSLINK\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DEPDLINK]

[ModelOptions\Cld\ClssNamingOptions\DEPDLINK\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DEPDLINK\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\OOMACTV]

[ModelOptions\Cld\ClssNamingOptions\OOMACTV\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\OOMACTV\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\ACDOBST]

[ModelOptions\Cld\ClssNamingOptions\ACDOBST\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\ACDOBST\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\STAT]

[ModelOptions\Cld\ClssNamingOptions\STAT\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\STAT\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DPDNODE]

[ModelOptions\Cld\ClssNamingOptions\DPDNODE\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DPDNODE\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DPDCMPI]

[ModelOptions\Cld\ClssNamingOptions\DPDCMPI\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DPDCMPI\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DPDASSC]

[ModelOptions\Cld\ClssNamingOptions\DPDASSC\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DPDASSC\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\OOMVAR]

[ModelOptions\Cld\ClssNamingOptions\OOMVAR\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\OOMVAR\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\FILO]

[ModelOptions\Cld\ClssNamingOptions\FILO\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=&quot;\/:*?&lt;&gt;|&quot;
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\FILO\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_. &quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\FRMEOBJ]

[ModelOptions\Cld\ClssNamingOptions\FRMEOBJ\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\FRMEOBJ\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\FRMELNK]

[ModelOptions\Cld\ClssNamingOptions\FRMELNK\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\FRMELNK\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DefaultClass]

[ModelOptions\Cld\ClssNamingOptions\DefaultClass\Name]
Template=
MaxLen=254
Case=M
ValidChar=
InvldChar=
AllValid=Yes
NoAccent=No
DefaultChar=_
Script=.convert_name(%Name%,&quot;_&quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Cld\ClssNamingOptions\DefaultClass\Code]
Template=
MaxLen=254
Case=M
ValidChar=&#39;a&#39;-&#39;z&#39;,&#39;A&#39;-&#39;Z&#39;,&#39;0&#39;-&#39;9&#39;,&quot;_&quot;
InvldChar=&quot; +-*/!=&lt;&gt;&#39;&quot;&quot;().&quot;
AllValid=Yes
NoAccent=Yes
DefaultChar=_
Script=.convert_code(%Code%,&quot; &quot;)
ConvTable=
ConvTablePath=%_HOME%\Fichiers de ressources\Tables de conversion

[ModelOptions\Generate]

[ModelOptions\Generate\Cdm]
CheckModel=Yes
SaveLinks=Yes
NameToCode=No
Notation=2

[ModelOptions\Generate\Pdm]
CheckModel=Yes
SaveLinks=Yes
ORMapping=No
NameToCode=No
BuildTrgr=No
TablePrefix=
RefrUpdRule=RESTRICT
RefrDelRule=RESTRICT
IndxPKName=%TABLE%_PK
IndxAKName=%TABLE%_AK
IndxFKName=%REFR%_FK
IndxThreshold=
ColnFKName=%.3:PARENT%_%COLUMN%
ColnFKNameUse=No

[ModelOptions\Generate\Xsm]
CheckModel=Yes
SaveLinks=Yes
ORMapping=No
NameToCode=No</a:ModelOptionsText>
<c:ObjectLanguage>
<o:Shortcut Id="o3">
<a:ObjectID>F8FEBFC8-FF6F-4955-B479-0E84B3E8D7FE</a:ObjectID>
<a:Name>Analyse</a:Name>
<a:Code>Analysis</a:Code>
<a:CreationDate>1795986757</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1795986757</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:TargetStereotype/>
<a:TargetID>87317290-AF03-469F-BC1E-99593F18A4AB</a:TargetID>
<a:TargetClassID>1811206C-1A4B-11D1-83D9-444553540000</a:TargetClassID>
</o:Shortcut>
</c:ObjectLanguage>
<c:DefaultDiagram>
<o:UseCaseDiagram Ref="o1168"/>
</c:DefaultDiagram>
<c:UseCaseDiagrams>
<o:UseCaseDiagram Id="o1168">
<a:ObjectID>89D31A91-499A-4286-B45B-2E60B81DC0D5</a:ObjectID>
<a:Name>Diagramme de cas d&#39;utilisation TransGest</a:Name>
<a:Code>Diagramme_de_cas_d_utilisation_TransGest</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DisplayPreferences>[DisplayPreferences]

[DisplayPreferences\UCD]

[DisplayPreferences\General]
Adjust to text=Yes
Snap Grid=No
Constrain Labels=Yes
Display Grid=No
Show Page Delimiter=Yes
Grid size=0
Graphic unit=2
Window color=255, 255, 255
Background image=
Background mode=8
Watermark image=
Watermark mode=8
Show watermark on screen=No
Gradient mode=0
Gradient end color=255, 255, 255
Show Swimlane=No
SwimlaneVert=Yes
TreeVert=No
CompDark=0

[DisplayPreferences\Object]
Mode=2
Trunc Length=40
Word Length=40
Word Text=!&quot;&quot;#$%&amp;&#39;()*+,-./:;&lt;=&gt;?@[\]^_`{|}~
Shortcut IntIcon=Yes
Shortcut IntLoct=Yes
Shortcut IntFullPath=No
Shortcut IntLastPackage=Yes
Shortcut ExtIcon=Yes
Shortcut ExtLoct=No
Shortcut ExtFullPath=No
Shortcut ExtLastPackage=Yes
Shortcut ExtIncludeModl=Yes
EObjShowStrn=Yes
ExtendedObject.Comment=No
ExtendedObject.IconPicture=No
ExtendedObject_SymbolLayout=&lt;Form&gt;[CRLF] &lt;StandardAttribute Name=&quot;Stéréotype&quot; Attribute=&quot;Stereotype&quot; Prefix=&quot;&amp;lt;&amp;lt;&quot; Suffix=&quot;&amp;gt;&amp;gt;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF] &lt;StandardAttribute Name=&quot;Nom de l&amp;#39;objet&quot; Attribute=&quot;DisplayName&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;Yes&quot; /&gt;[CRLF] &lt;Separator Name=&quot;Séparateur&quot; /&gt;[CRLF] &lt;StandardAttribute Name=&quot;Commentaire&quot; Attribute=&quot;Comment&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;LEFT&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF] &lt;StandardAttribute Name=&quot;Icône&quot; Attribute=&quot;IconPicture&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;Yes&quot; /&gt;[CRLF]&lt;/Form&gt;
ELnkShowStrn=Yes
ELnkShowName=Yes
ExtendedLink_SymbolLayout=&lt;Form&gt;[CRLF] &lt;Form Name=&quot;Centre&quot; &gt;[CRLF]  &lt;StandardAttribute Name=&quot;Stéréotype&quot; Attribute=&quot;Stereotype&quot; Prefix=&quot;&amp;lt;&amp;lt;&quot; Suffix=&quot;&amp;gt;&amp;gt;&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF]  &lt;StandardAttribute Name=&quot;Nom&quot; Attribute=&quot;DisplayName&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF] &lt;/Form&gt;[CRLF] &lt;Form Name=&quot;Source&quot; &gt;[CRLF] &lt;/Form&gt;[CRLF] &lt;Form Name=&quot;Destination&quot; &gt;[CRLF] &lt;/Form&gt;[CRLF]&lt;/Form&gt;
FileObject.Stereotype=No
FileObject.DisplayName=Yes
FileObject.LocationOrName=No
FileObject.IconPicture=No
FileObject.IconMode=Yes
FileObject_SymbolLayout=&lt;Form&gt;[CRLF] &lt;StandardAttribute Name=&quot;Stéréotype&quot; Attribute=&quot;Stereotype&quot; Prefix=&quot;&amp;lt;&amp;lt;&quot; Suffix=&quot;&amp;gt;&amp;gt;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF] &lt;ExclusiveChoice Name=&quot;Choix exclusif&quot; Mandatory=&quot;Yes&quot; Display=&quot;HorizontalRadios&quot; &gt;[CRLF]  &lt;StandardAttribute Name=&quot;Nom&quot; Attribute=&quot;DisplayName&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF]  &lt;StandardAttribute Name=&quot;Emplacement&quot; Attribute=&quot;LocationOrName&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF] &lt;/ExclusiveChoice&gt;[CRLF] &lt;StandardAttribute Name=&quot;Icône&quot; Attribute=&quot;IconPicture&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;Yes&quot; /&gt;[CRLF]&lt;/Form&gt;
PckgShowStrn=Yes
Package.Comment=No
Package.IconPicture=No
Package_SymbolLayout=
Display Model Version=Yes
Actor.IconPicture=No
Actor_SymbolLayout=
UseCase.Stereotype=Yes
UseCase.Comment=No
UseCase.IconPicture=No
UseCase_SymbolLayout=&lt;Form&gt;[CRLF] &lt;StandardAttribute Name=&quot;Stéréotype&quot; Attribute=&quot;Stereotype&quot; Prefix=&quot;&amp;lt;&amp;lt;&quot; Suffix=&quot;&amp;gt;&amp;gt;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF] &lt;StandardAttribute Name=&quot;Nom&quot; Attribute=&quot;DisplayName&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;Yes&quot; /&gt;[CRLF] &lt;Separator Name=&quot;Séparateur&quot; /&gt;[CRLF] &lt;StandardAttribute Name=&quot;Commentaire&quot; Attribute=&quot;Comment&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;LEFT&quot; Caption=&quot;&quot; Mandatory=&quot;No&quot; /&gt;[CRLF] &lt;StandardAttribute Name=&quot;Icône&quot; Attribute=&quot;IconPicture&quot; Prefix=&quot;&quot; Suffix=&quot;&quot; Alignment=&quot;CNTR&quot; Caption=&quot;&quot; Mandatory=&quot;Yes&quot; /&gt;[CRLF]&lt;/Form&gt;
ActrShowStrn=Yes
AsscShowName=No
AsscShowDirt=No
AsscShowStrn=No
GnrlShowName=No
GnrlShowStrn=No
GnrlShowCntr=No
DepdShowName=No
DepdShowStrn=Yes
DepdShowCntr=No

[DisplayPreferences\Symbol]

[DisplayPreferences\Symbol\FRMEOBJ]
STRNFont=Arial,8,N
STRNFont color=0, 0, 0
DISPNAMEFont=Arial,8,N
DISPNAMEFont color=0, 0, 0
LABLFont=Arial,8,N
LABLFont color=0, 0, 0
AutoAdjustToText=Yes
Keep aspect=No
Keep center=No
Keep size=No
Width=6000
Height=2000
Brush color=255 255 255
Fill Color=Yes
Brush style=6
Brush bitmap mode=12
Brush gradient mode=64
Brush gradient color=192 192 192
Brush background image=
Custom shape=
Custom text mode=0
Pen=1 0 255 128 128
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\FRMELNK]
CENTERFont=Arial,8,N
CENTERFont color=0, 0, 0
Line style=1
AutoAdjustToText=Yes
Keep aspect=No
Keep center=No
Keep size=No
Brush color=255 255 255
Fill Color=Yes
Brush style=1
Brush bitmap mode=12
Brush gradient mode=0
Brush gradient color=118 118 118
Brush background image=
Custom shape=
Custom text mode=0
Pen=1 0 128 128 255
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\FILO]
OBJSTRNFont=Arial,8,N
OBJSTRNFont color=0, 0, 0
DISPNAMEFont=Arial,8,N
DISPNAMEFont color=0, 0, 0
LCNMFont=Arial,8,N
LCNMFont color=0, 0, 0
AutoAdjustToText=Yes
Keep aspect=No
Keep center=No
Keep size=No
Width=4800
Height=3600
Brush color=255 255 255
Fill Color=Yes
Brush style=1
Brush bitmap mode=12
Brush gradient mode=0
Brush gradient color=118 118 118
Brush background image=
Custom shape=
Custom text mode=0
Pen=1 0 0 0 255
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\CLDPCKG]
STRNFont=Arial,8,N
STRNFont color=0, 0, 0
DISPNAMEFont=Arial,8,N
DISPNAMEFont color=0, 0, 0
LABLFont=Arial,8,N
LABLFont color=0, 0, 0
AutoAdjustToText=Yes
Keep aspect=No
Keep center=No
Keep size=No
Width=4800
Height=3600
Brush color=255 255 192
Fill Color=Yes
Brush style=6
Brush bitmap mode=12
Brush gradient mode=65
Brush gradient color=255 255 255
Brush background image=
Custom shape=
Custom text mode=0
Pen=1 0 178 178 178
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\UCDACTR]
STRNFont=Arial,8,N
STRNFont color=0, 0, 0
DISPNAMEFont=Arial,8,N
DISPNAMEFont color=0, 0, 0
AutoAdjustToText=Yes
Keep aspect=Yes
Keep center=Yes
Keep size=No
Width=4800
Height=3600
Brush color=255 255 192
Fill Color=Yes
Brush style=6
Brush bitmap mode=12
Brush gradient mode=65
Brush gradient color=255 255 255
Brush background image=
Custom shape=
Custom text mode=0
Pen=1 150 0 128 255
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\UCDASSC]
DISPNAMEFont=Arial,8,N
DISPNAMEFont color=0, 0, 0
Line style=1
Pen=1 0 0 128 255
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\GNRLLINK]
DISPNAMEFont=Arial,8,N
DISPNAMEFont color=0, 0, 0
Line style=1
Pen=1 0 128 128 255
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\DEPDLINK]
DISPNAMEFont=Arial,8,N
DISPNAMEFont color=0, 0, 0
Line style=1
Pen=2 0 128 128 255
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\UCDUCAS]
STRNFont=Arial,8,N
STRNFont color=0, 0, 0
DISPNAMEFont=Arial,8,N
DISPNAMEFont color=0, 0, 0
LABLFont=Arial,8,N
LABLFont color=0, 0, 0
AutoAdjustToText=Yes
Keep aspect=No
Keep center=No
Keep size=No
Width=7200
Height=5400
Brush color=192 255 255
Fill Color=Yes
Brush style=6
Brush bitmap mode=12
Brush gradient mode=65
Brush gradient color=255 255 255
Brush background image=
Custom shape=
Custom text mode=0
Pen=1 150 0 128 255
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\USRDEPD]
OBJXSTRFont=Arial,8,N
OBJXSTRFont color=0, 0, 0
Line style=1
AutoAdjustToText=Yes
Keep aspect=No
Keep center=No
Keep size=No
Brush color=255 255 255
Fill Color=Yes
Brush style=1
Brush bitmap mode=12
Brush gradient mode=0
Brush gradient color=118 118 118
Brush background image=
Custom shape=
Custom text mode=0
Pen=2 0 128 128 255
Shadow color=192 192 192
Shadow=0

[DisplayPreferences\Symbol\Free Symbol]
Free TextFont=Arial,8,N
Free TextFont color=0, 0, 0
Line style=0
AutoAdjustToText=Yes
Keep aspect=No
Keep center=No
Keep size=No
Brush color=255 255 255
Fill Color=Yes
Brush style=1
Brush bitmap mode=12
Brush gradient mode=0
Brush gradient color=118 118 118
Brush background image=
Custom shape=
Custom text mode=0
Pen=1 0 0 0 255
Shadow color=192 192 192
Shadow=0</a:DisplayPreferences>
<a:PaperSize>(8268, 11693)</a:PaperSize>
<a:PageMargins>((315,354), (433,354))</a:PageMargins>
<a:PageOrientation>1</a:PageOrientation>
<a:PaperSource>1</a:PaperSource>
<c:Symbols>
<o:RectangleSymbol Id="o1169">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-28000,50000), (28000,-30000))</a:Rect>
<a:TextStyle>4130</a:TextStyle>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16711680</a:LineColor>
<a:FillColor>16777215</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontName>Arial,8,N</a:FontName>
</o:RectangleSymbol>
<o:RectangleSymbol Id="o1170">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-28000,50000), (28000,47000))</a:Rect>
<a:TextStyle>4130</a:TextStyle>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16711680</a:LineColor>
<a:FillColor>16777215</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontName>Arial,8,N</a:FontName>
<a:ManuallyResized>1</a:ManuallyResized>
</o:RectangleSymbol>
<o:TextSymbol Id="o1171">
<a:Text>SYSTEME DE GESTION DES RESERVATIONS TRANSGEST</a:Text>
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-16000,50000), (16000,47000))</a:Rect>
<a:TextStyle>4130</a:TextStyle>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>0</a:LineColor>
<a:DashStyle>7</a:DashStyle>
<a:FillColor>0</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontName>Arial,8,N</a:FontName>
<a:ManuallyResized>1</a:ManuallyResized>
</o:TextSymbol>
<o:ActorSymbol Id="o1121">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:IconMode>-1</a:IconMode>
<a:Rect>((-48400,31800), (-43600,28200))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:KeepAspect>1</a:KeepAspect>
<a:KeepCenter>1</a:KeepCenter>
<c:Object>
<o:Actor Ref="o1120"/>
</c:Object>
</o:ActorSymbol>
<o:ActorSymbol Id="o1123">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:IconMode>-1</a:IconMode>
<a:Rect>((-62400,-4200), (-57600,-7800))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:KeepAspect>1</a:KeepAspect>
<a:KeepCenter>1</a:KeepCenter>
<c:Object>
<o:Actor Ref="o1122"/>
</c:Object>
</o:ActorSymbol>
<o:ActorSymbol Id="o1125">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:IconMode>-1</a:IconMode>
<a:Rect>((-48400,3800), (-43600,200))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:KeepAspect>1</a:KeepAspect>
<a:KeepCenter>1</a:KeepCenter>
<c:Object>
<o:Actor Ref="o1124"/>
</c:Object>
</o:ActorSymbol>
<o:ActorSymbol Id="o1127">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:IconMode>-1</a:IconMode>
<a:Rect>((-48400,-14200), (-43600,-17800))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:KeepAspect>1</a:KeepAspect>
<a:KeepCenter>1</a:KeepCenter>
<c:Object>
<o:Actor Ref="o1126"/>
</c:Object>
</o:ActorSymbol>
<o:ActorSymbol Id="o1129">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:IconMode>-1</a:IconMode>
<a:Rect>((43600,23800), (48400,20200))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:KeepAspect>1</a:KeepAspect>
<a:KeepCenter>1</a:KeepCenter>
<c:Object>
<o:Actor Ref="o1128"/>
</c:Object>
</o:ActorSymbol>
<o:ActorSymbol Id="o1131">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:IconMode>-1</a:IconMode>
<a:Rect>((43600,-14200), (48400,-17800))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:KeepAspect>1</a:KeepAspect>
<a:KeepCenter>1</a:KeepCenter>
<c:Object>
<o:Actor Ref="o1130"/>
</c:Object>
</o:ActorSymbol>
<o:UseCaseSymbol Id="o1133">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-6500,46200), (6500,41800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1132"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1135">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20500,38200), (-7500,33800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1134"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1137">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20500,32200), (-7500,27800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1136"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1139">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((7500,32200), (20500,27800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1138"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1141">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20695,26200), (-7305,21800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1140"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1143">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((7500,24200), (20500,19800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1142"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1145">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20500,14200), (-7500,9800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1144"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1147">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20500,8200), (-7500,3800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1146"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1149">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20500,2200), (-7500,-2200))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1148"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1151">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20500,-7800), (-7500,-12200))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1150"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1153">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20695,-13800), (-7305,-18200))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1152"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1155">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((7500,16200), (20500,11800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1154"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1157">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((7500,10200), (20500,5800))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1156"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1159">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((7500,4200), (20500,-200))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1158"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1161">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((7500,-1800), (20500,-6200))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1160"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1163">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((7500,-9800), (20500,-14200))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1162"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1165">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((6975,-15800), (21025,-20200))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1164"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseSymbol Id="o1167">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((7500,-21800), (20500,-26200))</a:Rect>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>16777152</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<a:ManuallyResized>1</a:ManuallyResized>
<c:Object>
<o:UseCase Ref="o1166"/>
</c:Object>
</o:UseCaseSymbol>
<o:UseCaseAssociationSymbol Id="o1173">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,44000), (0,30000))</a:Rect>
<a:ListOfPoints>((-46000,30000),(0,44000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1121"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1133"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1172"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1175">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,36000), (-14000,30000))</a:Rect>
<a:ListOfPoints>((-46000,30000),(-14000,36000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1121"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1135"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1174"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1177">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,30000), (-14000,30000))</a:Rect>
<a:ListOfPoints>((-46000,30000),(-14000,30000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1121"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1137"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1176"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1179">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,30000), (-14000,24000))</a:Rect>
<a:ListOfPoints>((-46000,30000),(-14000,24000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1121"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1141"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1178"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1181">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,30000), (14000,22000))</a:Rect>
<a:ListOfPoints>((-46000,30000),(14000,22000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1121"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1143"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1180"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1183">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-60000,44000), (0,-6000))</a:Rect>
<a:ListOfPoints>((-60000,-6000),(0,44000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1123"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1133"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1182"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1185">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,12000), (-14000,2000))</a:Rect>
<a:ListOfPoints>((-46000,2000),(-14000,12000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1125"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1145"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1184"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1187">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,6000), (-14000,2000))</a:Rect>
<a:ListOfPoints>((-46000,2000),(-14000,6000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1125"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1147"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1186"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1189">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,2000), (-14000,0))</a:Rect>
<a:ListOfPoints>((-46000,2000),(-14000,0))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1125"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1149"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1188"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1191">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,-10000), (-14000,-16000))</a:Rect>
<a:ListOfPoints>((-46000,-16000),(-14000,-10000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1127"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1151"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1190"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1193">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-46000,-16000), (-14000,-16000))</a:Rect>
<a:ListOfPoints>((-46000,-16000),(-14000,-16000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1127"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1153"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1192"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1195">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((14000,22000), (46000,14000))</a:Rect>
<a:ListOfPoints>((46000,22000),(14000,14000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1129"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1155"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1194"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1197">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((14000,22000), (46000,8000))</a:Rect>
<a:ListOfPoints>((46000,22000),(14000,8000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1129"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1157"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1196"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1199">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((14000,22000), (46000,2000))</a:Rect>
<a:ListOfPoints>((46000,22000),(14000,2000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1129"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1159"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1198"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1201">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((14000,22000), (46000,-4000))</a:Rect>
<a:ListOfPoints>((46000,22000),(14000,-4000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1129"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1161"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1200"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1203">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((14000,-12000), (46000,-16000))</a:Rect>
<a:ListOfPoints>((46000,-16000),(14000,-12000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1131"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1163"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1202"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1205">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((14000,-16000), (46000,-18000))</a:Rect>
<a:ListOfPoints>((46000,-16000),(14000,-18000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1131"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1165"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1204"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:UseCaseAssociationSymbol Id="o1207">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((14000,-16000), (46000,-24000))</a:Rect>
<a:ListOfPoints>((46000,-16000),(14000,-24000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1131"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1167"/>
</c:DestinationSymbol>
<c:Object>
<o:UseCaseAssociation Ref="o1206"/>
</c:Object>
</o:UseCaseAssociationSymbol>
<o:DependencySymbol Id="o1209">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-14000,30000), (14000,30000))</a:Rect>
<a:ListOfPoints>((-14000,30000),(14000,30000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>8</a:ArrowStyle>
<a:LineColor>16744576</a:LineColor>
<a:DashStyle>2</a:DashStyle>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:UseCaseSymbol Ref="o1137"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1139"/>
</c:DestinationSymbol>
<c:Object>
<o:Dependency Ref="o1208"/>
</c:Object>
</o:DependencySymbol>
<o:DependencySymbol Id="o1211">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-14000,30000), (-14000,24000))</a:Rect>
<a:ListOfPoints>((-14000,24000),(-14000,30000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>8</a:ArrowStyle>
<a:LineColor>16744576</a:LineColor>
<a:DashStyle>2</a:DashStyle>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:UseCaseSymbol Ref="o1141"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:UseCaseSymbol Ref="o1137"/>
</c:DestinationSymbol>
<c:Object>
<o:Dependency Ref="o1210"/>
</c:Object>
</o:DependencySymbol>
<o:GeneralizationSymbol Id="o1213">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-60000,2000), (-46000,-6000))</a:Rect>
<a:ListOfPoints>((-46000,2000),(-60000,-6000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>1</a:ArrowStyle>
<a:LineColor>16744576</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1125"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ActorSymbol Ref="o1123"/>
</c:DestinationSymbol>
<c:Object>
<o:Generalization Ref="o1212"/>
</c:Object>
</o:GeneralizationSymbol>
<o:GeneralizationSymbol Id="o1215">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-60000,-6000), (-46000,-16000))</a:Rect>
<a:ListOfPoints>((-46000,-16000),(-60000,-6000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>1</a:ArrowStyle>
<a:LineColor>16744576</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1127"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ActorSymbol Ref="o1123"/>
</c:DestinationSymbol>
<c:Object>
<o:Generalization Ref="o1214"/>
</c:Object>
</o:GeneralizationSymbol>
<o:GeneralizationSymbol Id="o1217">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-60000,22000), (46000,-6000))</a:Rect>
<a:ListOfPoints>((46000,22000),(-60000,-6000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>1</a:ArrowStyle>
<a:LineColor>16744576</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1129"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ActorSymbol Ref="o1123"/>
</c:DestinationSymbol>
<c:Object>
<o:Generalization Ref="o1216"/>
</c:Object>
</o:GeneralizationSymbol>
<o:GeneralizationSymbol Id="o1219">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-60000,-6000), (46000,-16000))</a:Rect>
<a:ListOfPoints>((46000,-16000),(-60000,-6000))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>1</a:ArrowStyle>
<a:LineColor>16744576</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ActorSymbol Ref="o1131"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ActorSymbol Ref="o1123"/>
</c:DestinationSymbol>
<c:Object>
<o:Generalization Ref="o1218"/>
</c:Object>
</o:GeneralizationSymbol>
</c:Symbols>
</o:UseCaseDiagram>
</c:UseCaseDiagrams>
<c:Dependencies>
<o:Dependency Id="o1208">
<a:ObjectID>647E9526-219B-4021-8728-4C1F199DF005</a:ObjectID>
<a:Name>Dependance_1</a:Name>
<a:Code>Dependance_1</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:Stereotype>include</a:Stereotype>
<c:Object1>
<o:UseCase Ref="o1138"/>
</c:Object1>
<c:Object2>
<o:UseCase Ref="o1136"/>
</c:Object2>
</o:Dependency>
<o:Dependency Id="o1210">
<a:ObjectID>800E9939-546B-4865-9512-A59278C10BBC</a:ObjectID>
<a:Name>Dependance_2</a:Name>
<a:Code>Dependance_2</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:Stereotype>extend</a:Stereotype>
<c:Object1>
<o:UseCase Ref="o1136"/>
</c:Object1>
<c:Object2>
<o:UseCase Ref="o1140"/>
</c:Object2>
</o:Dependency>
</c:Dependencies>
<c:Actors>
<o:Actor Id="o1120">
<a:ObjectID>0155DF34-08A2-4F18-9E5D-AA4E1F1CF56D</a:ObjectID>
<a:Name>Voyageur</a:Name>
<a:Code>Voyageur</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:Actor>
<o:Actor Id="o1122">
<a:ObjectID>1FAC8441-C3FB-4739-9DA4-64A8A9FE03FB</a:ObjectID>
<a:Name>Employe</a:Name>
<a:Code>Employe</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:Actor>
<o:Actor Id="o1124">
<a:ObjectID>DB50F278-C8F0-443A-92BA-99382C1E6CC9</a:ObjectID>
<a:Name>Caissier</a:Name>
<a:Code>Caissier</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:Actor>
<o:Actor Id="o1126">
<a:ObjectID>EBE5186F-A858-4421-9D41-E4D340EBADF1</a:ObjectID>
<a:Name>Controleur</a:Name>
<a:Code>Controleur</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:Actor>
<o:Actor Id="o1128">
<a:ObjectID>1399BD35-EDC2-4490-AE36-9D77C226D12A</a:ObjectID>
<a:Name>Chef d&#39;agence</a:Name>
<a:Code>Chef_d_agence</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:Actor>
<o:Actor Id="o1130">
<a:ObjectID>B0BBC73D-6CD5-451D-9113-C2D92DCC3F3B</a:ObjectID>
<a:Name>Administrateur</a:Name>
<a:Code>Administrateur</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:Actor>
</c:Actors>
<c:UseCases>
<o:UseCase Id="o1132">
<a:ObjectID>F4825369-94A0-4E58-B39D-A4CC762CEFCB</a:ObjectID>
<a:Name>S&#39;authentifier</a:Name>
<a:Code>S_authentifier</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1134">
<a:ObjectID>B7E6F29E-415F-4AAF-A677-ADD38957F3B7</a:ObjectID>
<a:Name>Rechercher un voyage</a:Name>
<a:Code>Rechercher_un_voyage</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1136">
<a:ObjectID>779E5712-13B1-447E-9979-6A3677CF41D2</a:ObjectID>
<a:Name>Reserver un billet</a:Name>
<a:Code>Reserver_un_billet</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1138">
<a:ObjectID>6B6CEBCF-20C2-4D92-8F39-B7158AB7342A</a:ObjectID>
<a:Name>Payer en ligne</a:Name>
<a:Code>Payer_en_ligne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1140">
<a:ObjectID>6CE6EE99-40EB-4F53-9916-3F8122F64709</a:ObjectID>
<a:Name>S&#39;inscrire sur la liste d&#39;attente</a:Name>
<a:Code>S_inscrire_sur_la_liste_d_attente</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1142">
<a:ObjectID>EE3A961A-4660-41DF-A0FD-641745625DBC</a:ObjectID>
<a:Name>Suivre son car sur la carte</a:Name>
<a:Code>Suivre_son_car_sur_la_carte</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1144">
<a:ObjectID>D6CBD47F-14C9-4EFA-A158-07CF4F6510F7</a:ObjectID>
<a:Name>Vendre un billet</a:Name>
<a:Code>Vendre_un_billet</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1146">
<a:ObjectID>1BEDEFFE-AAA9-41BC-8B04-4A85FF93ECFA</a:ObjectID>
<a:Name>Enregistrer un colis</a:Name>
<a:Code>Enregistrer_un_colis</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1148">
<a:ObjectID>93A58587-A472-4AC9-B323-FA957287B150</a:ObjectID>
<a:Name>Remettre un colis</a:Name>
<a:Code>Remettre_un_colis</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1150">
<a:ObjectID>DC5AE39E-35B4-4F31-B8C3-660F5F21FCA2</a:ObjectID>
<a:Name>Controler l&#39;embarquement</a:Name>
<a:Code>Controler_l_embarquement</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1152">
<a:ObjectID>48F95A8D-E69F-496E-9814-8699BBF6DA17</a:ObjectID>
<a:Name>Charger les colis et donner le GO</a:Name>
<a:Code>Charger_les_colis_et_donner_le_GO</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1154">
<a:ObjectID>9B0196AC-6E1D-4709-8EB9-4E1E762F750A</a:ObjectID>
<a:Name>Programmer un depart</a:Name>
<a:Code>Programmer_un_depart</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1156">
<a:ObjectID>F387075A-3F87-4D6F-9253-AFED908B9FFB</a:ObjectID>
<a:Name>Gerer les cars et chauffeurs</a:Name>
<a:Code>Gerer_les_cars_et_chauffeurs</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1158">
<a:ObjectID>285C2191-4AD6-43DC-BC80-E42A6B80D0B7</a:ObjectID>
<a:Name>Confirmer l&#39;arrivee</a:Name>
<a:Code>Confirmer_l_arrivee</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1160">
<a:ObjectID>1FC5C501-0C77-4721-89B1-F431A96335B4</a:ObjectID>
<a:Name>Consulter les statistiques</a:Name>
<a:Code>Consulter_les_statistiques</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1162">
<a:ObjectID>80AF2AA9-DCA2-46EE-9FB2-019822B0173C</a:ObjectID>
<a:Name>Gerer lignes et tarifs</a:Name>
<a:Code>Gerer_lignes_et_tarifs</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1164">
<a:ObjectID>2645F948-1473-404D-BE17-A06E1DF3D7DF</a:ObjectID>
<a:Name>Gerer les promotions et la fidelite</a:Name>
<a:Code>Gerer_les_promotions_et_la_fidelite</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
<o:UseCase Id="o1166">
<a:ObjectID>A5466590-6EE9-4122-9B2A-0463DB040C16</a:ObjectID>
<a:Name>Gerer les comptes employes</a:Name>
<a:Code>Gerer_les_comptes_employes</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
</o:UseCase>
</c:UseCases>
<c:UseCaseAssociations>
<o:UseCaseAssociation Id="o1172">
<a:ObjectID>84B756D7-D12D-420D-B62D-180F8BD8A3AE</a:ObjectID>
<a:Name>Association_1</a:Name>
<a:Code>Association_1</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1132"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1120"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1174">
<a:ObjectID>AF26DDB1-E0DE-4CEB-B72A-C4B4B79C69D1</a:ObjectID>
<a:Name>Association_2</a:Name>
<a:Code>Association_2</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1134"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1120"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1176">
<a:ObjectID>81598AE8-C81F-4FDE-932C-FA8F0596B4B7</a:ObjectID>
<a:Name>Association_3</a:Name>
<a:Code>Association_3</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1136"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1120"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1178">
<a:ObjectID>28727921-7FDE-48AC-A474-9AC1157875B6</a:ObjectID>
<a:Name>Association_4</a:Name>
<a:Code>Association_4</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1140"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1120"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1180">
<a:ObjectID>DE0E9A56-A67F-4881-BAE9-D1D7F370B88B</a:ObjectID>
<a:Name>Association_5</a:Name>
<a:Code>Association_5</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1142"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1120"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1182">
<a:ObjectID>45BFF8E7-1467-46A9-AB77-34AD18F577A7</a:ObjectID>
<a:Name>Association_6</a:Name>
<a:Code>Association_6</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1132"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1122"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1184">
<a:ObjectID>4BDDCAE3-2E3D-4C00-A888-575E7D968DF0</a:ObjectID>
<a:Name>Association_7</a:Name>
<a:Code>Association_7</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1144"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1124"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1186">
<a:ObjectID>529EAEF7-3224-4703-95D1-8763EDBB0436</a:ObjectID>
<a:Name>Association_8</a:Name>
<a:Code>Association_8</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1146"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1124"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1188">
<a:ObjectID>274C724C-6FC1-4A1D-961A-F9FDF0C062E1</a:ObjectID>
<a:Name>Association_9</a:Name>
<a:Code>Association_9</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1148"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1124"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1190">
<a:ObjectID>44B1904C-9665-4CB4-AD57-24770F3448A3</a:ObjectID>
<a:Name>Association_10</a:Name>
<a:Code>Association_10</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1150"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1126"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1192">
<a:ObjectID>ACF3B0B0-1AD6-43BD-ACB2-4A422500A91A</a:ObjectID>
<a:Name>Association_11</a:Name>
<a:Code>Association_11</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1152"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1126"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1194">
<a:ObjectID>D789C27E-881E-4436-BEFD-BA644D1A4F9E</a:ObjectID>
<a:Name>Association_12</a:Name>
<a:Code>Association_12</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1154"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1128"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1196">
<a:ObjectID>AABB508F-A73A-465C-8056-23650D1C9751</a:ObjectID>
<a:Name>Association_13</a:Name>
<a:Code>Association_13</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1156"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1128"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1198">
<a:ObjectID>8986A8F9-C727-46E1-A391-869D8F3F7CA0</a:ObjectID>
<a:Name>Association_14</a:Name>
<a:Code>Association_14</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1158"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1128"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1200">
<a:ObjectID>08802739-76C6-460B-BCB1-E5B12781E7D2</a:ObjectID>
<a:Name>Association_15</a:Name>
<a:Code>Association_15</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1160"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1128"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1202">
<a:ObjectID>307745BC-7769-48A2-B3A4-308980E5CF8C</a:ObjectID>
<a:Name>Association_16</a:Name>
<a:Code>Association_16</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1162"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1130"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1204">
<a:ObjectID>211FC18A-67F8-4432-AD5A-99F4E9A1F99A</a:ObjectID>
<a:Name>Association_17</a:Name>
<a:Code>Association_17</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1164"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1130"/>
</c:Object2>
</o:UseCaseAssociation>
<o:UseCaseAssociation Id="o1206">
<a:ObjectID>CE4DD52D-580D-4A7A-82CD-289130830847</a:ObjectID>
<a:Name>Association_18</a:Name>
<a:Code>Association_18</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:UseCase Ref="o1166"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1130"/>
</c:Object2>
</o:UseCaseAssociation>
</c:UseCaseAssociations>
<c:Generalizations>
<o:Generalization Id="o1212">
<a:ObjectID>E50DB110-417C-4ADC-9673-39110950F404</a:ObjectID>
<a:Name>Caissier herite de Employe</a:Name>
<a:Code>Caissier_herite_de_Employe</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:Actor Ref="o1122"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1124"/>
</c:Object2>
</o:Generalization>
<o:Generalization Id="o1214">
<a:ObjectID>5B5AB890-3068-45A5-9F6C-CFDFA05A6793</a:ObjectID>
<a:Name>Controleur herite de Employe</a:Name>
<a:Code>Controleur_herite_de_Employe</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:Actor Ref="o1122"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1126"/>
</c:Object2>
</o:Generalization>
<o:Generalization Id="o1216">
<a:ObjectID>6EC68A47-7591-4022-9C5F-DAC993084138</a:ObjectID>
<a:Name>Chef d&#39;agence herite de Employe</a:Name>
<a:Code>Chef_d_agence_herite_de_Employe</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:Actor Ref="o1122"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1128"/>
</c:Object2>
</o:Generalization>
<o:Generalization Id="o1218">
<a:ObjectID>53467D97-D43B-4A60-95B3-C746230F9DB2</a:ObjectID>
<a:Name>Administrateur herite de Employe</a:Name>
<a:Code>Administrateur_herite_de_Employe</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:Actor Ref="o1122"/>
</c:Object1>
<c:Object2>
<o:Actor Ref="o1130"/>
</c:Object2>
</o:Generalization>
</c:Generalizations>
<c:TargetModels>
<o:TargetModel Id="o128">
<a:ObjectID>FF2F6DF0-63CD-4C1F-840C-3BD8889C840C</a:ObjectID>
<a:Name>Analyse</a:Name>
<a:Code>Analysis</a:Code>
<a:CreationDate>1795986757</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1795986757</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:TargetModelURL>file:///%_OBJLANG%/analysis.xol</a:TargetModelURL>
<a:TargetModelID>87317290-AF03-469F-BC1E-99593F18A4AB</a:TargetModelID>
<a:TargetModelClassID>1811206C-1A4B-11D1-83D9-444553540000</a:TargetModelClassID>
<c:SessionShortcuts>
<o:Shortcut Ref="o3"/>
</c:SessionShortcuts>
</o:TargetModel>
</c:TargetModels>
</o:Model>
</c:Children>
</o:RootObject>

</Model>
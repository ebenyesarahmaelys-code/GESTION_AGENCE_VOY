<?xml version="1.0" encoding="UTF-8"?>
<?PowerDesigner AppLocale="UTF16" ID="{498B63ED-E6A8-43AD-8F9F-3D5C5FBC95FC}" Label="" LastModificationDate="1796204385" Name="TransGest_Classes" Objects="120" Symbols="41" Target="Analyse" TargetLink="Reference" Type="{18112060-1A4B-11D1-83D9-444553540000}" signature="CLD_OBJECT_MODEL" version="15.1.0.2850"?>
<!-- Veuillez ne pas modifier ce fichier -->

<Model xmlns:a="attribute" xmlns:c="collection" xmlns:o="object">

<o:RootObject Id="o1">
<c:Children>
<o:Model Id="o2">
<a:ObjectID>498B63ED-E6A8-43AD-8F9F-3D5C5FBC95FC</a:ObjectID>
<a:Name>TransGest_Classes</a:Name>
<a:Code>TransGest_Classes</a:Code>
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
<o:ClassDiagram Ref="o1031"/>
</c:DefaultDiagram>
<c:ClassDiagrams>
<o:ClassDiagram Id="o1031">
<a:ObjectID>9AEDBD77-48CE-4F8B-9337-FE2AA2DF48E7</a:ObjectID>
<a:Name>Diagramme de classes TransGest</a:Name>
<a:Code>Diagramme_de_classes_TransGest</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:PaperSize>(8268, 11693)</a:PaperSize>
<a:PageMargins>((315,354), (433,354))</a:PageMargins>
<a:PageOrientation>2</a:PageOrientation>
<a:PaperSource>1</a:PaperSource>
<c:Symbols>
<o:TextSymbol Id="o1032">
<a:Text>TRANSGEST - DIAGRAMME DE CLASSES</a:Text>
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-20000,76000), (20000,72000))</a:Rect>
<a:TextStyle>4130</a:TextStyle>
<a:AutoAdjustToText>0</a:AutoAdjustToText>
<a:LineColor>0</a:LineColor>
<a:DashStyle>7</a:DashStyle>
<a:FillColor>0</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontName>Arial,12,B</a:FontName>
<a:ManuallyResized>1</a:ManuallyResized>
</o:TextSymbol>
<o:ClassSymbol Id="o1002">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-5500,56000), (5500,50900))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1001"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1004">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-31500,36000), (-20500,28800))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1003"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1006">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-5500,36000), (5500,28800))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1005"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1008">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((20500,36000), (31500,30900))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1007"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1010">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((50500,56000), (61500,50900))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1009"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1012">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((50500,36000), (61500,29850))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1011"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1014">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((50195,12000), (61805,3750))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1013"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1016">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((20500,12000), (31500,4800))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1015"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1018">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-5805,12000), (5805,4800))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1017"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1020">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-5500,-12000), (5500,-20250))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1019"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1022">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-31500,-12000), (-20500,-17100))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1021"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1024">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-31500,12000), (-20500,5850))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1023"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1026">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((20500,-12000), (31500,-21300))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1025"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1028">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((50500,-12000), (61500,-17100))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1027"/>
</c:Object>
</o:ClassSymbol>
<o:ClassSymbol Id="o1030">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((78500,36000), (89500,29850))</a:Rect>
<a:LineColor>16744448</a:LineColor>
<a:LineWidth>1</a:LineWidth>
<a:FillColor>12648447</a:FillColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>STRN 0 Arial,8,N
DISPNAME 0 Arial,8,N
CNTR 0 Arial,8,N
Attributes 0 Arial,8,N
ClassPrimaryAttribute 0 Arial,8,U
Operations 0 Arial,8,N
InnerClassifiers 0 Arial,8,N
LABL 0 Arial,8,N</a:FontList>
<a:BrushStyle>6</a:BrushStyle>
<a:GradientFillMode>65</a:GradientFillMode>
<a:GradientEndColor>16777215</a:GradientEndColor>
<c:Object>
<o:Class Ref="o1029"/>
</c:Object>
</o:ClassSymbol>
<o:GeneralizationSymbol Id="o1034">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-26000,53450), (0,32400))</a:Rect>
<a:ListOfPoints>((-26000,32400),(0,53450))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>1</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1004"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1002"/>
</c:DestinationSymbol>
<c:Object>
<o:Generalization Ref="o1033"/>
</c:Object>
</o:GeneralizationSymbol>
<o:GeneralizationSymbol Id="o1036">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((0,53450), (0,32400))</a:Rect>
<a:ListOfPoints>((0,32400),(0,53450))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>1</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1006"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1002"/>
</c:DestinationSymbol>
<c:Object>
<o:Generalization Ref="o1035"/>
</c:Object>
</o:GeneralizationSymbol>
<o:GeneralizationSymbol Id="o1038">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((0,53450), (26000,33450))</a:Rect>
<a:ListOfPoints>((26000,33450),(0,53450))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>1</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1008"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1002"/>
</c:DestinationSymbol>
<c:Object>
<o:Generalization Ref="o1037"/>
</c:Object>
</o:GeneralizationSymbol>
<o:AssociationSymbol Id="o1040">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-26000,53450), (56000,32400))</a:Rect>
<a:ListOfPoints>((56000,53450),(-26000,32400))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1010"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1004"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1039"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1042">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((56000,53450), (56000,7875))</a:Rect>
<a:ListOfPoints>((56000,53450),(56000,7875))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1010"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1014"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1041"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1044">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((56000,53450), (56000,32925))</a:Rect>
<a:ListOfPoints>((56000,53450),(56000,32925))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1010"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1012"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1043"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1046">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((26000,32925), (56000,8400))</a:Rect>
<a:ListOfPoints>((56000,32925),(26000,8400))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1012"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1016"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1045"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1048">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((26000,8400), (56000,7875))</a:Rect>
<a:ListOfPoints>((56000,7875),(26000,8400))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1014"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1016"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1047"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1050">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((26000,33450), (26000,8400))</a:Rect>
<a:ListOfPoints>((26000,33450),(26000,8400))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1008"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1016"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1049"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1052">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((0,32400), (0,8400))</a:Rect>
<a:ListOfPoints>((0,32400),(0,8400))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1006"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1018"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1051"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1054">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((0,8400), (26000,8400))</a:Rect>
<a:ListOfPoints>((26000,8400),(0,8400))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1016"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1018"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1053"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1056">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((0,8400), (0,-16125))</a:Rect>
<a:ListOfPoints>((0,8400),(0,-16125))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1018"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1020"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1055"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1058">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-26000,-14550), (0,-16125))</a:Rect>
<a:ListOfPoints>((0,-16125),(-26000,-14550))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1020"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1022"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1057"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1060">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((-26000,8925), (0,8400))</a:Rect>
<a:ListOfPoints>((0,8400),(-26000,8925))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1018"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1024"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1059"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1062">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((26000,8400), (26000,-16650))</a:Rect>
<a:ListOfPoints>((26000,8400),(26000,-16650))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1016"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1026"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1061"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1064">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((0,32400), (56000,-14550))</a:Rect>
<a:ListOfPoints>((0,32400),(56000,-14550))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1006"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1028"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1063"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1066">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((56000,32925), (56000,-14550))</a:Rect>
<a:ListOfPoints>((56000,32925),(56000,-14550))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1012"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1028"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1065"/>
</c:Object>
</o:AssociationSymbol>
<o:AssociationSymbol Id="o1068">
<a:CreationDate>1796860000</a:CreationDate>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Rect>((56000,32925), (84000,32925))</a:Rect>
<a:ListOfPoints>((56000,32925),(84000,32925))</a:ListOfPoints>
<a:CornerStyle>1</a:CornerStyle>
<a:ArrowStyle>0</a:ArrowStyle>
<a:LineColor>16744448</a:LineColor>
<a:ShadowColor>12632256</a:ShadowColor>
<a:FontList>DISPNAME 0 Arial,8,N
MULA 0 Arial,8,N
MULB 0 Arial,8,N</a:FontList>
<c:SourceSymbol>
<o:ClassSymbol Ref="o1012"/>
</c:SourceSymbol>
<c:DestinationSymbol>
<o:ClassSymbol Ref="o1030"/>
</c:DestinationSymbol>
<c:Object>
<o:Association Ref="o1067"/>
</c:Object>
</o:AssociationSymbol>
</c:Symbols>
</o:ClassDiagram>
</c:ClassDiagrams>
<c:Classes>
<o:Class Id="o1001">
<a:ObjectID>D21BE5B2-7EA5-49BE-B1CD-19C0238652B7</a:ObjectID>
<a:Name>Personne</a:Name>
<a:Code>Personne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<a:Abstract>1</a:Abstract>
<c:Attributes>
<o:Attribute Id="o1069">
<a:ObjectID>DE05D87A-C07A-4FC3-A732-A331AE3963CB</a:ObjectID>
<a:Name>nom</a:Name>
<a:Code>nom</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1070">
<a:ObjectID>3E112A26-86A5-4BB8-83F0-0D278FEE8E47</a:ObjectID>
<a:Name>telephone</a:Name>
<a:Code>telephone</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
</o:Class>
<o:Class Id="o1003">
<a:ObjectID>69009969-EB11-40C2-A26A-F92FAAE3ED7B</a:ObjectID>
<a:Name>Utilisateur</a:Name>
<a:Code>Utilisateur</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1071">
<a:ObjectID>0D0FA0D9-A9F6-4AC2-AB94-052EC22F3738</a:ObjectID>
<a:Name>login</a:Name>
<a:Code>login</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1072">
<a:ObjectID>093B9EAC-5F28-4B9F-8CED-C99B390038E3</a:ObjectID>
<a:Name>motDePasse</a:Name>
<a:Code>motDePasse</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1073">
<a:ObjectID>69B24047-C927-48BF-97D6-94A1D6AC4A1D</a:ObjectID>
<a:Name>role</a:Name>
<a:Code>role</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Role</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
<c:Operations>
<o:Operation Id="o1074">
<a:ObjectID>8E625FD8-57C2-4A18-ACDF-E6167E012164</a:ObjectID>
<a:Name>seConnecter</a:Name>
<a:Code>seConnecter</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>boolean</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
</c:Operations>
</o:Class>
<o:Class Id="o1005">
<a:ObjectID>A6963CA3-1BDE-4A6A-87BC-61701F7E5FEB</a:ObjectID>
<a:Name>Client</a:Name>
<a:Code>Client</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1075">
<a:ObjectID>F7B296C5-A2A9-4CE3-A5E7-75A6BAD2967B</a:ObjectID>
<a:Name>cni</a:Name>
<a:Code>cni</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1076">
<a:ObjectID>92C6B509-3FF5-4B05-BBE9-EFBC994A24C4</a:ObjectID>
<a:Name>email</a:Name>
<a:Code>email</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1077">
<a:ObjectID>41F8DC5A-18FC-4C9B-85D0-7D8BCF34E6DE</a:ObjectID>
<a:Name>points</a:Name>
<a:Code>points</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
<c:Operations>
<o:Operation Id="o1078">
<a:ObjectID>D978D46C-D52B-4A0D-BFE2-3E9AB9167F89</a:ObjectID>
<a:Name>reserver</a:Name>
<a:Code>reserver</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>Reservation</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
</c:Operations>
</o:Class>
<o:Class Id="o1007">
<a:ObjectID>CDF56AF9-E150-485A-ABA0-0AFE1904DADB</a:ObjectID>
<a:Name>Chauffeur</a:Name>
<a:Code>Chauffeur</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1079">
<a:ObjectID>C4CF25DE-2D5B-4106-8647-D91F6A03D12D</a:ObjectID>
<a:Name>numeroPermis</a:Name>
<a:Code>numeroPermis</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1080">
<a:ObjectID>F43357F7-D690-49C3-B062-7E6CE32E6F23</a:ObjectID>
<a:Name>finPermis</a:Name>
<a:Code>finPermis</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
</o:Class>
<o:Class Id="o1009">
<a:ObjectID>02B69952-9115-4610-924D-923C82D35938</a:ObjectID>
<a:Name>Agence</a:Name>
<a:Code>Agence</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1081">
<a:ObjectID>4C67F855-C967-49CB-8FA3-E43012340898</a:ObjectID>
<a:Name>nom</a:Name>
<a:Code>nom</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1082">
<a:ObjectID>4DACBF4B-684E-4A0B-9166-6EF1B7EA5D41</a:ObjectID>
<a:Name>ville</a:Name>
<a:Code>ville</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
</o:Class>
<o:Class Id="o1011">
<a:ObjectID>DB4BF6E4-0422-4F7B-AAE9-AB377B71E7E2</a:ObjectID>
<a:Name>Ligne</a:Name>
<a:Code>Ligne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1083">
<a:ObjectID>756A8A88-E922-40FF-8429-B18A61651CAD</a:ObjectID>
<a:Name>prixStandard</a:Name>
<a:Code>prixStandard</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1084">
<a:ObjectID>913A2539-E903-4C8C-B098-A150B35A39E6</a:ObjectID>
<a:Name>prixVip</a:Name>
<a:Code>prixVip</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1085">
<a:ObjectID>DFA9797E-A304-43EE-88A2-7DE3068E1C60</a:ObjectID>
<a:Name>dureeMinutes</a:Name>
<a:Code>dureeMinutes</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
</o:Class>
<o:Class Id="o1013">
<a:ObjectID>F8D6D060-D7F1-4E48-9CA5-E02E34A2AA2F</a:ObjectID>
<a:Name>Vehicule</a:Name>
<a:Code>Vehicule</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1086">
<a:ObjectID>BA67632C-01FF-4C17-8D92-1B75B3ECDFEE</a:ObjectID>
<a:Name>immatriculation</a:Name>
<a:Code>immatriculation</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1087">
<a:ObjectID>6BC09F12-5458-4A42-AE05-DA9C0D187960</a:ObjectID>
<a:Name>capacite</a:Name>
<a:Code>capacite</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1088">
<a:ObjectID>4D6F99A7-C2D2-43EA-AD6E-196AD0BDA929</a:ObjectID>
<a:Name>finVisite</a:Name>
<a:Code>finVisite</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1089">
<a:ObjectID>3972A342-943B-48AF-9721-6FF9E75B4CF8</a:ObjectID>
<a:Name>finAssurance</a:Name>
<a:Code>finAssurance</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
<c:Operations>
<o:Operation Id="o1090">
<a:ObjectID>EDAD1F6C-6789-4802-B447-916E7DD4D3CB</a:ObjectID>
<a:Name>papiersValides</a:Name>
<a:Code>papiersValides</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>boolean</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
</c:Operations>
</o:Class>
<o:Class Id="o1015">
<a:ObjectID>3FABDCFF-CD22-4403-B645-638C8C350076</a:ObjectID>
<a:Name>Depart</a:Name>
<a:Code>Depart</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1091">
<a:ObjectID>288E1924-5434-411C-81B1-074B97CF3881</a:ObjectID>
<a:Name>dateHeure</a:Name>
<a:Code>dateHeure</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1092">
<a:ObjectID>49D1C661-B07B-4597-860C-475EA97C8124</a:ObjectID>
<a:Name>statut</a:Name>
<a:Code>statut</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>StatutDepart</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
<c:Operations>
<o:Operation Id="o1093">
<a:ObjectID>695E1525-19F9-4432-94F4-AE0CAC70CE1C</a:ObjectID>
<a:Name>partir</a:Name>
<a:Code>partir</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>void</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
<o:Operation Id="o1094">
<a:ObjectID>131EA02E-5914-49B0-AAD2-6B5AB474CD4C</a:ObjectID>
<a:Name>arriver</a:Name>
<a:Code>arriver</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>void</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
</c:Operations>
</o:Class>
<o:Class Id="o1017">
<a:ObjectID>10B0ABB4-3797-4028-9AE4-862EF1792861</a:ObjectID>
<a:Name>Reservation</a:Name>
<a:Code>Reservation</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1095">
<a:ObjectID>1E77BEF2-8DD2-4028-B4A2-193A8B95983E</a:ObjectID>
<a:Name>date</a:Name>
<a:Code>date</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1096">
<a:ObjectID>196E740C-6722-49B9-96F7-F54CA0A6506F</a:ObjectID>
<a:Name>statut</a:Name>
<a:Code>statut</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>StatutReservation</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1097">
<a:ObjectID>49A9621D-A1DA-4AD3-A732-D1D66AAAE8AC</a:ObjectID>
<a:Name>montant</a:Name>
<a:Code>montant</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
<c:Operations>
<o:Operation Id="o1098">
<a:ObjectID>51B244BD-ED58-4417-B8E1-7E18E3005645</a:ObjectID>
<a:Name>annuler</a:Name>
<a:Code>annuler</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>void</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
</c:Operations>
</o:Class>
<o:Class Id="o1019">
<a:ObjectID>8D9AB0B3-C1F9-4AF2-8B43-C96151ED2C20</a:ObjectID>
<a:Name>Billet</a:Name>
<a:Code>Billet</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1099">
<a:ObjectID>D1118766-0166-4566-982D-13A6A04235D0</a:ObjectID>
<a:Name>numero</a:Name>
<a:Code>numero</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1100">
<a:ObjectID>B8618153-9DD8-4C05-A22F-A2833B474B1C</a:ObjectID>
<a:Name>siege</a:Name>
<a:Code>siege</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1101">
<a:ObjectID>D19467E0-D61F-40C3-A9C5-9D25D6384C33</a:ObjectID>
<a:Name>prix</a:Name>
<a:Code>prix</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1102">
<a:ObjectID>AA6A00FC-0A33-427B-9141-839DFF36A5F3</a:ObjectID>
<a:Name>statut</a:Name>
<a:Code>statut</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>StatutBillet</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
<c:Operations>
<o:Operation Id="o1103">
<a:ObjectID>9C829172-0EB0-41EC-9385-BA0985AD9662</a:ObjectID>
<a:Name>imprimer</a:Name>
<a:Code>imprimer</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>void</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
</c:Operations>
</o:Class>
<o:Class Id="o1021">
<a:ObjectID>3B0D01A1-F90F-4BD0-8122-E0E5E9A4B382</a:ObjectID>
<a:Name>Bagage</a:Name>
<a:Code>Bagage</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1104">
<a:ObjectID>83479B5B-21ED-4B51-9467-D7EE8C6773BA</a:ObjectID>
<a:Name>poids</a:Name>
<a:Code>poids</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>float</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1105">
<a:ObjectID>002897A3-9C5B-4224-9695-37787EA47AB7</a:ObjectID>
<a:Name>frais</a:Name>
<a:Code>frais</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
</o:Class>
<o:Class Id="o1023">
<a:ObjectID>622204E6-8545-41C8-9553-36FC2DE9EFD8</a:ObjectID>
<a:Name>Paiement</a:Name>
<a:Code>Paiement</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1106">
<a:ObjectID>2A6D0E96-5327-4E8B-B101-3D4895FC67C9</a:ObjectID>
<a:Name>montant</a:Name>
<a:Code>montant</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1107">
<a:ObjectID>AD10D3CC-0F07-457F-A215-FDF48A83E9DD</a:ObjectID>
<a:Name>moyen</a:Name>
<a:Code>moyen</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>MoyenPaiement</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1108">
<a:ObjectID>E23548C3-657A-45A4-BBF1-5EE930F87BFD</a:ObjectID>
<a:Name>date</a:Name>
<a:Code>date</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
</o:Class>
<o:Class Id="o1025">
<a:ObjectID>5330085C-C5BC-4362-958C-F3839A2F355C</a:ObjectID>
<a:Name>Colis</a:Name>
<a:Code>Colis</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1109">
<a:ObjectID>3A47D252-14AA-4A29-B9E8-3827DA7ACDB3</a:ObjectID>
<a:Name>code</a:Name>
<a:Code>code</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1110">
<a:ObjectID>9D0CC278-C285-4BD5-85F5-6D04CDF55147</a:ObjectID>
<a:Name>destinataire</a:Name>
<a:Code>destinataire</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>String</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1111">
<a:ObjectID>3260A0FA-972B-40EA-8A4A-F70D79AE9BB1</a:ObjectID>
<a:Name>poids</a:Name>
<a:Code>poids</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>float</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1112">
<a:ObjectID>2260B208-8F19-41F4-BA64-12F47C0427EF</a:ObjectID>
<a:Name>statut</a:Name>
<a:Code>statut</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>StatutColis</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
<c:Operations>
<o:Operation Id="o1113">
<a:ObjectID>51B27CFF-FC11-4549-A82B-1C68D6A3EA6B</a:ObjectID>
<a:Name>charger</a:Name>
<a:Code>charger</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>void</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
<o:Operation Id="o1114">
<a:ObjectID>D9412BD6-0026-4ADB-BF36-4DA3BF1DBA8B</a:ObjectID>
<a:Name>remettre</a:Name>
<a:Code>remettre</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:ReturnType>void</a:ReturnType>
<a:Operation.Visibility>+</a:Operation.Visibility>
</o:Operation>
</c:Operations>
</o:Class>
<o:Class Id="o1027">
<a:ObjectID>CAD3EE01-58C9-4C47-989C-039BE1C4BF74</a:ObjectID>
<a:Name>ListeAttente</a:Name>
<a:Code>ListeAttente</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1115">
<a:ObjectID>FAEFE1F9-31E9-4FD5-BE82-23DD9CE1864E</a:ObjectID>
<a:Name>jour</a:Name>
<a:Code>jour</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1116">
<a:ObjectID>E8E59305-7CB4-4B96-AEDD-637F6708DD84</a:ObjectID>
<a:Name>statut</a:Name>
<a:Code>statut</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>StatutAttente</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
</o:Class>
<o:Class Id="o1029">
<a:ObjectID>61944833-0ABD-44A0-B383-7AB9AEA2DB0B</a:ObjectID>
<a:Name>Promotion</a:Name>
<a:Code>Promotion</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:UseParentNamespace>0</a:UseParentNamespace>
<c:Attributes>
<o:Attribute Id="o1117">
<a:ObjectID>EB283758-9133-49C1-BF80-EFD0C60EA54C</a:ObjectID>
<a:Name>pourcent</a:Name>
<a:Code>pourcent</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>int</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1118">
<a:ObjectID>508B406F-B23D-413E-B05F-1EEA1A002DB7</a:ObjectID>
<a:Name>debut</a:Name>
<a:Code>debut</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
<o:Attribute Id="o1119">
<a:ObjectID>9E71F7EF-8999-47AA-A604-AC3F27FE8F21</a:ObjectID>
<a:Name>fin</a:Name>
<a:Code>fin</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:DataType>Date</a:DataType>
<a:Attribute.Visibility>-</a:Attribute.Visibility>
</o:Attribute>
</c:Attributes>
</o:Class>
</c:Classes>
<c:Associations>
<o:Association Id="o1039">
<a:ObjectID>DB093FD9-3DFB-4E3D-B616-910CA5B8D614</a:ObjectID>
<a:Name>emploie</a:Name>
<a:Code>emploie</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>1..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1003"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1009"/>
</c:Object2>
</o:Association>
<o:Association Id="o1041">
<a:ObjectID>33BE63E7-7F16-4FCA-8C58-F29C3DB93C60</a:ObjectID>
<a:Name>possede</a:Name>
<a:Code>possede</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1013"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1009"/>
</c:Object2>
</o:Association>
<o:Association Id="o1043">
<a:ObjectID>90BD8198-3FE5-4B8D-993C-5CB33810F51E</a:ObjectID>
<a:Name>relie</a:Name>
<a:Code>relie</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>2..2</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1011"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1009"/>
</c:Object2>
</o:Association>
<o:Association Id="o1045">
<a:ObjectID>8D81F5B2-3A9A-45AD-858A-E05BE5F3C32E</a:ObjectID>
<a:Name>suit</a:Name>
<a:Code>suit</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1015"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1011"/>
</c:Object2>
</o:Association>
<o:Association Id="o1047">
<a:ObjectID>79CE9AAC-4DE7-4967-AE8E-DA7E067F7C33</a:ObjectID>
<a:Name>assure</a:Name>
<a:Code>assure</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1015"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1013"/>
</c:Object2>
</o:Association>
<o:Association Id="o1049">
<a:ObjectID>BD6E848F-9214-4EA3-89CC-5177DA7A75D6</a:ObjectID>
<a:Name>conduit</a:Name>
<a:Code>conduit</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1015"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1007"/>
</c:Object2>
</o:Association>
<o:Association Id="o1051">
<a:ObjectID>935CA682-0DAD-42CA-A699-16EA9E30E73E</a:ObjectID>
<a:Name>effectue</a:Name>
<a:Code>effectue</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>0..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1017"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1005"/>
</c:Object2>
</o:Association>
<o:Association Id="o1053">
<a:ObjectID>167FAEE2-C21B-4660-980F-149391833F8B</a:ObjectID>
<a:Name>concerne</a:Name>
<a:Code>concerne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1017"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1015"/>
</c:Object2>
</o:Association>
<o:Association Id="o1055">
<a:ObjectID>FAC6A225-E41A-4F4E-A22E-C12468C12198</a:ObjectID>
<a:Name>contient</a:Name>
<a:Code>contient</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>1..*</a:RoleBMultiplicity>
<a:RoleAIndicator>C</a:RoleAIndicator>
<c:Object1>
<o:Class Ref="o1019"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1017"/>
</c:Object2>
</o:Association>
<o:Association Id="o1057">
<a:ObjectID>3FFE3390-63D3-4B71-915A-FDFFE80DB2D6</a:ObjectID>
<a:Name>accompagne</a:Name>
<a:Code>accompagne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<a:RoleAIndicator>C</a:RoleAIndicator>
<c:Object1>
<o:Class Ref="o1021"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1019"/>
</c:Object2>
</o:Association>
<o:Association Id="o1059">
<a:ObjectID>F5FACFBF-1073-4042-AE49-3C0EF23CD8FD</a:ObjectID>
<a:Name>reglee par</a:Name>
<a:Code>reglee_par</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>1..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1023"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1017"/>
</c:Object2>
</o:Association>
<o:Association Id="o1061">
<a:ObjectID>4A508F9D-74A5-4C6C-A720-27AC688A1CC1</a:ObjectID>
<a:Name>transporte</a:Name>
<a:Code>transporte</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1025"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1015"/>
</c:Object2>
</o:Association>
<o:Association Id="o1063">
<a:ObjectID>826742E6-93CC-477F-9AE9-7ADF6725F355</a:ObjectID>
<a:Name>s&#39;inscrit</a:Name>
<a:Code>s_inscrit</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1027"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1005"/>
</c:Object2>
</o:Association>
<o:Association Id="o1065">
<a:ObjectID>8904E4DB-C87E-4C44-A65E-6ACFFA2F04F4</a:ObjectID>
<a:Name>concerne</a:Name>
<a:Code>concerne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>1..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1027"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1011"/>
</c:Object2>
</o:Association>
<o:Association Id="o1067">
<a:ObjectID>8C6B1487-0325-4320-9894-2F49F9CC09C1</a:ObjectID>
<a:Name>beneficie de</a:Name>
<a:Code>beneficie_de</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<a:RoleAMultiplicity>0..1</a:RoleAMultiplicity>
<a:RoleBMultiplicity>0..*</a:RoleBMultiplicity>
<c:Object1>
<o:Class Ref="o1029"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1011"/>
</c:Object2>
</o:Association>
</c:Associations>
<c:Generalizations>
<o:Generalization Id="o1033">
<a:ObjectID>36CB9478-D66D-49EF-8ED6-20D96B584324</a:ObjectID>
<a:Name>Utilisateur herite de Personne</a:Name>
<a:Code>Utilisateur_herite_de_Personne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:Class Ref="o1001"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1003"/>
</c:Object2>
</o:Generalization>
<o:Generalization Id="o1035">
<a:ObjectID>8598C51D-DA6C-4472-9DD1-F11ABE8C14D8</a:ObjectID>
<a:Name>Client herite de Personne</a:Name>
<a:Code>Client_herite_de_Personne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:Class Ref="o1001"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1005"/>
</c:Object2>
</o:Generalization>
<o:Generalization Id="o1037">
<a:ObjectID>9F08A35F-CAA0-4E2C-B554-070A99453F63</a:ObjectID>
<a:Name>Chauffeur herite de Personne</a:Name>
<a:Code>Chauffeur_herite_de_Personne</a:Code>
<a:CreationDate>1796860000</a:CreationDate>
<a:Creator>SARAH MAELYS</a:Creator>
<a:ModificationDate>1796860000</a:ModificationDate>
<a:Modifier>SARAH MAELYS</a:Modifier>
<c:Object1>
<o:Class Ref="o1001"/>
</c:Object1>
<c:Object2>
<o:Class Ref="o1007"/>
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
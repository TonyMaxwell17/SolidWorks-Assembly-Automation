using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.sldworks;
class Finish{
 static ISldWorks sw;
 static void log(string s){Console.WriteLine(s);File.AppendAllText("finish.log",s+"\r\n");}
 static string full(string s){return Path.GetFullPath(s);}
 static int e=0,w=0;
 static void pose(ModelDoc2 m,double yaw,double pitch,string name){
 double a=yaw*Math.PI/180,b=pitch*Math.PI/180,x=Math.Cos(a),y=Math.Sin(a),s=Math.Sin(b),c=Math.Cos(b);
 double[] t={x,y*s,-y*c, -y,x*s,-x*c, 0,c,s, 0,0,0,1,0,0,0};
 var v=(ModelView)m.ActiveView;
 var util=(MathUtility)sw.GetMathUtility();
 v.Orientation3=(MathTransform)util.CreateTransform(t);m.ViewZoomtofit2();m.GraphicsRedraw2();
 m.SaveBMP(full(name+".bmp"),1680,1080);
 }
 [STAThread] static int Main(string[] args){
 Directory.SetCurrentDirectory(full(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"../SW")));
 try{sw=(ISldWorks)Marshal.GetActiveObject("SldWorks.Application");
 string am=full("AG03_R11.SLDASM");
 ModelDoc2 m=(ModelDoc2)sw.GetOpenDocumentByName(am);
 if(m==null)m=sw.OpenDoc6(am,2,1,"",ref e,ref w);
 var a=(IAssemblyDoc)m;a.ResolveAllLightWeightComponents(false);
 var set=File.ReadAllLines("../native/density.csv").Select(l=>l.Split(',')).ToDictionary(r=>full("R11_"+r[0]+".SLDPRT"),StringComparer.OrdinalIgnoreCase);
 var cs=(Array)a.GetComponents(false);
 if(cs.Length!=80)throw new Exception("count");
 int den=(int)swUserPreferenceDoubleValue_e.swMaterialPropertyDensity;
 if(args[0]=="stock"){
 int location=(int)swUserPreferenceStringValue_e.swFileLocationsMaterialDatabases;
 string old=sw.GetUserPreferenceStringValue(location);
 try{
 sw.SetUserPreferenceStringValue(location,old+";"+Directory.GetCurrentDirectory());
 foreach(Component2 comp in cs){
 var r=set[comp.GetPathName()];if(r[1]=="Film")continue;
 var d=(ModelDoc2)comp.GetModelDoc2();var part=(IPartDoc)d;
 string db;string mat=r[1];double rho=double.Parse(r[3]);
 part.SetMaterialPropertyName2("","R11.sldmat",mat);
 string n=part.GetMaterialPropertyName2("",out db);
 if(n==""){part.SetMaterialPropertyName2("",full("R11.sldmat"),mat);n=part.GetMaterialPropertyName2("",out db);}
 var pr=d.Extension.CustomPropertyManager[""];pr.Add3("UNNC_Stock",30,mat,2);pr.Add3("Estimated_g",30,r[2],2);pr.Add3("Density_kg_m3",30,r[3],2);
 if(Math.Abs(d.GetUserPreferenceDoubleValue(den)-rho)>.01)d.SetUserPreferenceDoubleValue(den,rho);
 double[] col=mat=="Birch"?new[]{.75,.42,.15}:mat=="MPP"?(r[0]=="Fin"?new[]{1.0,.38,.06}:new[]{.76,.90,.95}):new[]{.95,.81,.56};
 d.MaterialPropertyValues=new double[]{col[0],col[1],col[2],.52,.84,.20,.24,0,0};
 bool ok=d.Save3(1,ref e,ref w);
 log(r[0]+" "+mat+" assigned="+n+" den="+d.GetUserPreferenceDoubleValue(den)+" saved="+ok+" e="+e+" w="+w);
 }
 }finally{sw.SetUserPreferenceStringValue(location,old);}
 }
 sw.ActivateDoc3(m.GetTitle(),false,0,ref w);
 var pp=m.Extension.CustomPropertyManager[""];
 pp.Add3("Estimated_flight_g",30,"35.497",2);pp.Add3("CG_mm",30,"X35.871 Y0 Z-5.798 from wing root LE",2);
 pose(m,0,90,"Plan");pose(m,0,0,"Side");pose(m,60,31,"Perspective");
 m.Save3(1,ref e,ref w);log("save "+e+" "+w);
 sw.CloseDoc(m.GetTitle());
 m=sw.OpenDoc6(am,2,1,"",ref e,ref w);log("Reopen "+e+" "+w);a=(IAssemblyDoc)m;a.ResolveAllLightWeightComponents(false);
 cs=(Array)a.GetComponents(false);int good=0;double mass=0;
 foreach(Component2 comp in cs){
 var r=set[comp.GetPathName()];if(comp.IsSuppressed()||!comp.IsFixed())throw new Exception("unresolved "+r[0]);
 var d=(ModelDoc2)comp.GetModelDoc2();if(d==null)throw new Exception("null");
 if(r[1]=="Film")continue;
 double rho=d.GetUserPreferenceDoubleValue(den);
 var p=(double[])d.GetMassProperties();mass+=p[5]*1000;
 if(Math.Abs(1000*p[5]-double.Parse(r[2]))<.002)good++;
 else log("difference "+r[0]+" "+rho+" "+p[5]*1000+" "+r[2]);
 }
 log("total "+cs.Length+" matched "+good+" solid g "+mass);
 pose(m,60,31,"Perspective");return 0;
 }catch(Exception ex){log(ex.ToString());return 1;}}
}

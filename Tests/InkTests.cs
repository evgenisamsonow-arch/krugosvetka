using Eteria;
using System;
using System.IO;
using System.Runtime.InteropServices;
using V=System.Numerics.Vector3;
using Q=System.Numerics.Quaternion;

public static class InkTests {
 static readonly V hand=new V(-.018f,-.637f,.046f),shoulder=new V(-.28f,1.39f,0);
 static readonly RuneInk ink=new RuneInk();
 static void Write(BinaryWriter output,V v){
  output.Write(v.X);output.Write(v.Y);output.Write(v.Z);
 }
 static void Frame(float t,bool quiet,BinaryWriter output=null){
  RuneInk.Pose(t,out var l,out var r,out var head);
  RuneInk.Camera(t,out var aim,out var eye,out float fov);
  V forward=V.Normalize(aim-eye);
  V right=V.Normalize(V.Cross(V.UnitY,forward)),up=V.Cross(forward,right);
  ink.Begin(eye,right,up,quiet);
  V e=l*(MathF.PI/180);
  var cup=shoulder+V.Transform(hand,Q.CreateFromYawPitchRoll(e.Y,e.X,e.Z))+V.UnitY*RuneInk.Lift(t);
  ink.Ritual(V.Zero,cup,t);
  if(output==null)return;
  output.Write(ink.Count);
  Write(output,eye);Write(output,aim);output.Write(fov);
  Write(output,l);Write(output,r);Write(output,head);
  output.Write(RuneInk.Lift(t));Write(output,ink.LightAt);Write(output,ink.LightColor);
  output.Write(ink.Strength);output.Write(ink.Range);output.Write(ink.Dim);
  Write(output,RuneInk.Leg(t,-1));Write(output,RuneInk.Leg(t,1));
  output.Write(MemoryMarshal.AsBytes(ink.Vertices.AsSpan(0,ink.Count)));
 }
 static int peak=0;
 static void Validate(){
  if(ink.Clipped||ink.Count%4!=0||ink.Elements>ink.Indices.Length)throw new Exception("buffer overflow");
  peak=Math.Max(ink.Count,peak);
  foreach(var f in MemoryMarshal.Cast<InkVertex,float>(ink.Vertices.AsSpan(0,ink.Count)))
   if(!float.IsFinite(f))throw new Exception("invalid mesh");
 }
 public static void Run(){
  if(Marshal.SizeOf<InkVertex>()!=36)throw new Exception("vertex stride");
  if(RuneInk.Hit!=.38f||RuneInk.Release>=RuneInk.Hit)throw new Exception("timing");
  foreach(bool quiet in new[]{false,true}){
   for(int i=0;i<=510;i++){
    float t=i/60f;
    Frame(t,quiet);Validate();
    if(t>1&&t<7.8f&&ink.Count==0)throw new Exception("gap");
    if(t>=RuneInk.Duration&&(ink.Count!=0||ink.Strength!=0||ink.Dim!=0||RuneInk.Lift(t)!=0))throw new Exception("cleanup");
    ink.Begin(-V.UnitZ*4,V.UnitX,V.UnitY,quiet);
    ink.Ward(V.Zero,t);ink.Parry(V.UnitX,t);ink.Spark(V.UnitY,hand,V.UnitZ*12,t);ink.Mend(V.Zero,t);
    Validate();
    if(t>4&&ink.Count>0)throw new Exception("residual effect");
    ink.Begin(-V.UnitZ*4,V.UnitX,V.UnitY,quiet);
    ink.Embers(V.UnitZ*3,t,1);
    ink.Wyrm(V.UnitX,-V.UnitX,V.UnitY,1.29f,true);
    ink.Breath(V.UnitY,-V.UnitZ,t);
    ink.Sword(V.Zero,V.UnitX,V.UnitY,V.UnitZ,t,1,true,true);
    Validate();
    if(ink.Count<=0)throw new Exception("empty dragon frame");
    ink.Begin(-V.UnitZ*4,V.UnitX,V.UnitY,quiet);
    ink.Wyrm(V.UnitX,-V.UnitX,V.UnitY,0,false);
    if(ink.Count!=0||ink.Strength!=0)throw new Exception("eye glow after death");
   }
  }
  Console.WriteLine($"PASS: 1022 dragon VFX frames + 2044 spell frames, peak {peak} / {RuneInk.Capacity} vertices, finite, clean fade, both settings");
 }
 public static void Stream(string[] args){
  using var data=new BinaryWriter(Console.OpenStandardOutput());
  if(args.Length==2){
   int fps=int.Parse(args[1]);
   for(int i=0;i<MathF.Ceiling(RuneInk.Duration*fps);i++)Frame(i/(float)fps,false,data);
  }else for(int i=1;i<args.Length;i++)Frame(float.Parse(args[i],System.Globalization.CultureInfo.InvariantCulture),false,data);
 }
}

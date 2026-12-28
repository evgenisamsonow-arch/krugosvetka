using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
static class AuthorText {
 public static string Norm(string v)=>Regex.Replace(v??"",@"\s+"," ").Trim();
 public static void Equal(string a,string b,string msg){if(Norm(a)!=Norm(b))throw new Exception("Author manuscript mismatch: "+msg);}
 public static string Section(string first,string end,bool omitFirstHeading=false){
  var lines=File.ReadAllLines("Source/Manuscript-11.5-I-XX.txt");
  int a=Array.FindIndex(lines,s=>s.StartsWith("Глава "+first+" ",StringComparison.Ordinal));
  int b=end==null?lines.Length:Array.FindIndex(lines,s=>s.StartsWith("Глава "+end+" ",StringComparison.Ordinal));
  if(a<0||b<=a)throw new Exception("Chapter section");
  return string.Join(" ",lines.Skip(a+(omitFirstHeading?1:0)).Take(b-a-(omitFirstHeading?1:0)));
 }
}

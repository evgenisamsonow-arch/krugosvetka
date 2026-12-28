using System;
namespace Eteria {
[Serializable] public class Page {
 public int line,correct;
 public string speaker,text;
 public string[] answers;
}
[Serializable] public class Book {public Page[] pages; public string wrong;}
public sealed class Story {
 readonly Book book;
 public int Index {get;private set;}
 public int Money {get;private set;}
 public int Charms {get;private set;}
 public int Correct {get;private set;}
 public bool Wrong {get;private set;}
 public bool Reading {get;private set;}
 public bool Complete=>Index>=book.pages.Length;
 public Page Current=>Complete?null:book.pages[Index];
 public int Next=>Complete?999:Current.line;
 public Story(Book source){book=source; Reading=true;}
 public static Story Practice(Book source){
  int index=Array.FindIndex(source.pages,p=>p.line==361);
  if(index<0)throw new InvalidOperationException("Missing road scene");
  return new Story(source){Index=index,Reading=false};
 }
 public void Trigger(){if(!Complete)Reading=true;}
 public const int Price=3*500000;
 public void Credit(int amount){if(amount>0)Money+=amount;} public bool RestoreState(int index,int money,int charms,int correct,bool reading,bool wrong){if(index<0||index>book.pages.Length||money<0||charms<0||charms>3||correct<0||correct>3)return false;Index=index;Money=money;Charms=charms;Correct=correct;Reading=reading;Wrong=wrong;return true;}
 public bool Offer=>Next==49&&Charms==0;
 public bool Shop=>Reading&&Offer;
 public void LeaveShop(){if(Shop)Reading=false;}
 public bool Buy(){
  if(!Shop||Money<Price)return false;
  Money-=Price;Charms=3;
  Advance();
  return true;
 }
 public bool Fracture=>Reading&&Next==63&&Index>0&&book.pages[Index-1].line==63&&Index+1<book.pages.Length&&book.pages[Index+1].line==63;
 public void Shatter(){if(Fracture&&Charms>0)Charms--;}
 public void Advance(int option=-1){
  if(!Reading||Complete||Shop||(Fracture&&Charms!=0))return;
  if(Current.correct>=0){
   if(option<0)return;
   if(option!=Current.correct){Wrong=true;return;}
   Correct++;
  }
  Wrong=false;
  int line=Next;
  Index++;
  if(Next==line)return;
  switch(line){
   case 26:Money=40000000;break;
  }
  if(Complete||Next==12||Next==18||Next==35||Next==361||Next==40||
      Next==55||Next==57||Next==63||Next==88||Next==89||Next==90)
   Reading=false;
 }
}
}

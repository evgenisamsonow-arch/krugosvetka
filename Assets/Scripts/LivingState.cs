using System;
namespace Eteria {
 [Serializable] public sealed class LivingState {
  public double minutes=480;
  public int money=120000, food=3, herbs=0, ore=0, potions=0, artifacts=0, sword=0, armor=0, lessons=0, cooling=0, xp=0;
  public int[] progress=new int[80], visited=new int[80], gathered=new int[80]; public float[] escortX=new float[80],escortZ=new float[80];
  public bool freeWorld; public float returnX,returnZ; public System.Collections.Generic.List<int> exploredE=new System.Collections.Generic.List<int>(),exploredT=new System.Collections.Generic.List<int>(); public int restCount, mandatoryCamp, optionalSkipped, selected=-1;public int[] battleMasks=new int[5];
  public int Day=>1+(int)Math.Floor(minutes/1440);
  public float Hour=>(float)(minutes%1440)/60f;
  public int Rank=>Math.Min(6,xp/100);
  public void Validate(){if(exploredE==null)exploredE=new System.Collections.Generic.List<int>();if(exploredT==null)exploredT=new System.Collections.Generic.List<int>();minutes=Math.Max(0,Math.Min(1440*999,minutes));money=Math.Max(0,money);food=Math.Clamp(food,0,999);herbs=Math.Clamp(herbs,0,999);ore=Math.Clamp(ore,0,999);potions=Math.Clamp(potions,0,999);artifacts=Math.Clamp(artifacts,0,999);sword=Math.Clamp(sword,0,3);armor=Math.Clamp(armor,0,3);lessons=Math.Clamp(lessons,0,6);cooling=Math.Clamp(cooling,0,3);xp=Math.Max(0,xp);progress=Resize(progress);visited=Resize(visited);gathered=Resize(gathered);if(battleMasks==null)battleMasks=new int[5];Array.Resize(ref battleMasks,5);if(escortX==null)escortX=new float[80];if(escortZ==null)escortZ=new float[80];Array.Resize(ref escortX,80);Array.Resize(ref escortZ,80);}
  static int[] Resize(int[] a){if(a==null)return new int[80];if(a.Length!=80)Array.Resize(ref a,80);return a;}
  public void Advance(double seconds){if(seconds>0&&seconds<86400)minutes+=seconds/6d;}
  public void Rest(int hours){if(hours<=0)return;minutes+=60*hours;restCount++;}
  public void Morning(){double target=Math.Floor(minutes/1440)*1440+360;if(target<=minutes)target+=1440;minutes=target;restCount++;}
  public bool Pay(int price){if(price<0||money<price)return false;money-=price;return true;}
  public void Earn(int cash,int experience){money=Math.Max(0,money+cash);xp=Math.Max(0,xp+experience);}
  public void Visit(int id){if(visited[id]==0){visited[id]=1;Earn(0,12);}}
  public bool Buy(int product,int price){if(!Pay(price))return false;switch(product){case 0:food++;break;case 1:potions++;break;case 2:ore++;break;case 3:herbs++;break;case 4:artifacts++;break;default:money+=price;return false;}return true;}
  public bool Sell(int product,int price){if(price<0)return false;switch(product){case 0:if(food==0)return false;food--;break;case 1:if(potions==0)return false;potions--;break;case 2:if(ore==0)return false;ore--;break;case 3:if(herbs==0)return false;herbs--;break;case 4:if(artifacts==0)return false;artifacts--;break;default:return false;}Earn(price,0);return true;}
  public bool Forge(bool weapon){int level=weapon?sword:armor;if(level>=3||ore<2+level||!Pay(18000+level*12000))return false;ore-=2+level;if(weapon)sword++;else armor++;Earn(0,35);return true;}
  public bool TuneDevice(){if(cooling>=3||ore<2+cooling||!Pay(12000+cooling*8000))return false;ore-=2+cooling;cooling++;Earn(0,40);return true;} public bool BuyGear(bool weapon){int n=weapon?sword:armor;if(n>=3||!Pay(32000+n*16000))return false;if(weapon)sword++;else armor++;Earn(0,15);return true;} public bool SellGear(bool weapon){int n=weapon?sword:armor;if(n<=0)return false;if(weapon)sword--;else armor--;Earn(10000+n*6000,0);return true;} public bool Study(){if(lessons>=6||herbs==0||!Pay(14000+lessons*6000))return false;herbs--;lessons++;Earn(0,55);return true;}
 }
}
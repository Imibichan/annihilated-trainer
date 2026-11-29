using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Trainer {
// 强化词条文案：ReinforceData.name -> 本地化模板。
// 模板里的 {[VALUE]} / {[EFFECT_VALUE]} 显示时代入 reinforceValue；
// 少数带图标或条件占位符的条目，用下面的替代表补成中文，补不到的整段删掉。
public static class ReinforceNames {
 static readonly Dictionary<int,string> map=new Dictionary<int,string>{
  {0,"扩大光标范围"},
  {1,"扩大光标范围（无法致命）"},
  {2,"降低光标速度"},
  {3,"攻击效果 +{[VALUE]}"},
  {4,"全效果 +{[VALUE]}"},
  {5,"击破敌人，恢复HP+{[VALUE]}"},
  {6,"使用次数变为1，但效果随减少次数提升"},
  {7,"已附加效果各-{[VALUE]}，改为追加相当于减少量2倍的自身格挡效果"},
  {8,"赋予光标会在可盗取武器的进度条处瞬间停留效果"},
  {9,"光标速度提升，攻击效果变为{[VALUE]}倍"},
  {10,"赋予可左右移动光标进行操作效果"},
  {11,"赋予光标反复 {[EFFECT_VALUE]} 次效果"},
  {12,"攻击次数 +{[VALUE]}"},
  {13,"可选定要攻击的敌人作为效果目标"},
  {14,"赋予回复时，超出最大HP部分转为格挡效果"},
  {15,"赋予使用时，消耗{[EFFECT_VALUE]}%最大HP，增加等量攻击效果"},
  {16,"首次命中攻击效果提升{[VALUE]}倍，未命中则无效"},
  {17,"赋予回合内可无限使用效果"},
  {18,"同一战斗中，首次使用免回合消耗"},
  {19,"攻击全命中时，每命中+{[VALUE]}倍，最后一击强化（仅适用于攻击次数2次以上的武器）"},
  {20,"未使用 {[VALUE]} 回合，效果翻倍"},
  {21,"敌人破防状态时，可免回合消耗使用"},
  {22,"出现两个光标"},
  {23,"赋予吸收伤害（上限：{[EFFECT_VALUE]}）效果"},
  {24,"HP低于 {[VALUE]}% 时，效果提升至1.5倍"},
  {25,"命中即将发起攻击的敌人时，效果为{[VALUE]}倍"},
  {26,"命中不打算攻击的敌人时，效果为{[VALUE]}倍"},
  {27,"进行武器夺取攻击时，效果提升{[VALUE]}倍"},
  {28,"未命中时，敌方全体附加中毒"},
  {29,"效果属性与自身最高属性相关，但各项效果-5"},
  {30,"效果与力量(STR)相关，效果提升{[VALUE]}倍"},
  {31,"效果与灵巧(DEX)相关，光标更易操作"},
  {32,"效果与速度(AGI)相关，攻击次数+{[VALUE]}"},
  {33,"效果与魔力(MAG)相关，造成伤害时敌人破防槽额外+{[VALUE]}%"},
  {34,"击败敌人后，效果增加10%，最多{[VALUE]}次"},
  {35,"将赋予格挡的效果转为回避"},
  {36,"仅限受伤害后的回合使用，  将前次所受伤害的{[VALUE]}%转化为攻击加成"},
  {37,"治疗与格挡效果提升{[VALUE]}倍"},
  {38,"{[Condition_OnlyPerfectBlockCounter]}不消耗使用次数"},
  {39,"追加ExEffect"},
  {40,"召唤与武器同等效果的敌人"},
  {41,"给使用者增加{[VALUE]}点格挡"},
  {42,"给使用者增加{[VALUE]}点格挡"},
  {43,"赋予治愈{[Group_Debuff]}效果"},
  {45,"赋予攻击命中时不消耗攻击次数效果"},
  {46,"战斗中未使用此武器的回合数，会增加此武器的攻击次数（最多{[VALUE]}次）"},
  {47,"赋予将目标{[STATE_BLOCK]}减半效果"},
  {48,"每命中一次，威力提升{[VALUE]}（上限随属性变化）"},
  {49,"赋予根据目标数量，威力提升{[EFFECT_VALUE]}效果"},
  {50,"赋予击败敌人时夺取武器，使用次数变为{[EFFECT_VALUE]}倍效果"},
  {51,"赋予获得目标预定效果数值{[EFFECT_VALUE]}%的{[EFFECT_OPTION]}（每个目标限1次）效果"},
  {52,"赋予此武器损坏时，生成相同武器且效果提升 {[EFFECT_VALUE]}（限1次）效果"},
  {53,"赋予击败敌人时，夺取武器效果"},
  {66,"赋予无视目标{[STATE_Block]}效果"},
  {54,"赋予防止该物品损坏{[EFFECT_VALUE]}次效果"},
  {55,"赋予防止该物品损坏{[EFFECT_VALUE]}次效果"},
  {56,"战斗中每回合，获得等同于本场战斗已破坏物品数×{[VALUE]}的格挡"},
  {57,"战斗中每回合，获得等同于本场战斗已破坏物品数×{[VALUE]}的再生"},
  {58,"赋予{[playerName]}即将死亡时，改为破坏该物品并以1点HP存活效果"},
  {59,"每回合一次，使用该物品时不消耗回合"},
  {60,"赋予使用时，最多消耗{[EFFECT_VALUE]}点诅咒，并获得其两倍的{[STATE_OPTION]}效果"},
  {61,"该物品破坏时，不消耗回合"},
  {62,"将可变更的目标改为全体目标"},
  {63,"赋予{[Condition_OnBreak]}召唤一个能使用该物品普通效果的魔像效果"},
  {64,"赋予攻击命中时，将所有负面状态转移给目标效果"},
  {65,"与另一个选定的物品合成"},
  {67,"赋予无视目标{[EFFECT_OPTION]}效果"},
 };
 static readonly Dictionary<string,string> ph=new Dictionary<string,string>{
  {"{[STATE_Block]}","格挡"},{"{[STATE_BLOCK]}","格挡"},{"{[STATE_OPTION]}","防御状态"},
  {"{[EFFECT_OPTION]}","状态"},{"{[Group_Debuff]}","负面状态"},{"{[Group_Buff]}","正面状态"},
  {"{[Condition_OnlyPerfectBlockCounter]}","若完全格挡下攻击，下次使用时："},
  {"{[Condition_OnBreak]}","破坏时："},
  {"{[ACTION_OPTION]}",""},{"{[TARGET_OPTION]}",""},{"{[DESTINATION]}",""}
 };
 public static string Template(int name){
  string t;
  return map.TryGetValue(name,out t)?t:null;
 }
 public static string Render(int name,float value){
  string t=Template(name);
  if(t==null)return null;
  string v=Num(value);
  t=t.Replace("{[VALUE]}",v).Replace("{[EFFECT_VALUE]}",v).Replace("{[playerName]}","玩家");
  foreach(var kv in ph)t=t.Replace(kv.Key,kv.Value);
  t=t.Replace("->","\u2192");
  return Pack(Strip(t));
 }
 static string Num(float f){
  if(Math.Abs(f-Math.Round(f))<0.0001f)return ((int)Math.Round(f)).ToString(CultureInfo.InvariantCulture);
  return f.ToString("0.##",CultureInfo.InvariantCulture);
 }
 static string Strip(string s){
  var sb=new StringBuilder();
  int i=0;
  while(i<s.Length){
   int a=s.IndexOf("{[",i,StringComparison.Ordinal);
   if(a<0){sb.Append(s,i,s.Length-i);break;}
   sb.Append(s,i,a-i);
   int b=s.IndexOf("]}",a,StringComparison.Ordinal);
   if(b<0)break;
   i=b+2;
  }
  return sb.ToString();
 }
 // 去掉占位符留下的多余空白：连续空格并成一个、标点前后的空格删掉。
 static string Pack(string s){
  var sb=new StringBuilder();
  bool space=false;
  foreach(char c in s.Trim()){
   if(c==' '||c=='\u3000'){space=true;continue;}
   if(space){
    space=false;
    bool noBefore="，。；：、！？）》".IndexOf(c)>=0;
    bool noAfter="（《".IndexOf(c)>=0;
    bool prevPunct=sb.Length>0&&"（《，。；：、！？）》".IndexOf(sb[sb.Length-1])>=0;
    if(!noBefore&&!noAfter&&!prevPunct&&sb.Length>0)sb.Append(' ');
   }
   sb.Append(c);
  }
  return sb.ToString();
 }
}
}

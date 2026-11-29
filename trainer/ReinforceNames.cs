using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Trainer {
// 强化词条文案：ReinforceData.name -> 本地化模板。
// 模板里的 {[VALUE]} / {[EFFECT_VALUE]} 显示时代入 reinforceValue；
// 少数带图标或条件占位符的条目，用下面的替代表补成中文，补不到的整段删掉。
public static class ReinforceNames {
 sealed class Entry {
  internal readonly string Text;
  internal readonly string[] Groups;
  internal Entry(string text, params string[] groups) { Text=text; Groups=groups; }
 }
 static readonly Dictionary<int,Entry> map=new Dictionary<int,Entry>{
  {0, new Entry("扩大光标范围", "光标与判定")},
  {1, new Entry("扩大光标范围（无法致命）", "光标与判定")},
  {2, new Entry("降低光标速度", "光标与判定")},
  {3, new Entry("攻击效果 +{[VALUE]}", "攻击与连击")},
  {4, new Entry("全效果 +{[VALUE]}", "状态与特殊效果")},
  {5, new Entry("击破敌人，恢复HP+{[VALUE]}", "攻击与连击", "防御与回复")},
  {6, new Entry("使用次数变为1，但效果随减少次数提升", "耐久与回合")},
  {7, new Entry("已附加效果各-{[VALUE]}，改为追加相当于减少量2倍的自身格挡效果", "防御与回复")},
  {8, new Entry("赋予光标会在可盗取武器的进度条处瞬间停留效果", "光标与判定", "状态与特殊效果")},
  {9, new Entry("光标速度提升，攻击效果变为{[VALUE]}倍", "攻击与连击", "光标与判定")},
  {10, new Entry("赋予可左右移动光标进行操作效果", "光标与判定")},
  {11, new Entry("赋予光标反复 {[EFFECT_VALUE]} 次效果", "光标与判定")},
  {12, new Entry("攻击次数 +{[VALUE]}", "攻击与连击")},
  {13, new Entry("可选定要攻击的敌人作为效果目标", "攻击与连击", "状态与特殊效果")},
  {14, new Entry("赋予回复时，超出最大HP部分转为格挡效果", "防御与回复")},
  {15, new Entry("赋予使用时，消耗{[EFFECT_VALUE]}%最大HP，增加等量攻击效果", "攻击与连击")},
  {16, new Entry("首次命中攻击效果提升{[VALUE]}倍，未命中则无效", "攻击与连击", "光标与判定")},
  {17, new Entry("赋予回合内可无限使用效果", "耐久与回合")},
  {18, new Entry("同一战斗中，首次使用免回合消耗", "耐久与回合")},
  {19, new Entry("攻击全命中时，每命中+{[VALUE]}倍，最后一击强化（仅适用于攻击次数2次以上的武器）", "攻击与连击", "光标与判定")},
  {20, new Entry("未使用 {[VALUE]} 回合，效果翻倍", "耐久与回合", "状态与特殊效果")},
  {21, new Entry("敌人破防状态时，可免回合消耗使用", "耐久与回合", "状态与特殊效果")},
  {22, new Entry("出现两个光标", "光标与判定")},
  {23, new Entry("赋予吸收伤害（上限：{[EFFECT_VALUE]}）效果", "防御与回复")},
  {24, new Entry("HP低于 {[VALUE]}% 时，效果提升至1.5倍", "状态与特殊效果")},
  {25, new Entry("命中即将发起攻击的敌人时，效果为{[VALUE]}倍", "攻击与连击")},
  {26, new Entry("命中不打算攻击的敌人时，效果为{[VALUE]}倍", "攻击与连击")},
  {27, new Entry("进行武器夺取攻击时，效果提升{[VALUE]}倍", "攻击与连击", "状态与特殊效果")},
  {28, new Entry("未命中时，敌方全体附加中毒", "攻击与连击", "光标与判定", "状态与特殊效果")},
  {29, new Entry("效果属性与自身最高属性相关，但各项效果-5", "状态与特殊效果")},
  {30, new Entry("效果与力量(STR)相关，效果提升{[VALUE]}倍", "攻击与连击", "状态与特殊效果")},
  {31, new Entry("效果与灵巧(DEX)相关，光标更易操作", "光标与判定", "状态与特殊效果")},
  {32, new Entry("效果与速度(AGI)相关，攻击次数+{[VALUE]}", "攻击与连击", "状态与特殊效果")},
  {33, new Entry("效果与魔力(MAG)相关，造成伤害时敌人破防槽额外+{[VALUE]}%", "攻击与连击", "状态与特殊效果")},
  {34, new Entry("击败敌人后，效果增加10%，最多{[VALUE]}次", "攻击与连击", "状态与特殊效果")},
  {35, new Entry("将赋予格挡的效果转为回避", "防御与回复", "状态与特殊效果")},
  {36, new Entry("仅限受伤害后的回合使用，  将前次所受伤害的{[VALUE]}%转化为攻击加成", "攻击与连击", "防御与回复", "耐久与回合")},
  {37, new Entry("治疗与格挡效果提升{[VALUE]}倍", "防御与回复")},
  {38, new Entry("{[Condition_OnlyPerfectBlockCounter]}不消耗使用次数", "光标与判定", "防御与回复", "耐久与回合")},
  {39, new Entry("追加ExEffect", "状态与特殊效果")},
  {40, new Entry("召唤与武器同等效果的敌人", "状态与特殊效果")},
  {41, new Entry("给使用者增加{[VALUE]}点格挡", "防御与回复")},
  {42, new Entry("给使用者增加{[VALUE]}点格挡", "防御与回复")},
  {43, new Entry("赋予治愈{[Group_Debuff]}效果", "防御与回复", "状态与特殊效果")},
  {45, new Entry("赋予攻击命中时不消耗攻击次数效果", "攻击与连击", "光标与判定", "耐久与回合")},
  {46, new Entry("战斗中未使用此武器的回合数，会增加此武器的攻击次数（最多{[VALUE]}次）", "攻击与连击", "耐久与回合")},
  {47, new Entry("赋予将目标{[STATE_BLOCK]}减半效果", "攻击与连击", "状态与特殊效果")},
  {48, new Entry("每命中一次，威力提升{[VALUE]}（上限随属性变化）", "攻击与连击", "光标与判定")},
  {49, new Entry("赋予根据目标数量，威力提升{[EFFECT_VALUE]}效果", "攻击与连击", "状态与特殊效果")},
  {50, new Entry("赋予击败敌人时夺取武器，使用次数变为{[EFFECT_VALUE]}倍效果", "攻击与连击", "耐久与回合", "状态与特殊效果")},
  {51, new Entry("赋予获得目标预定效果数值{[EFFECT_VALUE]}%的{[EFFECT_OPTION]}（每个目标限1次）效果", "防御与回复")},
  {52, new Entry("赋予此武器损坏时，生成相同武器且效果提升 {[EFFECT_VALUE]}（限1次）效果", "耐久与回合", "状态与特殊效果")},
  {53, new Entry("赋予击败敌人时，夺取武器效果", "攻击与连击", "状态与特殊效果")},
  {66, new Entry("赋予无视目标{[STATE_Block]}效果", "攻击与连击", "状态与特殊效果")},
  {54, new Entry("赋予防止该物品损坏{[EFFECT_VALUE]}次效果", "耐久与回合")},
  {55, new Entry("赋予防止该物品损坏{[EFFECT_VALUE]}次效果", "耐久与回合")},
  {56, new Entry("战斗中每回合，获得等同于本场战斗已破坏物品数×{[VALUE]}的格挡", "防御与回复", "耐久与回合")},
  {57, new Entry("战斗中每回合，获得等同于本场战斗已破坏物品数×{[VALUE]}的再生", "防御与回复", "耐久与回合", "状态与特殊效果")},
  {58, new Entry("赋予{[playerName]}即将死亡时，改为破坏该物品并以1点HP存活效果", "防御与回复", "耐久与回合", "状态与特殊效果")},
  {59, new Entry("每回合一次，使用该物品时不消耗回合", "耐久与回合")},
  {60, new Entry("赋予使用时，最多消耗{[EFFECT_VALUE]}点诅咒，并获得其两倍的{[STATE_OPTION]}效果", "防御与回复", "状态与特殊效果")},
  {61, new Entry("该物品破坏时，不消耗回合", "耐久与回合")},
  {62, new Entry("将可变更的目标改为全体目标", "状态与特殊效果")},
  {63, new Entry("赋予{[Condition_OnBreak]}召唤一个能使用该物品普通效果的魔像效果", "耐久与回合", "状态与特殊效果")},
  {64, new Entry("赋予攻击命中时，将所有负面状态转移给目标效果", "攻击与连击", "状态与特殊效果")},
  {65, new Entry("与另一个选定的物品合成")},
  {67, new Entry("赋予无视目标{[EFFECT_OPTION]}效果", "攻击与连击", "状态与特殊效果")},
 };
 static readonly Dictionary<string,string> ph=new Dictionary<string,string>{
  {"{[STATE_Block]}","格挡"},{"{[STATE_BLOCK]}","格挡"},{"{[STATE_OPTION]}","防御状态"},
  {"{[EFFECT_OPTION]}","状态"},{"{[Group_Debuff]}","负面状态"},{"{[Group_Buff]}","正面状态"},
  {"{[Condition_OnlyPerfectBlockCounter]}","若完全格挡下攻击，下次使用时："},
  {"{[Condition_OnBreak]}","破坏时："},
  {"{[ACTION_OPTION]}",""},{"{[TARGET_OPTION]}",""},{"{[DESTINATION]}",""}
 };
 public static string Template(int name){
  Entry entry;
  return map.TryGetValue(name,out entry)?entry.Text:null;
 }
 internal static bool InGroup(int id, string category) {
  Entry entry;
  return map.TryGetValue(id,out entry) ? Array.IndexOf(entry.Groups,category)>=0 : category=="状态与特殊效果";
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

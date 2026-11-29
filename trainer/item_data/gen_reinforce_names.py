# -*- coding: utf-8 -*-
# 用法：把「强化文案映射.csv」和这个脚本放在同一目录，直接运行；
#      更新上一级目录中的 ReinforceNames.cs。
# 改了映射表之后重跑即可，不要手改生成出来的 cs。
import csv, io, os

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, '强化文案映射.csv')
DST = os.path.join(os.path.dirname(HERE), 'ReinforceNames.cs')

rows = list(csv.reader(io.open(SRC, encoding='utf-8-sig')))[1:]

entries = []
for r in rows:
    n = int(r[0])
    t = r[5]
    t = t.replace('<BR>', '')
    t = t.replace('\\', '\\\\').replace('"', '\\"')
    categories = ''.join(', "' + name + '"' for name in r[7].split('|') if name)
    entries.append('  {%d, new Entry("%s"%s)},' % (n, t, categories))

body = '\n'.join(entries)

src = '''using System;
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
%s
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
  t=t.Replace("->","\\u2192");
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
   if(c==' '||c=='\\u3000'){space=true;continue;}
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
'''

io.open(DST, 'w', encoding='utf-8-sig').write(src % body)
print('written', len(entries))

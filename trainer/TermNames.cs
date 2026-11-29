using System;
using System.Collections.Generic;

// 由游戏本地化表生成：动作 Action / 目标 Target / 状态 State（中文）
public static class TermNames {
 static readonly Dictionary<string,string> Act=new Dictionary<string,string>(StringComparer.Ordinal){
  {"absorb","吸收"}, {"addBreak","破防"}, {"agiUp","赋予{[STATE_NAME]}"},
  {"aim","赋予{[STATE_NAME]}"}, {"attack","攻击"}, {"attraction","赋予{[STATE_NAME]}"},
  {"barrier","赋予{[STATE_NAME]}"}, {"berserk","赋予{[STATE_NAME]}"}, {"block","赋予{[STATE_NAME]}"},
  {"blockAttack","格挡攻击"}, {"blockOrder","赋予{[STATE_NAME]}"}, {"blockProtect","赋予{[STATE_NAME]}"},
  {"bossPower","赋予{[STATE_NAME]}"}, {"bossRegene","赋予{[STATE_NAME]}"}, {"concentration","赋予{[STATE_NAME]}"},
  {"copy","复制"}, {"covering","掩护"}, {"dexUp","赋予{[STATE_NAME]}"},
  {"domination","支配"}, {"doubleAction","再次行动"}, {"doubleFire","燃烧强化"},
  {"doublePoison","毒强化"}, {"doubleUp","赋予{[STATE_NAME]}"}, {"evading","赋予{[STATE_NAME]}"},
  {"fire","赋予{[STATE_NAME]}"}, {"formChange","形态变化"}, {"freeze","赋予{[STATE_NAME]}"},
  {"heal","回复"}, {"immortal","赋予{[STATE_NAME]}"}, {"kill","死亡"},
  {"killAttack","致命攻击"}, {"magUp","赋予{[STATE_NAME]}"}, {"maxHpUp","赋予{[STATE_NAME]}"},
  {"pain","赋予{[STATE_NAME]}"}, {"paralysis","赋予{[STATE_NAME]}"}, {"parry","赋予{[STATE_NAME]}"},
  {"petrifaction","赋予{[STATE_NAME]}"}, {"poison","赋予{[STATE_NAME]}"}, {"powerDown","弱化"},
  {"protect","赋予{[STATE_NAME]}"}, {"pull","拉近"}, {"rain","降雨"},
  {"rangeAttack","远程攻击"}, {"rangePlus","赋予{[STATE_NAME]}"}, {"regeneration","赋予{[STATE_NAME]}"},
  {"removeState","状态消除"}, {"repair","修理"}, {"run","逃跑"},
  {"spike","赋予{[STATE_NAME]}"}, {"spiritBomb","赋予{[STATE_NAME]}"}, {"stealAttack","夺取武器"},
  {"strUp","赋予{[STATE_NAME]}"}, {"strength","赋予{[STATE_NAME]}"}, {"summon","召唤"},
  {"ta","赋予{[STATE_NAME]}"}, {"teleport","传送"}, {"vulnerable","赋予{[STATE_NAME]}"},
 };
 static readonly Dictionary<string,string> Tgt=new Dictionary<string,string>(StringComparer.Ordinal){
  {"all","全体"}, {"allyAll","我方全体"}, {"choice","选择"},
  {"choiceAll","从全体中选择"}, {"choiceAlly","选择队友"}, {"choiceAllyAbsolute","选择队友"},
  {"choiceEnemy","选择敌人"}, {"enemy","敌人"}, {"enemyAll","敌方全体"},
  {"enemyBack","敌方后排"}, {"field","战场"}, {"lastDamaged","最后被攻击者"},
  {"myself","自身"}, {"nearAlly","最近的队友"}, {"otherAll","除自身外全体"},
  {"otherAllyAll","其他队友"}, {"partner","搭档"}, {"penetration","贯穿"},
  {"player","主角"}, {"random","随机"}, {"randomAlly","随机队友"},
  {"randomEnemy","随机敌人"},
 };
 static readonly Dictionary<string,string> St=new Dictionary<string,string>(StringComparer.Ordinal){
  {"Actionplus","行动增加"}, {"Agiup","AGI提升"}, {"Aim","狙击"},
  {"Alloutsupport","支援准备"}, {"Attraction","拉近"}, {"Barrier","结界"},
  {"Berserk","狂战士"}, {"Block","格挡"}, {"Blockisbreak","坚固"},
  {"Blockorder","分配格挡"}, {"Blockprotect","格挡保护"}, {"Bomb","炸弹"},
  {"Bosspower","力量"}, {"Bossregene","再生"}, {"Buffkiller","祭品"},
  {"Concentration","专注"}, {"Copy","模仿"}, {"Covering","掩护"},
  {"Curseofrage","诅咒：愤怒"}, {"Destroyer","诅咒：破坏者"}, {"Determination","决心"},
  {"Dexup","DEX提升"}, {"Domination","支配"}, {"Dontwintarget","杂兵"},
  {"Doubleup","双倍提升"}, {"Dropondamage","武器箱"}, {"Dropoutnextform3","潜能"},
  {"Evading","闪避"}, {"Fire","燃烧"}, {"Fission","分裂"},
  {"Freeze","冻结"}, {"Guarddownondamage","护甲剥落"}, {"Guilty","罪恶感"},
  {"Hesitate","迷惘"}, {"Hiderepeat","潜行"}, {"Immortal","暂时不死"},
  {"Immunedeath","死亡免疫"}, {"Knockback","击退"}, {"Magup","MAG提升"},
  {"Maxhpup","最大HP提升"}, {"Moverandomposx","游动"}, {"Pain","疼痛"},
  {"Paralysis","麻痹"}, {"Parry","招架"}, {"Petrifaction","石化"},
  {"Poison","中毒"}, {"Powerdown","弱化"}, {"Powerdownnextactionbydamage","受创次动弱化"},
  {"Powerdownondamage","受创弱化"}, {"Powerisbeforedamage","反击"}, {"Powerishp","体力"},
  {"Poweruponallydeath","血气"}, {"Powerupondamage","愤怒"}, {"Poweruponkill","亢奋"},
  {"Pray","祈祷"}, {"Priestrevive","暗黑祈祷"}, {"Promise","诅咒：约定"},
  {"Protect","保护"}, {"Rage","诅咒：愤怒"}, {"Rangeplus","范围扩大"},
  {"Reactguard","反应防御"}, {"Regeneration","再生"}, {"Reviver","顽强"},
  {"Royalcommand","王之号令"}, {"Selfcontradiction","自相矛盾"}, {"Sharedhealth","HP共享"},
  {"Sharedhealthmain","HP共享・主"}, {"Sharedhealthsub","HP共享・副"}, {"Slimefission","粘体分裂"},
  {"Spike","荆棘"}, {"Spiritbomb","魂爆"}, {"Stolencorpse","篡夺的尸体"},
  {"Strength","力量"}, {"Strup","STR提升"}, {"Villainesssummoncount","召唤弱化"},
  {"Vulnerable","脆弱"}, {"Weakpoint","弱点暴露"}, {"Weaponbuff","武器强化"},
 };
 static readonly Dictionary<string,string> Grp=new Dictionary<string,string>(StringComparer.Ordinal){
  {"Buff","强化状态"},{"Debuff","弱化状态"},{"ActionAttack","攻击行动"},{"ActionRecovery","回复行动"},
  {"ActionDefense","防御行动"},{"ActionBuff","强化行动"},{"ActionDebuff","弱化行动"},{"DefenseState","防御状态"},
  {"AttackUp","攻击提升"},{"Temporary","临时状态"},
 };
 static string Pick(Dictionary<string,string> map,string key){
  string v;
  return (key!=null&&map.TryGetValue(key,out v))?v:null;
 }
 static string LowerFirst(string s){
  if(String.IsNullOrEmpty(s))return s;
  return Char.ToLowerInvariant(s[0])+s.Substring(1);
 }
 public static string Action(string key){
  string v=Pick(Act,key);
  if(v!=null)return v;
  string s=key;
  if(s!=null&&s.StartsWith("Group_"))s=s.Substring(6);
  if(s!=null&&s.StartsWith("Action")){
   string tail=s.Substring(6);
   string t=Pick(Act,tail);
   if(t==null)t=Pick(Act,LowerFirst(tail));
   if(t!=null)return t+"行动";
  }
  return String.IsNullOrEmpty(key)?"":key;
 }
 public static string Option(string key){
  if(String.IsNullOrEmpty(key))return "";
  string s=key, note="";
  int br=s.IndexOf('[');
  if(br>=0){ note=FormatNote(s.Substring(br)); s=s.Substring(0,br); }
  int colon=s.IndexOf(':');
  if(colon>0)s=s.Substring(colon+1);
  if(s.StartsWith("Group_"))s=s.Substring(6);
  if(s.StartsWith("State_"))s=s.Substring(6);
  string v=Pick(Act,s);
  if(v==null)v=Pick(Grp,s);
  if(v==null)v=Pick(St,s);
  if(v==null)v=Pick(Tgt,s);
  if(v==null)v=s;
  return v+note;
 }
 static string FormatNote(string raw){
  string t=raw.Trim('[',']');
  int c=t.IndexOf(':');
  if(c>0){
   string k=t.Substring(0,c), v=t.Substring(c+1);
   if(k=="Max")return "（上限 "+v+"）";
   return "（"+k+" "+v+"）";
  }
  return "（"+t+"）";
 }
 public static string Target(string key){
  string v=Pick(Tgt,key);
  return v!=null?v:(String.IsNullOrEmpty(key)?"":key);
 }
 public static string State2(string key){
  if(String.IsNullOrEmpty(key))return "";
  string v=Pick(St,key);
  if(v!=null)return v;
  v=Pick(St,Char.ToUpperInvariant(key[0])+key.Substring(1));
  if(v!=null)return v;
  return "";
 }
 public static string State(string key){
  string v=Pick(St,key);
  return v!=null?v:(String.IsNullOrEmpty(key)?"":key);
 }
}

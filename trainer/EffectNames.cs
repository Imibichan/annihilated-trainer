using System;
using System.Collections.Generic;

// 由 词条字典.csv 生成：exEffect id -> 中文描述（含 {[EFFECT_VALUE]} 占位符）。
public static class EffectNames {
 static readonly Dictionary<string,string> Map=new Dictionary<string,string>(StringComparer.Ordinal){
  {"AddAction","额外执行{[ACTION_OPTION]}{[EFFECT_VALUE]}->{[TARGET_OPTION]}"},
  {"absorbDamageByLimit","吸收伤害（上限：{[EFFECT_VALUE]}）"},
  {"addPowerAndState","效果提升 {[EFFECT_VALUE]}，并赋予1层 {[EFFECT_OPTION]} 状态"},
  {"addPowerBySelfState","自身{[EFFECT_OPTION]}的总值×{[EFFECT_VALUE]}，效果将相应提升"},
  {"addPowerByTargetState","目标的{[EFFECT_OPTION]}总值×{[EFFECT_VALUE]}，效果将相应提升"},
  {"addPowerIfTargetState","目标处于 {[EFFECT_OPTION]} 状态时，效果提升 {[EFFECT_VALUE]}"},
  {"addPowerIfTargetStateMulti","目标每处于一种{[EFFECT_OPTION]}状态，效果提升{[EFFECT_VALUE]}"},
  {"addPowerPerTargetState","目标每处于一种{[EFFECT_OPTION]}状态，效果提升{[EFFECT_VALUE]}"},
  {"addValueByDamage","累积所受伤害的{[EFFECT_OPTION]}%，提升效果。使用后或战斗结束后重置"},
  {"autoLostAfterTurn","{[EFFECT_OPTION]}回合后将被丢弃"},
  {"autoPlayOnEnemyDeath","敌人倒下时自动触发"},
  {"autoPlayOnTurn","回合开始时自动发动"},
  {"boostPower","效果变为 {[EFFECT_VALUE]} 倍"},
  {"boostStateEffect","承受{[EFFECT_OPTION]}效果的{[EFFECT_VALUE]}倍"},
  {"boostTargetState","将目标的 {[EFFECT_OPTION]} 变为 {[EFFECT_VALUE]}%"},
  {"canCursorOperation","可左右移动光标进行操作"},
  {"canFrontBackUse","回合内可无限使用"},
  {"canGoOutWay","消耗1点使用次数，前往原本无法通行的路径。"},
  {"canStealWithoutBreaking","这把武器可以夺取敌人的道具"},
  {"canUse","可使用"},
  {"cantStealItem","无法夺取武器/无法致命"},
  {"cantUse","无法使用"},
  {"changeActionTarget","将效果的目标更改为{[EFFECT_OPTION]}"},
  {"changeActionTypeOnTurn","每回合武器效果变化"},
  {"clearTargetStates","移除目标身上的所有{[EFFECT_OPTION]}"},
  {"consumeCurseToGainState","使用时，最多消耗{[EFFECT_VALUE]}点诅咒，并获得其两倍的{[STATE_OPTION]}"},
  {"convertSelfStates","将自己的所有{[EFFECT_OPTION]}转换为{[DESTINATION]}"},
  {"convertSelfStatesByLimit","将自身的{[EFFECT_OPTION]}转换为{[DESTINATION]}，合计最多{[EFFECT_VALUE]}"},
  {"convertSelfStatesToTarget","消耗自身的{[EFFECT_OPTION]}并转换为{[DESTINATION]}分配给目标，消耗总量最多为{[EFFECT_VALUE]}"},
  {"convertTargetStates","将目标的所有{[EFFECT_OPTION]}转换为{[DESTINATION]}"},
  {"convertTargetStatesByLimit","将目标的{[EFFECT_OPTION]}转换为{[DESTINATION]}，合计最多{[EFFECT_VALUE]}"},
  {"copyStuckedItemActionSet","◆敌人专用◆"},
  {"cureBadStates","治愈{[Group_Debuff]}"},
  {"cursorRepeat","光标反复 {[EFFECT_VALUE]} 次"},
  {"decreaseEnemyPlusStateBeforeAction","攻击前，使目标的{[Group_Buff]}降低{[EFFECT_VALUE]}"},
  {"decreaseEnemyPlusStateOnHit","对受到伤害的目标，减少其{[EFFECT_VALUE]}点{[Group_Buff]}"},
  {"decreasePlayerSanity","{[PLAYER_NAME]}的理智值下降。"},
  {"defeatEffectBoost","击败敌人时，效果每次 +{[EFFECT_VALUE]}%（剩余{[REMAINING_COUNT]}次）"},
  {"divideTargetBlock","将目标{[STATE_BLOCK]}减半"},
  {"dontLossAttackCountIfGaugeHit","攻击命中时不消耗攻击次数"},
  {"dontLossConcentration","不消耗专注"},
  {"dontLossUseLimit","不消耗使用次数"},
  {"dontUseTurn","使用时不消耗回合数"},
  {"dualCursor","光标变为两个"},
  {"finalHitPowerUpByHitCount","攻击全命中时，最后一击威力为命中总次数x {[EFFECT_VALUE]} 倍"},
  {"finishVillainessBattle","反派千金所执着之物。一旦被破坏……"},
  {"firstHitPowerUp","首次命中攻击的效果变为{[EFFECT_VALUE]}倍，未命中无效"},
  {"gainEffectByEnemyPlannedValue","获得目标预定效果数值{[EFFECT_VALUE]}%的{[EFFECT_OPTION]}（每个目标限1次）"},
  {"gainRandomState","从{[EFFECT_OPTION]}中随机获得{[EFFECT_VALUE]}"},
  {"gainState","受到 {[EFFECT_VALUE]} 的 {[EFFECT_OPTION]}"},
  {"gainStateByBrokenItemCountOnTurnStart","战斗中每回合，获得等同于本场战斗已破坏物品数×{[EFFECT_VALUE]}的{[STATE_OPTION]}"},
  {"gainStateByDamage","获得所造成伤害{[EFFECT_VALUE]}%的{[EFFECT_OPTION]}"},
  {"gainStateByTargetState","获得相当于目标{[STATE_OPTION]}{[EFFECT_VALUE]}倍的{[EFFECT_OPTION]}"},
  {"gaugeEasymode","光标速度减慢"},
  {"gaugeEasymodeFreeCursor","命中率提升"},
  {"gaugeHardmode","光标速度加快"},
  {"gaugeHardmodeFreeCursor","命中率降低"},
  {"gaugeRandomPos","敌人槽位随机变化"},
  {"giveRandomState","从{[EFFECT_OPTION]}中随机选择一种，并以{[EFFECT_VALUE]}的数值对目标施加该状态"},
  {"healMhpOverBlock","回复时，超出最大HP部分转为格挡"},
  {"healOnKill","击败敌人时回复 {[EFFECT_VALUE]}"},
  {"hitRateBonus","命中率+{[EFFECT_VALUE]}%"},
  {"hitRateBonusStealWeaponOnly","仅限致命攻击，命中率+{[EFFECT_VALUE]}%"},
  {"hpSacrificeAtk","使用时，消耗{[EFFECT_VALUE]}%最大HP，增加等量攻击效果"},
  {"idleTurnAttackBoost","战斗中未使用此武器的回合数，会增加此武器的攻击次数（最多{[EFFECT_OPTION]}次。目前：+{[PROPERTY_chargedIdleTurnBoost]}次）"},
  {"ignoreBlock","无视目标{[STATE_Block]}"},
  {"ignoreBlockByLimit","无视目标格挡（上限：{[EFFECT_VALUE]}）"},
  {"ignoreStateEffects","无视目标{[EFFECT_OPTION]}"},
  {"ignoreStateEffectsSelf","无视自身{[EFFECT_OPTION]}"},
  {"increaseAttackCount","攻击次数增加{[EFFECT_VALUE]}"},
  {"increaseCursorWidth","光标范围扩大"},
  {"increaseDamage","伤害量增加 {[EFFECT_VALUE]}"},
  {"increaseDamageBreakPower","造成伤害时，敌人破防进度减少效果 {[EFFECT_VALUE]} 倍"},
  {"increaseDamageIfMinusOtherLimit","使用此道具时，可选择其他武器，消耗其剩余使用次数以增加{[EFFECT_VALUE]}伤害"},
  {"increasePowerByHitCount","每命中一次，威力提升{[EFFECT_VALUE]}<size=75%>(上限：{[EFFECT_OPTION]})</size>"},
  {"increasePowerByTargetCount","根据目标数量，威力提升{[EFFECT_VALUE]}"},
  {"inheritBrokenWeaponAbility","此武器继承最近一件损坏武器的能力"},
  {"knockBack","可击飞敌人"},
  {"lostHpBeforeUse","使用前HP减少 {[EFFECT_VALUE]}"},
  {"mageBuffExplain","下回合开始时，为{[PLAYER_NAME]}赋予{[STATE_STRENGTH]}+5和{[STATE_ACTION_PLUS]}+1。若魔法师在待机状态下受到伤害，则不会触发。"},
  {"magicCooldown","冷却时间：{[MAGIC_COOLDOWN]} 回合后可使用"},
  {"metamolize","每回合随机变为其他道具效果"},
  {"minusLimitByAttackHitNum","此道具的使用次数，会随命中次数消耗。"},
  {"nonplannedAttackHitBoost","命中不打算攻击的敌人时，效果变为{[EFFECT_VALUE]}倍"},
  {"oppositeSideCursor","光标也会从另一侧出现"},
  {"plannedAttackHitBoost","命中即将发起攻击的敌人时，效果变为{[EFFECT_VALUE]}倍"},
  {"powerIsHp","武器数值变为当前HP的 {[EFFECT_VALUE]}%"},
  {"preventItemBreak","防止该物品损坏{[EFFECT_VALUE]}次"},
  {"priestFinalWeaponProtect","此武器在时机到来之前无法破坏"},
  {"randomMoveOnHit","将敌人击飞至随机位置"},
  {"rebirthAndAddPowerOnBreak","此武器损坏时，生成相同武器且效果提升 {[EFFECT_VALUE]}（限1次）"},
  {"removeTargetStates","使目标的各项{[EFFECT_OPTION]}分别减少{[EFFECT_VALUE]}"},
  {"repeatActionSet","重复发动{[EFFECT_VALUE]}次"},
  {"replaceActionType","将{[EFFECT_OPTION]}的效果作为{[DESTINATION]}，对{[TARGET_OPTION]}发动"},
  {"scaleTargetPlannedActions","将目标预定的{[EFFECT_OPTION]}效果调整为{[EFFECT_VALUE]}%"},
  {"scaleTargetPlannedActionsAll","将目标所有预定行动的效果乘以{[EFFECT_VALUE]}%"},
  {"stateEnemyAllOnMiss","攻击失误时，使敌全体附加{[EFFECT_VALUE]}层 {[EFFECT_OPTION]} 状态"},
  {"stealTargetStates","从目标处夺取{[EFFECT_OPTION]}，合计最多{[EFFECT_VALUE]}"},
  {"stealTargetStatesEach","从目标处分别夺取各项{[EFFECT_OPTION]}，每项最多{[EFFECT_VALUE]}"},
  {"stealWeaponOnKill","击败敌人时，夺取武器"},
  {"stealWeaponOnKillReduceLimit","击败敌人时夺取武器，使用次数变为{[EFFECT_VALUE]}倍"},
  {"stopGaugeOnSteal","光标会在可盗取武器的进度条处瞬间停留"},
  {"summonDeadEnemy","召唤最近击败的普通敌人：{[EFFECT_OPTION]}"},
  {"summonGolemWithItemEffectOnBreak","召唤一个能使用该物品普通效果的魔像"},
  {"summonPositions","◆敌人专用◆"},
  {"summonTarget","召唤目标：{[EFFECT_OPTION]}"},
  {"surviveFatalDamageOnItemBreak","{[playerName]}即将死亡时，改为破坏该物品并以1点HP存活"},
  {"transferBadStatesOnHit","攻击命中时，将所有负面状态转移给目标"},
  {"transferSelfStates","消耗自身的{[EFFECT_OPTION]}并转移给目标，消耗总量最多为{[EFFECT_VALUE]}"},
  {"updateValueOnDamage","战斗中受到伤害时，以伤害量覆盖武器数值"},
  {"upgradeOnKill","击败敌人时升级"},
  {"upgradePowerOnBreakItem","其他道具破坏时，此道具效果提升{[EFFECT_VALUE]}"},
  {"upgradeTo","升级对象：{[EFFECT_OPTION]}"},
  {"warriorFinalStopBattleCard","结束这场战斗"},
  {"weaponStealBoost","进行武器夺取攻击时，效果变为{[EFFECT_VALUE]}倍"},
 };
 public static string Of(string id){string s;if(id!=null&&Map.TryGetValue(id,out s))return s;return id;}
 static bool Plain(string v){
  if(String.IsNullOrEmpty(v))return true;
  foreach(char c in v)if(!(Char.IsDigit(c)||c=='.'||c=='-'))return false;
  return true;
 }
 public static string Render(string id,string value,string option,int condition){
  string s=Of(id);
  if(s==null)s="";
  string[] opts=(option==null||option.Length==0)?new string[0]:option.Split('|');
  string first=opts.Length>0?opts[0]:"";
  string second=opts.Length>1?opts[1]:"";
  string left=first, right="";
  int arrow=first.IndexOf("=>");
  if(arrow>0){left=first.Substring(0,arrow);right=first.Substring(arrow+2);}
  bool allGroups=opts.Length>1;
  foreach(string o in opts)if(!o.StartsWith("Group_")){allGroups=false;break;}
  string optText;
  if(allGroups){
   var parts=new List<string>();
   foreach(string o in opts)parts.Add(TermNames.Option(o));
   optText=String.Join("/",parts.ToArray());
  }else optText=TermNames.Option(left);
  string v=value==null?"":value;
  if(id=="scaleTargetPlannedActions"){
   double d;
   if(Double.TryParse(v,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out d))
    v=(d*100).ToString("0.#");
  }
  if(!Plain(v))v="["+v+"]";
  s=s.Replace("{[EFFECT_VALUE]}",v);
  s=s.Replace("{[ACTION_VALUE]}",v);
  s=s.Replace("{[PROP_VALUE]}",v);
  s=s.Replace("{[EFFECT_OPTION]}",optText);
  s=s.Replace("{[ACTION_OPTION]}",TermNames.Option(left));
  s=s.Replace("{[OPTION]}",TermNames.Option(left));
  s=s.Replace("{[STATE_OPTION]}",TermNames.Option(left));
  s=s.Replace("{[DESTINATION]}",TermNames.Option(right));
  s=s.Replace("{[TARGET_OPTION]}",TermNames.Option(second));
  s=s.Replace("{[STATE_NAME]}",TermNames.State2(left));
  s=s.Replace("->","→");
  s=System.Text.RegularExpressions.Regex.Replace(s,@"\{\[[A-Za-z_]+\]\}","");
  if(condition==45)s="破坏时："+s;
  return s;
 }
}

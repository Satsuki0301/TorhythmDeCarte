using UnityEngine;
using System.Collections;

///
/// !!! Machine generated code !!!
/// !!! DO NOT CHANGE Tabs to Spaces !!!
/// 
[System.Serializable]
public class EnemyData
{
  [SerializeField]
  string enemyid;
  public string Enemyid { get {return enemyid; } set { this.enemyid = value;} }
  
  [SerializeField]
  string enemyname;
  public string Enemyname { get {return enemyname; } set { this.enemyname = value;} }
  
  [SerializeField]
  int hp;
  public int Hp { get {return hp; } set { this.hp = value;} }
  
  [SerializeField]
  int attack;
  public int Attack { get {return attack; } set { this.attack = value;} }
  
  [SerializeField]
  int debuff;
  public int Debuff { get {return debuff; } set { this.debuff = value;} }
  
  [SerializeField]
  string image;
  public string Image { get {return image; } set { this.image = value;} }
  
  [SerializeField]
  int test;
  public int Test { get {return test; } set { this.test = value;} }
  
}
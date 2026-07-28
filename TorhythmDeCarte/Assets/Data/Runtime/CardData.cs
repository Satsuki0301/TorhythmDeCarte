using UnityEngine;
using System.Collections;

///
/// !!! Machine generated code !!!
/// !!! DO NOT CHANGE Tabs to Spaces !!!
/// 
[System.Serializable]
public class CardData
{
  [SerializeField]
  int cardid;
  public int Cardid { get {return cardid; } set { this.cardid = value;} }
  
  [SerializeField]
  string cardtype;
  public string Cardtype { get {return cardtype; } set { this.cardtype = value;} }
  
  [SerializeField]
  string subtype;
  public string Subtype { get {return subtype; } set { this.subtype = value;} }
  
  [SerializeField]
  int rhythmlevel;
  public int Rhythmlevel { get {return rhythmlevel; } set { this.rhythmlevel = value;} }
  
  [SerializeField]
  int maxattack;
  public int Maxattack { get {return maxattack; } set { this.maxattack = value;} }
  
  [SerializeField]
  int minattack;
  public int Minattack { get {return minattack; } set { this.minattack = value;} }
  
  [SerializeField]
  int cost;
  public int Cost { get {return cost; } set { this.cost = value;} }
  
  [SerializeField]
  string rarity;
  public string Rarity { get {return rarity; } set { this.rarity = value;} }
  
}
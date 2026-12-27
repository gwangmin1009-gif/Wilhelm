using UnityEngine;
namespace Nightwire {
[CreateAssetMenu(menuName="Nightwire/Balance")]
public sealed class Tuning:ScriptableObject { public Rules rules=new Rules(); }
}
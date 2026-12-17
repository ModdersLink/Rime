///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>BloodMoneyScoringHandlerData, in Havana.</summary>
public interface IBloodMoneyScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	float DepositAssistRadius { get; set; }
	/// <summary>In Havana.</summary>
	float VaultDefenderRadius { get; set; }
	/// <summary>In Havana.</summary>
	float VaultMoneyExcessPercentage { get; set; }
}

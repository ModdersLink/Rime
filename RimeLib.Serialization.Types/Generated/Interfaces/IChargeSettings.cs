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

/// <summary>ChargeSettings, in Havana, Warsaw.</summary>
public interface IChargeSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float AllowedToChargeDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> ChargeCoverQuery { get; set; }
	/// <summary>In Havana.</summary>
	float LostVisibilityTimeout { get; set; }
	/// <summary>In Havana.</summary>
	float MinCoverTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMoveSettings> MoveSettings { get; set; }
}

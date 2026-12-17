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

/// <summary>LocalWindForceConeEntityData, in Havana, Warsaw.</summary>
public interface ILocalWindForceConeEntityData : ILocalWindForceEntityBaseData
{
	/// <summary>In Havana, Warsaw.</summary>
	float ConeInnerAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ConeOuterAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InnerRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OuterRadius { get; set; }
}

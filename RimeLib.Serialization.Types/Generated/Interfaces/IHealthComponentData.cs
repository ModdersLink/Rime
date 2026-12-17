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

/// <summary>HealthComponentData, in Havana, Venice, Warsaw.</summary>
public interface IHealthComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	float Health { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMaterialContainerPair> MaterialPair { get; set; }
}

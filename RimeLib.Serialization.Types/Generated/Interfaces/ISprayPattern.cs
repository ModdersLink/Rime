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

/// <summary>SprayPattern, in Havana, Warsaw.</summary>
public interface ISprayPattern : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float AreaHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AreaWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SweepTimePitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SweepTimeYaw { get; set; }
}

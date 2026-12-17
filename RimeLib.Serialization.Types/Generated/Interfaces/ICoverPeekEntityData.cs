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

/// <summary>CoverPeekEntityData, in Havana, Warsaw.</summary>
public interface ICoverPeekEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	ICoverPeekBinding Binding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DetectDistanceForward { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DetectDistanceHorizontal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HorizEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OverEnabled { get; set; }
}

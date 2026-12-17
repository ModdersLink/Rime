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

/// <summary>BFPlayerFilterExtEntityData, in Warsaw.</summary>
public interface IBFPlayerFilterExtEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	RefArray<IAwardData> Awards { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> Consumables { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForwardToSpectators { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> Licenses { get; set; }
}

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

/// <summary>ConnectivityEntityData, in Warsaw.</summary>
public interface IConnectivityEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	List<int> BreakableModelEventIds { get; set; }
	/// <summary>In Warsaw.</summary>
	float BreakableModelExtraRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IBreakablePartToStaticEntityPart> BreakablePartToStaticModelPartArray { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	List<int> StaticModelEventIds { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> StaticModelFirstIndices { get; set; }
	/// <summary>In Warsaw.</summary>
	List<IStaticModelToBreakableParts> StaticModelToBreakablePartsArray { get; set; }
}

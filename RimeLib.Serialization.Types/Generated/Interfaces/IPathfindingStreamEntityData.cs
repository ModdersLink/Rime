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

/// <summary>PathfindingStreamEntityData, in Warsaw.</summary>
public interface IPathfindingStreamEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	bool Autoload { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPathfindingBlobAsset> PathfindingBlobs { get; set; }
}

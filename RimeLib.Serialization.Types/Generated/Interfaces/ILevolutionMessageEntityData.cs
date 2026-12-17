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

/// <summary>LevolutionMessageEntityData, in Warsaw.</summary>
public interface ILevolutionMessageEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	string LevolutionId { get; set; }
	/// <summary>In Warsaw.</summary>
	LevolutionType LevolutionType { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform WorldPosition { get; set; }
}

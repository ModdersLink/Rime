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

/// <summary>FbProxyControllerEntityData, in Havana, Warsaw.</summary>
public interface IFbProxyControllerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AlwaysClearEntitySpaceWhenInScenario { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int AnimationEntitySpacePriority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IFbProxyControllerEntityBinding CannedAnimBinding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef PointerGameState { get; set; }
}

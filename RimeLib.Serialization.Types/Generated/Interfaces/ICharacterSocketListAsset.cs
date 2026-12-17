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

/// <summary>CharacterSocketListAsset, in Venice, Warsaw.</summary>
public interface ICharacterSocketListAsset : IAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ISocketData> GameplaySockets { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<ISocketData> RigidVisualSockets { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<ISocketData> SkinnedVisualSockets { get; set; }
}

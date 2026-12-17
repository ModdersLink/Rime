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

/// <summary>CharacterAnimationSpaceEntityData, in Venice, Warsaw.</summary>
public interface ICharacterAnimationSpaceEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef SpacePositionGS { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef SpaceRotationGS { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WarpAnimationBlendTime { get; set; }
}

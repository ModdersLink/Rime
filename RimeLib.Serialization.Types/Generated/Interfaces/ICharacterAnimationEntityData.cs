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

/// <summary>CharacterAnimationEntityData, in Venice, Warsaw.</summary>
public interface ICharacterAnimationEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef Controller { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	LinearTransform EntitySpaceTransform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RestoreControllerOnFinish { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TrackLength { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WarpAnimationBlendTime { get; set; }
}

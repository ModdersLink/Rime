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

/// <summary>AutoAimData, in Venice, Warsaw.</summary>
public interface IAutoAimData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 AutoAimInnerBoxExtends { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 AutoAimInnerBoxOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 AutoAimOuterBoxExtends { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 AutoAimOuterBoxOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CharacterPoseType PoseType { get; set; }
}

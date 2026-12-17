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

/// <summary>MissileUnguidedData, in Havana, Venice, Warsaw.</summary>
public interface IMissileUnguidedData : IEbxSerializable
{
	Vec2 StaticPosition { get; set; }
	Vec2 TargetPositionOffset { get; set; }
	bool UseStaticPosition { get; set; }
	bool UseTargetPosition { get; set; }
}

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

/// <summary>DebugTextEntityData, in Havana, Venice, Warsaw.</summary>
public interface IDebugTextEntityData : ISpatialEntityData
{
	bool Centered { get; set; }
	string DebugText { get; set; }
	bool DepthTest { get; set; }
	Realm Realm { get; set; }
	float Scale { get; set; }
	bool ScaleWithDistance { get; set; }
	Vec3 TextColor { get; set; }
	bool Visible { get; set; }
}

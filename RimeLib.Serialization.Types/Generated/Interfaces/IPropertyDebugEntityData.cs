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

/// <summary>PropertyDebugEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPropertyDebugEntityData : IEntityData
{
	bool BoolValue { get; set; }
	bool DefaultVisible { get; set; }
	float FloatValue { get; set; }
	int IntValue { get; set; }
	bool Multiline { get; set; }
	Realm Realm { get; set; }
	Vec2 ScreenPosition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowTransformCoordinates { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowTransformInWorld { get; set; }
	string StringValue { get; set; }
	Vec3 TextColor { get; set; }
	float TextScale { get; set; }
	LinearTransform TransformValue { get; set; }
	string ValuePrefix { get; set; }
	Vec2 Vec2Value { get; set; }
	Vec3 Vec3Value { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 WorldPosition { get; set; }
}

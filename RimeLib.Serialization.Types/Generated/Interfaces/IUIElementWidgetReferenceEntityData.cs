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

/// <summary>UIElementWidgetReferenceEntityData, in Havana, Warsaw.</summary>
public interface IUIElementWidgetReferenceEntityData : ILogicReferenceObjectData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float Alpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementAnchor Anchor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string CodeAccessIdentifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor Color { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementRectExpansion Expansion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementInclusionSettings InclusionSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string InstanceName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint InstanceNameHash { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UILayoutMode LayoutMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementOffset Offset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementOffset Position { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 PositionOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 RotationOffset { get; set; }
	/// <summary>In Havana.</summary>
	float Scale { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ScaleAnchor { get; set; }
	/// <summary>In Havana.</summary>
	bool ScaleAnchorScreenRelative { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementSize Size { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementTransform UIElementTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseElementSize { get; set; }
}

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

/// <summary>UIScreenRenderEntityData, in Havana, Warsaw.</summary>
public interface IUIScreenRenderEntityData : ILogicReferenceObjectData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float BlueprintAlpha { get; set; }
	/// <summary>In Havana.</summary>
	float BlueprintScale { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 BlueprintScaleAnchor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CenterScreen { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableDepthCulling { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputBoolProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputEvents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputFloatProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputIntProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputStringProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputTransformProperties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputVec3Properties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputVec4Properties { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> OutputEvents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIScreenProjectionMode ProjectionMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIScreenRenderingPass RenderPass { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int RenderToRootView { get; set; }
	/// <summary>In Warsaw.</summary>
	float Scale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUICppScreenData> ScreenData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int UpdateOrder { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseGameViewProjection { get; set; }
	/// <summary>In Havana.</summary>
	float WorldScale { get; set; }
}

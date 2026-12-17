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

/// <summary>UIWidgetEntityData, in Havana, Warsaw.</summary>
public interface IUIWidgetEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	UIElementBlendType BlendType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> InputEvents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUIElementLayerEntityData> Layers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementSize Size { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUITextureMappingAsset> TextureMappings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUICompareDataSource VisibilityDataSource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Visible { get; set; }
}

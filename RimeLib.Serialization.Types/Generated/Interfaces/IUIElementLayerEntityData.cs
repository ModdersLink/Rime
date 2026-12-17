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

/// <summary>UIElementLayerEntityData, in Havana, Warsaw.</summary>
public interface IUIElementLayerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IGameObjectData> Elements { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementInclusionSettings InclusionSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LayerName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUICompareDataSource VisibilityDataSource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Visible { get; set; }
}

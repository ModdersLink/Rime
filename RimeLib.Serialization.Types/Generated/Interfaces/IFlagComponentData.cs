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

/// <summary>FlagComponentData, in Havana, Venice, Warsaw.</summary>
public interface IFlagComponentData : IComponentData
{
	/// <summary>In Havana.</summary>
	List<IFlagAttachData> AttachData { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawModel { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IObjectBlueprint> Flag_Team1 { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IObjectBlueprint> Flag_Team2 { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform TransformOverride { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseTransformOverride { get; set; }
}

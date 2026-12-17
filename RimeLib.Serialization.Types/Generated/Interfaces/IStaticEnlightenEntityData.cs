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

/// <summary>StaticEnlightenEntityData, in Havana, Venice, Warsaw.</summary>
public interface IStaticEnlightenEntityData : IEnlightenEntityData
{
	CtrRef<IEnlightenDataAsset> DynamicEnlightenData { get; set; }
	CtrRef<IStaticEnlightenData> EnlightenData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IObjectBlueprint> VisualEnvironment { get; set; }
}

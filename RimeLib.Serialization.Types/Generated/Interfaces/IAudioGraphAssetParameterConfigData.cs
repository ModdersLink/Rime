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

/// <summary>AudioGraphAssetParameterConfigData, in Havana, Warsaw.</summary>
public interface IAudioGraphAssetParameterConfigData : IAudioGraphParameterConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAsset> Asset { get; set; }
}

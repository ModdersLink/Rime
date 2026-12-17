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

/// <summary>DecalEntityData, in Havana, Venice, Warsaw.</summary>
public interface IDecalEntityData : ISpatialEntityData
{
	IDecalAtlasTile AtlasTile { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	sbyte MaterialIndex { get; set; }
	bool Projected { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Shader { get; set; }
}

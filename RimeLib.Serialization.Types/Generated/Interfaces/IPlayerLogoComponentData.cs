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

/// <summary>PlayerLogoComponentData, in Havana, Warsaw.</summary>
public interface IPlayerLogoComponentData : IShaderParameterComponentData, IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	PlayerDefaultLogoType DefaultLogoType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> DefaultTexture { get; set; }
}

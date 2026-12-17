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

/// <summary>CustomizedMaterialData, in Venice.</summary>
public interface ICustomizedMaterialData : IDataContainer
{
	/// <summary>In Venice.</summary>
	RefArray<IUnlockableColorCollection> ColorParameters { get; set; }
	/// <summary>In Venice.</summary>
	List<string> MaterialNames { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IUnlockableTextureCollection> TextureParameters { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IUnlockableTextureSliceCollection> TextureSliceParameters { get; set; }
}

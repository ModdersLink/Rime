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

/// <summary>UITextureMappingOutputEntry, in Havana, Warsaw.</summary>
public interface IUITextureMappingOutputEntry : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string Id { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 Max { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 Min { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Streaming { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> Texture { get; set; }
}

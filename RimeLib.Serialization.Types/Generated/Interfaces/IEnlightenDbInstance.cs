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

/// <summary>EnlightenDbInstance, in Venice.</summary>
public interface IEnlightenDbInstance : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	GUID CacheKey { get; set; }
	/// <summary>In Venice.</summary>
	string EnlightenMeshName { get; set; }
	/// <summary>In Venice.</summary>
	uint GeometryId { get; set; }
	/// <summary>In Venice.</summary>
	string GuidString { get; set; }
	/// <summary>In Venice.</summary>
	List<ulong> InstanceAlbedos { get; set; }
	/// <summary>In Venice.</summary>
	string MeshAsset { get; set; }
	/// <summary>In Venice.</summary>
	string ObjectVariation { get; set; }
	/// <summary>In Venice.</summary>
	float PixelSize { get; set; }
	/// <summary>In Venice.</summary>
	uint UvSizeX { get; set; }
	/// <summary>In Venice.</summary>
	uint UvSizeY { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 UvTransform { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 UvTranslation { get; set; }
	/// <summary>In Venice.</summary>
	AxisAlignedBox WorldBoundingbox { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform WorldTransform { get; set; }
}

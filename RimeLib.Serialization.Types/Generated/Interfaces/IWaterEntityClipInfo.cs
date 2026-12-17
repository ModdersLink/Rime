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

/// <summary>WaterEntityClipInfo, in Havana, Warsaw.</summary>
public interface IWaterEntityClipInfo : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ClipFaceEast { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClipFaceNorth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClipFaceSouth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClipFaceWest { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enable { get; set; }
}

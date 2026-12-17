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

/// <summary>OffsetInfo, in Warsaw.</summary>
public interface IOffsetInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string AssetName { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Offset { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Size { get; set; }
}

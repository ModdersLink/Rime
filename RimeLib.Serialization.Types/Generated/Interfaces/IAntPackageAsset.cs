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

/// <summary>AntPackageAsset, in Venice.</summary>
public interface IAntPackageAsset : IAsset
{
	/// <summary>In Venice.</summary>
	uint ChunkSize { get; set; }
	/// <summary>In Venice.</summary>
	AntPackagingType PackagingType { get; set; }
	/// <summary>In Venice.</summary>
	GUID StreamingGuid { get; set; }
	/// <summary>In Venice.</summary>
	string Win32FileName { get; set; }
	/// <summary>In Venice.</summary>
	string XePs3FileName { get; set; }
}

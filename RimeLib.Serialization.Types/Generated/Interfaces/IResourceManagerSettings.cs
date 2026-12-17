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

/// <summary>ResourceManagerSettings, in Venice, Warsaw.</summary>
public interface IResourceManagerSettings : ISystemSettings
{
	/// <summary>In Venice, Warsaw.</summary>
	bool BundleProfilingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int CasBundleDecompressBufferCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int CasBundleDecompressBufferSizeKb { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int CasBundleReadBufferSizeKb { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SPUDecompressEnable { get; set; }
}

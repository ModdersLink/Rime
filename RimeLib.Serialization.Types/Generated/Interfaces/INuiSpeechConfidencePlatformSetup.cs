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

/// <summary>NuiSpeechConfidencePlatformSetup, in Warsaw.</summary>
public interface INuiSpeechConfidencePlatformSetup : IAsset
{
	/// <summary>In Warsaw.</summary>
	CtrRef<INuiSpeechConfidencePlatformSetupEntry> Entry { get; set; }
}

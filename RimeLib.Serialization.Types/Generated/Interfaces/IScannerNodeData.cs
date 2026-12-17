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

/// <summary>ScannerNodeData, in Havana.</summary>
public interface IScannerNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Distance { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ScannerActive { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Zoom { get; set; }
}

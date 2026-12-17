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

/// <summary>VoiceOverGlobalNodeConfigData, in Warsaw.</summary>
public interface IVoiceOverGlobalNodeConfigData : IVoiceOverNodeConfigData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IVoiceOverNamedValue> Field { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IVoiceOverObject> Object { get; set; }
}

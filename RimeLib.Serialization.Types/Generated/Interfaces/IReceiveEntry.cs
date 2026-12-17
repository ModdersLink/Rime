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

/// <summary>ReceiveEntry, in Havana, Venice, Warsaw.</summary>
public interface IReceiveEntry : IAudioGraphNodePortGroup
{
	IAudioGraphNodePort Out { get; set; }
	float Parameter { get; set; }
	float SavedValue { get; set; }
	CtrRef<IAudioGraphParameter> Source { get; set; }
}

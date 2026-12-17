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

/// <summary>PlatformAimAssistData, in Warsaw.</summary>
public interface IPlatformAimAssistData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoldierAimAssistData> AimAssistData { get; set; }
	/// <summary>In Warsaw.</summary>
	GamePlatform Platform { get; set; }
}

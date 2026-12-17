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

/// <summary>PlatformProjectId, in Warsaw.</summary>
public interface IPlatformProjectId : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	GamePlatform Platform { get; set; }
	/// <summary>In Warsaw.</summary>
	string ProjectId { get; set; }
}

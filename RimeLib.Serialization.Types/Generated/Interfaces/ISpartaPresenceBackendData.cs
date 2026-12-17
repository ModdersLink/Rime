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

/// <summary>SpartaPresenceBackendData, in Warsaw.</summary>
public interface ISpartaPresenceBackendData : IPresenceBackendData
{
	/// <summary>In Warsaw.</summary>
	List<ISpartaPs4Service> Services { get; set; }
}

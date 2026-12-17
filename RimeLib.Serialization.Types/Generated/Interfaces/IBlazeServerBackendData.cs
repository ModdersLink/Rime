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

/// <summary>BlazeServerBackendData, in Havana, Venice, Warsaw.</summary>
public interface IBlazeServerBackendData : IServerBackendData
{
	IOnlineEnvironmentConsoleUrl ConfigUrl { get; set; }
	IBlazeCreateGameParameters CreateParameters { get; set; }
}

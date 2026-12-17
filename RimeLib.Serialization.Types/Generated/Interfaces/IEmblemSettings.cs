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

/// <summary>EmblemSettings, in Warsaw.</summary>
public interface IEmblemSettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	IPlatformScalableInt EmblemSize { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enable { get; set; }
}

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

/// <summary>DebugComponentData, in Venice, Warsaw.</summary>
public interface IDebugComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> DebugTexture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Fullscreen { get; set; }
	/// <summary>In Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
}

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

/// <summary>SpartaAudioEffectsAsset, in Warsaw.</summary>
public interface ISpartaAudioEffectsAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> ClickSound { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> MenuClosedSound { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> MenuOpenedSound { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> MouseOverSound { get; set; }
}

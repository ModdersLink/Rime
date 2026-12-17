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

/// <summary>PlayVideoEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPlayVideoEntityData : IEntityData
{
	bool AllowSkip { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawInWidget { get; set; }
	bool KeepBlackScreen { get; set; }
	CtrRef<IMovieTextureAsset> Movie { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NetworkStreamingUrl { get; set; }
	/// <summary>In Havana.</summary>
	bool PreventAudioFromStreaming { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string VideoIdentifier { get; set; }
}

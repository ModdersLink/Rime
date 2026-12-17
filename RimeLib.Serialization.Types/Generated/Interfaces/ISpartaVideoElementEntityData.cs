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

/// <summary>SpartaVideoElementEntityData, in Warsaw.</summary>
public interface ISpartaVideoElementEntityData : IUIElementEntityData
{
	/// <summary>In Warsaw.</summary>
	bool KeepAspectRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	bool KeepBlackScreen { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Loop { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IMovieTextureAsset> Movie { get; set; }
	/// <summary>In Warsaw.</summary>
	string NetworkStreamingUrl { get; set; }
	/// <summary>In Warsaw.</summary>
	string VideoIdentifier { get; set; }
}

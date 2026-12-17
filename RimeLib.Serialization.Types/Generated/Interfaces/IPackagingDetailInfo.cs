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

/// <summary>PackagingDetailInfo, in Venice.</summary>
public interface IPackagingDetailInfo : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	bool IncludeAnimation { get; set; }
	/// <summary>In Venice.</summary>
	bool IncludeMeshes { get; set; }
	/// <summary>In Venice.</summary>
	bool IncludeSounds { get; set; }
	/// <summary>In Venice.</summary>
	bool IncludeTextures { get; set; }
	/// <summary>In Venice.</summary>
	int LodsToSkip { get; set; }
	/// <summary>In Venice.</summary>
	int MipsToSkip { get; set; }
}

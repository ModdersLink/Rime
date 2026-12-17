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

/// <summary>SpartaStreamingInstallStateData, in Warsaw.</summary>
public interface ISpartaStreamingInstallStateData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float InstallProgress { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsInstalling { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsMpInstalled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsSpInstalled { get; set; }
	/// <summary>In Warsaw.</summary>
	float SpInstallProgress { get; set; }
}

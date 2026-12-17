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

/// <summary>SpartaStreamingInstallEntityData, in Warsaw.</summary>
public interface ISpartaStreamingInstallEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	float InstallProgress { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsInstalling { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsMpInstalled { get; set; }
}

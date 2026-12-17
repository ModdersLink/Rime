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

/// <summary>ProfileOptionsAsset, in Havana, Venice, Warsaw.</summary>
public interface IProfileOptionsAsset : IAsset
{
	bool AutoSaveOnQuit { get; set; }
	string ContentName { get; set; }
	string FileName { get; set; }
	uint FileSize { get; set; }
	RefArray<IProfileOptionData> Options { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IProfileOptionData> OptionsGen4a { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IProfileOptionData> OptionsGen4b { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IProfileOptionData> OptionsPs3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IProfileOptionData> OptionsWin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IProfileOptionData> OptionsXenon { get; set; }
}

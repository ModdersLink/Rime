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

/// <summary>NuiSpeechDataSetPhrase, in Havana, Warsaw.</summary>
public interface INuiSpeechDataSetPhrase : INuiSpeechPhrase
{
	/// <summary>In Havana, Warsaw.</summary>
	IUISimpleDataSource DataSource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	NuiSpeechTargetDataType DataType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceUpdate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Param { get; set; }
}

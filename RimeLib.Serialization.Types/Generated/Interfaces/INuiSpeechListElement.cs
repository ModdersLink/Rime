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

/// <summary>NuiSpeechListElement, in Warsaw.</summary>
public interface INuiSpeechListElement : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	string Sid { get; set; }
	/// <summary>In Warsaw.</summary>
	string Tag { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> Variations { get; set; }
}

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

/// <summary>NuiSpeechDialect, in Warsaw.</summary>
public interface INuiSpeechDialect : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	Dialect Dialect { get; set; }
	/// <summary>In Warsaw.</summary>
	LanguageFormat Language { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	string Tag { get; set; }
}

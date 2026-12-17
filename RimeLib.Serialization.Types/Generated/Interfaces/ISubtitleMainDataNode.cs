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

/// <summary>SubtitleMainDataNode, in Venice.</summary>
public interface ISubtitleMainDataNode : ITreeNodeBase
{
	/// <summary>In Venice.</summary>
	LanguageFormat Language { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<ISubtitleDataNode> Subtitles { get; set; }
}

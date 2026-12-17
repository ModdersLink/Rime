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

/// <summary>UIFontAsset, in Venice, Warsaw.</summary>
public interface IUIFontAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	bool Bold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CompleteJapanese { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CompleteKorean { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CompleteTraditionalChinese { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool NumericsOnly { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<string> ScaleformFontName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string SourceFile { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUITextDatabase> TextDatabase { get; set; }
}

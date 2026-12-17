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

/// <summary>UICreditsPage, in Venice.</summary>
public interface IUICreditsPage : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	string Header1 { get; set; }
	/// <summary>In Venice.</summary>
	string Header2 { get; set; }
	/// <summary>In Venice.</summary>
	List<IUICreditsLine> Lines { get; set; }
}

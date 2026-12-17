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

/// <summary>UIMouseButtonsGroup, in Warsaw.</summary>
public interface IUIMouseButtonsGroup : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool IsDurango { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsOrbis { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsPS3 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsWin32 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsXenon { get; set; }
}

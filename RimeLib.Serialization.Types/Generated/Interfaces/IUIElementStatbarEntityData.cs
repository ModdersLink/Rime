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

/// <summary>UIElementStatbarEntityData, in Warsaw.</summary>
public interface IUIElementStatbarEntityData : IUIElementStatbarBaseEntityData
{
	/// <summary>In Warsaw.</summary>
	bool ShowIfEmpty { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ShowIfFull { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IUIElementStatbarStyle> Style { get; set; }
}

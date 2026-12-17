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

/// <summary>UIModDescription, in Havana, Venice, Warsaw.</summary>
public interface IUIModDescription : IUIItemDescription
{
	string Desc { get; set; }
	string FullName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconPath { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Identifier { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Mod { get; set; }
	string ShortName { get; set; }
}

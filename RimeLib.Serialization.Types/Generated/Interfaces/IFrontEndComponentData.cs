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

/// <summary>FrontEndComponentData, in Havana, Venice, Warsaw.</summary>
public interface IFrontEndComponentData : IUIComponentData
{
	/// <summary>In Havana.</summary>
	int BecomeLegendaryTimeOutTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIStreamInstallGroup> Groups { get; set; }
}

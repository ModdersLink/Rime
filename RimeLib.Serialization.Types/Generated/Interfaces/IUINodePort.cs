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

/// <summary>UINodePort, in Havana, Venice, Warsaw.</summary>
public interface IUINodePort : IDataContainer
{
	bool AllowManualRemove { get; set; }
	string InstanceName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsReferencePort { get; set; }
	string Name { get; set; }
	UIWidgetEventID Query { get; set; }
}

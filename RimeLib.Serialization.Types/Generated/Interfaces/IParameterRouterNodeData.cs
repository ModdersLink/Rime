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

/// <summary>ParameterRouterNodeData, in Havana, Warsaw.</summary>
public interface IParameterRouterNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort DefaultOut { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IParameterRouterEntry> ParameterRouterEntries { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort RouteIn { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort RouteOut { get; set; }
}

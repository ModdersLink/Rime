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

/// <summary>ParamRouterNodeData, in Havana.</summary>
public interface IParamRouterNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort DefaultOut { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> IO { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort RouteIn { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort RouteOut { get; set; }
}

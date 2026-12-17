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

/// <summary>UINodeData, in Havana, Venice, Warsaw.</summary>
public interface IUINodeData : IDataContainer
{
	bool IsRootNode { get; set; }
	string Name { get; set; }
	CtrRef<IUIGraphAsset> ParentGraph { get; set; }
	bool ParentIsScreen { get; set; }
}

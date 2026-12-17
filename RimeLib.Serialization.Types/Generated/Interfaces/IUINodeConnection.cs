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

/// <summary>UINodeConnection, in Havana, Venice, Warsaw.</summary>
public interface IUINodeConnection : IDataContainer
{
	int NumScreensToPop { get; set; }
	CtrRef<IUINodeData> SourceNode { get; set; }
	CtrRef<IUINodePort> SourcePort { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SourcePortName { get; set; }
	CtrRef<IUINodeData> TargetNode { get; set; }
	CtrRef<IUINodePort> TargetPort { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TargetPortName { get; set; }
}

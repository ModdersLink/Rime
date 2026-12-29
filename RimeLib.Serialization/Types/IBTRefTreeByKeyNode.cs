///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BTRefTreeByKeyNode, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// Default of BTNodeData.NodeType: 12 in PVZGW1.<br/>
	/// </remarks>
	public interface IBTRefTreeByKeyNode :
		IBTNodeData
	{
		/// <remarks>
		/// BTRefTreeKey: 'BTRefTreeKey' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IBTRefTreeKey? BTRefTreeKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

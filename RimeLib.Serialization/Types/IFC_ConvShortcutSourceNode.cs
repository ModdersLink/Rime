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
	/// FC_ConvShortcutSourceNode, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// Default of FC_ConvShortcutNode.IsSource: true in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_ConvShortcutSourceNode :
		IFC_ConvShortcutNode
	{
		/// <remarks>
		/// ResolvedTargetNode: 'FC_ConvNode' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_ConvNode? ResolvedTargetNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

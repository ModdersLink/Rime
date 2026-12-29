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
	/// BTCommentNode, declared in Beyond, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison, PVZGW3.<br/>
	/// Default of BTNodeData.NodeType: 13 in Beyond, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBTCommentNode :
		IBTNodeData
	{
		/// <remarks>
		/// CommentText: 'CString' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: "" in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		string CommentText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommentTextWidth: 'Int32' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: 300 in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		int CommentTextWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

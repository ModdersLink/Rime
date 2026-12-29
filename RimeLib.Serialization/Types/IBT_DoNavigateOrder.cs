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
	/// BT_DoNavigateOrder, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IBT_DoNavigateOrder :
		IBTTaskFunc
	{
		/// <remarks>
		/// Order: 'NavOrder' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Init: true, Reset: true } in NFS12.<br/>
		/// </remarks>
		INavOrder Order
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

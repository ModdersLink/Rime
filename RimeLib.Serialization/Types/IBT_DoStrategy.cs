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
	/// BT_DoStrategy, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IBT_DoStrategy :
		IBTTaskFunc
	{
		/// <remarks>
		/// Strategy: 'EStrategy' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		EStrategy Strategy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Context: 'EContext' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 3 in NFS12.<br/>
		/// </remarks>
		EContext Context
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

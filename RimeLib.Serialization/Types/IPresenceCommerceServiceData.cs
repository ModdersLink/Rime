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
	/// PresenceCommerceServiceData, declared in DAI, MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IPresenceCommerceServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// OverlayFiles: 'OverlayFileUrl[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IOverlayFileUrl> OverlayFiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

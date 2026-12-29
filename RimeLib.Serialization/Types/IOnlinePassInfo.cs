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
	/// OnlinePassInfo, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IOnlinePassInfo :
		IAsset
	{
		/// <remarks>
		/// OnlinePasses: 'OnlinePass[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IOnlinePass?> OnlinePasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

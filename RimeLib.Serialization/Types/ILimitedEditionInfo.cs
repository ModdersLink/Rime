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
	/// LimitedEditionInfo, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface ILimitedEditionInfo :
		IAsset
	{
		/// <remarks>
		/// LimitedEditions: 'LimitedEdition[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<ILimitedEdition?> LimitedEditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

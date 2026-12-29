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
	/// InclusionOptionFilterEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IInclusionOptionFilterEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// IncludedOptions: 'InclusionOption[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IInclusionOption> IncludedOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// ScatterContentSpawnData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IScatterContentSpawnData :
		IExtraSpawnData
	{
		/// <remarks>
		/// ScatterContentSettings: 'ScatterContentSettings' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// Default: { Category: -1, TuningOverride: null, ShouldPersist: true } in Contact, DAI.<br/>
		/// </remarks>
		IScatterContentSettings ScatterContentSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

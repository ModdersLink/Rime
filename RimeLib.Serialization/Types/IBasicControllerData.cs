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
	/// BasicControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IBasicControllerData :
		ICinebotControllerData
	{
		/// <remarks>
		/// Transposer: 'CinebotTransposerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotTransposerData? Transposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Composer: 'CinebotComposerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotComposerData? Composer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeScale: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float TimeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// ImpulseControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IImpulseControllerData :
		ICinebotControllerData
	{
		/// <remarks>
		/// MaxReactions: 'Int32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 3 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		int MaxReactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Responses: 'ImpulseControllerResponse[]' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IList<IImpulseControllerResponse?> Responses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inertia: 'ImpulseControllerInertia' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable in Contact, DAI, none in NFS12.<br/>
		/// Default: { Linear: { x: 2.0, y: 2.0, z: 2.0 }, Angular: { x: 2.0, y: 2.0, z: 2.0 }, FOV: 2.0 } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IImpulseControllerInertia Inertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Limit: 'ImpulseControllerLimit' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable in Contact, DAI, none in NFS12.<br/>
		/// Default: { Linear: { x: 1.0, y: 1.0, z: 1.0 }, Angular: { x: 360.0, y: 360.0, z: 360.0 }, FOV: 90.0 } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IImpulseControllerLimit Limit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// CollisionPushInControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface ICollisionPushInControllerData :
		ICinebotControllerData
	{
		/// <summary>
		/// The type of CollisionPushInControllerData.PushInReturnBlend, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotTransitionBlendData?: 'CinebotTransitionBlendData' from Contact.<br/>
		/// ICinebotBlendData?: 'CinebotBlendData' from DAI, NFS12.<br/>
		/// </remarks>
		public union PushInReturnBlendUnion(ICinebotTransitionBlendData?, ICinebotBlendData?);

		/// <remarks>
		/// TimeToDelay: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float TimeToDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushInReturnBlend: 'CinebotTransitionBlendData' in Contact, 'CinebotBlendData' in DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		PushInReturnBlendUnion PushInReturnBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: true in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyCheckStaticObjects: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool OnlyCheckStaticObjects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePushInReturnBlend: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: true in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool UsePushInReturnBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

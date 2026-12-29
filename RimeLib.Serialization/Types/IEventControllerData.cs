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
	/// EventControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IEventControllerData :
		ICinebotControllerData
	{
		/// <remarks>
		/// Conditions: 'CinebotConditionData[]' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IList<ICinebotConditionData?> Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinebotEventName: 'CString' in Contact, DAI, NFS12.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: "" in Contact, DAI, NFS12.<br/>
		/// </remarks>
		string CinebotEventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionRayLength: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float CollisionRayLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FramesToDelay: 'Int32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		int FramesToDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XOR_Conditions: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool XOR_Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestForOcclusion: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool TestForOcclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestCollisionWithCamera: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool TestCollisionWithCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestVehicleIsOnTerrain: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool TestVehicleIsOnTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

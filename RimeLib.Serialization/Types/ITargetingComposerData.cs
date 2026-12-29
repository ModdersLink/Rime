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
	/// TargetingComposerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface ITargetingComposerData :
		ICinebotComposerData
	{
		/// <summary>
		/// The type of TargetingComposerData.PitchControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, DAI.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from NFS12.<br/>
		/// </remarks>
		public union PitchControlUnion(int, EntryInputActionEnum);

		/// <summary>
		/// The type of TargetingComposerData.YawControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, DAI.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from NFS12.<br/>
		/// </remarks>
		public union YawControlUnion(int, EntryInputActionEnum);

		/// <remarks>
		/// PitchControl: 'Int32' in Contact, DAI, 'EntryInputActionEnum' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: -754024050 in Contact, DAI, 5 in NFS12.<br/>
		/// </remarks>
		PitchControlUnion PitchControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawControl: 'Int32' in Contact, DAI, 'EntryInputActionEnum' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: -1921408025 in Contact, DAI, 4 in NFS12.<br/>
		/// </remarks>
		YawControlUnion YawControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawSpeed: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float YawSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSpeed: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float PitchSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPitch: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 89.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float MaxPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPitch: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: -89.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float MinPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 45.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roll: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float Roll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearPlane: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: -1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float NearPlane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarPlane: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: -1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FarPlane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

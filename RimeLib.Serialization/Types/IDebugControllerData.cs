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
	/// DebugControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IDebugControllerData :
		IBasicControllerData
	{
		/// <summary>
		/// The type of DebugControllerData.IncreaseFOVControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, DAI.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from NFS12.<br/>
		/// </remarks>
		public union IncreaseFOVControlUnion(int, EntryInputActionEnum);

		/// <summary>
		/// The type of DebugControllerData.DecreaseFOVControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, DAI.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from NFS12.<br/>
		/// </remarks>
		public union DecreaseFOVControlUnion(int, EntryInputActionEnum);

		/// <remarks>
		/// IncreaseFOVControl: 'Int32' in Contact, DAI, 'EntryInputActionEnum' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: 899534898 in Contact, DAI, 128 in NFS12.<br/>
		/// </remarks>
		IncreaseFOVControlUnion IncreaseFOVControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreaseFOVControl: 'Int32' in Contact, DAI, 'EntryInputActionEnum' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: 899534898 in Contact, DAI, 128 in NFS12.<br/>
		/// </remarks>
		DecreaseFOVControlUnion DecreaseFOVControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVSpeed: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 10.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FOVSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFOV: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 120.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float MaxFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// MovementBehavior, declared in Contact, DAI, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IMovementBehavior :
		IDataContainer
	{
		/// <remarks>
		/// Timeout: 'Float32' in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2.<br/>
		/// </remarks>
		float Timeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnValue: 'ENodeState' in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		ENodeState ReturnValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireAndForget: 'Boolean' in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool FireAndForget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTimeout: 'Boolean' in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool UseTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehaviorIdentifier: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int BehaviorIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseMoverTuneId: 'MoverTuneId' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Id: -1 } in DAI.<br/>
		/// </remarks>
		IMoverTuneId BaseMoverTuneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseMoveSpeedMultiplier: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float BaseMoveSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Breakout: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool Breakout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeleportResponse: 'MovementBehavior_TeleportResponse' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		MovementBehavior_TeleportResponse TeleportResponse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "Undefined" in PVZGW2.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

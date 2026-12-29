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
	/// DamageGateData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDamageGateData :
		IDataContainer
	{
		/// <remarks>
		/// GateMaxDamageProvider: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? GateMaxDamageProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GateDurationProvider: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? GateDurationProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GateValueProvider: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? GateValueProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GateCooldownProvider: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? GateCooldownProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GateInputPropertyHashes: 'GateInputPropertyHashes' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { GateCooldown: 0, GateValue: 0, GateMaxDamage: 0, GateDuration: 0 } in Morrison.<br/>
		/// </remarks>
		IGateInputPropertyHashes GateInputPropertyHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GateOutputEventHashes: 'GateOutputEventHashes' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { GateBroken: 0, GateHolding: 0 } in Morrison.<br/>
		/// </remarks>
		IGateOutputEventHashes GateOutputEventHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GateInputEventHashes: 'GateInputEventHashes' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { GateDisable: 0, GateEnable: 0 } in Morrison.<br/>
		/// </remarks>
		IGateInputEventHashes GateInputEventHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

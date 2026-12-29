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
	/// ApplyExternalImpulseAsset, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IApplyExternalImpulseAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of ApplyExternalImpulseAsset.ApplyDuringPhysicsStates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;BeyondPhysicsState&gt;: 'BeyondPhysicsState[]' from Beyond.<br/>
		/// IList&lt;DylanPhysicsState&gt;: 'DylanPhysicsState[]' from Morrison.<br/>
		/// </remarks>
		public union ApplyDuringPhysicsStatesUnion(IList<BeyondPhysicsState>, IList<DylanPhysicsState>);

		/// <remarks>
		/// ApplyDuringPhysicsStates: 'BeyondPhysicsState[]' in Beyond, 'DylanPhysicsState[]' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ApplyDuringPhysicsStatesUnion ApplyDuringPhysicsStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Impulse: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float Impulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

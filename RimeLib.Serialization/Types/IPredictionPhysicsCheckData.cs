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
	/// PredictionPhysicsCheckData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IPredictionPhysicsCheckData
	{
		/// <summary>
		/// The type of PredictionPhysicsCheckData.States, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;BeyondPhysicsState&gt;: 'BeyondPhysicsState[]' from Beyond.<br/>
		/// IList&lt;DylanPhysicsState&gt;: 'DylanPhysicsState[]' from Morrison.<br/>
		/// </remarks>
		public union StatesUnion(IList<BeyondPhysicsState>, IList<DylanPhysicsState>);

		/// <remarks>
		/// States: 'BeyondPhysicsState[]' in Beyond, 'DylanPhysicsState[]' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		StatesUnion States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoNotRunInWorldAppliedVelocity: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: true in Beyond, Morrison.<br/>
		/// </remarks>
		bool DoNotRunInWorldAppliedVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoNotRunInPenaltyFall: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool DoNotRunInPenaltyFall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

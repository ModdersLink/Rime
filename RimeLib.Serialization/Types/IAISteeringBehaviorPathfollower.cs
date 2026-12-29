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
	/// AISteeringBehaviorPathfollower, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IAISteeringBehaviorPathfollower :
		IAIPathfollower
	{
		/// <remarks>
		/// SteeringBehaviors: 'AISteeringBehaviorData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAISteeringBehaviorData?> SteeringBehaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleController: 'PIDData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Q: 2.0, MaxITerm: 1.0, MaxPTerm: 1.0, ErrorSumDecay: 0.05, D: 0.0, P: 0.4, MaxErrorSum: 10.0, MaxError: 1.0, MaxOutput: 1.0, I: 0.0, MaxQTerm: 1.0, MaxDTerm: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPIDData ThrottleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringController: 'PIDData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Q: 2.0, MaxITerm: 1.0, MaxPTerm: 1.0, ErrorSumDecay: 0.05, D: 0.0, P: 0.4, MaxErrorSum: 10.0, MaxError: 1.0, MaxOutput: 1.0, I: 0.0, MaxQTerm: 1.0, MaxDTerm: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPIDData SteeringController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Maxdanger: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.9 in Kingston.<br/>
		/// </remarks>
		float Maxdanger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x84d2aabd: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 3.0 in Kingston.<br/>
		/// </remarks>
		float _field_0x84d2aabd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringLookAheadMin: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float SteeringLookAheadMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxReverseSteer: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.75 in Kingston.<br/>
		/// </remarks>
		float MaxReverseSteer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4ba062cb: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0x4ba062cb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

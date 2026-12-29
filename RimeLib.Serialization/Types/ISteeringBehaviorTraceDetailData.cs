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
	/// SteeringBehaviorTraceDetailData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISteeringBehaviorTraceDetailData
	{
		/// <summary>
		/// The type of SteeringBehaviorTraceDetailData.danger, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAISteeringValue: 'AISteeringValue' from Glacier.<br/>
		/// IList&lt;float&gt;: 'Float32[]' from Kingston.<br/>
		/// </remarks>
		public union dangerUnion(IAISteeringValue, IList<float>);

		/// <summary>
		/// The type of SteeringBehaviorTraceDetailData.Interest, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAISteeringValue: 'AISteeringValue' from Glacier.<br/>
		/// IList&lt;float&gt;: 'Float32[]' from Kingston.<br/>
		/// </remarks>
		public union InterestUnion(IAISteeringValue, IList<float>);

		/// <remarks>
		/// Name: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvalS: '_type_0x3df7b7fc[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x3df7b7fc> EvalS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedAdjustment: 'AISteeringValue' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { minmax: { X: 0.0, Y: 1.0 }, MinMaxInterest: { X: 0.0, Y: 1.0 }, MinMaxSpeed: 0.0, Weight: 1.0 } in Glacier.<br/>
		/// </remarks>
		IAISteeringValue SpeedAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// danger: 'AISteeringValue' in Glacier, 'Float32[]' in Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { minmax: { X: 0.0, Y: 1.0 }, MinMaxInterest: { X: 0.0, Y: 1.0 }, MinMaxSpeed: 0.0, Weight: 1.0 } in Glacier.<br/>
		/// </remarks>
		dangerUnion danger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interest: 'AISteeringValue' in Glacier, 'Float32[]' in Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { minmax: { X: 0.0, Y: 1.0 }, MinMaxInterest: { X: 0.0, Y: 1.0 }, MinMaxSpeed: 0.0, Weight: 1.0 } in Glacier.<br/>
		/// </remarks>
		InterestUnion Interest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Eval: '_type_0x3df7b7fc' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Interest: 0.0, SpeedAdjustment: 0.0, danger: 0.0, MaxSpeed: 0.0, Strafe: false, turnInPlace: false } in Glacier.<br/>
		/// </remarks>
		I_type_0x3df7b7fc Eval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

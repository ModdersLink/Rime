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
	/// NoiseControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface INoiseControllerData :
		ICinebotControllerData
	{
		/// <summary>
		/// The type of NoiseControllerData.CurveParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotCurveData?: 'CinebotCurveData' from Contact, DAI.<br/>
		/// ICurveData?: 'CurveData' from NFS12.<br/>
		/// </remarks>
		public union CurveParamsUnion(ICinebotCurveData?, ICurveData?);

		/// <remarks>
		/// Parameter: 'CinebotNoiseParameter' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: 0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		CinebotNoiseParameter Parameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Frequency: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float Frequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roughness: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float Roughness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Magnitude: 'Vec3' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IVec3 Magnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Octaves: 'Int32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		int Octaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delay: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RampIn: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float RampIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: -1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RampOut: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float RampOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurveParams: 'CinebotCurveData' in Contact, DAI, 'CurveData' in NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		CurveParamsUnion CurveParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurveDampingTime: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float CurveDampingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionGoesFalseBehavior: 'CinebotConditionGoesFalseBehavior' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: 2 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		CinebotConditionGoesFalseBehavior ConditionGoesFalseBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

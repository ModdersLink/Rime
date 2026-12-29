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
	/// SensingArea, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ISensingArea
	{
		/// <remarks>
		/// AwareTimeDistanceCurve: 'FloatCurve' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IFloatCurve? AwareTimeDistanceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwareTimeAngleCurve: 'FloatCurve' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IFloatCurve? AwareTimeAngleCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaId: 'SensingAreaId' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { AreaCategory: 801911457, AreaType: 24921878 } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ISensingAreaId AreaId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Range: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 40.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float Range
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Angle: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 60.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float Angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleAbove: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 15.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float AngleAbove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleBelow: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 55.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float AngleBelow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeScale: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float TimeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledRefCount: 'Int32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int EnabledRefCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: true in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// AccumulateOverTimeOp, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAccumulateOverTimeOp :
		IWeatheringOp
	{
		/// <remarks>
		/// TargetValue: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float TargetValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialValue: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float InitialValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToReachTarget: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Tunguska, 0.01 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float TimeToReachTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepValueWhenMaterialChanged: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool KeepValueWhenMaterialChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// DVRMomentEvent, declared in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IDVRMomentEvent :
		IDataContainer
	{
		/// <remarks>
		/// MomentType: 'Moments' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 4 in Casablanca, 6 in Havana, Tunguska, Warsaw, 9 in PVZGW1.<br/>
		/// </remarks>
		Moments MomentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondsStartTime: 'Float32' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SecondsStartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondsDurationTime: 'Float32' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SecondsDurationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MomentId: 'CString' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		string MomentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableTiming: 'Boolean' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool VariableTiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filename: 'CString' in PVZGW1.<br/>
		/// Flags: LayoutImmutable in PVZGW1.<br/>
		/// Default: "" in PVZGW1.<br/>
		/// </remarks>
		string Filename
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

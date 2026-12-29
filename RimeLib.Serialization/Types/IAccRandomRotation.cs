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
	/// AccRandomRotation, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IAccRandomRotation :
		IAccumulativeRule
	{
		/// <remarks>
		/// AxisName: 'AxisName' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1 in Contact.<br/>
		/// </remarks>
		AxisName AxisName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distribution: 'Distribution1D' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDistribution1D? Distribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// AvailableFloatValues, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface IAvailableFloatValues
	{
		/// <remarks>
		/// ValueType: 'AvailableFloatValueType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		AvailableFloatValueType ValueType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Range: 'FloatRange' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MinValue: 0.0, MaxValue: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IFloatRange Range
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SparseValues: 'SparseFloatValues' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Values: null } in Casablanca.<br/>
		/// </remarks>
		ISparseFloatValues SparseValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

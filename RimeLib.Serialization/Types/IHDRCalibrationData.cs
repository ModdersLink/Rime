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
	/// HDRCalibrationData, declared in Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IHDRCalibrationData :
		IIOptionData,
		IEntityData
	{
		/// <summary>
		/// The type of HDRCalibrationData.AvailabilityExpression, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDiceExpressionGraphBase?: 'DiceExpressionGraphBase' from Glacier.<br/>
		/// IDiceExpression?: 'DiceExpression' from Kingston.<br/>
		/// </remarks>
		public union AvailabilityExpressionUnion(IDiceExpressionGraphBase?, IDiceExpression?);

		/// <remarks>
		/// AvailabilityExpression: 'DiceExpressionGraphBase' in Glacier, 'DiceExpression' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		AvailabilityExpressionUnion AvailabilityExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LabelHash: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint LabelHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionHash: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint DescriptionHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

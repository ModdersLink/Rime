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
	/// PieWedgeQueryFilterAsset, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IPieWedgeQueryFilterAsset :
		ICommandQueryFilterAsset
	{
		/// <remarks>
		/// FromInput: 'FilterInputAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFilterInputAsset? FromInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToInput: 'FilterInputAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFilterInputAsset? ToInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RatioAsset: 'FloatAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFloatAsset? RatioAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleInput: 'FloatAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFloatAsset? AngleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PieWedgeBus: 'PieWedgeResultBusAsset' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IPieWedgeResultBusAsset? PieWedgeBus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FromZone1: 'PieWedgeZone' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { RangeMin: 0.0, RangeMax: 5.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC25, Morrison, { RangeMin: 0.0, RangeMax: 5.0, RangeIdeal: -1.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IPieWedgeZone FromZone1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToZone1: 'PieWedgeZone' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { RangeMin: 0.0, RangeMax: 5.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC25, Morrison, { RangeMin: 0.0, RangeMax: 5.0, RangeIdeal: -1.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IPieWedgeZone ToZone1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FromZone0: 'PieWedgeZone' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { RangeMin: 0.0, RangeMax: 5.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC25, Morrison, { RangeMin: 0.0, RangeMax: 5.0, RangeIdeal: -1.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IPieWedgeZone FromZone0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToZone0: 'PieWedgeZone' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { RangeMin: 0.0, RangeMax: 5.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC25, Morrison, { RangeMin: 0.0, RangeMax: 5.0, RangeIdeal: -1.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IPieWedgeZone ToZone0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnSetMethod: 'ReturnSet' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		ReturnSet ReturnSetMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsesVerticalOffsets: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		bool UsesVerticalOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

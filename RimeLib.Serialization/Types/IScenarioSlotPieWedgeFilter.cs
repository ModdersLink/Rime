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
	/// ScenarioSlotPieWedgeFilter, declared in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IScenarioSlotPieWedgeFilter :
		IScenarioSlotRelativeFilter
	{
		/// <remarks>
		/// _field_0xdfdb473a: 'PieWedgeZone' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x866f4c75: 0.0, RangeMax: 5.0, RangeIdeal: -1.0, _field_0xe9d0a7a2: 0.0, HalfAngle: 180.0, _field_0xe2358ef7: 0.0, _field_0x915e025f: 0.0 } in Dingo.<br/>
		/// </remarks>
		IPieWedgeZone _field_0xdfdb473a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbec2f558: 'PieWedgeZone' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x866f4c75: 0.0, RangeMax: 5.0, RangeIdeal: -1.0, _field_0xe9d0a7a2: 0.0, HalfAngle: 180.0, _field_0xe2358ef7: 0.0, _field_0x915e025f: 0.0 } in Dingo.<br/>
		/// </remarks>
		IPieWedgeZone _field_0xbec2f558
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x702fc87b: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x702fc87b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7d0e4efd: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x7d0e4efd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsesVerticalOffsets: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool UsesVerticalOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FromMasterZone: 'PieWedgeZone' in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { RangeMin: 0.0, RangeMax: 5.0, RangeIdeal: -1.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in Dingo_1.0.32.5, Glacier, Madden25, Madden26, { RangeMin: 0.0, RangeMax: 5.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC25, Morrison.<br/>
		/// </remarks>
		IPieWedgeZone FromMasterZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToMasterZone: 'PieWedgeZone' in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { RangeMin: 0.0, RangeMax: 5.0, RangeIdeal: -1.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in Dingo_1.0.32.5, Glacier, Madden25, Madden26, { RangeMin: 0.0, RangeMax: 5.0, AngleFacing: 0.0, HalfAngle: 180.0, VerticalOffsetMin: 0.0, VerticalOffsetMax: 0.0 } in FC25, Morrison.<br/>
		/// </remarks>
		IPieWedgeZone ToMasterZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreDistanceWeight: 'Float32' in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float ScoreDistanceWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreAngleWeight: 'Float32' in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float ScoreAngleWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

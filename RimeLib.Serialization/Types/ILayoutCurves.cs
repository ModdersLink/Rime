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
	/// LayoutCurves, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ILayoutCurves
	{
		/// <summary>
		/// The type of LayoutCurves.CurveIndex, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// int: 'Int32' from FC25, Madden25, Morrison.<br/>
		/// </remarks>
		public union CurveIndexUnion(uint, int);

		/// <remarks>
		/// _field_0xf220e6ba: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xf220e6ba
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x71344671: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x71344671
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForEachSlot: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		bool ForEachSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurveIndex: 'UInt32' in Dingo_1.0.32.5, FC26, Glacier, Madden26, 'Int32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		CurveIndexUnion CurveIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// numSlots: 'UInt32' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		uint numSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSlots: 'UInt32' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// </remarks>
		uint NumSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

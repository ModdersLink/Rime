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
	/// MouseStateAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IMouseStateAsset :
		ITableValueAsset
	{
		/// <summary>
		/// The type of MouseStateAsset.Default, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMouseStateInfo: 'MouseStateInfo' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// Void: 'Void' from Madden25.<br/>
		/// </remarks>
		public union DefaultUnion(IMouseStateInfo, Void);

		/// <remarks>
		/// Default: 'MouseStateInfo' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison, 'Void' in Madden25.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison, none in Madden25.<br/>
		/// Default: { _field_0x1f7c8364: 0, _field_0xc5965b7b: 0, _field_0xb473069c: 0, _field_0x1d3e683b: 0.0, _field_0xd5f69c17: 0.0, _field_0x25441da1: 0.0 } in Dingo, { DeltaX: 0, DeltaY: 0, DeltaWheel: 0, DeltaXSpeed: 0.0, DeltaYSpeed: 0.0, DeltaWheelSpeed: 0.0 } in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// </remarks>
		DefaultUnion Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

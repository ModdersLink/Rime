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
	/// EcsTimelineAutoTestColorComponent, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsTimelineAutoTestColorComponent :
		IEcsComponent
	{
		/// <summary>
		/// The type of EcsTimelineAutoTestColorComponent.ColorNoAlpha, which differs between games.
		/// </summary>
		/// <remarks>
		/// IColorRGB: 'ColorRGB' from Dingo.<br/>
		/// IColorRgb: 'ColorRgb' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union ColorNoAlphaUnion(IColorRGB, IColorRgb);

		/// <remarks>
		/// ColorWithAlpha: 'ColorRgba' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { _field_0xe4bdbe7b: 1.0, _field_0xbdc9524f: 1.0, _field_0x01f58320: 1.0, _field_0xe7e413c5: 1.0, Metadata: 1 } in Dingo, { R: 1.0, G: 1.0, B: 1.0, A: 1.0, Metadata: 1 } in Dingo_1.0.32.5, Glacier, { R: 1.0, G: 1.0, B: 1.0, A: 1.0, MetaData: 1 } in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IColorRgba ColorWithAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorNoAlpha: 'ColorRGB' in Dingo, 'ColorRgb' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { _field_0xe4bdbe7b: 1.0, _field_0xbdc9524f: 1.0, _field_0x01f58320: 1.0, Metadata: 1 } in Dingo, { R: 1.0, G: 1.0, B: 1.0, Metadata: 1 } in Dingo_1.0.32.5, Glacier, { R: 1.0, G: 1.0, B: 1.0, MetaData: 1 } in FC25, FC26, Madden25.<br/>
		/// </remarks>
		ColorNoAlphaUnion ColorNoAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

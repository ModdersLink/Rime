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
	/// EcsRimeSvgDynamicState, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IEcsRimeSvgDynamicState
	{
		/// <summary>
		/// The type of EcsRimeSvgDynamicState.CornerSizes, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x34bfffa9: '_type_0x34bfffa9' from Dingo.<br/>
		/// I_type_0x9652a188: '_type_0x9652a188' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union CornerSizesUnion(I_type_0x34bfffa9, I_type_0x9652a188);

		/// <remarks>
		/// Image: 'SvgBaseImage' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ISvgBaseImage? Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CornerSizes: '_type_0x34bfffa9' in Dingo, '_type_0x9652a188' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0x76e5ce03: 0.0, _field_0x88f9e5fd: 0.0, _field_0x159675c6: 0.0, _field_0xf22d832f: 0.0, _field_0xb319511b: false } in Dingo, { TopLeft: 0.0, TopRight: 0.0, BottomRight: 0.0, BottomLeft: 0.0, _field_0xa8ef9b3f: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		CornerSizesUnion CornerSizes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RasterMode: 'RimeSvgRasterSizeMode' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		RimeSvgRasterSizeMode RasterMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResizeMode: 'RimeSvgResizeMode' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		RimeSvgResizeMode ResizeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RasterScale: 'Float32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		float RasterScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RasterizeSize: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		uint RasterizeSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'RimeVerticalContentAlignment' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		RimeVerticalContentAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'RimeHorizontalContentAlignment' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		RimeHorizontalContentAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x496420b3: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x496420b3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipToBounds: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		bool ClipToBounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLocaleDirection: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		bool UseLocaleDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x80b8c766: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x80b8c766
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagTeleported0: 'UInt8' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		byte FieldFlagTeleported0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x16212682: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x16212682
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa6383084: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xa6383084
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlipHorizontal: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		bool FlipHorizontal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlipVertical: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		bool FlipVertical
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RasterizeOnSizeChanged: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		bool RasterizeOnSizeChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCustomRasterSize: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// </remarks>
		bool UseCustomRasterSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmoothEdges: 'Boolean' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Glacier, Madden26.<br/>
		/// </remarks>
		bool SmoothEdges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

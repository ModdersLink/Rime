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
	/// RimeSvgFillLayer, declared in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IRimeSvgFillLayer :
		IRimeFillStyleLayer
	{
		/// <remarks>
		/// Color: 'ColorListValue' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Beyond, FC25, FC26, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "" } in Dingo, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Dingo_1.0.32.5, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null } in Glacier, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Kingston, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Morrison.<br/>
		/// </remarks>
		IColorListValue Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Image: 'SvgBaseImage' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// </remarks>
		ISvgBaseImage? Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResizeMode: 'RimeSvgResizeMode' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		RimeSvgResizeMode ResizeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alpha: 'Float32' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		float Alpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// a: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
